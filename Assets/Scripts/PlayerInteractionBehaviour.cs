using System;
using UnityEngine;

public class PlayerInteractionBehaviour : MonoBehaviour
{
    public event Action OnMenuAction;
    public event Action OnMovementAction;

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
            if (_player.PitchAngle < 0)
            {
                CloseInventory();
            }
        }
    }

    public void ShowButtons(bool active)
    {
        _buttons.SetActive(active);
    }

    public void ButtonMovementAction()
    {
        OnMovementAction.SafeInvoke();
    }

    public void ButtonMenuAction()
    {
        OnMenuAction.SafeInvoke();
    }

    public void ButtonBackpackOpenAction()
    {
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
