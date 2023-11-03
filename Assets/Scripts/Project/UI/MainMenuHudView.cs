using System;
using Game.Core.UI;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class MainMenuHudView : BaseHud
    {
        public event Action OnNetworkHostButtonClicked;
        public event Action OnNetworkClientButtonClicked;

        [SerializeField]
        private Button _btnNetworkHost;

        [SerializeField]
        private Button _btnNetworkClient;

        protected override void OnEnable()
        {
            _btnNetworkHost.onClick.AddListener(ButtonNetworkHostClickHandler);
            _btnNetworkClient.onClick.AddListener(ButtonNetworkClientClickHandler);
        }

        protected override void OnDisable()
        {
            _btnNetworkHost.onClick.RemoveListener(ButtonNetworkHostClickHandler);
            _btnNetworkClient.onClick.RemoveListener(ButtonNetworkClientClickHandler);
        }

        private void ButtonNetworkHostClickHandler()
        {
            OnNetworkHostButtonClicked.SafeInvoke();
        }

        private void ButtonNetworkClientClickHandler()
        {
            OnNetworkClientButtonClicked.SafeInvoke();
        }
    }

    public sealed class MainMenuHudMediator : Mediator<MainMenuHudView>
    {
        public event Action OnClickNetworkHost;
        public event Action OnClickNetworkClient;

        protected override void Show()
        {
            _view.OnNetworkHostButtonClicked += View_OnNetworkHostButtonClicked;
            _view.OnNetworkClientButtonClicked += View_OnNetworkClientButtonClicked;
        }

        protected override void Hide()
        {
            _view.OnNetworkHostButtonClicked -= View_OnNetworkHostButtonClicked;
            _view.OnNetworkClientButtonClicked -= View_OnNetworkClientButtonClicked;
        }

        private void View_OnNetworkHostButtonClicked()
        {
            OnClickNetworkHost.SafeInvoke();
        }

        private void View_OnNetworkClientButtonClicked()
        {
            OnClickNetworkClient.SafeInvoke();
        }
    }
}
