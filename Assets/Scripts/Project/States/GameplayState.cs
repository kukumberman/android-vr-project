using Game.States;
using Injection;

namespace Project.States
{
    public sealed class GameplayState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private LevelController _level;

        [Inject]
        private PointerRaycastController _pointerRaycaster;

        private PlayerController _playerController;
        private PlayerInteractionBehaviour _playerInteraction;
        private InventoryView _inventoryView;

        private Inventory _inventory;

        public override void Initialize()
        {
            _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;

            _level.OnLevelLoaded += Level_OnLevelLoaded;
            _level.LoadScene();
        }

        public override void Dispose()
        {
            _level.ToggleMenuCamera(true);

            _level.OnLevelLoaded -= Level_OnLevelLoaded;
            _level.UnloadScene();

            _playerInteraction.ShowButtons(false);
            _playerInteraction.OnMenuAction -= PlayerInteraction_OnMenuAction;
            _playerInteraction.OnMovementAction -= PlayerInteraction_OnMovementAction;

            _inventory.OnInventoryChanged -= Inventory_OnInventoryChanged;

            _inventoryView.Clear();

            _level.DestroyLocalPlayer(_playerController);

            _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;
        }

        private void Level_OnLevelLoaded()
        {
            _playerController = _level.SpawnLocalPlayer();
            _level.ToggleMenuCamera(false);

            _playerInteraction = _playerController.GetComponent<PlayerInteractionBehaviour>();
            _inventoryView = _playerController.GetComponent<InventoryView>();

            _inventoryView.Setup(_inventoryView.SlotsCount);
            _inventory = new Inventory(_inventoryView.SlotsCount);

            _playerInteraction.ShowButtons(true);
            _playerInteraction.OnMenuAction += PlayerInteraction_OnMenuAction;
            _playerInteraction.OnMovementAction += PlayerInteraction_OnMovementAction;

            _inventory.OnInventoryChanged += Inventory_OnInventoryChanged;
        }

        private void PlayerInteraction_OnMovementAction()
        {
            if (_playerController.CurrentState == PlayerController.PlayerState.MovingForward)
            {
                _playerController.CurrentState = PlayerController.PlayerState.Idle;
            }
            else
            {
                _playerController.CurrentState = PlayerController.PlayerState.MovingForward;
            }
        }

        private void PlayerInteraction_OnMenuAction()
        {
            _gameStateManager.SwitchToState(new MainMenuState());
        }

        private void PointerRaycaster_OnPointerDoneEvent()
        {
            if (
                _pointerRaycaster.GazedAtObject.TryGetComponent<InventoryItemBehaviour>(
                    out var inventoryItem
                )
            )
            {
                if (inventoryItem.FixMe_InsideInventory)
                {
                    _inventory.RemoveAt(inventoryItem.FixMe_SlotIndex);

                    UnityEngine.Object.Destroy(_pointerRaycaster.GazedAtObject);
                }
                else
                {
                    if (_inventory.Add(inventoryItem.ItemType))
                    {
                        UnityEngine.Object.Destroy(_pointerRaycaster.GazedAtObject);
                    }
                }
            }
        }

        private void Inventory_OnInventoryChanged()
        {
            _inventoryView.UpdateVisual(_inventory.Items);
        }
    }
}
