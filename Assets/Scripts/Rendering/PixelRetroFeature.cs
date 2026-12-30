using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

public class PixelRetroFeature : ScriptableRendererFeature
{
    [SerializeField] Shader shader;
    [SerializeField] RenderPassEvent passEvent = RenderPassEvent.AfterRenderingPostProcessing;

    [Header("Look")]
    [SerializeField, Range(90, 720)] int pixelHeight = 270;
    [SerializeField, Range(2, 64)] int colorSteps = 16;
    [SerializeField, Range(0f, 1f)] float ditherStrength = 0.5f;

    Material material;
    PixelRetroPass pass;

    public override void Create()
    {
        CoreUtils.Destroy(material);

        if (shader)
        {
            material = CoreUtils.CreateEngineMaterial(shader);
            material.SetFloat("ColorSteps", colorSteps);
            material.SetFloat("DitherStrength", ditherStrength);

            pass = new PixelRetroPass(material, pixelHeight) { renderPassEvent = passEvent };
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

    class PixelRetroPass : ScriptableRenderPass
    {
        readonly Material material;
        readonly int pixelHeight;

        public PixelRetroPass(Material material, int pixelHeight)
        {
            this.material = material;
            this.pixelHeight = pixelHeight;
            requiresIntermediateTexture = true;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            TextureHandle source = frameData.Get<UniversalResourceData>().activeColorTexture;

            TextureDesc desc = source.GetDescriptor(renderGraph);
            float aspect = (float)desc.width / desc.height;

            desc.name = "PixelRetroTexture";
            desc.sizeMode = TextureSizeMode.Explicit;
            desc.width = Mathf.RoundToInt(pixelHeight * aspect);
            desc.height = pixelHeight;
            desc.filterMode = FilterMode.Point;
            desc.msaaSamples = MSAASamples.None;
            desc.clearBuffer = false;

            TextureHandle lowRes = renderGraph.CreateTexture(desc);

            // Shrink and apply the retro colors
            var parameters = new RenderGraphUtils.BlitMaterialParameters(source, lowRes, material, 0);
            renderGraph.AddBlitPass(parameters, "Pixel Retro Downscale");

            // Stretch back up with hard pixel edges
            renderGraph.AddBlitPass(lowRes, source, Vector2.one, Vector2.zero,
                filterMode: RenderGraphUtils.BlitFilterMode.ClampNearest, passName: "Pixel Retro Upscale");
        }
    }
}