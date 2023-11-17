using UnityEngine;
using UnityEngine.UI;

public sealed class RadialMenuItemView : MonoBehaviour
{
    [SerializeField]
    private Image _img;

    public void Select()
    {
        _img.color = Color.green;
    }

    public void Deselect()
    {
        _img.color = Color.white;
    }
}
