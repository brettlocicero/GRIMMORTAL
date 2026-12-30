using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

public class ColorBandingFeature : ScriptableRendererFeature
{
    [SerializeField] Shader shader;
    [SerializeField] RenderPassEvent passEvent = RenderPassEvent.AfterRenderingPostProcessing;
    [SerializeField, Range(2, 64)] int colorSteps = 8;

    Material material;
    ColorBandingPass pass;

    public override void Create()
    {
        CoreUtils.Destroy(material);

        if (shader)
        {
            material = CoreUtils.CreateEngineMaterial(shader);
            material.SetFloat("ColorSteps", colorSteps);

            pass = new ColorBandingPass(material) { renderPassEvent = passEvent };
        }
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (material && renderingData.cameraData.cameraType == CameraType.Game)
            renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(material);
    }

    class ColorBandingPass : ScriptableRenderPass
    {
        readonly Material material;

        public ColorBandingPass(Material material)
        {
            this.material = material;
            requiresIntermediateTexture = true;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            TextureHandle source = resources.activeColorTexture;

            TextureDesc desc = source.GetDescriptor(renderGraph);
            desc.name = "ColorBandingTexture";
            desc.clearBuffer = false;

            TextureHandle destination = renderGraph.CreateTexture(desc);

            var parameters = new RenderGraphUtils.BlitMaterialParameters(source, destination, material, 0);
            renderGraph.AddBlitPass(parameters, "Color Banding");

            // Later passes use the banded image, so no copy back is needed
            resources.cameraColor = destination;
        }
    }
}