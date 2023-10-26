using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointerInteractableBehaviour : MonoBehaviour, IPointerInteractable
{
    public void OnPointerEnter() { }

    public void OnPointerExit() { }

    public void OnPointerProgress(float progress01) { }

    public void OnPointerDone() { }
}
