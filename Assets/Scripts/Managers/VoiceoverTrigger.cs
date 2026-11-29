using UnityEngine;

public class VoiceoverTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip voiceoverClip;
    [SerializeField] private bool doorOpener;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInputHandler>() == null)
        {
            return;
        }

        SoundFXManager.instance.QueueVoiceover2D(voiceoverClip);
        gameObject.SetActive(false);
    }
}
