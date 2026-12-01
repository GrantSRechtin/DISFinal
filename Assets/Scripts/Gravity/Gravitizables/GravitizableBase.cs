using System.Collections.Generic;
using UnityEngine;

public class GravitizableBase : RewindableBase, IGravitizable, IRewindable
{
    [Header("Selection Frame")]
    [SerializeField] GameObject frame;
    public float weight = 1f;
    Renderer[] frameRenderers = System.Array.Empty<Renderer>();
    GravityController gravityController;

    public HashSet<int> LinkNums { get; private set; } = new();
    public Dictionary<int, IGravitizable> Partners { get; private set; } = new();
    public Dictionary<int, GravityMode> Modes { get; private set; } = new();
    public Dictionary<int, Vector3> Anchors { get; private set; }= new();

    public Vector3 Position => transform.position;
    public bool IsSelected { get; private set; } = false;

    protected virtual void Awake()
    {
        if (frame == null) frame = FindFrame();
        if (frame != null) frameRenderers = frame.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in frameRenderers) r.enabled = false;

        Anchors[0] = transform.position;
        Anchors[1] = transform.position;
        Anchors[2] = transform.position;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        gravityController = GravityController.Instance;
        gravityController.GravLinksChanged += OnGravLinksChanged;
    }

    protected override void OnDisable()
    {   
        base.OnDisable();
        if (gravityController != null)
        {
            DisconnectAll();
            CheckDeselect();

            gravityController.GravLinksChanged -= OnGravLinksChanged;
            gravityController = null;
        }
    }

    // ---------------- Selection ----------------

    public void Select(SelectionStyle style)
    {
        IsSelected = true;
        SetFrame(style.color, style.frameScale, true);
    }

    public void CheckDeselect()
    {
        GravityController instance = GravityController.Instance;

        if (LinkNums.Count > 0) return;
        foreach (GravLink link in instance.gravLinks)
        {
            if (link.gravitizables.Contains(this)) return;
        }
        
        IsSelected = false;
        SetFrame(Color.white, false);
    }

    void OnGravLinksChanged()
    {
        GravLink[] links = GravityController.Instance.gravLinks;

        // update links, modes, anchors, & partners
        foreach (int linkNum in new List<int>(LinkNums))
        {
            GravityController instance = GravityController.Instance;
            GravLink link = links[linkNum];
            if (!link.Active() || !link.Contains(this)) 
            {
                Disconnect(linkNum);
                continue;
            }

            Partners[linkNum] = link.GetPartner(this);
            Modes[linkNum] = instance.gravLinks[linkNum].mode;
        }

        CheckDeselect();
        UpdateFrameColor();
    }

    // ---------------- Link ----------------

    public void Connect(IGravitizable partner, int linkNum)
    {
        // Make sure not already partner (a1,b1 && a1,b1) or self
        if (Partners.ContainsValue(partner) || ReferenceEquals(partner, this)) return; // May need to loop + reference equals if contain doesn't work

        // Disconnect if something already in slot
        if (LinkNums.Contains(linkNum)) Disconnect(linkNum);

        LinkNums.Add(linkNum);
        Partners[linkNum] = partner;
        Modes[linkNum] = GravityMode.None;
        // Anchors[linkNum] = something

        partner.Connect(this, linkNum);
    }

    public void Disconnect(int linkNum)
    {
        if (!LinkNums.Contains(linkNum)) return;

        IGravitizable oldPartner = Partners[linkNum];

        LinkNums.Remove(linkNum);
        Partners.Remove(linkNum);
        Modes.Remove(linkNum);
        Anchors[linkNum] = transform.position;

        oldPartner.Disconnect(linkNum);
    }

    void DisconnectAll()
    {
        foreach(int linkNum in LinkNums)
        {
            Partners.Remove(linkNum);
            Modes.Remove(linkNum);
            Anchors.Remove(linkNum);
        }

        LinkNums.Clear();
    }

    // ------------------ Anchors ------------------
    public void SetAnchor(Vector3 anchorPoint, int linkNum)
    {
        Anchors[linkNum] = anchorPoint;
    }
    public virtual Vector3 GetAnchor(int linkNum)
    {
        return Anchors[linkNum];
    }

    // ---------------- Gravity mode ----------------

    public void SetMode(GravityMode mode, int linkNum)
    {
        if (!LinkNums.Contains(linkNum)) return;
        Modes[linkNum] = mode;
    }

    public void Neutralize(int linkNum) => SetMode(GravityMode.None, linkNum);

    // ---------------- Frame visuals ----------------

    GameObject FindFrame()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child != transform && child.CompareTag("Frame"))
                return child.gameObject;
        }
        return null;
    }

    public void SetFrame(Color color, bool visible)
    {
        foreach (Renderer r in frameRenderers)
        {
            r.material.color = color;
            r.material.SetColor("_EmissionColor", color * 1.5f);
            r.enabled = visible;
        }
    }

    void SetFrame(Color color, Vector3 scale, bool visible)
    {
        if (frame != null) frame.transform.localScale = scale;
        foreach (Renderer r in frameRenderers)
        {
            r.material.color = color;
            r.material.SetColor("_EmissionColor", color * 1.5f);
            r.enabled = visible;
        }
    }

    void UpdateFrameColor()
    {
        int i = 0;
        Color32 combinedColor = Color.white;
        foreach(int linkNum in LinkNums)
        {
            Color color = GravityController.Instance.gravLinks[linkNum].style.color;

            float proportion = 1f/(i+1f); i++;
            Color lerpedColor = Color32.Lerp(combinedColor, color,  proportion);

            combinedColor = i == 0 ? color : lerpedColor;
        }
        SetFrame(combinedColor, IsSelected);
    }

    // ----------------- Rewindable -----------------

    List<Timestep> timesteps = new();

    public override void OnStoreTimestep()
    {
        Timestep currentTimestep = new()
        {
            Position = transform.position,
            Rotation = transform.rotation,
            LinearVelocity = TryGetComponent(out Rigidbody rb) ? rb.linearVelocity : Vector3.zero,
            AngularVelocity = rb != null ? rb.angularVelocity : Vector3.zero,
            LinkNums = new HashSet<int>(LinkNums),
            Partners = new Dictionary<int, IGravitizable>(Partners),
            Modes = new Dictionary<int, GravityMode>(Modes),
            Anchors = new Dictionary<int, Vector3>(Anchors),
            IsSelected = IsSelected
        };

        timesteps.Add(currentTimestep);
    }

    public override void OnRewindTimestep(int steps)
    {
        if (timesteps.Count == 0) return;

        Timestep timestep;
        if (timesteps.Count > steps)
        {
            int lastIndex = timesteps.Count - steps;
            timestep = timesteps[lastIndex];

            while(timesteps.Count > lastIndex+1)
            {
                timesteps.RemoveAt(timesteps.Count-1);
            }
            timesteps.RemoveAt(lastIndex);
        }
        else
        {
            int lastIndex = 0;
            timestep = timesteps[lastIndex];
            timesteps.Clear();
        }

        if (TryGetComponent(out Rigidbody rb))
        {
            rb.position = timestep.Position;
            rb.rotation = timestep.Rotation;
            rb.linearVelocity = timestep.LinearVelocity;
            rb.angularVelocity = timestep.AngularVelocity;
        }
        else
        {
            transform.position = timestep.Position;
            transform.rotation = timestep.Rotation;
        }

        LinkNums = timestep.LinkNums;
        Partners = timestep.Partners;
        Modes = timestep.Modes;
        Anchors = timestep.Anchors;
        IsSelected = timestep.IsSelected;
        UpdateFrameColor();
    }
}