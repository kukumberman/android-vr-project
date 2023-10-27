using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementBehaviour : MonoBehaviour
{
    [SerializeField]
    private PlayerController _player;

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

    public void ToggleMovement()
    {
        _overrideInput = !_overrideInput;
    }
}
