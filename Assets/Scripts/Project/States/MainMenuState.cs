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
        private HudManager _hudManager;

        private MainMenuHudMediator _menuHud;

        public override void Initialize()
        {
            _menuHud = _hudManager.ShowAdditional<MainMenuHudMediator>();
            _menuHud.OnPlay += MenuHud_OnPlay;
        }

        public override void Dispose()
        {
            _menuHud.OnPlay -= MenuHud_OnPlay;
            _menuHud = null;
            _hudManager.HideAdditional<MainMenuHudMediator>();
        }

        private void MenuHud_OnPlay()
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }
    }
}
