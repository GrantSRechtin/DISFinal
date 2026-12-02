using UnityEngine;

// De AI / Simplify a bit

public class UnlockDisplay : RewindableBase, IInteractible
{
    [SerializeField] bool[] slot1Unlocks = new bool[2];
    [SerializeField] bool[] slot2Unlocks = new bool[2];
    [SerializeField] bool[] slot3Unlocks = new bool[2];
    [SerializeField] GameObject displayedObject;
    [SerializeField] GameObject frame;

    Renderer[] frameRenderers = System.Array.Empty<Renderer>();

    bool interacting;

    void Awake()
    {
        if (frame == null) frame = FindFrame();
        if (frame != null) frameRenderers = frame.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in frameRenderers) r.enabled = false;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }

    void Update()
    {
        // Enable frame constantly while interacting
        if (!interacting) return;

        foreach (Renderer renderer in frameRenderers)
        {
            renderer.enabled = true;
        }
    }

    public void StartInteract()
    {
        if (interacting) return;
        interacting = true;

        UnlockSlot(0, slot1Unlocks);
        UnlockSlot(1, slot2Unlocks);
        UnlockSlot(2, slot3Unlocks);

        // Remove object from display
        displayedObject.SetActive(false);
    }

    public bool EndInteract()
    {
        interacting = false;

        // Disable frame once
        foreach (Renderer renderer in frameRenderers)
        {
            renderer.enabled = true;
        }

        return false;
    }

    void UnlockSlot(int linkNum, bool[] unlocks)
    {
        GravityController gc = GravityController.Instance;
        gc.SetLinkCapabilities(linkNum, unlocks[0], unlocks[1]);
    }

    public override void OnStoreTimestep() {}

    public override void OnRewindTimestep(int steps) {}

    public void SetFrame(Color color, bool visible)
    {
        foreach (Renderer r in frameRenderers)
        {
            r.material.color = color;
            r.material.SetColor("_EmissionColor", color * 1.5f);
            r.enabled = visible;
        }
    }

    GameObject FindFrame()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child != transform && child.CompareTag("Frame"))
                return child.gameObject;
        }
        return null;
    }
}
