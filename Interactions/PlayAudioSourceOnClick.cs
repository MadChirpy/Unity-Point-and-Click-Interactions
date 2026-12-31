using UnityEngine;

public class PlayAudioSourceOnClick : MonoBehaviour, IInteractable
{
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    void IInteractable.Interact()
    {
        _audioSource.Play();
    }
}
