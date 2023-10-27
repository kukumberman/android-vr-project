using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField]
    private Transform _pointMenu;

    [SerializeField]
    private Transform _pointGameplay;

    [SerializeField]
    private Transform _content;

    public Transform PointMenu => _pointMenu;

    public Transform PointGameplay => _pointGameplay;

    public void Show()
    {
        _content.gameObject.SetActive(true);
    }

    public void Hide()
    {
        _content.gameObject.SetActive(false);
    }
}
