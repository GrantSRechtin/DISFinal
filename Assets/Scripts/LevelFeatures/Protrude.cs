using System.Collections;
using UnityEngine;

public class Protrude : MonoBehaviour // Riley
{
    [SerializeField] PressurePlate pressurePlate;
    [SerializeField] Vector3 direction = Vector3.up;
    [SerializeField] float amount = 1f;
    [SerializeField] float duration = 1f;

    Vector3 originalPosition;
    Vector3 protrudedPosition;
    Coroutine movementCoroutine;
    void Awake()
    {
        if (pressurePlate == null)
        {
            Debug.LogError("Assign a pressure plate.", this);
        }

        if (direction.sqrMagnitude == 0f)
        {
            Debug.LogError("Protrusion direction must not be zero.", this);
        }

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
    }

    void RetractItem()
    {
        MoveTo(originalPosition);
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
