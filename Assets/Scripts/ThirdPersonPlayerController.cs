using UnityEngine;

public sealed class ThirdPersonPlayerController : MonoBehaviour
{
    [SerializeField]
    private Transform _headLookAtPoint;

    public void HeadLookAt(Vector3 position)
    {
        _headLookAtPoint.position = position;
    }
}
