using UnityEngine;
using UnityEngine.Events;

public class PointerInteractableBehaviour : MonoBehaviour, IPointerInteractable
{
    public UnityEvent PointerEnter;
    public UnityEvent PointerExit;
    public UnityEvent<float> PointerProgress;
    public UnityEvent PointerDone;

    public void OnPointerEnter()
    {
        PointerEnter?.Invoke();
    }

    public void OnPointerExit()
    {
        PointerExit?.Invoke();
    }

    public void OnPointerProgress(float progress01)
    {
        PointerProgress?.Invoke(progress01);
    }

    public void OnPointerDone()
    {
        PointerDone?.Invoke();
    }
}
