using UnityEngine;

public sealed class FirstPersonPlayerController : MonoBehaviour
{
    [SerializeField]
    private InventoryView _inventoryView;

    [SerializeField]
    private PlayerHandSlotBehaviour _handSlot;

    [SerializeField]
    private PlayerController _locomotion;

    [SerializeField]
    private PlayerHandController _handController;

    [SerializeField]
    private PlayerInteractionBehaviour _interaction;

    public EInventoryItemType HandActiveItem { get; private set; }

    public float BodyYawAngle => _locomotion.BodyYawAngle;

    public Vector3 PositionLookAt => _locomotion.PositionLookAt;

    public bool IsMoving
    {
        get => _locomotion.IsMoving;
        set => _locomotion.IsMoving = value;
    }

    public bool IsCrouching
    {
        get => _locomotion.IsCrouching;
        set
        {
            _handController.SetIsCrouching(value);
            _locomotion.IsCrouching = value;
        }
    }

    public PlayerController Locomotion => _locomotion;

    public PlayerInteractionBehaviour Interaction => _interaction;

    public Vector3 Forward => _locomotion.Forward;

    public void UpdateInventory(IInventory inventory)
    {
        _inventoryView.UpdateVisual(inventory.Items);
    }

    public void SetHandActiveItem(EInventoryItemType type)
    {
        _handSlot.SetActiveItem(type);

        HandActiveItem = type;

        _handController.PlayAnimationBasedOnActiveItem(type);
    }
}
