using UnityEngine;

public sealed class PlayerHandController : MonoBehaviour
{
    public enum AnimationStateType
    {
        Idle,
        Interaction,
        Holds1,
        Holds2,
        Holds3,
    }

    [SerializeField]
    private Transform _rotationOrigin;

    [SerializeField]
    private Transform _followTarget;

    [SerializeField]
    private Transform _depthOrigin;

    [SerializeField]
    private Transform _originForDepthAngle;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    [Range(0, 1)]
    private float _smoothFactor01;

    [SerializeField]
    [Range(0, 1)]
    private float _depthSmoothFactor01;

    [SerializeField]
    private bool _clampDynamicDepth;

    [SerializeField]
    private float _maxDynamicDepth;

    private float _targetDepth;
    private float _lastKnownDepth;

    private void Update()
    {
        HandleRotationSmoothly();
        HandleDepthSmoothly();
    }

    public void SetDepth(float depth)
    {
        _targetDepth = depth;

        if (_clampDynamicDepth)
        {
            _targetDepth = Mathf.Clamp(_targetDepth, 0, _maxDynamicDepth);
        }

        _lastKnownDepth = _targetDepth;
    }

    public void ResetDepth()
    {
        _targetDepth = 0;
    }

    public void PlayAnimation(AnimationStateType state)
    {
        _animator.CrossFade(state.ToString(), 0.1f);
    }

    public void PlayAnimationBasedOnActiveItem(EInventoryItemType item)
    {
        if (item == EInventoryItemType.None)
        {
            PlayAnimation(AnimationStateType.Idle);
        }
        else
        {
            PlayAnimation(AnimationStateType.Holds1);
        }
    }

    public void SetIsCrouching(bool active)
    {
        // todo: values from config
        var y = !active ? 1.4f : 1f;
        var z = !active ? 0.4f : 0.2f;

        _rotationOrigin.localPosition = Vector3.up * y;

        var pos = _originForDepthAngle.localPosition;
        pos.z = z;
        _originForDepthAngle.localPosition = pos;
    }

    private void HandleRotationSmoothly()
    {
        var t = _smoothFactor01 * 50 * Time.deltaTime;
        var currentAngles = _rotationOrigin.eulerAngles;
        var targetAngles = _followTarget.eulerAngles;
        currentAngles.x = Mathf.LerpAngle(currentAngles.x, targetAngles.x, t);
        currentAngles.y = Mathf.LerpAngle(currentAngles.y, targetAngles.y, t);
        _rotationOrigin.eulerAngles = currentAngles;
    }

    private void HandleDepthSmoothly()
    {
        var t = _depthSmoothFactor01 * 50 * Time.deltaTime;
        var pos = _depthOrigin.localPosition;
        pos.z = Mathf.Lerp(pos.z, _targetDepth, t);
        _depthOrigin.localPosition = pos;

        var angle = GetAngleForDepth(pos.z);
        _originForDepthAngle.localRotation = Quaternion.AngleAxis(angle, Vector3.up);
    }

    private int GetAngleForDepth(float currentDepth)
    {
        var triangle = new Vector2(_originForDepthAngle.localPosition.x, _lastKnownDepth);
        var sideC = triangle.magnitude;
        var a = Mathf.Asin(triangle.x / sideC) * Mathf.Rad2Deg;
        var angle = -a;

        var t = 0f;

        if (_lastKnownDepth > 0)
        {
            t = currentDepth / _lastKnownDepth;
        }

        return (int)Mathf.Lerp(0, angle, t);
    }
}
