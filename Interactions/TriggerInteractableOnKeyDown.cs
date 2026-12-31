using UnityEngine;

public class TriggerInteractableOnKeyDown : MonoBehaviour
{
    private IInteractable[] _interactables;
    [SerializeField] private KeyCode _keyCode;

    private void Awake()
    {
        _interactables = GetComponents<IInteractable>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(_keyCode))
        {
            Interact();
        }
    }

    private void Interact()
    {
        foreach (var interactable in _interactables)
        {
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}
