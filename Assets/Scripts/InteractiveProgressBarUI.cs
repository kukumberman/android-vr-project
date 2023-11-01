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
        if (_raycaster == null)
        {
            _raycaster = FindObjectOfType<PointerRaycastController>();
        }

        _containerProgress.gameObject.SetActive(false);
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
