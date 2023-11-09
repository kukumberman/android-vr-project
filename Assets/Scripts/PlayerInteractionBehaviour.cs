using System;
using UnityEngine;

public enum ButtonInteractionType
{
    InventoryOpen,
    InventoryClose,
    Movement,
    Shutdown,
    HideActiveHandItem,
}

public class PlayerInteractionBehaviour : MonoBehaviour
{
    public event Action<ButtonInteractionType> OnButtonInteracted;

    [SerializeField]
    private PlayerController _player;

    [SerializeField]
    private GameObject _buttons;

    [SerializeField]
    private GameObject _inventoryButtons;

    [SerializeField]
    private Animator _backpackAnimator;

    public void ButtonMovementAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.Movement);
    }

    public void ButtonShutdownAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.Shutdown);
    }

    public void ButtonOpenInventoryAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.InventoryOpen);

        OpenInventory();
    }

    public void ButtonCloseInventoryAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.InventoryClose);

        CloseInventory();
    }

    public void ButtonHideActiveHandItemAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.HideActiveHandItem);
    }

    private void OpenInventory()
    {
        _buttons.SetActive(false);
        _inventoryButtons.SetActive(true);
        _backpackAnimator.SetTrigger("Open Trigger");
    }

    private void CloseInventory()
    {
        _buttons.SetActive(true);
        _inventoryButtons.SetActive(false);
        _backpackAnimator.SetTrigger("Close Trigger");
    }
}
