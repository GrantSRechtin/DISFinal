using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Adds extra material draws to Unity's render pipeline.
public class RenderOutline : ScriptableRendererFeature
//AI written but mostly understood. Not needed for shader to work but added 
// to allow for game needs of colors and other flexibilities. Overcommented for understanding. 
{
    // Settings for one outline draw.
    [Serializable]
    private class OutlinePassSettings
    {
        [SerializeField] internal string passName; // Name of this draw step.
        [SerializeField] internal LayerMask layerMask; // Only draw objects on these layers.
        [SerializeField] internal Material material; // Material to use for these objects.
    }

    // Settings saved in the renderer asset. Starts with no draw steps.
    [SerializeField] OutlinePassSettings[] passes = Array.Empty<OutlinePassSettings>();

    // Holds the draw steps made from the settings above.
    readonly List<RenderObjectsPass> renderPasses = new();

    // Makes the draw steps when Unity sets up this feature.
    public override void Create()
    {
        // Remove old draw steps before making new ones.
        renderPasses.Clear();

        // Make one draw step for each setting in the Inspector.
        foreach (OutlinePassSettings passSettings in passes)
        {
            // Skip this setting if it or its material is missing.
            if (passSettings == null || passSettings.material == null)
            {
                Debug.LogError("Every outline color pass must have a material assigned.", this);
                continue; // Go to the next setting.
            }

            // No layers are selected, so this draw would affect nothing.
            if (passSettings.layerMask.value == 0)
            {
                Debug.LogError($"The '{passSettings.passName}' outline pass has no layers configured.", this);
                continue; // Go to the next setting.
            }

            // Set when this draw runs and which objects it can draw.
            RenderObjectsPass pass = new(
                passSettings.passName, // Name this draw step.
                RenderPassEvent.BeforeRenderingOpaques, // Run before solid objects are drawn.
                Array.Empty<string>(), // Do not add a shader-tag filter.
                RenderQueueType.Opaque, // Draw solid objects.
                passSettings.layerMask.value, // Only draw objects on the chosen layers.
                new RenderObjects.CustomCameraSettings()); // Keep the camera's normal settings.
            // Draw the objects with this material for this step.
            pass.overrideMaterial = passSettings.material;
            // Use the material's first shader step.
            pass.overrideMaterialPassIndex = 0;
            // Use depth testing so nearer objects can hide farther ones.
            pass.SetDepthState(true, CompareFunction.LessEqual);
            // Save this draw step so cameras can use it.
            renderPasses.Add(pass);
        }
    }

    // Unity calls this for each camera to add the draw steps.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        // Skip preview cameras in the Editor.
        if (renderingData.cameraData.cameraType == CameraType.Preview)
            return;

        // Add each draw step to this camera.
        foreach (RenderObjectsPass pass in renderPasses)
            renderer.EnqueuePass(pass);
    }
}
