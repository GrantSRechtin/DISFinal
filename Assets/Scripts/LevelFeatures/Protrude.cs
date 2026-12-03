using System.Collections;
using UnityEngine;

public class Protrude : MonoBehaviour // Mostly handwritten with some AI help with coroutine interruption, based on door logic
{
    [SerializeField] PressurePlate pressurePlate;
    [SerializeField] Vector3 direction = Vector3.up;
    [SerializeField] float amount = 1f;
    [SerializeField] float duration = 1f;
    [SerializeField] AudioClip protrudeSound;

    Vector3 originalPosition;
    Vector3 protrudedPosition;
    Coroutine movementCoroutine;
    void Awake()
    {
        originalPosition = transform.position;
        protrudedPosition = originalPosition + direction.normalized * amount;
    }

    void OnEnable()
    {
        if (pressurePlate != null)
        {
            pressurePlate.Activated += ProtrudeItem;
            pressurePlate.Deactivated += RetractItem;
        }
    }

    void OnDisable()
    {
        if (pressurePlate != null)
        {
            pressurePlate.Activated -= ProtrudeItem;
            pressurePlate.Deactivated -= RetractItem;
        }

        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
            movementCoroutine = null;
        }
    }

    void ProtrudeItem()
    {
        MoveTo(protrudedPosition);

        if (protrudeSound != null)
        {
            SoundFXManager.instance.PlayAttached(protrudeSound, transform);
        }
            
    }

    void RetractItem()
    {
        MoveTo(originalPosition);
         if (protrudeSound != null)
        {
            SoundFXManager.instance.PlayAttached(protrudeSound, transform);
        }
    }

    void MoveTo(Vector3 targetPosition)
    {
        if (movementCoroutine != null)
            StopCoroutine(movementCoroutine);

        movementCoroutine = StartCoroutine(MoveToPosition(targetPosition));
    }

    IEnumerator MoveToPosition(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float moveDuration = Mathf.Max(duration, 0.01f);
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsed / moveDuration);
            yield return null;
        }

        transform.position = targetPosition;
        movementCoroutine = null;
    }
}
