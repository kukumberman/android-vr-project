public interface IPointerInteractable
{
    void OnPointerEnter();

    void OnPointerExit();

    void OnPointerProgress(float progress01);

    void OnPointerDone();
}
