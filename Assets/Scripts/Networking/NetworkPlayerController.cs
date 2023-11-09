using System;
using Unity.Collections;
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

    [SerializeField]
    private InventoryView _firstPersonInventoryView;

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

    private NetworkVariable<bool> _isMoving = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private NetworkVariable<FixedString32Bytes> _inventoryRawString =
        new("", NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);

    public NetworkVariable<FixedString32Bytes> InventoryRawString => _inventoryRawString;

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
            _isMoving.Value = _localPlayerController.IsMoving;
        }
        else
        {
            _thirdPersonController.RotateBodyOvertime(_bodyYawAngle.Value);
            _thirdPersonController.HeadLookAtOvertime(_positionLookAt.Value);
            _thirdPersonController.SetIsMoving(_isMoving.Value);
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

        _inventoryRawString.OnValueChanged += OnInventoryChanged;
    }

    public override void OnNetworkDespawn()
    {
        _inventoryRawString.OnValueChanged -= OnInventoryChanged;
    }

    private void OnInventoryChanged(FixedString32Bytes prev, FixedString32Bytes current)
    {
        SyncFirstPersonInventory();
    }

    private void SyncFirstPersonInventory()
    {
        var str = _inventoryRawString.Value.ToString();
        var inventory = InventoryHelper.FromRawString(str, str.Length);
        _firstPersonInventoryView.UpdateVisual(inventory.Array);
    }
}
