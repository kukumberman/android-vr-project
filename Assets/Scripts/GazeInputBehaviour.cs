using UnityEngine;

public sealed class GazeInputBehaviour : MonoBehaviour
{
    [SerializeField]
    private GazeInput _gazeInput;

    [SerializeField]
    private PointerRaycastController _pointerRaycaster;

    public void OnModeChanged(bool isVrActive)
    {
        _gazeInput.enabled = isVrActive;
        _pointerRaycaster.ShouldProcessGraphicRaycast = isVrActive;
    }
}
