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
    private float _speed;

    [SerializeField]
    private float _mouseSensitivity;

    private Vector2 _moveInput;

    private Vector3 _translation;
    private Vector3 _eulerAngles;

    private Vector2 _relativeMoveDirection;
    private Transform _xrDevice;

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
        _translation *= _speed * Time.deltaTime;

        _origin.Translate(_translation, Space.World);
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

    public void PlaceAtPoint(Transform point)
    {
        transform.position = point.position;
        _eulerAngles.y = point.eulerAngles.y;
    }

    private void ProcessRotationStandaloneInput()
    {
        _eulerAngles.x -= Input.GetAxisRaw("Mouse Y") * _mouseSensitivity;
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, -90, 90);

        _eulerAngles.y += Input.GetAxisRaw("Mouse X") * _mouseSensitivity;
        _eulerAngles.y %= 360;

        _body.rotation = Quaternion.AngleAxis(_eulerAngles.y, Vector3.up);
        _head.rotation = Quaternion.Euler(_eulerAngles);
    }

    private void ProcessRotationVrInput()
    {
        _eulerAngles.x = 0;
        _eulerAngles.y = _xrDevice.localEulerAngles.y;

        _body.rotation = Quaternion.AngleAxis(_eulerAngles.y, Vector3.up);
        _head.localRotation = Quaternion.identity;
    }
}
