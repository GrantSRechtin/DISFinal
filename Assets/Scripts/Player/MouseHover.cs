using System;
using System.Collections;
using UnityEngine;

public class MouseHover : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private GameObject crosshair;

    private GameObject hand;
    private GameObject handBack;

    private PlayerInteract PlayerInteract;

    readonly float linkHoverDistance = 20f;
    readonly float holdHoverDistance = 4f;
    readonly float interactHoverDistance = 2f;
    IGravitizable hoveredGravitizable;
    OutlineHighlight hoveredOutline;
    bool holdHighlighting = false;
    bool interactHighlighting = false;

    private void Awake()
    {
        if (crosshair == null)
        {
            Crosshair crosshairComponent = FindFirstObjectByType<Crosshair>();
            if (crosshairComponent != null) crosshair = crosshairComponent.gameObject;
        }

        hand = Utils.FindChild(crosshair.transform, "Grab");
        handBack = Utils.FindChild(crosshair.transform, "GrabBack");

        PlayerInteract = GetComponentInParent<PlayerInteract>();
    }

    private void Start()
    {
        if (hand != null) hand.SetActive(false);
        if (handBack != null) handBack.SetActive(false);
    }

    private void Update()
    {
        if (!interactHighlighting)
        {
            IInteractible interactible = Utils.RaycastForInteractible(transform, isHolding: PlayerInteract.IsHolding, maxDistance: interactHoverDistance);
            if (interactible != null)
            {
                interactible.SetFrame(Color.white, true); // start highlight
                interactHighlighting = true;
                StartCoroutine(InteractibleUnhighlight(interactible));
            }
        }

        if (!holdHighlighting && hand != null && handBack != null)
        {
            // Hold Highlight
            IHoldable holdable = Utils.RaycastForHoldable(transform, maxDistance: holdHoverDistance);
            if (holdable != null)
            {
                // Show Crosshair thing
                hand.SetActive(true);
                handBack.SetActive(true);
                holdHighlighting = true;
                StartCoroutine(HoldableUnhighlight(holdable));
            }
        }
        // Link Highlight
        GravityController gc = GravityController.Instance;
        float hoverDistance = (gc.gravLinks[gc.currentPlayerLinkNum].gravitizables.Count == 1) ? Mathf.Infinity : linkHoverDistance;
        hoverDistance = HasLinks() ? linkHoverDistance : 0.1f;

        IGravitizable gravitizable = Utils.RaycastForGravitizable(transform, isHolding: PlayerInteract.IsHolding, maxDistance: hoverDistance);
        IGravitizable heldGravitizable = PlayerInteract.HeldGravitizable;
        if (heldGravitizable != null && !heldGravitizable.IsSelected)
        {
            gravitizable = heldGravitizable;
        }
        else if (gravitizable != null && (gravitizable.IsSelected || !(gc.gravLinks[gc.currentPlayerLinkNum].Length() < gc.maxLinkDistance)))
        {
            gravitizable = null;
        }

        if (!ReferenceEquals(hoveredGravitizable, gravitizable))
        {
            if (hoveredGravitizable != null && !hoveredGravitizable.IsSelected)
            {
                // unselect
                hoveredGravitizable.SetFrame(Color.white, false);
            }

            hoveredGravitizable = gravitizable;
        }

        if (hoveredGravitizable != null)
            hoveredGravitizable.SetFrame(Color.white, true);

        // AI Assisted From Here, conceptually understood, patch to switch to shader after quirkiness

        OutlineHighlight outlineHighlight = Utils.RaycastForOutlineHighlight(
            transform,
            isHolding: PlayerInteract.IsHolding,
            maxDistance: interactHoverDistance);
        if (outlineHighlight != null && outlineHighlight.GetComponentInParent<IGravitizable>() != null)
            outlineHighlight = null;

        if (!ReferenceEquals(hoveredOutline, outlineHighlight))
        {
            if (hoveredOutline != null)
                hoveredOutline.SetHighlighted(false);

            hoveredOutline = outlineHighlight;
        }

        if (hoveredOutline != null)
            hoveredOutline.SetHighlighted(true);
    }

    bool HasLinks()
    {
        GravLink[] links = GravityController.Instance.gravLinks;
        foreach (GravLink link in links)
        {
            if (link.linkControllable) return true;
        }
        return false;
    }

    IEnumerator InteractibleUnhighlight(IInteractible interactible)
    {
        while (ReferenceEquals(interactible, Utils.RaycastForInteractible(
            transform,
            isHolding: PlayerInteract.IsHolding,
            maxDistance: interactHoverDistance)))
        {
            yield return new WaitForEndOfFrame();
        }

        interactible.SetFrame(Color.white, false);
        interactHighlighting = false;
    }

    IEnumerator HoldableUnhighlight(IHoldable holdable)
    {
        while (PlayerInteract.IsHolding || ReferenceEquals(holdable, Utils.RaycastForHoldable(transform, isHolding: PlayerInteract.IsHolding, maxDistance: holdHoverDistance)))
        {
            yield return new WaitForEndOfFrame();
        }
        hand.SetActive(false);
        handBack.SetActive(false);
        holdHighlighting = false;
    }

}