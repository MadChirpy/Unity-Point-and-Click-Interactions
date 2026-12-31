using UnityEngine;

public class TriggerInteractableOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject _interactable;
    private IInteractable[] _interactables;

    private void Awake()
    {
        if (_interactable != null)
        {
            _interactables = _interactable.GetComponents<IInteractable>();
        }
    }

    void IInteractable.Interact()
    {
        if (_interactables == null) { return; }

        foreach (var interactable in _interactables)
        {
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}
