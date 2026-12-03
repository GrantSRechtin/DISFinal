using UnityEngine;

public class OutlineHighlight : MonoBehaviour // Riley
{
    const string WhiteOutlineLayerName = "Outlined";

    Transform[] highlightedTransforms = System.Array.Empty<Transform>();
    int[] originalLayers = System.Array.Empty<int>();
    int whiteOutlineLayer;
    bool isHighlighted;

    void Awake()
    {
        whiteOutlineLayer = LayerMask.NameToLayer(WhiteOutlineLayerName);
        if (whiteOutlineLayer < 0)
        {
            Debug.LogError($"The '{WhiteOutlineLayerName}' layer is not configured.", this);
            enabled = false;
            return;
        }

        highlightedTransforms = GetComponentsInChildren<Transform>(true);
        originalLayers = new int[highlightedTransforms.Length];
        for (int i = 0; i < highlightedTransforms.Length; i++)
            originalLayers[i] = highlightedTransforms[i].gameObject.layer;
    }

    public void SetHighlighted(bool highlighted)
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
