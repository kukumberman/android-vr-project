using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Management;
#if UNITY_ANDROID && !UNITY_EDITOR
using Google.XR.Cardboard;
#endif

public sealed class CardboardStartup : MonoBehaviour
{
    public UnityEvent<bool> EventOnModeChanged;

    public event Action<bool> OnModeChanged;

    [SerializeField]
    private Camera _camera;

    private float _defaultFieldOfView;

    private int _touchCountPreviuosFrame;

    private bool _isBusy;

    private void Start()
    {
        _defaultFieldOfView = _camera.fieldOfView;

#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1.0f;
        if (!Api.HasDeviceParams())
        {
            Api.ScanDeviceParams();
        }
#endif

        DispatchChangedEvent();
    }

    private void Update()
    {
        if (IsAndroidRuntime())
        {
            if (XRGeneralSettings.Instance.Manager.isInitializationComplete)
            {
                ProcessCardboardPlugin();
            }

            if (_touchCountPreviuosFrame != Input.touchCount)
            {
                _touchCountPreviuosFrame = Input.touchCount;

                if (Input.touchCount == 3)
                {
                    ToggleMode();
                }
            }
        }
    }

    private void ProcessCardboardPlugin()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Api.IsGearButtonPressed)
        {
            Api.ScanDeviceParams();
        }

        if (Api.IsCloseButtonPressed)
        {
            Application.Quit();
        }

        if (Api.IsGearButtonPressed)
        {
            Api.ScanDeviceParams();
        }

        if (Api.IsTriggerHeldPressed)
        {
            Api.Recenter();
        }

        if (Api.HasNewDeviceParams())
        {
            Api.ReloadDeviceParams();
        }

        Api.UpdateScreenParams();
#endif
    }

    public bool IsAndroidRuntime()
    {
        return !Application.isEditor && Application.platform == RuntimePlatform.Android;
    }

    public bool IsVrActive()
    {
        if (IsAndroidRuntime())
        {
            return XRGeneralSettings.Instance.Manager.isInitializationComplete;
        }

        return false;
    }

    public void ToggleMode()
    {
        if (XRGeneralSettings.Instance.Manager.isInitializationComplete)
        {
            StopXR();
        }
        else
        {
            if (!_isBusy)
            {
                StartXR();
            }
        }
    }

    private IEnumerator StartXrCoroutine()
    {
        _isBusy = true;

        Debug.Log("Initializing XR...");
        yield return XRGeneralSettings.Instance.Manager.InitializeLoader();

        if (XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            Debug.LogError("Initializing XR Failed.");
        }
        else
        {
            Debug.Log("XR initialized.");

            Debug.Log("Starting XR...");
            XRGeneralSettings.Instance.Manager.StartSubsystems();
            Debug.Log("XR started.");

            DispatchChangedEvent();
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        if (Api.HasNewDeviceParams())
        {
            Api.ReloadDeviceParams();
        }
#endif

        _isBusy = false;
    }

    public void StartXR()
    {
        StartCoroutine(StartXrCoroutine());
    }

    public void StopXR()
    {
        Debug.Log("Stopping XR...");
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        Debug.Log("XR stopped.");

        Debug.Log("Deinitializing XR...");
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        Debug.Log("XR deinitialized.");

        _camera.ResetAspect();
        _camera.fieldOfView = _defaultFieldOfView;

        DispatchChangedEvent();
    }

    private void DispatchChangedEvent()
    {
        var active = IsVrActive();
        EventOnModeChanged.Invoke(active);
        OnModeChanged?.Invoke(active);
    }

    [ContextMenu(nameof(EditorEnterVr))]
    private void EditorEnterVr()
    {
        EventOnModeChanged.Invoke(true);
        OnModeChanged?.Invoke(true);
    }

    [ContextMenu(nameof(EditorExirVr))]
    private void EditorExirVr()
    {
        EventOnModeChanged.Invoke(false);
        OnModeChanged?.Invoke(false);
    }
}
