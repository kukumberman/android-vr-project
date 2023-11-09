using UnityEngine;

public sealed class FirstPersonPlayerController : MonoBehaviour
{
    [SerializeField]
    private InventoryView _inventoryView;

    [SerializeField]
    private PlayerHandSlotBehaviour _handSlot;

    public void UpdateInventory(Inventory inventory)
    {
        _inventoryView.UpdateVisual(inventory.Array);
    }

    public void SetHandActiveItem(EInventoryItemType type)
    {
        _handSlot.SetActiveItem(type);
    }
}
