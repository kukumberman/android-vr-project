using System;
using Unity.Netcode;
using UnityEngine;

public sealed class NetworkPlayerController : NetworkBehaviour
{
    public static event Action<NetworkPlayerController> OnLocalPlayerSpawned;

    [SerializeField]
    private PlayerController _localPlayerController;

    [SerializeField]
    private ThirdPersonPlayerController _thirdPersonController;

    [SerializeField]
    private GameObject _localContent;

    [SerializeField]
    private GameObject _remoteContent;

    private NetworkVariable<float> _bodyYawAngle = new NetworkVariable<float>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private NetworkVariable<Vector3> _positionLookAt = new NetworkVariable<Vector3>(
        Vector3.zero,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    public PlayerController Controller => _localPlayerController;

    private void Awake()
    {
        _localPlayerController.AutoUpdate = false;
    }

    private void Update()
    {
        if (IsOwner)
        {
            _localPlayerController.ProcessUpdate();

            _bodyYawAngle.Value = _localPlayerController.BodyYawAngle;
            _positionLookAt.Value = _localPlayerController.PositionLookAt;
        }
        else
        {
            var angles = _remoteContent.transform.localEulerAngles;
            angles.y = _bodyYawAngle.Value;
            _remoteContent.transform.localEulerAngles = angles;

            _thirdPersonController.HeadLookAt(_positionLookAt.Value);
        }
    }

    public override void OnNetworkSpawn()
    {
        _localContent.SetActive(IsOwner);
        _remoteContent.SetActive(!IsOwner);

        var nameFormat = IsOwner ? "Local Player {0}" : "Player {0}";
        gameObject.name = string.Format(nameFormat, OwnerClientId);

        if (IsOwner)
        {
            OnLocalPlayerSpawned.SafeInvoke(this);
        }
    }
}
