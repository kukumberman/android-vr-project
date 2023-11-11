using System;
using UnityEngine;
using PrimeTween;

public class PlayerInteractableButtonBehaviour : MonoBehaviour
{
    public event Action<PlayerInteractableButtonBehaviour> OnClick;

    private const float kTweenDuration = 0.5f;

    [SerializeField]
    private ButtonInteractionType _type;

    [SerializeField]
    private Mesh[] _meshes;

    private bool _activeState;

    public ButtonInteractionType InteractionType => _type;

    public void InvokeClickEvent()
    {
        OnClick.SafeInvoke(this);
    }

    public void UpdateVisualByIndex(int index)
    {
        GetComponent<MeshFilter>().mesh = _meshes[index];
    }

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
