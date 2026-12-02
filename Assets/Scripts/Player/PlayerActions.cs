using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Turns player intent into commands on IGravitizable objects.
/// Holds only "which objects am I holding"; the objects own everything else.
/// </summary>
public class PlayerActions : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerInputHandler input;
    [SerializeField] Transform head;
    [SerializeField] AudioClip canisterChangeClip;

    PlayerInteract PlayerInteract;
    GravityController gc;

    bool wasLastScrollUp = false;
    bool canInstaSwap = true;
    int scrollCountSinceSwap = 0;

    void Awake()
    {
        if (input == null) input = GetComponent<PlayerInputHandler>();
        PlayerInteract = GetComponent<PlayerInteract>();
    }

    void Start()
    {
        gc = GravityController.Instance;
    }

    void OnEnable()
    {
        input.SelectPressed              += OnSelectPressed;
        input.SelectReleased             += OnSelectReleased;
        input.GravityControlPerformed    += OnGravityControl;
        input.GravityReleasePerformed    += OnGravityRelease;
        input.ChangeCurrentLinkPerformed += OnChangeCurrentLink;
    }

    void OnDisable()
    {
        input.SelectPressed              -= OnSelectPressed;
        input.SelectReleased             -= OnSelectReleased;
        input.GravityControlPerformed    -= OnGravityControl;
        input.GravityReleasePerformed    -= OnGravityRelease;
        input.ChangeCurrentLinkPerformed -= OnChangeCurrentLink;
    }

    // Press: start a new pair
    void OnSelectPressed()
    {
        // Disable multiselect if enabled
        gc.ChangeCurrentLink(gc.currentPlayerLinkNum);

        // Clear current link
        gc.PlayerClearCurrentLink();

        // First selection
        IGravitizable gravitizableA = Utils.RaycastForGravitizable(head, isHolding: PlayerInteract.IsHolding);
        if (gravitizableA == null) { return; }

        gc.PlayerStartCurrentMode(gravitizableA, RaycastPoint());
    }

    // Release: finish the pair, or cancel it
    void OnSelectReleased()
    {
        // Disable multiselect if enabled
        gc.ChangeCurrentLink(gc.currentPlayerLinkNum);
        
        // Get current link
        GravLink currentLink = gc.gravLinks[gc.currentPlayerLinkNum];

        // Do nothing if first object wasn't selected
        if (currentLink.gravitizables.Count == 0) return;

        // Second selection
        IGravitizable gravitizableB = Utils.RaycastForGravitizable(head, isHolding: PlayerInteract.IsHolding);
        if (gravitizableB == null || ReferenceEquals(gravitizableB, currentLink.gravitizables[0]))
        {
            gc.PlayerClearCurrentLink();
            return;
        }

        gc.PlayerEndCurrentMode(gravitizableB, RaycastPoint());
    }

    // Scroll up = Push, scroll down = Pull. Ignored by the object if it isn't linked.
    void OnGravityControl(float direction)
    {
        bool isCurrentScrollUp = direction > 0f;

        // If waited on no pull direction, count ignored
        if (canInstaSwap)
        {
            GravityControlSwitch(direction);
            scrollCountSinceSwap = 0;
            wasLastScrollUp = isCurrentScrollUp;

            canInstaSwap = false;
        }

        // On reverse scroll, stop first, then swap
        if (isCurrentScrollUp == wasLastScrollUp)
        {
            if (scrollCountSinceSwap > 2)
            {
                GravityControlSwitch(direction);
            }

            scrollCountSinceSwap++;
        }
        else
        {
            OnGravityRelease();

            wasLastScrollUp = isCurrentScrollUp;
            scrollCountSinceSwap = 0;

            StartCoroutine(InstaSwapDelay());
        }
    }

    void OnGravityRelease()
    {
        if (gc.multiselect) gc.PlayerSetAllLinkModes(GravityMode.None);
        else gc.PlayerSetCurrentLinkMode(GravityMode.None);
    }

    void OnChangeCurrentLink(int newLinkNum)
    {
        if (newLinkNum > 2) gc.EnableMultiselect();
        else if (!gc.gravLinks[newLinkNum].linkControllable) return;
        else gc.ChangeCurrentLink(newLinkNum);

        if (canisterChangeClip != null && SoundFXManager.instance != null)
        {
            SoundFXManager.instance.Play2D(canisterChangeClip, 0.1f);
        }
    }

    void GravityControlSwitch(float direction)
    {
        if (gc.multiselect) gc.PlayerSetAllLinkModes(direction > 0f ? GravityMode.Push : GravityMode.Pull);
        else gc.PlayerSetCurrentLinkMode(direction > 0f ? GravityMode.Push : GravityMode.Pull);
    }

    IEnumerator InstaSwapDelay()
    {
        yield return new WaitForSeconds(0.1f);
        canInstaSwap = true;
    }


    Vector3 RaycastPoint()
    {
        if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit)) return Vector3.zero;

        Vector3 p = hit.point;
        Vector3 anchorPoint = new(
            Utils.RoundTo0625(p.x),
            Utils.RoundTo0625(p.y),
            Utils.RoundTo0625(p.z)
        );

        return anchorPoint;
    }
}