using UnityEngine;
using UnityEngine.Events;

public class PublishUnityEventOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private UnityEvent _event;

    void IInteractable.Interact()
    {
        _event?.Invoke();
    }
}
