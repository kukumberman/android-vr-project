using UnityEngine;

public sealed class PhysicsMovementBehaviour : MonoBehaviour
{
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private LayerMask _groundLayerMask;

    [SerializeField]
    private float _groundRayDistance;

    [SerializeField]
    private float _speed;

    [SerializeField]
    private float _gravity;

    private Vector3 _normal;
    private Vector3 _projectedOnSurface;
    private Vector3 _velocity;

    private bool _isGrounded;

    private void OnDrawGizmos()
    {
        if (_characterController != null)
        {
            var origin = _characterController.transform.position;

            Debug.DrawLine(origin, origin + _normal, Color.white);
            Debug.DrawLine(origin, origin + _projectedOnSurface, Color.blue);
            Debug.DrawLine(origin, origin + Vector3.down * _groundRayDistance, Color.red);
        }
    }

    public void Move(Vector3 direction)
    {
        var ray = new Ray(_characterController.transform.position, Vector3.down);

        _normal = Vector3.up;

        if (Physics.Raycast(ray, out var hit, _groundRayDistance, _groundLayerMask))
        {
            _normal = hit.normal;
        }

        _projectedOnSurface = Vector3.ProjectOnPlane(direction, _normal);

        _velocity = _projectedOnSurface * _speed * Time.deltaTime;

        // Dima: weird result
        _isGrounded = _characterController.isGrounded;

        if (_isGrounded)
        {
            _velocity.y = 0;
        }
        else
        {
            _velocity.y -= _gravity * Time.deltaTime;
        }

        _characterController.Move(_velocity);
    }

    public void SetColliderHeight(float height)
    {
        _characterController.height = height;
        _characterController.center = height * 0.5f * Vector3.up;
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
    }
}
