using UnityEngine;
using UnityEngine.UI;
using PrimeTween;

public sealed class RadialMenuItemView : MonoBehaviour
{
    [SerializeField]
    private ERadialMenuActionType _actionType;

    [SerializeField]
    private Image _img;

    [SerializeField]
    private Text _txtDebugAction;

    [Header("Tween")]
    [SerializeField]
    private float _tweenDuration = 0.5f;

    [SerializeField]
    private int _radiusOffset;

    private Tween _tween;

    private float _angle;

    public ERadialMenuActionType ActionType
    {
        get => _actionType;
        set => _actionType = value;
    }

    public void Select()
    {
        _img.color = Color.green;

        PlayTween(true);
    }

    public void Deselect()
    {
        _img.color = Color.white;

        PlayTween(false);
    }

    public void SetRotationAngle(float angle)
    {
        _angle = angle;

        transform.localRotation = Quaternion.AngleAxis(angle, Vector3.forward);

        // Dima:
        // rotate in opposite side to set zero rotation
        // do not use world rotation since hud in world space
        _txtDebugAction.transform.localRotation = Quaternion.AngleAxis(-angle, Vector3.forward);
    }

    public void UpdateVisual(string debugText)
    {
        _txtDebugAction.text = debugText;
    }

    private void PlayTween(bool active)
    {
        var targetPosition = Vector2.zero;

        if (active)
        {
            var angleRad = -1 * _angle * Mathf.Deg2Rad;
            targetPosition.x = Mathf.Sin(angleRad) * _radiusOffset;
            targetPosition.y = Mathf.Cos(angleRad) * _radiusOffset;
        }

        _tween.Stop();
        _tween = Tween.UIAnchoredPosition(
            transform as RectTransform,
            targetPosition,
            _tweenDuration,
            Ease.Default
        );
    }
}
