using Unity.Netcode;
using UnityEngine;

public sealed class InventoryItemBehaviour : MonoBehaviour
{
    [SerializeField]
    private EInventoryItemType _itemType;

    public EInventoryItemType ItemType => _itemType;

    // Dima: temporary solution
    public bool FixMe_InsideInventory { get; set; }

    public int FixMe_SlotIndex { get; set; }
}
