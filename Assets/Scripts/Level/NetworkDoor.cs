using Unity.Netcode;
using UnityEngine;
using PrimeTween;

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

    [Header("Tween")]
    [SerializeField]
    private float _tweenDuration = 1;

    private Tween _tween;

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
        SetAngleSmoothly(GetAngle());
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

    private void SetAngleSmoothly(int angle)
    {
        var targetRotation = Quaternion.AngleAxis(angle, Vector3.up);

        _tween.Stop();
        _tween = Tween.LocalRotation(_origin, targetRotation, _tweenDuration, Ease.Default);
    }
}
