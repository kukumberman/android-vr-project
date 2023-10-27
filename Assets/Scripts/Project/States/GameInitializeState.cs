using Game.Managers;
using Game.States;
using Injection;
using Project.Enums;
using UnityEngine;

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
        private PlayerController _playerController;

        [Inject]
        private PlayerInteractionBehaviour _playerInteraction;

        [Inject]
        private LevelController _levelController;

        public override void Initialize()
        {
            SetupScene();

            _context.Install(new HudManager(_hudFactory));
            _context.ApplyInstall();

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
                case EStateType.Gameplay:
                    return new GameplayState();
                default:
                    Debug.LogWarning(
                        $"Initial swith for state [{_game.InitialState}] is not implemened"
                    );
                    return new MainMenuState();
            }
        }

        private void SetupScene()
        {
            _playerInteraction.ShowButtons(false);
        }
    }
}
