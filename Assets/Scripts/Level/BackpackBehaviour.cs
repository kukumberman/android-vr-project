using UnityEngine;

public sealed class BackpackBehaviour : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    public void Open()
    {
        _animator.SetTrigger("Open Trigger");
    }

    public void Close()
    {
        _animator.SetTrigger("Close Trigger");
    }

    public void OpenImmediately()
    {
        _animator.Play("Armature_Bagpack|Bagpack_Open");
    }

    public void CloseImmediately()
    {
        _animator.Play("Armature_Bagpack|Bagpack_Closed");
    }
}
