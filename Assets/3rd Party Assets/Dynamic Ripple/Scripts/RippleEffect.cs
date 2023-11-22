using UnityEngine;

public sealed class RippleEffect : MonoBehaviour
{
    [SerializeField]
    private int _textureSize = 512;

    [SerializeField]
    private RenderTexture _cameraRT;

    [SerializeField]
    private Shader _shaderAdd;

    [SerializeField]
    private Material _materialRipple;

    private Material _materialAdd;

    private RenderTexture _currRT,
        _prevRT,
        _tempRT;

    private void Start()
    {
        //Creating render textures and materials
        _currRT = CreateRT();
        _prevRT = CreateRT();
        _tempRT = CreateRT();

        _materialAdd = new Material(_shaderAdd);

        //Change the texture in the material of this object to the render texture calculated by the ripple shader.
        GetComponent<Renderer>().material.SetTexture("_RippleTex", _currRT);
    }

    private void OnDestroy()
    {
        Destroy(_currRT);
        Destroy(_prevRT);
        Destroy(_tempRT);
        Destroy(_materialAdd);
    }

    private void Update()
    {
        //Copy the result of blending the render textures to TempRT.
        _materialAdd.SetTexture("_ObjectsRT", _cameraRT);
        _materialAdd.SetTexture("_CurrentRT", _currRT);
        Graphics.Blit(null, _tempRT, _materialAdd);

        Swap(ref _tempRT, ref _currRT);

        //Calculate the ripple animation using ripple shader.
        _materialRipple.SetTexture("_PrevRT", _prevRT);
        _materialRipple.SetTexture("_CurrentRT", _currRT);
        Graphics.Blit(null, _tempRT, _materialRipple);
        Graphics.Blit(_tempRT, _prevRT);

        //Swap PrevRT and CurrentRT to calculate the result for the next frame.
        Swap(ref _prevRT, ref _currRT);
    }

    private void Swap(ref RenderTexture a, ref RenderTexture b)
    {
        var temp = a;
        a = b;
        b = temp;
    }

    private RenderTexture CreateRT()
    {
        return new RenderTexture(_textureSize, _textureSize, 0, RenderTextureFormat.RFloat);
    }
}
