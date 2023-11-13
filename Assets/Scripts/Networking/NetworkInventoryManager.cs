using Injection;
using Unity.Netcode;
using UnityEngine;

public sealed class NetworkInventoryManager : NetworkBehaviour
{
    [SerializeField]
    private int _maxSlots = 6;

    [Inject]
    private InventoryItemCollectionScriptableObject _itemCollection;

    public PlayerInventory CreateEmptyInventory()
    {
        var largeCapacity = 2;
        var smallCapacity = _maxSlots - largeCapacity;
        var inventory = new PlayerInventory(largeCapacity, smallCapacity);
        return inventory;
    }

    [ServerRpc(RequireOwnership = false)]
    public void TryPickupItemServerRpc(
        NetworkObjectReference networkObjectReference,
        ServerRpcParams serverRpcParams = default
    )
    {
        // Dima: todo
        // check raycast and distance

        if (!networkObjectReference.TryGet(out var networkObject))
        {
            return;
        }

        if (!networkObject.TryGetComponent<InventoryItemBehaviour>(out var inventoryItem))
        {
            return;
        }

        var senderId = serverRpcParams.Receive.SenderClientId;

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var networkClient))
        {
            return;
        }

        if (
            !networkClient.PlayerObject.TryGetComponent<NetworkPlayerController>(
                out var networkPlayer
            )
        )
        {
            return;
        }

        var inventory = FromRawEnumList(networkPlayer.InventoryItems);

        if (!inventory.Add(inventoryItem.ItemType))
        {
            return;
        }

        FillListFromInventory(inventory, networkPlayer.InventoryItems);

        networkObject.Despawn();
    }

    [ServerRpc(RequireOwnership = false)]
    public void TryUseItemServerRpc(int slotIndex, ServerRpcParams serverRpcParams = default)
    {
        var senderId = serverRpcParams.Receive.SenderClientId;

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var networkClient))
        {
            return;
        }

        if (
            !networkClient.PlayerObject.TryGetComponent<NetworkPlayerController>(
                out var networkPlayer
            )
        )
        {
            return;
        }

        var inventory = FromRawEnumList(networkPlayer.InventoryItems);

        var itemType = inventory.ItemAt(slotIndex);

        if (!inventory.RemoveAt(slotIndex))
        {
            return;
        }

        var handItem = networkPlayer.HandActiveItem.Value;

        if (handItem != EInventoryItemType.None)
        {
            inventory.Add(handItem);
        }

        FillListFromInventory(inventory, networkPlayer.InventoryItems);
        networkPlayer.HandActiveItem.Value = itemType;
    }

    [ServerRpc(RequireOwnership = false)]
    public void TryHideActiveHandItemServerRpc(ServerRpcParams serverRpcParams = default)
    {
        var senderId = serverRpcParams.Receive.SenderClientId;

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var networkClient))
        {
            return;
        }

        if (
            !networkClient.PlayerObject.TryGetComponent<NetworkPlayerController>(
                out var networkPlayer
            )
        )
        {
            return;
        }

        if (networkPlayer.HandActiveItem.Value == EInventoryItemType.None)
        {
            return;
        }

        var itemType = networkPlayer.HandActiveItem.Value;

        var inventory = FromRawEnumList(networkPlayer.InventoryItems);

        if (inventory.Add(itemType))
        {
            FillListFromInventory(inventory, networkPlayer.InventoryItems);
            networkPlayer.HandActiveItem.Value = EInventoryItemType.None;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void TryDropActiveHandItemServerRpc(ServerRpcParams serverRpcParams = default)
    {
        var senderId = serverRpcParams.Receive.SenderClientId;

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var networkClient))
        {
            return;
        }

        if (
            !networkClient.PlayerObject.TryGetComponent<NetworkPlayerController>(
                out var networkPlayer
            )
        )
        {
            return;
        }

        var item = networkPlayer.HandActiveItem.Value;

        if (item == EInventoryItemType.None)
        {
            return;
        }

        if (!_itemCollection.TryGet(item, out var prefab))
        {
            Debug.LogWarning(
                $"[Server]: TryDropActiveHandItemServerRpc failed, item not found {item}"
            );

            return;
        }

        var locationView = FindFirstObjectByType<LocationLevelView>();

        if (locationView == null)
        {
            return;
        }

        var playerOrigin = networkPlayer.transform.position;
        var playerForward = networkPlayer.Forward * 1;

        var position = playerOrigin + Vector3.up * 1 + playerForward;
        var rotation = Quaternion.identity;
        locationView.SpawnPickableItemAt(prefab, position, rotation);

        networkPlayer.HandActiveItem.Value = EInventoryItemType.None;
    }

    [ServerRpc(RequireOwnership = false)]
    public void HandleDoorInteractionServerRpc(
        NetworkObjectReference networkObjectReference,
        ServerRpcParams serverRpcParams = default
    )
    {
        if (!networkObjectReference.TryGet(out var networkObject))
        {
            return;
        }

        if (!networkObject.TryGetComponent<NetworkDoor>(out var door))
        {
            return;
        }

        var senderId = serverRpcParams.Receive.SenderClientId;

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var networkClient))
        {
            return;
        }

        if (
            !networkClient.PlayerObject.TryGetComponent<NetworkPlayerController>(
                out var networkPlayer
            )
        )
        {
            return;
        }

        if (
            networkPlayer.HandActiveItem.Value == EInventoryItemType.Lockpick
            && door.State.Value == EDoorState.Locked
        )
        {
            door.State.Value = EDoorState.Opened;

            networkPlayer.HandActiveItem.Value = EInventoryItemType.None;
        }
        else
        {
            if (door.State.Value == EDoorState.Opened)
            {
                door.State.Value = EDoorState.Closed;
            }
            else if (door.State.Value == EDoorState.Closed)
            {
                door.State.Value = EDoorState.Opened;
            }
        }
    }

    public PlayerInventory FromRawEnumList(NetworkList<byte> list)
    {
        var inventory = CreateEmptyInventory();

        for (int i = 0, length = list.Count; i < length; i++)
        {
            var item = (EInventoryItemType)list[i];
            if (item == EInventoryItemType.None)
            {
                continue;
            }

            var result = inventory.Add(item);
            if (!result)
            {
                Debug.LogWarning("This should never happen");
            }
        }

        return inventory;
    }

    public static void FillListFromInventory(PlayerInventory inventory, NetworkList<byte> list)
    {
        var difference = inventory.Length - list.Count;
        for (int i = 0; i < difference; i++)
        {
            var value = (byte)EInventoryItemType.None;
            list.Add(value);
        }

        for (int i = 0, length = inventory.Length; i < length; i++)
        {
            var value = (byte)inventory.ItemAt(i);
            if (list[i] != value)
            {
                list[i] = value;
            }
        }
    }
}
