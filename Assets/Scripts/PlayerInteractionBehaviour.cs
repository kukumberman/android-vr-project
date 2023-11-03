using System;
using UnityEngine;

public enum ButtonInteractionType
{
    Inventory,
    Movement,
    Shutdown,
}

public class PlayerInteractionBehaviour : MonoBehaviour
{
    public event Action<ButtonInteractionType> OnButtonInteracted;

    [SerializeField]
    private PlayerController _player;

    [SerializeField]
    private GameObject _buttons;

    [SerializeField]
    private Animator _backpackAnimator;

    private bool _isInventoryOpen;

    private void Update()
    {
        if (_isInventoryOpen)
        {
            if (_player.HeadPitchAngle < 0)
            {
                CloseInventory();
            }
        }
    }

    public void ButtonMovementAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.Movement);
    }

    public void ButtonShutdownAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.Shutdown);
    }

    public void ButtonInventoryAction()
    {
        OnButtonInteracted.SafeInvoke(ButtonInteractionType.Inventory);

        _buttons.SetActive(false);
        _backpackAnimator.SetTrigger("Open Trigger");
        _isInventoryOpen = true;
    }

    private void CloseInventory()
    {
        _buttons.SetActive(true);
        _backpackAnimator.SetTrigger("Close Trigger");
        _isInventoryOpen = false;
    }
}
