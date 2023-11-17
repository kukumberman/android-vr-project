using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class PointerRaycastController : MonoBehaviour
{
    public event Action OnPointerEnterEvent;
    public event Action OnPointerExitEvent;
    public event Action<float> OnPointerProgressEvent;
    public event Action OnPointerDoneEvent;

    public bool ShouldProcessGraphicRaycast;

    [SerializeField]
    private Transform _origin;

    [SerializeField]
    private float _maxDistance;

    [SerializeField]
    private LayerMask _layerMask;

    [SerializeField]
    private float _requiredInteractionDuration;

    [Header("Debug")]
    [SerializeField]
    private bool _debugLogEvents;

    [SerializeField]
    private bool _debugDrawRay;

    private GameObject _gazedAtObject;

    private Ray _ray;

    private Coroutine _coroutine;

    private FieldInfo m_PointerDataField;
    private Dictionary<int, PointerEventData> m_PointerData;

    public GameObject GazedAtObject => _gazedAtObject;

    public Transform Origin
    {
        get => _origin;
        set
        {
            if (value != null)
            {
                _origin = value;
            }
            else
            {
                _origin = transform;
            }
        }
    }

    public float HitDistance { get; private set; }

    public float MaxDistance => _maxDistance;

    private void Start()
    {
        var inputModule = EventSystem.current.GetComponent<StandaloneInputModule>();
        m_PointerDataField = inputModule
            .GetType()
            .GetField("m_PointerData", BindingFlags.Instance | BindingFlags.NonPublic);
        m_PointerData = (Dictionary<int, PointerEventData>)m_PointerDataField.GetValue(inputModule);

        if (_origin == null)
        {
            _origin = transform;
        }
    }

    private void Update()
    {
        _ray = GetRay();

        if (ShouldProcessGraphicRaycast && EventSystem.current.IsPointerOverGameObject())
        {
            ProcessGraphicRaycast();
        }
        else
        {
            ProcessPhysicsRaycast();
        }

        if (_debugDrawRay)
        {
            var color = _gazedAtObject != null ? Color.green : Color.red;
            Debug.DrawLine(_ray.origin, _ray.GetPoint(HitDistance), color);
        }
    }

    public Ray GetRay()
    {
        return new Ray(_origin.position, _origin.forward);
    }

    private void ProcessGraphicRaycast()
    {
        var eventData = m_PointerData[PointerInputModule.kMouseLeftId];

        var wasSet = false;
        foreach (var item in eventData.hovered)
        {
            if (item.TryGetComponent<PointerInteractableBehaviour>(out var _))
            {
                SetGazedObject(item);
                wasSet = true;
                break;
            }
        }

        foreach (var item in eventData.hovered)
        {
            if (item.TryGetComponent<Canvas>(out var canvas))
            {
                var plane = new Plane(-canvas.transform.forward, canvas.transform.position);

                if (plane.Raycast(_ray, out var distance))
                {
                    HitDistance = distance;
                }

                break;
            }
        }

        if (!wasSet)
        {
            SetGazedObject(null);
        }
    }

    private void ProcessPhysicsRaycast()
    {
        if (Physics.Raycast(_ray, out var hit, _maxDistance, _layerMask))
        {
            SetGazedObject(hit.transform.gameObject);

            HitDistance = hit.distance;
        }
        else
        {
            SetGazedObject(null);

            HitDistance = _maxDistance;
        }
    }

    private void OnPointerEnter()
    {
        if (_debugLogEvents)
        {
            Debug.Log($"OnPointerEnter: {_gazedAtObject.name}");
        }

        if (_gazedAtObject.TryGetComponent<IPointerInteractable>(out var handler))
        {
            handler.OnPointerEnter();
            OnPointerEnterEvent?.Invoke();

            _coroutine = StartCoroutine(MyCoroutine(handler));
        }
    }

    private void OnPointerExit()
    {
        if (_debugLogEvents)
        {
            Debug.Log($"OnPointerExit: {_gazedAtObject.name}");
        }

        if (_gazedAtObject.TryGetComponent<IPointerInteractable>(out var handler))
        {
            handler.OnPointerExit();
            OnPointerExitEvent?.Invoke();
        }

        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator MyCoroutine(IPointerInteractable handler)
    {
        var progress01 = 0f;

        handler.OnPointerProgress(0);
        OnPointerProgressEvent?.Invoke(progress01);

        while (progress01 < 1)
        {
            progress01 += 1f / _requiredInteractionDuration * Time.deltaTime;
            progress01 = Mathf.Clamp01(progress01);
            handler.OnPointerProgress(progress01);
            OnPointerProgressEvent?.Invoke(progress01);

            yield return null;
        }

        if (_debugLogEvents)
        {
            Debug.Log($"OnPointerDoneEvent: {_gazedAtObject.name}");
        }

        // Dima: handle other pointer events?
        if (_gazedAtObject.TryGetComponent<IPointerClickHandler>(out var clickHandler))
        {
            var eventData = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
            };
            clickHandler.OnPointerClick(eventData);
        }

        handler.OnPointerDone();
        OnPointerDoneEvent?.Invoke();
    }

    public void SetGazedObject(GameObject gazedAt)
    {
        if (_gazedAtObject == gazedAt)
        {
            return;
        }

        if (_gazedAtObject != null)
        {
            OnPointerExit();
        }

        _gazedAtObject = gazedAt;

        if (_gazedAtObject != null)
        {
            OnPointerEnter();
        }
    }
}
