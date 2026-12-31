using UnityEngine;

public class ToggleObjectsOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject[] _objectsToToggle;

    void IInteractable.Interact()
    {
        for (int i = 0; i < _objectsToToggle.Length; i++)
        {
            GameObject go = _objectsToToggle[i];
            if (go != null)
            {
                go.SetActive(!go.activeSelf);
            }
        }
    }
}
