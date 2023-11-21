using System.Collections.Generic;
using UnityEngine;

public sealed class OceanRenderer : MonoBehaviour
{
    [SerializeField]
    private bool _displayGizmo;

    [SerializeField]
    private bool _recalculateInUpdate;

    [SerializeField]
    private bool _useDynamicMesh;

    [SerializeField]
    private GridPlacement _grid;

    [SerializeField]
    private PlaneMeshGenerator _meshGenerator;

    [SerializeField]
    private OptimizedMeshRenderer _renderer = new OptimizedMeshRenderer();

    [Header("Water Trail")]
    [SerializeField]
    private WaterTrailCamera _camera;

    [SerializeField]
    private int _renderTextureResolution = 512;

    [SerializeField]
    private List<RenderTexture> _renderTextures = new List<RenderTexture>();

    private List<Vector3> _positions;

    private void Start()
    {
        if (_useDynamicMesh)
        {
            _renderer.Mesh = _meshGenerator.Generate();
        }

        var capacity = _grid.GridSize.x * _grid.GridSize.y;
        _positions = new(capacity);
        RecalculatePositions();

        _renderer.MaterialPropertyBlock = new MaterialPropertyBlock();

        for (int i = 0; i < _positions.Count; i++)
        {
            _renderTextures.Add(
                RenderTexture.GetTemporary(_renderTextureResolution, _renderTextureResolution)
            );
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _renderTextures.Count; i++)
        {
            RenderTexture.ReleaseTemporary(_renderTextures[i]);
        }
    }

    private void Update()
    {
        if (_recalculateInUpdate)
        {
            if (_useDynamicMesh)
            {
                _renderer.Mesh = _meshGenerator.Generate();
            }

            RecalculatePositions();
        }

        if (_camera != null)
        {
            RenderMeshesWithWaterTrail();
        }
        else
        {
            RenderMeshes();
        }
    }

    private void OnDrawGizmos()
    {
        if (!_displayGizmo)
        {
            return;
        }

        var size = new Vector3(_grid.ChunkSize, 0, _grid.ChunkSize);
        var origin = transform.position;

        Gizmos.color = Color.green;

        for (int y = 0; y < _grid.GridSize.y; y++)
        {
            for (int x = 0; x < _grid.GridSize.x; x++)
            {
                var pos = GetPosition(x, y);
                Gizmos.DrawWireCube(pos + origin, size);
            }
        }
    }

    private Vector3 GetPosition(int x, int y)
    {
        var pos2d = _grid.GetPosition(x, y);
        var pos = new Vector3(pos2d.x, 0, pos2d.y);
        return pos;
    }

    private void RecalculatePositions()
    {
        _positions.Clear();

        for (int y = 0; y < _grid.GridSize.y; y++)
        {
            for (int x = 0; x < _grid.GridSize.x; x++)
            {
                var pos = GetPosition(x, y);
                _positions.Add(pos);
            }
        }
    }

    private void RenderMeshes()
    {
        var origin = transform.position;

        for (int i = 0, length = _positions.Count; i < length; i++)
        {
            var targetPosition = _positions[i] + origin;
            _renderer.DrawMeshAt(targetPosition);
        }
    }

    private void RenderMeshesWithWaterTrail()
    {
        _camera.SetOrtographicSize(_grid.ChunkSize * 0.5f);

        var origin = transform.position;

        for (int i = 0, length = _positions.Count; i < length; i++)
        {
            var renderTexture = _renderTextures[i];

            var targetPosition = _positions[i] + origin;

            _renderer.MaterialPropertyBlock.SetColor(
                "_TestColor",
                Color.HSVToRGB((float)i / length, 1, 1)
            );
            _renderer.MaterialPropertyBlock.SetTexture(
                WaterTrailCamera.kParamRenderTexture,
                renderTexture
            );
            _renderer.MaterialPropertyBlock.SetVector(
                WaterTrailCamera.kParamWorldPosition,
                targetPosition
            );

            _camera.SetPosition(targetPosition);
            _camera.Render(renderTexture);

            _renderer.DrawMeshAt(targetPosition);
        }
    }
}
