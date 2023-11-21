using System;
using UnityEngine;

[Serializable]
public sealed class GridPlacement
{
    public Vector2Int GridSize = Vector2Int.one;
    public Vector2 Pivot = new Vector2(0.5f, 0.5f);
    public float ChunkSize = 3;
    public float Spacing = 0;

    public Vector3 GetPosition(int x, int y)
    {
        Vector2 pos = new Vector2(x, y);
        pos -= Vector2.Scale(GridSize, Pivot);
        pos += Vector2.one * 0.5f;

        var halfSpacing = Spacing * 0.5f;

        Vector2 spacingOffset = new Vector2(x, y) * Spacing;
        spacingOffset -= Vector2.Scale(GridSize, Pivot) * Spacing;
        spacingOffset += Vector2.one * halfSpacing;
        spacingOffset += new Vector2(
            Mathf.Lerp(-halfSpacing, halfSpacing, Pivot.x),
            Mathf.Lerp(-halfSpacing, halfSpacing, Pivot.y)
        );

        pos *= ChunkSize;
        pos += spacingOffset;
        return pos;
    }

    public Vector2 GetPositionWithoutPivot(int x, int y)
    {
        Vector2 xy = new Vector2(x, y);
        Vector2 centerOffset = Vector2.one * 0.5f;
        Vector2 gridOffset = new Vector2(-GridSize.x * 0.5f, -GridSize.y * 0.5f);
        Vector2 pos = gridOffset + xy + centerOffset;
        Vector2 position = pos * ChunkSize + pos * Spacing;
        return position;
    }
}
