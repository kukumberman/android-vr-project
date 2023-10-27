using System;
using UnityEngine;

public class PlayerInteractionBehaviour : MonoBehaviour
{
    public event Action OnMenuAction;

    [SerializeField]
    private PlayerController _player;

    [SerializeField]
    private GameObject _buttons;

    private bool _overrideInput = false;

    private void Update()
    {
        if (_overrideInput)
        {
            _player.RelativeMoveDirection = new Vector2(0, 1);
        }
        else
        {
            _player.RelativeMoveDirection = _player.MoveInput;
        }
    }

    public void ShowButtons(bool active)
    {
        _buttons.SetActive(active);
    }

    public void ButtonMovementAction()
    {
        _overrideInput = !_overrideInput;
    }

    public void ButtonMenuAction()
    {
        OnMenuAction.SafeInvoke();
    }
}
