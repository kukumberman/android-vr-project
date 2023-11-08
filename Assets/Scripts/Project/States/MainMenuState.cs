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
        private ProjectStartBehaviour _game;

        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private HudManager _hudManager;

        [Inject("HudManager_WorldCanvas")]
        private HudManager _hudManagerWorldCanvas;

        [Inject]
        private LevelController _levelController;

        [Inject]
        private CardboardStartup _cardboardManager;

        [Inject]
        private NetworkRelayManager _relayManager;

        private HudManager _activeHudManager;

        private MainMenuHudMediator _menuHud;

        private bool _isVrActive;

        public override void Initialize()
        {
            _isVrActive = _cardboardManager.IsVrActive();

            SelectHudManager();

            _cardboardManager.OnModeChanged += CardboardManager_OnModeChanged;

            _levelController.ToggleMenuCamera(true);

            _menuHud = _activeHudManager.ShowAdditional<MainMenuHudMediator>();
            SubscribeToMenuHud();
        }

        public override void Dispose()
        {
            _cardboardManager.OnModeChanged -= CardboardManager_OnModeChanged;

            UnsubscribeFromMenuHud();
            _menuHud = null;
            _activeHudManager.HideAdditional<MainMenuHudMediator>();
        }

        private async void MenuHud_OnClickNetworkServer()
        {
            if (_game.UseRelayService && await _relayManager.CreateAllocationAsync())
            {
                _gameStateManager.SwitchToState(new NetworkServerState());
            }
            else
            {
                _gameStateManager.SwitchToState(new NetworkServerState());
            }
        }

        private async void MenuHud_OnClickNetworkHost()
        {
            if (_game.UseRelayService && await _relayManager.CreateAllocationAsync())
            {
                _gameStateManager.SwitchToState(new NetworkHostState());
            }
            else
            {
                _gameStateManager.SwitchToState(new NetworkHostState());
            }
        }

        private async void MenuHud_OnClickNetworkClient()
        {
            if (_game.UseRelayService && await _relayManager.JoinAllocationAsync())
            {
                _gameStateManager.SwitchToState(new NetworkClientState());
            }
            else
            {
                _gameStateManager.SwitchToState(new NetworkClientState());
            }
        }

        private void MenuHud_OnClickPlayOffline()
        {
            _relayManager.SetOfflineConnectionData();
            _gameStateManager.SwitchToState(new NetworkHostState());
        }

        private void CardboardManager_OnModeChanged(bool isVrActive)
        {
            _isVrActive = isVrActive;

            if (_menuHud != null)
            {
                UnsubscribeFromMenuHud();
            }

            if (_activeHudManager.IsShowed<MainMenuHudMediator>())
            {
                _activeHudManager.HideAdditional<MainMenuHudMediator>();
            }

            SelectHudManager();

            _menuHud = _activeHudManager.ShowAdditional<MainMenuHudMediator>();

            SubscribeToMenuHud();
        }

        private void SubscribeToMenuHud()
        {
            _menuHud.OnClickNetworkServer += MenuHud_OnClickNetworkServer;
            _menuHud.OnClickNetworkHost += MenuHud_OnClickNetworkHost;
            _menuHud.OnClickNetworkClient += MenuHud_OnClickNetworkClient;
            _menuHud.OnClickPlayOffline += MenuHud_OnClickPlayOffline;
        }

        private void UnsubscribeFromMenuHud()
        {
            _menuHud.OnClickNetworkServer -= MenuHud_OnClickNetworkServer;
            _menuHud.OnClickNetworkHost -= MenuHud_OnClickNetworkHost;
            _menuHud.OnClickNetworkClient -= MenuHud_OnClickNetworkClient;
            _menuHud.OnClickPlayOffline -= MenuHud_OnClickPlayOffline;
        }

        private void SelectHudManager()
        {
            _activeHudManager = _isVrActive ? _hudManagerWorldCanvas : _hudManager;
        }
    }
}
