using UnityEngine;
using UnityEngine.UI;

public sealed class InteractiveProgressBarUI : MonoBehaviour
{
    [SerializeField]
    private Transform _containerProgress;

    [SerializeField]
    private Image _imgProgress;

    [SerializeField]
    private PointerRaycastController _raycaster;

    [SerializeField]
    private Canvas _canvas;

    [SerializeField]
    private float _planeMinDistance;

    private float _cachedPositionDepth;
    private float _cachedScale;

    private void OnEnable()
    {
        _raycaster.OnPointerEnterEvent += Raycaster_OnPointerEnterEvent;
        _raycaster.OnPointerExitEvent += Raycaster_OnPointerExitEvent;
        _raycaster.OnPointerProgressEvent += Raycaster_OnPointerProgressEvent;
        _raycaster.OnPointerDoneEvent += Raycaster_OnPointerDoneEvent;
    }

    private void OnDisable()
    {
        _raycaster.OnPointerEnterEvent -= Raycaster_OnPointerEnterEvent;
        _raycaster.OnPointerExitEvent -= Raycaster_OnPointerExitEvent;
        _raycaster.OnPointerProgressEvent -= Raycaster_OnPointerProgressEvent;
        _raycaster.OnPointerDoneEvent -= Raycaster_OnPointerDoneEvent;
    }

    private void Awake()
    {
        _cachedPositionDepth = _canvas.transform.position.z;
        _cachedScale = _canvas.transform.localScale.x;

        if (_raycaster == null)
        {
            _raycaster = FindFirstObjectByType<PointerRaycastController>();
        }

        _containerProgress.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (_canvas.renderMode == RenderMode.ScreenSpaceCamera)
        {
            _canvas.planeDistance = Mathf.Max(_planeMinDistance, _raycaster.HitDistance);
        }
        else if (_canvas.renderMode == RenderMode.WorldSpace)
        {
            var hitDistance = Mathf.Max(_planeMinDistance, _raycaster.HitDistance);
            var scale = _cachedScale * hitDistance / _cachedPositionDepth;
            _canvas.transform.localScale = Vector3.one * scale;

            var pos = _canvas.transform.localPosition;
            pos.z = hitDistance;
            _canvas.transform.localPosition = pos;
        }
    }

    private void Raycaster_OnPointerEnterEvent()
    {
        _containerProgress.gameObject.SetActive(true);
    }

    private void Raycaster_OnPointerExitEvent()
    {
        _containerProgress.gameObject.SetActive(false);
    }

    private void Raycaster_OnPointerProgressEvent(float progress01)
    {
        _imgProgress.fillAmount = progress01;
    }

    private void Raycaster_OnPointerDoneEvent()
    {
        _imgProgress.gameObject.SetActive(false);
    }
}
