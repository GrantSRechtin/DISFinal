using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OutlineColorRendererFeature : ScriptableRendererFeature // Riley
{
    [Serializable]
    public class OutlinePassSettings
    {
        public string passName;
        public LayerMask layerMask;
        public Material material;
    }

    [SerializeField] OutlinePassSettings[] passes = Array.Empty<OutlinePassSettings>();

    readonly List<RenderObjectsPass> renderPasses = new();

    public override void Create()
    {
        renderPasses.Clear();

        foreach (OutlinePassSettings passSettings in passes)
        {
            if (passSettings == null || passSettings.material == null)
            {
                Debug.LogError("Every outline color pass must have a material assigned.", this);
                continue;
            }

            if (passSettings.layerMask.value == 0)
            {
                Debug.LogError($"The '{passSettings.passName}' outline pass has no layers configured.", this);
                continue;
            }

            RenderObjectsPass pass = new(
                passSettings.passName,
                RenderPassEvent.BeforeRenderingOpaques,
                Array.Empty<string>(),
                RenderQueueType.Opaque,
                passSettings.layerMask.value,
                new RenderObjects.CustomCameraSettings());
            pass.overrideMaterial = passSettings.material;
            pass.overrideMaterialPassIndex = 0;
            pass.SetDepthState(true, CompareFunction.LessEqual);
            renderPasses.Add(pass);
        }
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (renderingData.cameraData.cameraType == CameraType.Preview)
            return;

        foreach (RenderObjectsPass pass in renderPasses)
            renderer.EnqueuePass(pass);
    }
}
