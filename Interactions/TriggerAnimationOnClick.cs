using UnityEngine;

public class TriggerAnimationOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private string _trigger;
    [SerializeField] private Animator _animator;

    void IInteractable.Interact()
    {
        _animator.SetTrigger(_trigger);
    }
}
