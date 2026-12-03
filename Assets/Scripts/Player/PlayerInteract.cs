using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Turns player intent into commands on IGravitizable objects.
/// Holds only "which objects am I holding"; the objects own everything else.
/// </summary>
public class PlayerInteract : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerInputHandler input;
    [SerializeField] Transform head;
    [SerializeField] Transform holdPosition;

    [Header("Settings")]
    [SerializeField] float pickupRange = 4f;
    [SerializeField] float pickupForce = 150f;

    internal bool IsHolding => heldObject != null;
    internal IGravitizable HeldGravitizable => heldScript as IGravitizable;

    GameObject heldObject;
    Rigidbody heldRigidbody;
    IHoldable heldScript;
    float heldMass;

    float prevLinearDamping;
    Quaternion prevRotation;

    void Awake()
    {
        if (input == null) input = GetComponent<PlayerInputHandler>();
    }

    void OnEnable()
    {
        input.InteractPressed  += OnInteractPressed;
        input.InteractReleased += OnInteractReleased;
    }

    void OnDisable()
    {
        input.InteractPressed  -= OnInteractPressed;
        input.InteractReleased -= OnInteractReleased;
    }

    void FixedUpdate()
    {
        if (!heldObject || heldObject.GetComponentInParent<IInteractible>() != null) return;
        MoveObject();
    }

    void OnInteractPressed()
    {
        if (heldObject != null)
        {
            heldObject.GetComponentInParent<IInteractible>().StartInteract();
            heldObject = null;
            return;
        }

        heldObject = RaycastForInteractibleGameObject();

        if (heldObject != null)
        {
            heldObject.GetComponentInParent<IInteractible>().StartInteract();
            return;
        }

        heldObject = RaycastForHoldableGameObject();

        if (!heldObject) return;

        if (heldObject.GetComponentInParent<IInteractible>() != null)
        {
            IInteractible interactible = heldObject.GetComponentInParent<IInteractible>();
            interactible.StartInteract();
            return;
        }

        heldRigidbody = heldObject.GetComponent<Rigidbody>();
        if (heldRigidbody == null)
        {
            heldObject = null;
            return;
        }

        heldObject = heldRigidbody.gameObject;
        prevRotation = heldObject.transform.rotation;
        heldRigidbody.useGravity = false;

        prevLinearDamping = heldRigidbody.linearDamping;
        heldMass = heldRigidbody.mass;

        heldRigidbody.mass = 0.00001f;
        heldRigidbody.linearDamping = 10;
        heldRigidbody.transform.parent = holdPosition;

        heldScript = heldObject.GetComponentInParent<IHoldable>();
        heldScript.IsHeld = true;
    }

    void OnInteractReleased()
    {
        if (!heldObject) return;

        IInteractible interactible = heldObject.GetComponentInParent<IInteractible>();
        if (interactible != null)
        {
            if (!interactible.EndInteract()) heldObject = null;
            return;
        }

        if (heldRigidbody == null)
        {
            if (heldScript != null) heldScript.IsHeld = false;
            heldObject.transform.parent = null;
            heldObject = null;
            heldScript = null;
            return;
        }

        heldRigidbody.useGravity = true;
        heldRigidbody.mass = heldMass;
        heldRigidbody.linearDamping = prevLinearDamping;
        heldRigidbody.transform.parent = holdPosition;
        
        StopObject();

        heldRigidbody = null;

        heldScript.IsHeld = false;
        heldScript = null;

        heldObject.transform.parent = null;
        heldObject = null;
    }

    internal void ReleaseInteractible(IInteractible interactible)
    {
        if (heldObject != null && ReferenceEquals(heldObject.GetComponentInParent<IInteractible>(), interactible))
        {
            heldObject = null;
        }
    }

    void MoveObject()
    {
        heldObject.transform.rotation = prevRotation;
        if (Vector3.Distance(heldObject.transform.position, holdPosition.position) > 0.1f)
        {
            Vector3 moveDirection = holdPosition.position - heldObject.transform.position;
            heldRigidbody.AddForce(moveDirection * pickupForce, ForceMode.Acceleration);
        }
    }

    void StopObject()
    {
        Rigidbody playerRb = holdPosition.GetComponentInParent<Rigidbody>();
        heldRigidbody.linearVelocity = playerRb.GetPointVelocity(heldRigidbody.worldCenterOfMass);
    }

    GameObject RaycastForHoldableGameObject()
    {
        if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit, pickupRange)) return null;
        IHoldable holdable = hit.collider.GetComponentInParent<IHoldable>();
        if (holdable == null || holdable is Component component && component.CompareTag("Environment")) return null;

        Rigidbody rigidbody = hit.rigidbody;
        if (rigidbody == null) return null;

        return rigidbody.gameObject;
    }

    GameObject RaycastForInteractibleGameObject()
    {
        if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit, 2f)) return null;
        if (hit.collider.GetComponentInParent<IInteractible>() == null) return null;
        return hit.collider.gameObject;
    }
}