using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private enum InputType
    {
        Default,
        AndroidVR,
    }

    [SerializeField]
    private bool _processUpdateOutside;

    [SerializeField]
    private InputType _inputType;

    [SerializeField]
    private Transform _origin;

    [SerializeField]
    private Transform _body;

    [SerializeField]
    private Transform _head;

    [SerializeField]
    private float _mouseSensitivity;

    [SerializeField]
    [Range(0, 360)]
    private float _headMaxAngle;

    [SerializeField]
    [Range(0, 1)]
    private float _headSmoothFactor01 = 0.1f;

    [SerializeField]
    private PhysicsMovementBehaviour _movement;

    [Header("Debug")]
    [SerializeField]
    private bool _debugDrawGizmos;

    private Vector2 _moveInput;

    private Vector3 _translation;
    private Vector3 _eulerAngles;

    private Vector2 _relativeMoveDirection;
    private Transform _xrDevice;

    private float _targetBodyAngle;
    private float _currentBodyAngle;

    private Vector3 _headVrAnglesOffset;

    public bool ProcessUpdateOutside
    {
        get => _processUpdateOutside;
        set => _processUpdateOutside = value;
    }

    public Vector2 RelativeMoveDirection
    {
        get => _relativeMoveDirection;
        set
        {
            _relativeMoveDirection.x = Mathf.Clamp(value.x, -1, 1);
            _relativeMoveDirection.y = Mathf.Clamp(value.y, -1, 1);
        }
    }

    public Vector2 MoveInput => _moveInput;

    public float PitchAngle => _eulerAngles.x;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        if (!Application.isEditor && Application.platform == RuntimePlatform.Android)
        {
            _inputType = InputType.AndroidVR;
        }

        _eulerAngles.x = _head.eulerAngles.x;
        _eulerAngles.y = _origin.eulerAngles.y;
        _origin.eulerAngles = Vector3.zero;

        _xrDevice = _head.GetChild(0);
    }

    private void Update()
    {
        if (!_processUpdateOutside)
        {
            ProcessTranslation();
            ProcessRotation();
        }
    }

    private void OnDrawGizmos()
    {
        if (!_debugDrawGizmos)
        {
            return;
        }
#if UNITY_EDITOR
        if (_body == null)
        {
            return;
        }

        var origin = _body.transform.position;

        var halfAngle = _headMaxAngle * 0.5f - _body.eulerAngles.y;
        var pointFrom = Quaternion.AngleAxis(-halfAngle, Vector3.up) * Vector3.forward;
        var pointTo = Quaternion.AngleAxis(halfAngle, Vector3.up) * Vector3.forward;
        var color = Color.blue;
        color.a = 0.2f;
        UnityEditor.Handles.color = color;
        UnityEditor.Handles.DrawSolidArc(origin, Vector3.up, pointFrom, _headMaxAngle, 2);
#endif
    }

    public void ProcessTranslation()
    {
        if (_inputType == InputType.AndroidVR)
        {
            _moveInput.x = 0;
            _moveInput.y = 0;
        }
        else
        {
            _moveInput.x = Input.GetAxisRaw("Horizontal");
            _moveInput.y = Input.GetAxisRaw("Vertical");
        }

        _translation =
            _relativeMoveDirection.x * _body.right + _relativeMoveDirection.y * _body.forward;
        _translation.Normalize();

        _movement.Move(_translation);
    }

    public void ProcessRotation()
    {
        if (_inputType == InputType.AndroidVR)
        {
            ProcessRotationVrInput();
        }
        else
        {
            ProcessRotationStandaloneInput();
        }
    }

    public void ProcessClampedRotation()
    {
        var headForward = _xrDevice.forward;
        headForward.y = 0;
        headForward.Normalize();

        var angle = Vector3.SignedAngle(_body.forward, headForward, Vector3.up);
        var halfAngle = _headMaxAngle * 0.5f;

        if (Mathf.Abs(angle) >= halfAngle)
        {
            _targetBodyAngle = _body.eulerAngles.y + Mathf.Sign(angle) * halfAngle;
        }
    }

    public void ProcessFreeLookRotation()
    {
        _targetBodyAngle = _eulerAngles.y;
    }

    public void ProcessPostRotation()
    {
        _currentBodyAngle = Mathf.LerpAngle(
            _currentBodyAngle,
            _targetBodyAngle,
            _headSmoothFactor01 * 50 * Time.deltaTime
        );

        _body.rotation = Quaternion.AngleAxis(_currentBodyAngle, Vector3.up);
    }

    public void PlaceAtPoint(Transform point)
    {
        transform.position = point.position;
        _eulerAngles.y = point.eulerAngles.y;
        _eulerAngles.x = point.eulerAngles.x;

        _currentBodyAngle = _eulerAngles.y;
        _targetBodyAngle = _eulerAngles.y;

        _headVrAnglesOffset = new Vector3(0, _eulerAngles.y, 0);

        _body.rotation = Quaternion.AngleAxis(_eulerAngles.y, Vector3.up);
    }

    private void ProcessRotationStandaloneInput()
    {
        _eulerAngles.x -= Input.GetAxisRaw("Mouse Y") * _mouseSensitivity;
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, -90, 90);

        _eulerAngles.y += Input.GetAxisRaw("Mouse X") * _mouseSensitivity;
        _eulerAngles.y %= 360;

        _head.rotation = Quaternion.Euler(_eulerAngles);
    }

    private void ProcessRotationVrInput()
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
