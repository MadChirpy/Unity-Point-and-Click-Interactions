using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class SwitchSpriteOnClick : MonoBehaviour, IInteractable
{
    [SerializeField] private Image _image;
    [SerializeField] private Sprite _sprite;

    void IInteractable.Interact()
    {
        _image.sprite = _sprite;
    }
}
