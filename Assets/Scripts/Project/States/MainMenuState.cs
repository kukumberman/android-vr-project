using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using Project.UI;

namespace Project.States
{
    public sealed class MainMenuState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private Timer _timer;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private LevelController _level;

        [Inject]
        private PlayerController _playerController;

        private MainMenuHudMediator _menuHud;

        public override void Initialize()
        {
            _menuHud = _hudManager.ShowAdditional<MainMenuHudMediator>();
            _menuHud.OnPlay += MenuHud_OnPlay;

            _timer.TICK += Timer_TICK;

            _playerController.PlaceAtPoint(_level.PointMenu);
        }

        public override void Dispose()
        {
            _menuHud.OnPlay -= MenuHud_OnPlay;
            _menuHud = null;
            _hudManager.HideAdditional<MainMenuHudMediator>();

            _timer.TICK -= Timer_TICK;
        }

        private void MenuHud_OnPlay()
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }

        private void Timer_TICK()
        {
            if (_playerController.ProcessUpdateOutside)
            {
                _playerController.ProcessRotation();
            }
        }
    }
}
