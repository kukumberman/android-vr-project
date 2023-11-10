using UnityEngine;

public sealed class NetworkDoorLock : MonoBehaviour
{
    [SerializeField]
    private NetworkDoor _targetDoor;

    public NetworkDoor TargetDoor => _targetDoor;
}
