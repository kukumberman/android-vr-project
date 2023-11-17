using System;
using UnityEngine;

public enum ERadialMenuActionType
{
    None,
    Menu,
    ToggleCrouch,
}

public sealed class RadialMenuController : MonoBehaviour
{
    public event Action<ERadialMenuActionType> OnRadialMenuAction;

    [SerializeField]
    private ERadialMenuActionType[] _actions;

    [SerializeField]
    private RadialMenuView _view;

    [SerializeField]
    private RectTransform _intersectionContent;

    private Vector3[] _worldCorners = new Vector3[4];

    private Vector3 _intersectionWorldPosition;
    private Vector2 _intersectionLocalPosition;
    private Vector2 _intersection01;

    private bool _isIntersecting;
    private bool _isIntersectingPreviousFrame;

    private Vector2 _direction;
    private float _angle;
    private int _selectedItemIndex;
    private int _selectedItemIndexPreviousFrame;

    private bool _isHoverOverRadialItem;
    private bool _isHoverOverRadialItemPreviousFrame;

    private PointerRaycastController _pointerRaycaster;

    private void Awake()
    {
        _pointerRaycaster = FindFirstObjectByType<PointerRaycastController>();
    }

    private void OnEnable()
    {
        _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;
    }

    private void OnDisable()
    {
        _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;

        _pointerRaycaster.enabled = true;
    }

    private void Start()
    {
        _view.CreateItems(_actions.Length);

        _view.DisplayActiveItem(ERadialMenuActionType.None);

        UpdateItems();
    }

    private void Update()
    {
        HandleIntersection();

        _view.ParallaxSetActive(_isIntersecting);

        if (_isIntersecting)
        {
            _view.ParallaxSetLookPosition(_intersectionWorldPosition);
        }

        if (_isIntersecting)
        {
            HandleAngle();
        }

        _pointerRaycaster.enabled = !_isIntersecting;
    }

    private void HandleIntersection()
    {
        _intersectionContent.GetWorldCorners(_worldCorners);

        var ray = _pointerRaycaster.GetRay();
        var plane = new Plane(
            -_intersectionContent.forward,
            _intersectionContent.transform.position
        );

        _isIntersecting = false;

        if (plane.Raycast(ray, out var distance))
        {
            if (distance < _pointerRaycaster.MaxDistance)
            {
                _intersectionWorldPosition = ray.GetPoint(distance);

                var x01 = Mathf.InverseLerp(
                    _worldCorners[0].x,
                    _worldCorners[2].x,
                    _intersectionWorldPosition.x
                );
                var y01 = Mathf.InverseLerp(
                    _worldCorners[0].y,
                    _worldCorners[1].y,
                    _intersectionWorldPosition.y
                );

                _intersection01.x = x01;
                _intersection01.y = y01;

                var pixelSize = _intersectionContent.rect.size;
                var halfPixelSize = pixelSize * 0.5f;
                _intersectionLocalPosition.x = Mathf.Lerp(
                    -halfPixelSize.x,
                    halfPixelSize.x,
                    _intersection01.x
                );
                _intersectionLocalPosition.y = Mathf.Lerp(
                    -halfPixelSize.y,
                    halfPixelSize.y,
                    _intersection01.y
                );

                if (x01 > 0 && x01 < 1 && y01 > 0 && y01 < 1)
                {
                    _isIntersecting = true;
                }
            }
        }

        if (_isIntersecting != _isIntersectingPreviousFrame)
        {
            OnIntersectionStateChanged();

            _isIntersectingPreviousFrame = _isIntersecting;
        }
    }

    private void HandleAngle()
    {
        // Dima: direction is wrong when content is rotated
        // _direction = _intersectionWorldPosition - _intersectionContent.transform.position;

        _direction = _intersectionLocalPosition;
        _direction.Normalize();

        _angle = -Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        _angle += 90;

        if (_angle < 0)
        {
            _angle += 360;
        }

        _selectedItemIndex = Mathf.FloorToInt(_angle / _view.AngleStep);

        if (_selectedItemIndexPreviousFrame != _selectedItemIndex)
        {
            OnSelectedItemIndexChanged();

            _selectedItemIndexPreviousFrame = _selectedItemIndex;
        }

        var pixelDistanceFromCenter = _intersectionLocalPosition.magnitude;
        _isHoverOverRadialItem =
            pixelDistanceFromCenter > _view.InnerRadius
            && pixelDistanceFromCenter < _view.OuterRadius;

        if (_isHoverOverRadialItem != _isHoverOverRadialItemPreviousFrame)
        {
            OnItemHoverOverStateChanged();

            _isHoverOverRadialItemPreviousFrame = _isHoverOverRadialItem;
        }
    }

    private void OnIntersectionStateChanged()
    {
        if (!_isIntersecting)
        {
            if (_actions[_selectedItemIndex] != ERadialMenuActionType.None)
            {
                _view.Items[_selectedItemIndex].Deselect();
            }

            _selectedItemIndex = -1;
            _selectedItemIndexPreviousFrame = -1;

            _isHoverOverRadialItem = false;
            _isHoverOverRadialItemPreviousFrame = false;
        }
    }

    private void OnSelectedItemIndexChanged()
    {
        if (_selectedItemIndex != -1)
        {
            if (_actions[_selectedItemIndex] != ERadialMenuActionType.None)
            {
                _view.Items[_selectedItemIndex].Select();
            }

            _view.DisplayActiveItem(_actions[_selectedItemIndex]);
        }

        if (_selectedItemIndexPreviousFrame != -1)
        {
            if (_actions[_selectedItemIndexPreviousFrame] != ERadialMenuActionType.None)
            {
                _view.Items[_selectedItemIndexPreviousFrame].Deselect();
            }
        }

        if (_isHoverOverRadialItem)
        {
            BeginGaze();
        }
    }

    private void OnItemHoverOverStateChanged()
    {
        if (_isHoverOverRadialItem)
        {
            BeginGaze();
        }
        else
        {
            _pointerRaycaster.SetGazedObject(null);
        }
    }

    private void BeginGaze()
    {
        if (_actions[_selectedItemIndex] != ERadialMenuActionType.None)
        {
            var item = _view.Items[_selectedItemIndex];
            _pointerRaycaster.SetGazedObject(item.gameObject);
        }
    }

    private void UpdateItems()
    {
        for (int i = 0, length = _view.Items.Length; i < length; i++)
        {
            var item = _view.Items[i];
            var action = _actions[i];

            item.ActionType = action;
            item.UpdateVisual(action.ToString());
        }
    }

    private void PointerRaycaster_OnPointerDoneEvent()
    {
        if (_pointerRaycaster.GazedAtObject.TryGetComponent<RadialMenuItemView>(out var radialItem))
        {
            OnRadialMenuAction.SafeInvoke(radialItem.ActionType);
        }
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        Gizmos.color = _isIntersecting ? Color.green : Color.red;

        var radius = 0.1f;

        for (int i = 0; i < _worldCorners.Length; i++)
        {
            Gizmos.DrawWireSphere(_worldCorners[i], radius);
        }

        for (int i = 0; i < _worldCorners.Length; i++)
        {
            var indexOfNext = (i + 1) % _worldCorners.Length;
            Gizmos.DrawLine(_worldCorners[i], _worldCorners[indexOfNext]);
        }

        if (_isIntersecting)
        {
            Gizmos.DrawWireSphere(_intersectionWorldPosition, radius);
        }
    }
}
