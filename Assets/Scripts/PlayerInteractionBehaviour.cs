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
}
