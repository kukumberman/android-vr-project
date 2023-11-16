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

    private NetworkList<byte> _rawInventoryItems = null;

    private NetworkVariable<EInventoryItemType> _handActiveItem =
        new(
            EInventoryItemType.None,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private NetworkVariable<bool> _backpackState =
        new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    public NetworkList<byte> InventoryItems => _rawInventoryItems;

    public NetworkVariable<EInventoryItemType> HandActiveItem => _handActiveItem;

    public FirstPersonPlayerController LocalController => _firstPersonController;

    public Vector3 Forward =>
        IsLocalPlayer ? _firstPersonController.Forward : _thirdPersonController.Forward;

    private NetworkInventoryManager _inventoryManager;

    private void Awake()
    {
        _inventoryManager = FindFirstObjectByType<NetworkInventoryManager>();

        _firstPersonController.Locomotion.AutoUpdate = false;
        _rawInventoryItems = new(
            null,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );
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
        else
        {
            GetComponent<CharacterController>().enabled = false;
        }

        _rawInventoryItems.OnListChanged += Items_OnListChanged;
        _handActiveItem.OnValueChanged += OnCurrentItemInHand_ValueChanged;
        _backpackState.OnValueChanged += Backpack_OnValueChanged;

        SyncHand();
        SyncInventory();
        SyncBackpackImmediately();
    }

    public override void OnNetworkDespawn()
    {
        _rawInventoryItems.OnListChanged -= Items_OnListChanged;
        _handActiveItem.OnValueChanged -= OnCurrentItemInHand_ValueChanged;
        _backpackState.OnValueChanged -= Backpack_OnValueChanged;
    }

    public void ChangeBackpackState(bool isOpen)
    {
        _backpackState.Value = isOpen;
    }

    private void Items_OnListChanged(NetworkListEvent<byte> changeEvent)
    {
        // Dima: event is called for each modification, its a little bit overhead to sync inventory each time
        SyncInventory();
    }

    private void OnCurrentItemInHand_ValueChanged(
        EInventoryItemType prev,
        EInventoryItemType current
    )
    {
        SyncHand();
    }

    private void Backpack_OnValueChanged(bool prev, bool current)
    {
        SyncBackpack();
    }

    private void SyncHand()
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

    private void SyncInventory()
    {
        var inventory = _inventoryManager.FromRawEnumList(_rawInventoryItems);

        if (IsOwner)
        {
            _firstPersonController.UpdateInventory(inventory);
        }
        else
        {
            _thirdPersonController.UpdateInventory(inventory);
        }
    }

    private void SyncBackpack()
    {
        if (!IsOwner)
        {
            _thirdPersonController.ChangeBackpackState(_backpackState.Value);
        }
    }

    private void SyncBackpackImmediately()
    {
        if (!IsOwner)
        {
            _thirdPersonController.ChangeBackpackStateImmediately(_backpackState.Value);
        }
    }
}
