using System;
using UnityEngine;

public class VoiceoverTrigger : MonoBehaviour //Handwritten except for logic to wait for audio completion
{
    internal event Action Activated;
    [SerializeField] private AudioClip voiceoverClip;
    [SerializeField] private bool doorOpener;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInputHandler>() == null)
        {
            return;
        }

        Action onComplete = doorOpener ? new Action(OnVoiceoverComplete) : null;
        SoundFXManager.instance.QueueVoiceover2D(voiceoverClip, onComplete);
        gameObject.SetActive(false);
    }

    private void OnVoiceoverComplete()
    {
        if (this != null)
        {
            Activated?.Invoke();
        }
    }
}
