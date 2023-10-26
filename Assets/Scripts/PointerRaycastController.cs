using System;
using System.Collections;
using UnityEngine;

public sealed class PointerRaycastController : MonoBehaviour
{
    public event Action OnPointerEnterEvent;
    public event Action OnPointerExitEvent;
    public event Action<float> OnPointerProgressEvent;
    public event Action OnPointerDoneEvent;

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

    private void Start()
    {
        if (_origin == null)
        {
            _origin = transform;
        }
    }

    private void Update()
    {
        _ray = new Ray(_origin.position, _origin.forward);

        if (Physics.Raycast(_ray, out var hit, _maxDistance, _layerMask))
        {
            if (_gazedAtObject != hit.transform.gameObject)
            {
                if (_gazedAtObject != null)
                {
                    OnPointerExit();
                }
                _gazedAtObject = hit.transform.gameObject;
                OnPointerEnter();
            }
        }
        else
        {
            if (_gazedAtObject != null)
            {
                OnPointerExit();
                _gazedAtObject = null;
            }
        }

        if (_debugDrawRay)
        {
            var color = _gazedAtObject != null ? Color.green : Color.red;
            var distance = _gazedAtObject != null ? hit.distance : _maxDistance;
            Debug.DrawLine(_ray.origin, _ray.GetPoint(distance), color);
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

        handler.OnPointerDone();
        OnPointerDoneEvent?.Invoke();
    }
}
