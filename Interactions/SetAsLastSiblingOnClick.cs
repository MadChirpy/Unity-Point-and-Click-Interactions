using UnityEngine;

public class SetAsLastSiblingOnClick : MonoBehaviour, IInteractable
{
    void IInteractable.Interact()
    {
        transform.SetAsLastSibling();
    }
}
