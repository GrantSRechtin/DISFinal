using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour 
// Sound handwritten, Patch to account for block capsule colliders done by AI as well as the coroutine interruption
//Lizzie
{
    internal event Action Activated;
    internal event Action Deactivated;
    [SerializeField] private float pressDepth = 0.1f;
    [SerializeField] Transform plateToMove;
    [SerializeField] float requiredWeight =2f;
    [SerializeField] AudioClip plateGrindingClip;
    Vector3 originalPosition;
    Vector3 pressedPosition;
    Coroutine movementCoroutine;
    readonly HashSet<Collider> qualifyingColliders = new();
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
        GravitizableBase gravitizableBase = other.GetComponentInParent<GravitizableBase>();
        if (gravitizableBase == null || gravitizableBase.weight < requiredWeight)
            return;

        if (qualifyingColliders.Add(other))
            UpdatePressedState();
    }

    void OnTriggerExit(Collider other)
    {
        if (qualifyingColliders.Remove(other))
            UpdatePressedState();
    }

    void UpdatePressedState()
    {
        MovePlate(qualifyingColliders.Count > 0);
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
        const float duration = 0.5f;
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
            SoundFXManager.instance.PlayAttached(plateGrindingClip, transform, 1f);
        }
    }
}
        