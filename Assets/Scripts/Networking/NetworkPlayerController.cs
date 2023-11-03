using System;
using Unity.Netcode;
using UnityEngine;

public sealed class NetworkPlayerController : NetworkBehaviour
{
    public static event Action<NetworkPlayerController> OnLocalPlayerSpawned;

    [SerializeField]
    private PlayerController _localPlayerController;

    [SerializeField]
    private GameObject _localContent;

    [SerializeField]
    private GameObject _remoteContent;

    private NetworkVariable<float> _yawAngle = new NetworkVariable<float>(
        0,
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

            _yawAngle.Value = _localPlayerController.YawAngle;
        }
        else
        {
            var angles = _remoteContent.transform.localEulerAngles;
            angles.y = _yawAngle.Value;
            _remoteContent.transform.localEulerAngles = angles;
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
