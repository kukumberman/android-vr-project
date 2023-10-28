using Game.Core;
using Game.States;
using Injection;

namespace Project.States
{
    public sealed class GameplayState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private Timer _timer;

        [Inject]
        private LevelController _level;

        [Inject]
        private PlayerController _playerController;

        [Inject]
        private PlayerInteractionBehaviour _playerInteraction;

        [Inject]
        private PointerRaycastController _pointerRaycaster;

        [Inject]
        private InventoryView _inventoryView;

        private Inventory _inventory;

        private bool _overrideInput;

        public override void Initialize()
        {
            var inventoryMaxCapacity = 5;
            _inventoryView.Setup(inventoryMaxCapacity);
            _inventory = new Inventory(inventoryMaxCapacity);

            _timer.TICK += Timer_TICK;

            _playerController.PlaceAtPoint(_level.PointGameplay);

            _playerInteraction.ShowButtons(true);
            _playerInteraction.OnMenuAction += PlayerInteraction_OnMenuAction;
            _playerInteraction.OnMovementAction += PlayerInteraction_OnMovementAction;

            _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;

            _inventory.OnInventoryChanged += Inventory_OnInventoryChanged;

            _level.LoadScene();
        }

        private void PlayerInteraction_OnMovementAction()
        {
            _overrideInput = !_overrideInput;
        }

        public override void Dispose()
        {
            _timer.TICK -= Timer_TICK;

            _level.UnloadScene();

            _playerInteraction.ShowButtons(false);
            _playerInteraction.OnMenuAction -= PlayerInteraction_OnMenuAction;

            _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;

            _inventory.OnInventoryChanged -= Inventory_OnInventoryChanged;

            _inventoryView.Clear();
        }

        private void Timer_TICK()
        {
            if (_playerController.ProcessUpdateOutside)
            {
                _playerController.ProcessTranslation();
                _playerController.ProcessRotation();
            }

            if (_overrideInput)
            {
                _playerController.RelativeMoveDirection = new UnityEngine.Vector2(0, 1);
                _playerController.ProcessFreeLookRotation();
            }
            else
            {
                _playerController.RelativeMoveDirection = _playerController.MoveInput;
                _playerController.ProcessClampedRotation();
            }

            _playerController.ProcessPostRotation();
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
