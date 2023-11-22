using UnityEngine;

public class LimitFrameRate : MonoBehaviour
{
    [SerializeField]
    private int _frameRate;

    private void Start()
    {
        Application.targetFrameRate = _frameRate;
    }
}
