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
            _localPlayer.Controller.GetComponent<PlayerInteractionBehaviour>().OnButtonInteracted +=
                GameplayState_OnButtonInteracted;

            _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;
        }

        private void UnsubscribeFromLocalPlayerEvents()
        {
            _localPlayer.Controller.GetComponent<PlayerInteractionBehaviour>().OnButtonInteracted -=
                GameplayState_OnButtonInteracted;

            _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;
        }

        private void NetworkPlayerController_OnLocalPlayerSpawned(
            NetworkPlayerController localPlayer
        )
        {
            _localPlayer = localPlayer;

            SubscribeToLocalPlayerEvents();
        }

        private void GameplayState_OnButtonInteracted(ButtonInteractionType interactionType)
        {
            if (interactionType == ButtonInteractionType.Movement)
            {
                if (
                    _localPlayer.Controller.CurrentState
                    == PlayerController.PlayerState.MovingForward
                )
                {
                    _localPlayer.Controller.CurrentState = PlayerController.PlayerState.Idle;
                }
                else
                {
                    _localPlayer.Controller.CurrentState = PlayerController
                        .PlayerState
                        .MovingForward;
                }
            }
            else if (interactionType == ButtonInteractionType.Shutdown)
            {
                _shutdownManager.GoToMenu();
            }
            else if (interactionType == ButtonInteractionType.HideActiveHandItem)
            {
                _inventoryManager.TryHideActiveHandItemServerRpc();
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
