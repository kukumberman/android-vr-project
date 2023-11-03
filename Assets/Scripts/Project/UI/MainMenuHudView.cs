using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class MainMenuHudModel : Observable
    {
        public string JoinCode;
    }

    public class MainMenuHudView : BaseHudWithModel<MainMenuHudModel>
    {
        public event Action OnNetworkServerButtonClicked;
        public event Action OnNetworkHostButtonClicked;
        public event Action OnNetworkClientButtonClicked;
        public event Action<string> OnInputFieldValueChanged;

        [SerializeField]
        private InputField _inputFieldJoinCode;

        [SerializeField]
        private Button _btnNetworkServer;

        [SerializeField]
        private Button _btnNetworkHost;

        [SerializeField]
        private Button _btnNetworkClient;

        protected override void OnEnable()
        {
            _inputFieldJoinCode.onValueChanged.AddListener(InputFieldValueChangedHandler);
            _btnNetworkServer.onClick.AddListener(ButtonNetworkServerClickHandler);
            _btnNetworkHost.onClick.AddListener(ButtonNetworkHostClickHandler);
            _btnNetworkClient.onClick.AddListener(ButtonNetworkClientClickHandler);
        }

        protected override void OnDisable()
        {
            _inputFieldJoinCode.onValueChanged.RemoveListener(InputFieldValueChangedHandler);
            _btnNetworkServer.onClick.RemoveListener(ButtonNetworkServerClickHandler);
            _btnNetworkHost.onClick.RemoveListener(ButtonNetworkHostClickHandler);
            _btnNetworkClient.onClick.RemoveListener(ButtonNetworkClientClickHandler);
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            _inputFieldJoinCode.SetTextWithoutNotify(model.JoinCode);
        }

        private void InputFieldValueChangedHandler(string value)
        {
            OnInputFieldValueChanged.SafeInvoke(value);
        }

        private void ButtonNetworkServerClickHandler()
        {
            OnNetworkServerButtonClicked.SafeInvoke();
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
        public event Action OnClickNetworkServer;
        public event Action OnClickNetworkHost;
        public event Action OnClickNetworkClient;

        [Inject]
        private NetworkRelayManager _relayManager;

        private MainMenuHudModel _viewModel;

        protected override void Show()
        {
            _view.OnNetworkServerButtonClicked += View_OnNetworkServerButtonClicked;
            _view.OnNetworkHostButtonClicked += View_OnNetworkHostButtonClicked;
            _view.OnNetworkClientButtonClicked += View_OnNetworkClientButtonClicked;
            _view.OnInputFieldValueChanged += View_OnInputFieldValueChanged;

            _viewModel = new MainMenuHudModel { JoinCode = _relayManager.JoinCode };

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _view.OnNetworkServerButtonClicked -= View_OnNetworkServerButtonClicked;
            _view.OnNetworkHostButtonClicked -= View_OnNetworkHostButtonClicked;
            _view.OnNetworkClientButtonClicked -= View_OnNetworkClientButtonClicked;
            _view.OnInputFieldValueChanged -= View_OnInputFieldValueChanged;
        }

        private void View_OnNetworkServerButtonClicked()
        {
            OnClickNetworkServer.SafeInvoke();
        }

        private void View_OnNetworkHostButtonClicked()
        {
            OnClickNetworkHost.SafeInvoke();
        }

        private void View_OnNetworkClientButtonClicked()
        {
            OnClickNetworkClient.SafeInvoke();
        }

        private void View_OnInputFieldValueChanged(string value)
        {
            _relayManager.JoinCode = value;

            _viewModel.JoinCode = value;
            _viewModel.SetChanged();
        }
    }
}
