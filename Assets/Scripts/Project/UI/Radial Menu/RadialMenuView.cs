using UnityEngine;

public sealed class RadialMenuView : MonoBehaviour
{
    [SerializeField]
    private int _count;

    [SerializeField]
    private RadialMenuItemView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    [Header("Radius")]
    [SerializeField]
    private float _innerRadius;

    [SerializeField]
    private float _outerRadius;

    [Header("Parallax")]
    [SerializeField]
    private float _parallaxMagnitude;

    [SerializeField]
    [Range(0, 1)]
    private float _parallaxSmoothFactor01;

    [SerializeField]
    private Transform _parallaxOrigin;

    private float _angleStep;
    private RadialMenuItemView[] _items;

    private bool _isParallaxActive;
    private Vector3 _parallaxLookPosition;
    private Vector2 _targetEulerAngles;
    private Vector3 _smoothEulerAngles;

    public float AngleStep => _angleStep;
    public RadialMenuItemView[] Items => _items;
    public float InnerRadius => _innerRadius;
    public float OuterRadius => _outerRadius;

    private void Start()
    {
        _contentParent.DestroyChildrens();

        CreateItems();
    }

    private void Update()
    {
        HandleParallaxRotation();
    }

    public void ParallaxSetActive(bool active)
    {
        _isParallaxActive = active;
    }

    public void ParallaxSetLookPosition(Vector3 point)
    {
        _parallaxLookPosition = point;
    }

    private void CreateItems()
    {
        _items = new RadialMenuItemView[_count];

        _angleStep = 360f / _count;

        var halfStep = _angleStep * 0.5f;

        for (int i = 0; i < _count; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            var angle = i * _angleStep;

            // Dima:
            // add offset since element is "mirrored" - left edge is located at NW
            // do not add offset if left edge is located at N
            angle += halfStep;

            angle = -angle;
            item.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

            _items[i] = item;
        }
    }

    private void HandleParallaxRotation()
    {
        if (_isParallaxActive)
        {
            // todo: use proper direction (same issue was in RadialMenuController)
            var direction = _parallaxLookPosition - _parallaxOrigin.transform.position;
            direction.Normalize();

            _targetEulerAngles.x = direction.y * _parallaxMagnitude;
            _targetEulerAngles.y = -direction.x * _parallaxMagnitude;
        }
        else
        {
            _targetEulerAngles.x = 0;
            _targetEulerAngles.y = 0;
        }

        var t = _parallaxSmoothFactor01 * 50 * Time.deltaTime;
        _smoothEulerAngles.x = Mathf.Lerp(_smoothEulerAngles.x, _targetEulerAngles.x, t);
        _smoothEulerAngles.y = Mathf.Lerp(_smoothEulerAngles.y, _targetEulerAngles.y, t);

        _parallaxOrigin.localRotation = Quaternion.Euler(_smoothEulerAngles);
    }
}
