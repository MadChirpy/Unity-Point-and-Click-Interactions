using UnityEngine;
using UnityEngine.UI;

public class ChangeColorOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private Color _targetColor;
    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    void IInteractable.Interact()
    {
        if (_image == null) { return; }

        _image.color = _targetColor;
    }
}
