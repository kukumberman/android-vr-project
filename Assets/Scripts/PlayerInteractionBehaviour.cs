using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ButtonInteractionType
{
    InventoryOpen,
    InventoryClose,
    ToggleMovement,
    ToggleCrouch_NotUsed,
    Shutdown_NotUsed,
    HideActiveHandItem,
    DropActiveHandItem,
    OpenRadialMenu,
}

public class PlayerInteractionBehaviour : MonoBehaviour
{
    public event Action<ButtonInteractionType> OnButtonInteracted;

    public event Action<ERadialMenuActionType> OnRadialMenuAction;

    [SerializeField]
    private PlayerHandController _handController;

    [SerializeField]
    private PlayerInteractableButtonBehaviour[] _mainButtons;

    [SerializeField]
    private PlayerInteractableButtonBehaviour[] _inventoryButtons;

    [SerializeField]
    private BackpackBehaviour _backpack;

    [SerializeField]
    private RadialMenuController _radialMenu;

    [SerializeField]
    private float _waitDelayBeforeFullyOpened = 1;

    [SerializeField]
    private float _waitDelayBeforeFullyClosed = 1;

    private PointerRaycastController _pointerRaycaster;
    private FirstPersonPlayerController _firstPersonController;

    private List<PlayerInteractableButtonBehaviour> _allButtons = new();

    private void Awake()
    {
        _pointerRaycaster = FindFirstObjectByType<PointerRaycastController>();
        _firstPersonController = GetComponent<FirstPersonPlayerController>();

        _allButtons.AddRange(_mainButtons);
        _allButtons.AddRange(_inventoryButtons);
    }

    private void OnEnable()
    {
        _pointerRaycaster.OnPointerEnterEvent += PointerRaycaster_OnPointerEnterEvent;
        _pointerRaycaster.OnPointerExitEvent += PointerRaycaster_OnPointerExitEvent;
        _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;

        for (int i = 0; i < _allButtons.Count; i++)
        {
            _allButtons[i].OnClick += PlayerInteractableButtonBehaviour_OnClick;
        }

        _radialMenu.OnRadialMenuAction += RadialMenu_OnRadialMenuAction;
    }

    private void OnDisable()
    {
        _pointerRaycaster.OnPointerEnterEvent -= PointerRaycaster_OnPointerEnterEvent;
        _pointerRaycaster.OnPointerExitEvent -= PointerRaycaster_OnPointerExitEvent;
        _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;

        for (int i = 0; i < _allButtons.Count; i++)
        {
            _allButtons[i].OnClick -= PlayerInteractableButtonBehaviour_OnClick;
        }

        _radialMenu.OnRadialMenuAction -= RadialMenu_OnRadialMenuAction;
    }

    private void Start()
    {
        ButtonGroupSetActive(_mainButtons, true, true);
        ButtonGroupSetActive(_inventoryButtons, false, true);

        PlayHandAnimationBasedOnActiveItem();
    }

    public void SetActiveRadialMenu(bool active)
    {
        _radialMenu.gameObject.SetActive(active);
    }

    public void OpenInventory()
    {
        StartCoroutine(OpenInventoryCoroutine());
    }

    public void CloseInventory()
    {
        StartCoroutine(CloseInventoryCoroutine());
    }

    private IEnumerator OpenInventoryCoroutine()
    {
        ButtonGroupSetActive(_mainButtons, false);
        _backpack.Open();
        yield return new WaitForSeconds(_waitDelayBeforeFullyOpened);
        ButtonGroupSetActive(_inventoryButtons, true);
    }

    private IEnumerator CloseInventoryCoroutine()
    {
        ButtonGroupSetActive(_inventoryButtons, false);
        _backpack.Close();
        yield return new WaitForSeconds(_waitDelayBeforeFullyClosed);
        ButtonGroupSetActive(_mainButtons, true);
    }

    private void ButtonGroupSetActive(
        PlayerInteractableButtonBehaviour[] buttons,
        bool active,
        bool immediately = false
    )
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetActive(active, immediately);
        }
    }

    private void PlayerInteractableButtonBehaviour_OnClick(PlayerInteractableButtonBehaviour sender)
    {
        OnButtonInteracted.SafeInvoke(sender.InteractionType);
    }

    private void RadialMenu_OnRadialMenuAction(ERadialMenuActionType type)
    {
        OnRadialMenuAction.SafeInvoke(type);
    }

    public PlayerInteractableButtonBehaviour GetButtonByType(ButtonInteractionType type)
    {
        for (int i = 0; i < _allButtons.Count; i++)
        {
            if (_allButtons[i].InteractionType == type)
            {
                return _allButtons[i];
            }
        }

        return null;
    }

    private void PointerRaycaster_OnPointerEnterEvent()
    {
        if (
            _pointerRaycaster.GazedAtObject.TryGetComponent<PlayerHandInteractableModifier>(
                out var _
            )
        )
        {
            _handController.SetDepth(_pointerRaycaster.HitDistance);

            _handController.PlayAnimation(PlayerHandController.AnimationStateType.Interaction);
        }
    }

    private void PointerRaycaster_OnPointerExitEvent()
    {
        ResetHandInteraction();
    }

    private void PointerRaycaster_OnPointerDoneEvent()
    {
        ResetHandInteraction();
    }

    private void ResetHandInteraction()
    {
        _handController.ResetDepth();

        PlayHandAnimationBasedOnActiveItem();
    }

    private void PlayHandAnimationBasedOnActiveItem()
    {
        _handController.PlayAnimationBasedOnActiveItem(_firstPersonController.HandActiveItem);
    }
}
