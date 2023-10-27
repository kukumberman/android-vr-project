using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField]
    private Transform _pointMenu;

    [SerializeField]
    private Transform _pointGameplay;

    [SerializeField]
    private Transform _parentContainer;

    [SerializeField]
    private GameObject _levelPrefab;

    private GameObject _levelContent;

    public Transform PointMenu => _pointMenu;

    public Transform PointGameplay => _pointGameplay;

    public void Show()
    {
        _levelContent = Instantiate(_levelPrefab, _parentContainer);
    }

    public void Hide()
    {
        Destroy(_levelContent.gameObject);
    }
}
