using Injection;
using Unity.Netcode;
using UnityEngine;

public sealed class NetworkInventoryManager : NetworkBehaviour
{
    [SerializeField]
    private int _maxSlots = 6;

    [Inject]
    private InventoryItemCollectionScriptableObject _itemCollection;

    public string InitialInventoryRawString()
    {
        return InventoryHelper.ToRawString(InventoryHelper.FromRawString("001230", _maxSlots));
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

        var inventory = InventoryHelper.FromRawString(
            networkPlayer.InventoryRawString.Value.ToString(),
            _maxSlots
        );

        if (!inventory.Add(inventoryItem.ItemType))
        {
            return;
        }

        networkPlayer.InventoryRawString.Value = InventoryHelper.ToRawString(inventory);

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

        var inventory = InventoryHelper.FromRawString(
            networkPlayer.InventoryRawString.Value.ToString(),
            _maxSlots
        );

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

        networkPlayer.InventoryRawString.Value = InventoryHelper.ToRawString(inventory);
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

        var inventory = InventoryHelper.FromRawString(
            networkPlayer.InventoryRawString.Value.ToString(),
            _maxSlots
        );

        if (inventory.Add(itemType))
        {
            networkPlayer.InventoryRawString.Value = InventoryHelper.ToRawString(inventory);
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
}

public static class InventoryHelper
{
    public static void FromRawString(IInventory existingInventory, string str, int length)
    {
        if (str == null)
        {
            str = "";
        }

        var items = new EInventoryItemType[length];

        for (int i = 0; i < items.Length; i++)
        {
            if (i < str.Length)
            {
                if (byte.TryParse(str[i].ToString(), out var result))
                {
                    items[i] = (EInventoryItemType)result;
                }
            }
        }

        existingInventory.Items = items;
    }

    public static string ToRawString(IInventory inventory)
    {
        var sb = new System.Text.StringBuilder(inventory.Length);

        for (int i = 0; i < inventory.Length; i++)
        {
            var symbol = ((byte)inventory.ItemAt(i)).ToString();

            sb.Append(symbol);
        }

        return sb.ToString();
    }

    public static PlayerInventory FromRawString(string str, int length)
    {
        var largeCapacity = 2;
        var smallCapacity = length - largeCapacity;
        var inventory = new PlayerInventory(largeCapacity, smallCapacity);
        FromRawString(inventory, str, length);
        return inventory;
    }
}
