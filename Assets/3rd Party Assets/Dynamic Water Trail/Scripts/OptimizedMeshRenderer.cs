using System;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public sealed class OptimizedMeshRenderer
{
    public bool DrawInstanced;

    public Mesh Mesh;
    public Material Material;

    public int Layer = 0;
    public bool ReceiveShadows = false;
    public ShadowCastingMode CastShadows = ShadowCastingMode.Off;
    public LightProbeUsage LightProbeUsage = LightProbeUsage.Off;
    public Camera Camera = null;
    public int SubmeshIndex = 0;
    public MaterialPropertyBlock MaterialPropertyBlock = null;
    public LightProbeProxyVolume LightProbeProxyVolume = null;

    private readonly Matrix4x4[] _matrixArray = new Matrix4x4[1];

    public void DrawMeshAt(Vector3 position)
    {
        _matrixArray[0] = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);

        if (DrawInstanced)
        {
            Graphics.DrawMeshInstanced(
                Mesh,
                SubmeshIndex,
                Material,
                _matrixArray,
                1,
                MaterialPropertyBlock,
                CastShadows,
                ReceiveShadows,
                Layer,
                Camera,
                LightProbeUsage,
                LightProbeProxyVolume
            );
        }
        else
        {
            Graphics.DrawMesh(
                Mesh,
                _matrixArray[0],
                Material,
                Layer,
                Camera,
                SubmeshIndex,
                MaterialPropertyBlock,
                CastShadows,
                ReceiveShadows,
                null,
                LightProbeUsage,
                LightProbeProxyVolume
            );
        }
    }
}
