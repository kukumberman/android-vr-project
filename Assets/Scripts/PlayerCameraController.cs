using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    public bool AutoUpdate;

    [SerializeField]
    private float _mouseSensitivity;

    [SerializeField]
    private Transform _head;

    [SerializeField]
    private Transform _xrDevice;

    private Vector3 _eulerAngles;
    private Vector3 _headVrAnglesOffset;

    public Vector3 Origin => _xrDevice.transform.position;

    public Vector3 Forward => _xrDevice.forward;

    public float PitchAngle => _eulerAngles.x;

    public float YawAngle => _eulerAngles.y;

    private void Update()
    {
        if (AutoUpdate)
        {
            ProcessUpdate();
        }
    }

    public void ProcessUpdate()
    {
        if (Input.GetKey(KeyCode.LeftAlt))
        {
            ProcessStandaloneInput();
        }

        if (!Application.isEditor && Application.platform == RuntimePlatform.Android)
        {
            EulerAnglesFromXrDevice();
        }
        else
        {
            _xrDevice.rotation = Quaternion.Euler(_eulerAngles);
        }
    }

    public void SetupEulerAnglesFromPoint(Transform point)
    {
        _eulerAngles.y = point.eulerAngles.y;
        _eulerAngles.x = point.eulerAngles.x;

        _headVrAnglesOffset = new Vector3(0, _eulerAngles.y, 0);
    }

    public void ResetEulerAngles()
    {
        _eulerAngles.x = 0;
        _eulerAngles.y = 0;
    }

    public void SetCameraHeight(float y)
    {
        _head.localPosition = Vector3.up * y;
    }

    private void ProcessStandaloneInput()
    {
        _eulerAngles.x -= Input.GetAxisRaw("Mouse Y") * _mouseSensitivity;
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, -90, 90);

        _eulerAngles.y += Input.GetAxisRaw("Mouse X") * _mouseSensitivity;
        _eulerAngles.y %= 360;
        if (_eulerAngles.y < 0)
        {
            _eulerAngles.y += 360;
        }
    }

    private void EulerAnglesFromXrDevice()
    {
        _eulerAngles.x = _xrDevice.eulerAngles.x;

        if (_eulerAngles.x > 180)
        {
            _eulerAngles.x -= 360;
        }

        _eulerAngles.y = _xrDevice.eulerAngles.y;

        _head.localRotation = Quaternion.Euler(_headVrAnglesOffset);
    }
}
