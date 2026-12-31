using UnityEngine;

public class DeactivateObjectsOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject[] _objectsToDeactivate;

    void IInteractable.Interact()
    {
        foreach (var go in _objectsToDeactivate)
        {
            if (go != null)
            {
                go.SetActive(false);
            }
        }
    }
}
