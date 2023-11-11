using UnityEngine;

public sealed class ThirdPersonPlayerController : MonoBehaviour
{
    [SerializeField]
    private Transform _headLookAtPoint;

    [SerializeField]
    private Transform _body;

    [SerializeField]
    [Range(0, 1)]
    private float _smoothFactor01;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private PlayerHandSlotBehaviour _handSlot;

    public Vector3 Forward => _body.forward;

    public void HeadLookAtOvertime(Vector3 position)
    {
        var smoothPosition = Vector3.Lerp(
            _headLookAtPoint.position,
            position,
            _smoothFactor01 * 50 * Time.deltaTime
        );
        _headLookAtPoint.position = smoothPosition;
    }

    public void RotateBodyOvertime(float yaw)
    {
        var angles = _body.localEulerAngles;
        angles.y = Mathf.LerpAngle(angles.y, yaw, _smoothFactor01 * 50 * Time.deltaTime);
        _body.transform.localEulerAngles = angles;
    }

    public void SetIsMoving(bool active)
    {
        _animator.SetBool("IsMoving", active);
    }

    public void SetIsCrouching(bool active)
    {
        _animator.SetBool("IsCrouching", active);
    }

    public void SetHandActiveItem(EInventoryItemType type)
    {
        _handSlot.SetActiveItem(type);
    }
}
