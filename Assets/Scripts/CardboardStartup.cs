using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;
#if UNITY_ANDROID && !UNITY_EDITOR
using Google.XR.Cardboard;
#endif

public sealed class CardboardStartup : MonoBehaviour
{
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

    private bool IsAndroidRuntime()
    {
        return !Application.isEditor && Application.platform == RuntimePlatform.Android;
    }

    private void ToggleMode()
    {
        if (XRGeneralSettings.Instance.Manager.isInitializationComplete)
        {
            StopXR();
        }
        else
        {
            if (!_isBusy)
            {
                StartCoroutine(StartXR());
            }
        }
    }

    private IEnumerator StartXR()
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
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        if (Api.HasNewDeviceParams())
        {
            Api.ReloadDeviceParams();
        }
#endif

        _isBusy = false;
    }

    private void StopXR()
    {
        Debug.Log("Stopping XR...");
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        Debug.Log("XR stopped.");

        Debug.Log("Deinitializing XR...");
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        Debug.Log("XR deinitialized.");

        _camera.ResetAspect();
        _camera.fieldOfView = _defaultFieldOfView;
    }
}
