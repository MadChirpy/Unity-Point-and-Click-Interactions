using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Interactable : MonoBehaviour, IPointerClickHandler, IPointerDownHandler
{
    private enum TriggerType { OnPointerClick, OnPointerDown }
    [SerializeField] private bool _isInteractable = true;
    [SerializeField] private TriggerType _trigger = TriggerType.OnPointerClick;
    [SerializeField] private bool _raycastAlphaPixels = false; // Whether or not the hitbox includes transparent pixels
    private IInteractable[] _interactions;
    private Image _image;

    private void Awake()
    {
        // Get the necessary components
        _interactions = GetComponents<IInteractable>();
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        // Important: All sprites must have Read/Write enabled in their import settings for this to work properly
        if (_image != null && !_raycastAlphaPixels)
        {
            _image.alphaHitTestMinimumThreshold = 0.05f;
        }
    }

    private bool IsInteractable()
    {
        // Extra logic can be implemented here if needed
        return _isInteractable;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerInteraction(eventData, TriggerType.OnPointerClick);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnPointerInteraction(eventData, TriggerType.OnPointerDown);
    }

    private void OnPointerInteraction(PointerEventData eventData, TriggerType triggerType)
    {
        if (_trigger != triggerType || !IsInteractable()) { return; }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Interact();
        }
    }

    private void Interact()
    {
        foreach (var interactable in _interactions)
        {
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}