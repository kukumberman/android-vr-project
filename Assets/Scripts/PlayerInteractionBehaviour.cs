using System;
using System.Collections;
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
    private PlayerHandController _handController;

    [SerializeField]
    private PlayerInteractableButtonBehaviour[] _mainButtons;

    [SerializeField]
    private PlayerInteractableButtonBehaviour[] _inventoryButtons;

    [SerializeField]
    private Animator _backpackAnimator;

    [SerializeField]
    private float _waitDelayBeforeFullyOpened = 1;

    [SerializeField]
    private float _waitDelayBeforeFullyClosed = 1;

    private PointerRaycastController _pointerRaycaster;
    private FirstPersonPlayerController _firstPersonController;

    private void Awake()
    {
        _pointerRaycaster = FindFirstObjectByType<PointerRaycastController>();
        _firstPersonController = GetComponent<FirstPersonPlayerController>();
    }

    private void OnEnable()
    {
        _pointerRaycaster.OnPointerEnterEvent += PointerRaycaster_OnPointerEnterEvent;
        _pointerRaycaster.OnPointerExitEvent += PointerRaycaster_OnPointerExitEvent;
        _pointerRaycaster.OnPointerDoneEvent += PointerRaycaster_OnPointerDoneEvent;
    }

    private void OnDisable()
    {
        _pointerRaycaster.OnPointerEnterEvent -= PointerRaycaster_OnPointerEnterEvent;
        _pointerRaycaster.OnPointerExitEvent -= PointerRaycaster_OnPointerExitEvent;
        _pointerRaycaster.OnPointerDoneEvent -= PointerRaycaster_OnPointerDoneEvent;
    }

    private void Start()
    {
        ButtonGroupSetActive(_mainButtons, true, true);
        ButtonGroupSetActive(_inventoryButtons, false, true);

        PlayHandAnimationBasedOnActiveItem();
    }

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
        StartCoroutine(OpenInventoryCoroutine());
    }

    private void CloseInventory()
    {
        StartCoroutine(CloseInventoryCoroutine());
    }

    private IEnumerator OpenInventoryCoroutine()
    {
        ButtonGroupSetActive(_mainButtons, false);
        _backpackAnimator.SetTrigger("Open Trigger");
        yield return new WaitForSeconds(_waitDelayBeforeFullyOpened);
        ButtonGroupSetActive(_inventoryButtons, true);
    }

    private IEnumerator CloseInventoryCoroutine()
    {
        ButtonGroupSetActive(_inventoryButtons, false);
        _backpackAnimator.SetTrigger("Close Trigger");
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
        // Dima:
        // bug due to network delay
        // if player has no item and selects new item - idle anim is still played

        if (_firstPersonController.HandActiveItem == EInventoryItemType.None)
        {
            _handController.PlayAnimation(PlayerHandController.AnimationStateType.Idle);
        }
        else
        {
            _handController.PlayAnimation(PlayerHandController.AnimationStateType.Holds1);
        }
    }
}
