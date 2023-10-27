using System;
using Game.Core.UI;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class MainMenuHudView : BaseHud
    {
        public event Action OnPlayButtonClicked;

        [SerializeField]
        private Button _btnPlay;

        protected override void OnEnable()
        {
            _btnPlay.onClick.AddListener(ButtonMenuClickHandler);
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(ButtonMenuClickHandler);
        }

        private void ButtonMenuClickHandler()
        {
            OnPlayButtonClicked.SafeInvoke();
        }
    }

    public sealed class MainMenuHudMediator : Mediator<MainMenuHudView>
    {
        public event Action OnPlay;

        protected override void Show()
        {
            _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
        }

        protected override void Hide()
        {
            _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
        }

        private void View_OnPlayButtonClicked()
        {
            OnPlay.SafeInvoke();
        }
    }
}
