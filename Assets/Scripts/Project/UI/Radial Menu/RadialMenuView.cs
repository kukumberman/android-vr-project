using UnityEngine;
using UnityEngine.UI;

public sealed class RadialMenuView : MonoBehaviour
{
    [SerializeField]
    private RadialMenuItemView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    [SerializeField]
    private Text _txtDescription;

    [SerializeField]
    private bool _flagAngle;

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

    public RadialMenuItemView[] Items => _items;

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

    public void CreateItems(int count)
    {
        _contentParent.DestroyChildrens();

        _items = new RadialMenuItemView[count];

        _angleStep = 360f / count;

        var halfStep = _angleStep * 0.5f;

        for (int i = 0; i < count; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            var angle = i * _angleStep;

            // Dima:
            // add offset since element is "mirrored" - left edge is located at NW
            // do not add offset if left edge is located at N
            // update:
            // angle measurement can be configured, however center of the radial element should be located at N and edges at NW/NE

            if (!_flagAngle)
            {
                angle += halfStep;
            }

            angle = -angle;
            item.SetRotationAngle(angle);

            _items[i] = item;
        }
    }

    public void DisplayActiveItem(ERadialMenuActionType type)
    {
        var active = type != ERadialMenuActionType.None;
        _txtDescription.gameObject.SetActive(active);

        _txtDescription.text = type.ToString();
    }

    public int AngleToIndex(float angle)
    {
        if (_flagAngle)
        {
            return Mathf.RoundToInt(angle / _angleStep) % _items.Length;
        }

        return Mathf.FloorToInt(angle / _angleStep);
    }

    public bool IsCursorInsideItemRadius(Vector2 cursorLocalPosition)
    {
        var pixelDistanceFromCenter = cursorLocalPosition.magnitude;
        return pixelDistanceFromCenter > _innerRadius && pixelDistanceFromCenter < _outerRadius;
    }

    private void HandleParallaxRotation()
    {
        if (_isParallaxActive)
        {
            var direction = _parallaxLookPosition - _parallaxOrigin.transform.position;
            direction = _parallaxOrigin.InverseTransformDirection(direction);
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
