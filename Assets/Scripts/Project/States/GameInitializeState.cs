using Game.Managers;
using Game.States;
using Injection;
using Project.Enums;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
#if UNITY_EDITOR
using Unity.Multiplayer.Playmode;
#endif

namespace Project.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject]
        private ProjectStartBehaviour _game;

        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private Context _context;

        [Inject]
        private WorldCanvasHudFactory _hudFactory;

        [Inject]
        private InventoryItemCollectionScriptableObject _itemCollection;

        public override async void Initialize()
        {
            _context.InstallByName("HudManager_WorldCanvas", new HudManager(_hudFactory));
            _context.ApplyInstall();

            if (UnityServices.State == ServicesInitializationState.Uninitialized)
            {
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            _itemCollection.Setup();

#if UNITY_EDITOR
            if (_game.UseFastModeEnter && FastPlaymodeEnter())
            {
                return;
            }
#endif
            var nextState = GetNextState();
            _gameStateManager.SwitchToState(nextState);
        }

        public override void Dispose() { }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new MainMenuState();
            }

            switch (_game.InitialState)
            {
                case EStateType.MainMenu:
                    return new MainMenuState();
                case EStateType.NetworkClient:
                    return new NetworkClientState();
                case EStateType.NetworkHost:
                    return new NetworkHostState();
                case EStateType.NetworkServer:
                    return new NetworkServerState();
                default:
                    Debug.LogWarning(
                        $"Initial swith for state [{_game.InitialState}] is not implemened"
                    );
                    return new MainMenuState();
            }
        }

#if UNITY_EDITOR
        private bool FastPlaymodeEnter()
        {
            var mppmTag = CurrentPlayer.Tag;
            if (mppmTag.Contains("Server"))
            {
                _gameStateManager.SwitchToState(new NetworkServerState());

                return true;
            }
            else if (mppmTag.Contains("Host"))
            {
                _gameStateManager.SwitchToState(new NetworkHostState());

                return true;
            }
            else if (mppmTag.Contains("Client"))
            {
                _gameStateManager.SwitchToState(new NetworkClientState());

                return true;
            }

            return false;
        }
#endif
    }
}
