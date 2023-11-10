using Unity.Netcode;
using UnityEngine;

public enum EDoorState
{
    Locked,
    Closed,
    Opened,
}

public class NetworkDoor : NetworkBehaviour
{
    [SerializeField]
    private int _maxAngle = -90;

    [SerializeField]
    private Transform _origin;

    [SerializeField]
    private NetworkVariable<EDoorState> _state =
        new(
            EDoorState.Locked,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public NetworkVariable<EDoorState> State => _state;

    public override void OnNetworkSpawn()
    {
        _state.OnValueChanged += State_OnValueChanged;
    }

    public override void OnNetworkDespawn()
    {
        _state.OnValueChanged -= State_OnValueChanged;
    }

    [ContextMenu(nameof(EditorUpdateRotation))]
    private void EditorUpdateRotation()
    {
        SetAngle(GetAngle());
    }

    private void State_OnValueChanged(EDoorState prev, EDoorState current)
    {
        // Todo: smooth rotation
        SetAngle(GetAngle());
    }

    private int GetAngle()
    {
        var state = _state.Value;

        var angle = 0;

        if (state == EDoorState.Locked || state == EDoorState.Closed)
        {
            angle = 0;
        }
        else if (state == EDoorState.Opened)
        {
            angle = _maxAngle;
        }

        return angle;
    }

    private void SetAngle(int angle)
    {
        _origin.localRotation = Quaternion.AngleAxis(angle, Vector3.up);
    }
}
