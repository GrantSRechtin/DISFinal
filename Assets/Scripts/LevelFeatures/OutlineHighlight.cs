using UnityEngine;

public class OutlineHighlight : MonoBehaviour // Transforms array logic AI assisted, rest handwritten
{
    const string WhiteOutlineLayerName = "Outlined";

    Transform[] highlightedTransforms = System.Array.Empty<Transform>();
    int[] originalLayers = System.Array.Empty<int>();
    int whiteOutlineLayer;
    bool isHighlighted;

    void Awake() 
    {
        whiteOutlineLayer = LayerMask.NameToLayer(WhiteOutlineLayerName);

        highlightedTransforms = GetComponentsInChildren<Transform>(true);
        originalLayers = new int[highlightedTransforms.Length];
        for (int i = 0; i < highlightedTransforms.Length; i++)
            originalLayers[i] = highlightedTransforms[i].gameObject.layer;
    }

    internal void SetHighlighted(bool highlighted)
    {
        if (isHighlighted == highlighted)
            return;

        isHighlighted = highlighted;
        for (int i = 0; i < highlightedTransforms.Length; i++)
        {
            highlightedTransforms[i].gameObject.layer = highlighted
                ? whiteOutlineLayer
                : originalLayers[i];
        }
    }

    void OnDisable()
    {
        SetHighlighted(false);
    }
}
