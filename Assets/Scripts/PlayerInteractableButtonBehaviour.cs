using UnityEngine;
using PrimeTween;

public class PlayerInteractableButtonBehaviour : MonoBehaviour
{
    private const float kTweenDuration = 0.5f;

    private bool _activeState;

    public void SetActive(bool active, bool immediately)
    {
        if (active)
        {
            gameObject.SetActive(true);
        }

        _activeState = active;

        var material = GetComponent<Renderer>().material;
        var alpha = active ? 1 : 0;

        if (immediately)
        {
            var zero = 1e-3f;
            Tween.MaterialAlpha(material, alpha, zero);
            OnTweenComplete();
        }
        else
        {
            var tween = Tween.MaterialAlpha(material, alpha, kTweenDuration);
            tween.OnComplete(OnTweenComplete);
        }
    }

    private void OnTweenComplete()
    {
        if (!_activeState)
        {
            gameObject.SetActive(false);
        }
    }
}
