using System.Collections;
using UnityEngine;

public class DoorOpen : MonoBehaviour // Riley
{
    [SerializeField] bool isEntrance;
    [SerializeField] private PressurePlate activationObject;
    [SerializeField] private VoiceoverTrigger activationVoiceoverTrigger;
    [SerializeField] private GameObject barrierAndTrigger;
    [SerializeField] private AudioClip stoneGrindingClip;

    private const float OpenOffset = 4.7f;
    private Vector3 closedPosition;
    private Coroutine movementCoroutine;
    private Collider barrierCollider;

    void Awake()
    {
        if (barrierAndTrigger != null)
        {
            barrierCollider = barrierAndTrigger.GetComponent<Collider>();
        }

        if (!isEntrance)
        {
            if (barrierCollider == null)
            {
                Debug.LogError("Exit doors require a barrier with a Collider.", this);
            }
            else
            {
                barrierCollider.isTrigger = false;
            }
        }
    }

    void Start()
    {
        closedPosition = transform.position;

        if (isEntrance)
        {
            transform.position = closedPosition + Vector3.up * OpenOffset;
            MoveDoorTo(closedPosition, false);
            return;
        }

        bool hasActivationObject = activationObject != null;
        bool hasVoiceoverTrigger = activationVoiceoverTrigger != null;
        if (hasActivationObject == hasVoiceoverTrigger)
        {
            Debug.LogError("Assign exactly one door activation source.", this);
            return;
        }

        if (hasActivationObject)
        {
            activationObject.Activated += OpenDoor;
            activationObject.Deactivated += CloseDoor;
        }
        else
        {
            activationVoiceoverTrigger.Activated += OpenDoor;
        }
    }

    void OnDestroy()
    {
        if (activationObject != null)
        {
            activationObject.Activated -= OpenDoor;
            activationObject.Deactivated -= CloseDoor;
        }

        if (activationVoiceoverTrigger != null)
        {
            activationVoiceoverTrigger.Activated -= OpenDoor;
        }
    }

    void OpenDoor()
    {
        MoveDoorTo(closedPosition + Vector3.up * OpenOffset, true);
    }

    void CloseDoor()
    {
        MoveDoorTo(closedPosition, false);
    }

    void PlayDoorSound()
    {
        if (stoneGrindingClip != null && SoundFXManager.instance != null)
        {
            SoundFXManager.instance.PlayAttached(stoneGrindingClip, transform);
        }
    }

    void MoveDoorTo(Vector3 targetPosition, bool endOpen)
    {
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }

        SetBarrierTrigger(false);
        movementCoroutine = StartCoroutine(MoveToPosition(targetPosition, endOpen));
    }

    IEnumerator MoveToPosition(Vector3 targetPosition, bool endOpen)
    {
        Vector3 startPosition = transform.position;
        if (startPosition != targetPosition)
        {
            PlayDoorSound();
        }

        const float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsed / duration);
            yield return null;
        }

        transform.position = targetPosition;
        movementCoroutine = null;
        SetBarrierTrigger(endOpen);
    }

    void SetBarrierTrigger(bool isTrigger)
    {
        if (!isEntrance && barrierCollider != null)
        {
            barrierCollider.isTrigger = isTrigger;
        }
    }

}
