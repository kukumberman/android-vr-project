using Game.Managers;
using Game.States;
using Injection;
using Project.UI;
using Unity.Netcode;

namespace Project.States
{
    public sealed class NetworkClientState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        public override void Initialize()
        {
            NetworkManager.Singleton.StartClient();
            NetworkManager.Singleton.OnClientConnectedCallback +=
                NetworkManager_OnClientConnectedCallback;
        }

        public override void Dispose() { }

        private void NetworkManager_OnClientConnectedCallback(ulong client)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -=
                NetworkManager_OnClientConnectedCallback;

            UnityEngine.Debug.Log(
                $"OnClientConnectedCallback: {client}; LocalClientId: {NetworkManager.Singleton.LocalClientId}"
            );

            _gameStateManager.SwitchToState(new GameplayState());
        }
    }

    public sealed class NetworkHostState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        public override void Initialize()
        {
            NetworkManager.Singleton.StartHost();
            _gameStateManager.SwitchToState(new GameplayState());
        }

        public override void Dispose() { }
    }

    public sealed class NetworkServerState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        public override void Initialize()
        {
            NetworkManager.Singleton.StartServer();
            _gameStateManager.SwitchToState(new GameplayState());
        }

        public override void Dispose() { }
    }

    public sealed class MainMenuState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private LevelController _levelController;

        private MainMenuHudMediator _menuHud;

        public override void Initialize()
        {
            _menuHud = _hudManager.ShowAdditional<MainMenuHudMediator>();
            _menuHud.OnClickNetworkHost += MenuHud_OnClickNetworkHost;
            _menuHud.OnClickNetworkClient += MenuHud_OnClickNetworkClient;

            _levelController.ToggleMenuCamera(true);
        }

        public override void Dispose()
        {
            _menuHud.OnClickNetworkHost -= MenuHud_OnClickNetworkHost;
            _menuHud.OnClickNetworkClient -= MenuHud_OnClickNetworkClient;
            _menuHud = null;
            _hudManager.HideAdditional<MainMenuHudMediator>();
        }

        private void MenuHud_OnClickNetworkHost()
        {
            _gameStateManager.SwitchToState(new NetworkHostState());
        }

        private void MenuHud_OnClickNetworkClient()
        {
            _gameStateManager.SwitchToState(new NetworkClientState());
        }
    }
}
