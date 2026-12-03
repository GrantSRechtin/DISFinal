using System.Collections.Generic;
using UnityEngine;

public enum GravityMode { None, Pull, Push }

internal static class Utils
{
    internal static IGravitizable RaycastForGravitizable(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        return hit.collider.GetComponentInParent<IGravitizable>();
    }

    internal static IHoldable RaycastForHoldable(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        IHoldable holdable = hit.collider.GetComponentInParent<IHoldable>();
        if (holdable is Component component && component.CompareTag("Environment")) return null;
        return holdable;
    }

    internal static IInteractible RaycastForInteractible(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        return hit.collider.GetComponentInParent<IInteractible>();
    }

    internal static OutlineHighlight RaycastForOutlineHighlight(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        return hit.collider.GetComponentInParent<OutlineHighlight>();
    }

    internal static float RoundTo0625(float value) => Mathf.Round(value / 0.625f) * 0.625f;

    internal static GameObject FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child != parent && child.name == childName) return child.gameObject;
        }

        return null;
    }
}

[System.Serializable]
public struct SelectionStyle
{
    public Color color;
    public Vector3 frameScale;

    public SelectionStyle(Color color, Vector3 frameScale)
    {
        this.color = color;
        this.frameScale = frameScale;
    }
}

[System.Serializable]
internal struct GravLink
{
    internal List<IGravitizable> gravitizables;

    [SerializeField] internal GravityMode mode;
    [SerializeField] internal SelectionStyle style;
    [SerializeField] internal GameObject line;
    [SerializeField] internal int linkNum;

    [SerializeField] internal bool linkControllable;
    [SerializeField] internal bool modeControllable;

    internal GravLink(SelectionStyle style, GameObject line, int linkNum, bool[] capabilities)
    {
        gravitizables = new();
        mode = GravityMode.None;
        linkControllable = capabilities[0];
        modeControllable = capabilities[1];

        this.style = style;
        this.line = line;
        this.linkNum = linkNum;

        var lineScript = line.GetComponent<SelectionLine>();
        lineScript.linkNum = linkNum;
        lineScript.baseColor = style.color;
    }

    internal readonly bool Active()
    {
        return gravitizables.Count == 2;
    }

    internal readonly bool Contains(IGravitizable gravitizable)
    {
        return gravitizables.Contains(gravitizable);
    }

    internal readonly IGravitizable GetPartner(IGravitizable gravitizable)
    {
        if (!gravitizables.Contains(gravitizable)) return null;
        foreach (IGravitizable i in gravitizables)
        {
            if (!ReferenceEquals(i, gravitizable))
            {
                return i;
            }
        }
        return null;
    }

    internal readonly float Length()
    {
        return line.GetComponent<SelectionLine>().length;
    }
}