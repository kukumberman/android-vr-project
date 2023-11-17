using Game.States;
using Injection;
using Unity.Netcode;

namespace Project.States
{
    public sealed class GameplayState : GameState
    {
        [Inject]
        private LevelController _level;

        [Inject]
        private NetworkShutdownManager _shutdownManager;

        [Inject]
        private NetworkInventoryManager _inventoryManager;

        [Inject]
        private PointerRaycastController _pointerRaycaster;

        private NetworkPlayerController _localPlayer;

        private PlayerInteractionBehaviour _playerInteraction;

        public override void Initialize()
        {
            _level.ToggleMenuCamera(false);

            NetworkPlayerController.OnLocalPlayerSpawned +=
                NetworkPlayerController_OnLocalPlayerSpawned;

            if (NetworkManager.Singleton.IsServer)
            {
                _level.LoadScene();
            }
        }

        public override void Dispose()
        {
            NetworkPlayerController.OnLocalPlayerSpawned -=
                NetworkPlayerController_OnLocalPlayerSpawned;

            if (_localPlayer != null)
            {
                UnsubscribeFromLocalPlayerEvents();
            }
        }

        private void SubscribeToLocalPlayerEvents()
        {
            _playerInteraction.OnButtonInteracted += GameplayState_OnButtonInteracted;
            _playerInteraction.OnRadialMenuAction += Interaction_OnRadialMenuAction;

            _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;
        }

        private void UnsubscribeFromLocalPlayerEvents()
        {
            _playerInteraction.OnButtonInteracted -= GameplayState_OnButtonInteracted;
            _playerInteraction.OnRadialMenuAction -= Interaction_OnRadialMenuAction;

            _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;
        }

        private void NetworkPlayerController_OnLocalPlayerSpawned(
            NetworkPlayerController localPlayer
        )
        {
            _localPlayer = localPlayer;

            _playerInteraction = _localPlayer.LocalController.Interaction;

            SubscribeToLocalPlayerEvents();
        }

        private void GameplayState_OnButtonInteracted(ButtonInteractionType interactionType)
        {
            if (interactionType == ButtonInteractionType.ToggleMovement)
            {
                _localPlayer.LocalController.IsMoving = !_localPlayer.LocalController.IsMoving;
                var idx = _localPlayer.LocalController.IsMoving ? 1 : 0;
                _playerInteraction
                    .GetButtonByType(ButtonInteractionType.ToggleMovement)
                    .UpdateVisualByIndex(idx);
            }
            else if (interactionType == ButtonInteractionType.OpenRadialMenu)
            {
                _playerInteraction.SetActiveRadialMenu(true);
            }
            else if (interactionType == ButtonInteractionType.HideActiveHandItem)
            {
                _inventoryManager.TryHideActiveHandItemServerRpc();
            }
            else if (interactionType == ButtonInteractionType.DropActiveHandItem)
            {
                _inventoryManager.TryDropActiveHandItemServerRpc();
            }
            else if (interactionType == ButtonInteractionType.InventoryOpen)
            {
                _localPlayer.LocalController.Interaction.OpenInventory();
            }
            else if (interactionType == ButtonInteractionType.InventoryClose)
            {
                _localPlayer.LocalController.Interaction.CloseInventory();
            }
        }

        private void Interaction_OnRadialMenuAction(ERadialMenuActionType type)
        {
            if (type == ERadialMenuActionType.ToggleCrouch)
            {
                _localPlayer.LocalController.IsCrouching = !_localPlayer
                    .LocalController
                    .IsCrouching;

                _playerInteraction.SetActiveRadialMenu(false);
            }
            else if (type == ERadialMenuActionType.Menu)
            {
                _shutdownManager.GoToMenu();

                _playerInteraction.SetActiveRadialMenu(false);
            }
        }

        private void PointerRaycaster_OnPointerDoneEvent()
        {
            if (
                _pointerRaycaster.GazedAtObject.TryGetComponent<InventoryItemBehaviour>(
                    out var inventoryItem
                )
            )
            {
                if (!inventoryItem.FixMe_InsideInventory)
                {
                    var networkObject = inventoryItem.GetComponent<NetworkObject>();
                    _inventoryManager.TryPickupItemServerRpc(networkObject);
                }
                else
                {
                    _inventoryManager.TryUseItemServerRpc(inventoryItem.FixMe_SlotIndex);
                }
            }
            else if (
                _pointerRaycaster.GazedAtObject.TryGetComponent<NetworkDoorLock>(out var doorLock)
            )
            {
                var networkObject = doorLock.TargetDoor.GetComponent<NetworkObject>();
                _inventoryManager.HandleDoorInteractionServerRpc(networkObject);
            }
        }
    }
}
