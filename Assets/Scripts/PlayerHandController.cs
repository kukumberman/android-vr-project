using UnityEngine;

public sealed class PlayerHandController : MonoBehaviour
{
    [SerializeField]
    private Transform _origin;

    [SerializeField]
    private Transform _followTarget;

    [SerializeField]
    [Range(0, 1)]
    private float _smoothFactor01;

    private void Update()
    {
        var t = _smoothFactor01 * 50 * Time.deltaTime;
        var currentAngles = _origin.eulerAngles;
        var targetAngles = _followTarget.eulerAngles;
        currentAngles.x = Mathf.LerpAngle(currentAngles.x, targetAngles.x, t);
        currentAngles.y = Mathf.LerpAngle(currentAngles.y, targetAngles.y, t);
        _origin.eulerAngles = currentAngles;
    }
}
