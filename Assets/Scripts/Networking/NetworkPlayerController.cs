using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public sealed class NetworkPlayerController : NetworkBehaviour
{
    public static event Action<NetworkPlayerController> OnLocalPlayerSpawned;

    [SerializeField]
    private FirstPersonPlayerController _firstPersonController;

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

    private NetworkVariable<bool> _isMoving = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private NetworkVariable<bool> _isCrouching = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private NetworkVariable<FixedString32Bytes> _inventoryRawString =
        new("", NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);

    private NetworkVariable<EInventoryItemType> _handActiveItem =
        new(
            EInventoryItemType.None,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public NetworkVariable<FixedString32Bytes> InventoryRawString => _inventoryRawString;

    public NetworkVariable<EInventoryItemType> HandActiveItem => _handActiveItem;

    public FirstPersonPlayerController LocalController => _firstPersonController;

    public Vector3 Forward =>
        IsLocalPlayer ? _firstPersonController.Forward : _thirdPersonController.Forward;

    private void Awake()
    {
        _firstPersonController.Locomotion.AutoUpdate = false;
    }

    private void Update()
    {
        if (IsOwner)
        {
            _firstPersonController.Locomotion.ProcessUpdate();

            _bodyYawAngle.Value = _firstPersonController.BodyYawAngle;
            _positionLookAt.Value = _firstPersonController.PositionLookAt;
            _isMoving.Value = _firstPersonController.IsMoving;
            _isCrouching.Value = _firstPersonController.IsCrouching;
        }
        else
        {
            _thirdPersonController.RotateBodyOvertime(_bodyYawAngle.Value);
            _thirdPersonController.HeadLookAtOvertime(_positionLookAt.Value);
            _thirdPersonController.SetIsMoving(_isMoving.Value);
            _thirdPersonController.SetIsCrouching(_isCrouching.Value);

            if (_isCrouching.Value != _firstPersonController.IsCrouching)
            {
                _firstPersonController.IsCrouching = _isCrouching.Value;
            }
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

        _inventoryRawString.OnValueChanged += OnInventoryRawString_ValueChanged;
        _handActiveItem.OnValueChanged += OnCurrentItemInHand_ValueChanged;
    }

    public override void OnNetworkDespawn()
    {
        _inventoryRawString.OnValueChanged -= OnInventoryRawString_ValueChanged;
        _handActiveItem.OnValueChanged -= OnCurrentItemInHand_ValueChanged;
    }

    private void OnInventoryRawString_ValueChanged(
        FixedString32Bytes prev,
        FixedString32Bytes current
    )
    {
        SyncFirstPersonInventory();
    }

    private void OnCurrentItemInHand_ValueChanged(
        EInventoryItemType prev,
        EInventoryItemType current
    )
    {
        if (IsOwner)
        {
            _firstPersonController.SetHandActiveItem(_handActiveItem.Value);
        }
        else
        {
            _thirdPersonController.SetHandActiveItem(_handActiveItem.Value);
        }
    }

    private void SyncFirstPersonInventory()
    {
        var str = _inventoryRawString.Value.ToString();
        var inventory = InventoryHelper.FromRawString(str, str.Length);
        _firstPersonController.UpdateInventory(inventory);
    }
}
