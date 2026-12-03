using UnityEngine;
using UnityEngine.Splines.Interpolators;

/// <summary>
/// Turns player intent into commands on IGravitizable objects.
/// Holds only "which objects am I holding"; the objects own everything else.
/// </summary>
public class SelectionLine : MonoBehaviour
{
    internal IGravitizable a;
    internal IGravitizable b;

    [SerializeField] internal Transform head;
    [SerializeField] internal int linkNum;

    [SerializeField] internal float length = 0;

    [SerializeField] internal Color baseColor;

    LineRenderer lineRenderer;
    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void OnEnable()
    {
        lineRenderer.enabled = true;
    }

    void FixedUpdate()
    {
        if (a == null) 
        { 
            length = 0;
            return; 
        }

        Vector3 firstPoint = a.GetAnchor(linkNum);

        Vector3 frontFloatingPoint = head.position + head.forward * GravityController.Instance.maxLinkDistance;

        Vector3 frontClosePoint = LookingPoint();
        Vector3 frontPoint = frontClosePoint != Vector3.zero ? frontClosePoint : frontFloatingPoint;

        // If longer do something
        Vector3 linkDirection = (firstPoint - frontPoint).normalized;
        float linkLength = Mathf.Clamp(
            (firstPoint - frontPoint).magnitude, 0, GravityController.Instance.maxLinkDistance);

        frontPoint = firstPoint - (linkDirection * linkLength);

        length = b == null ? linkLength : (a.GetAnchor(linkNum) - b.GetAnchor(linkNum)).magnitude;
        Vector3 secondPoint = b == null ? frontPoint : b.GetAnchor(linkNum);
        
        Vector3[] points = {firstPoint, secondPoint};
        lineRenderer.SetPositions(points);
        UpdateColor();
    }

    // Opacity of line as length increases
    void UpdateColor() // AI Assisted - Mostly Understood
    {
        float maxDistance = Mathf.Max(GravityController.Instance.maxLinkDistance, Mathf.Epsilon);
        float ratio = Mathf.Clamp01(length / maxDistance);
        float fadeRatio = Mathf.Clamp01(Mathf.InverseLerp(0.2f, 1f, ratio));
        fadeRatio = fadeRatio * fadeRatio * (3f - 2f * fadeRatio);

        Color32 newColor = (Color32)baseColor;
        newColor.a = (byte)Mathf.RoundToInt(Mathf.Lerp(255f, 10f, fadeRatio));

        lineRenderer.startColor = newColor;
        lineRenderer.endColor = newColor;
    }

    Vector3 LookingPoint()
    {
        // make based on distance from first selected
        if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit, GravityController.Instance.maxLinkDistance)) return Vector3.zero;
        return hit.point;
    }
}