using System;
using System.Collections;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public event Action Activated;
    public event Action Deactivated;
    public float pressDepth = 0.1f;
    [SerializeField] Transform plateToMove;
    [SerializeField] float requiredWeight =2f;
    [SerializeField] AudioClip plateGrindingClip;
    Vector3 originalPosition;
    Vector3 pressedPosition;
    Coroutine movementCoroutine;
    bool shouldBePressed;
    bool isActivated;


    void Start()
    {
        if (plateToMove == null) plateToMove = transform;
        originalPosition = plateToMove.position;
        pressedPosition = originalPosition - new Vector3(0, pressDepth, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        // Added check since other objects that weren't gravitizable (player) would cause error
        GravitizableBase gravitizableBase = other.GetComponentInParent<GravitizableBase>();
        if (gravitizableBase != null && gravitizableBase.weight >= requiredWeight)
        {
            MovePlate(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        GravitizableBase gravitizableBase = other.GetComponentInParent<GravitizableBase>();
        if (gravitizableBase != null && gravitizableBase.weight >= requiredWeight)
        {
            MovePlate(false);
        }
    }

    void MovePlate(bool pressed)
    {
        if (shouldBePressed == pressed)
        {
            return;
        }

        shouldBePressed = pressed;
        if (!pressed && isActivated)
        {
            isActivated = false;
            Deactivated?.Invoke();
        }

        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }

        Vector3 targetPosition = pressed ? pressedPosition : originalPosition;
        if (plateToMove.position == targetPosition)
        {
            CompleteMovement(pressed);
            return;
        }

        PlayPressurePlateSound();
        movementCoroutine = StartCoroutine(MovePlateTo(targetPosition, pressed));
    }

    IEnumerator MovePlateTo(Vector3 targetPosition, bool pressed)
    {
        Vector3 startPosition = plateToMove.position;
        const float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            plateToMove.position = Vector3.Lerp(startPosition, targetPosition, elapsed / duration);
            yield return null;
        }

        plateToMove.position = targetPosition;
        movementCoroutine = null;
        CompleteMovement(pressed);
    }

    void CompleteMovement(bool pressed)
    {
        if (pressed && !isActivated)
        {
            isActivated = true;
            Activated?.Invoke();
        }
    }

    void PlayPressurePlateSound()
    {
        if (plateGrindingClip != null && SoundFXManager.instance != null)
        {
            SoundFXManager.instance.PlayAttached(plateGrindingClip, transform);
        }
    }
}
        