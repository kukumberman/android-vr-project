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

        public override void Initialize()
        {
            _timer.TICK += Timer_TICK;

            _level.Show();

            _playerController.PlaceAtPoint(_level.PointGameplay);

            _playerInteraction.ShowButtons(true);
            _playerInteraction.OnMenuAction += PlayerInteraction_OnMenuAction;
        }

        public override void Dispose()
        {
            _timer.TICK -= Timer_TICK;

            _level.Hide();

            _playerInteraction.ShowButtons(false);
            _playerInteraction.OnMenuAction -= PlayerInteraction_OnMenuAction;
        }

        private void Timer_TICK()
        {
            if (_playerController.ProcessUpdateOutside)
            {
                _playerController.ProcessTranslation();
                _playerController.ProcessRotation();
            }
        }

        private void PlayerInteraction_OnMenuAction()
        {
            _gameStateManager.SwitchToState(new MainMenuState());
        }
    }
}
