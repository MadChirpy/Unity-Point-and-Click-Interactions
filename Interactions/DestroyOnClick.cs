using UnityEngine;

public class DestroyOnClick : MonoBehaviour, IInteractable
{
    void IInteractable.Interact()
    {
        Destroy(gameObject);
    }
}
