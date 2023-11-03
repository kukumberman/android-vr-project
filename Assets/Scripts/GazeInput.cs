using UnityEngine;
using UnityEngine.EventSystems;

public sealed class GazeInput : BaseInput
{
    public override Vector2 mousePosition =>
        Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));

    public override bool mousePresent => true;

    public override int touchCount => 0;

    public override bool GetMouseButtonDown(int button)
    {
        return false;
    }

    public override bool GetMouseButton(int button)
    {
        return false;
    }

    public override bool GetMouseButtonUp(int button)
    {
        return false;
    }

    protected override void OnEnable()
    {
        GetComponent<StandaloneInputModule>().inputOverride = this;
    }

    protected override void OnDisable()
    {
        GetComponent<StandaloneInputModule>().inputOverride = null;
    }
}
