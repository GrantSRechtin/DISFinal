using System.Collections.Generic;
using UnityEngine;

public enum GravityMode { None, Pull, Push }

public static class Utils
{
    public static IGravitizable RaycastForGravitizable(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        return hit.collider.GetComponentInParent<IGravitizable>();
    }

    public static IHoldable RaycastForHoldable(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        IHoldable holdable = hit.collider.GetComponentInParent<IHoldable>();
        if (holdable is Component component && component.CompareTag("Environment")) return null;
        return holdable;
    }

    public static IInteractible RaycastForInteractible(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        return hit.collider.GetComponentInParent<IInteractible>();
    }

    public static OutlineHighlight RaycastForOutlineHighlight(Transform rayOrigin, bool isHolding = false, float maxDistance = Mathf.Infinity)
    {
        if (isHolding) return null;
        if (!Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance)) return null;
        return hit.collider.GetComponentInParent<OutlineHighlight>();
    }

    public static float RoundTo0625(float value) => Mathf.Round(value / 0.625f) * 0.625f;

    public static GameObject FindChild(Transform parent, string childName)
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
public struct GravLink
{
    public List<IGravitizable> gravitizables;

    public GravityMode mode;
    public SelectionStyle style;
    public GameObject line;
    public int linkNum;

    public bool linkControllable;
    public bool modeControllable;

    public GravLink(SelectionStyle style, GameObject line, int linkNum, bool[] capabilities)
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

    public readonly bool Active()
    {
        return gravitizables.Count == 2;
    }

    public readonly bool Contains(IGravitizable gravitizable)
    {
        return gravitizables.Contains(gravitizable);
    }

    public readonly IGravitizable GetPartner(IGravitizable gravitizable)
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

    public readonly float Length()
    {
        return line.GetComponent<SelectionLine>().length;
    }
}