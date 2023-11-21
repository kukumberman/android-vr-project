using UnityEngine;

public sealed class WaterTrailCamera : MonoBehaviour
{
    public const string kParamOrthographicSize = "_CameraOrthographicSize";
    public const string kParamWorldPosition = "_CameraWorldPosition";
    public const string kParamRenderTexture = "_RenderTex";

    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private Material _material;

    [SerializeField]
    private float _heightOffset;

    public void SetPosition(Vector3 position)
    {
        _camera.transform.position = position + Vector3.up * _heightOffset;
    }

    public void SetOrtographicSize(float size)
    {
        _camera.orthographicSize = size;
        _material.SetFloat(kParamOrthographicSize, _camera.orthographicSize);
    }

    public void Render(RenderTexture texture)
    {
        _camera.forceIntoRenderTexture = true;
        _camera.targetTexture = texture;
        _camera.Render();
    }

    [ContextMenu(nameof(SetMaterialProps))]
    private void SetMaterialProps()
    {
        _material.SetFloat(kParamOrthographicSize, _camera.orthographicSize);
        _material.SetVector(kParamWorldPosition, _camera.transform.position);
    }
}
