using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private enum InputType
    {
        Default,
        AndroidVR,
    }

    public bool AutoUpdate;

    [SerializeField]
    private InputType _inputType;

    [SerializeField]
    private Transform _body;

    [SerializeField]
    [Range(0, 360)]
    private float _headMaxAngle;

    [SerializeField]
    [Range(0, 1)]
    private float _headSmoothFactor01 = 0.1f;

    [SerializeField]
    private PhysicsMovementBehaviour _movement;

    [SerializeField]
    private PlayerCameraController _cameraController;

    [Header("Debug")]
    [SerializeField]
    private bool _debugDrawGizmos;

    private Vector2 _moveInput;

    private Vector3 _translation;

    private Vector2 _relativeMoveDirection;

    private float _targetBodyAngle;
    private float _currentBodyAngle;

    private bool _isMoving;
    private bool _isCrouching;

    public float BodyYawAngle => _currentBodyAngle;

    public Vector3 PositionLookAt => _cameraController.Origin + _cameraController.Forward * 5;

    public bool IsMoving
    {
        get => _isMoving;
        set => _isMoving = value;
    }

    public bool IsCrouching
    {
        get => _isCrouching;
        set
        {
            _isCrouching = value;

            // todo: values from config
            _movement.SetColliderHeight(!_isCrouching ? 2 : 1.5f);
            _movement.SetSpeed(!_isCrouching ? 2 : 0.75f);
            _cameraController.SetCameraHeight(!_isCrouching ? 1.6f : 1.2f);
        }
    }

    public Vector3 Forward => _body.forward;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        if (!Application.isEditor && Application.platform == RuntimePlatform.Android)
        {
            _inputType = InputType.AndroidVR;
        }
    }

    private void Update()
    {
        if (AutoUpdate)
        {
            ProcessUpdate();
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

        Gizmos.DrawWireSphere(PositionLookAt, 0.5f);
    }

    public void ProcessUpdate()
    {
        ProcessMovementInput();

        if (_isMoving)
        {
            _relativeMoveDirection.x = 0;
            _relativeMoveDirection.y = 1;

            ProcessFreeLookRotation();
        }
        else
        {
            _relativeMoveDirection.x = _moveInput.x;
            _relativeMoveDirection.y = _moveInput.y;

            ProcessClampedRotation();
        }

        ProcessTranslation();
        ProcessBodyRotation();

        _cameraController.ProcessUpdate();
    }

    private void ProcessTranslation()
    {
        _translation =
            _relativeMoveDirection.x * _body.right + _relativeMoveDirection.y * _body.forward;
        _translation.Normalize();

        _movement.Move(_translation);
    }

    private void ProcessClampedRotation()
    {
        var headForward = _cameraController.Forward;
        headForward.y = 0;
        headForward.Normalize();

        var angle = Vector3.SignedAngle(_body.forward, headForward, Vector3.up);
        var halfAngle = _headMaxAngle * 0.5f;

        if (Mathf.Abs(angle) >= halfAngle)
        {
            _targetBodyAngle = _body.eulerAngles.y + Mathf.Sign(angle) * halfAngle;
        }
    }

    private void ProcessFreeLookRotation()
    {
        _targetBodyAngle = _cameraController.YawAngle;
    }

    private void ProcessBodyRotation()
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

        _cameraController.SetupEulerAnglesFromPoint(point);

        _targetBodyAngle = _cameraController.YawAngle;
        _currentBodyAngle = _targetBodyAngle;

        _body.rotation = Quaternion.AngleAxis(_currentBodyAngle, Vector3.up);
    }

    private void ProcessMovementInput()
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
    }
}
