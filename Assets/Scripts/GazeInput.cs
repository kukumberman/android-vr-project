using UnityEngine;
using UnityEngine.EventSystems;

public sealed class GazeInput : BaseInput
{
    public override Vector2 mousePosition =>
        Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));

    public override bool mousePresent => true;

    public override int touchCount => 0;

    protected override void Start()
    {
        GetComponent<StandaloneInputModule>().inputOverride = this;
    }
}
