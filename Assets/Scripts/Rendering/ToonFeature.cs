using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

public class ToonFeature : ScriptableRendererFeature
{
    [SerializeField] Shader shader;
    [SerializeField] RenderPassEvent passEvent = RenderPassEvent.AfterRenderingPostProcessing;

    [Header("Bands")]
    [SerializeField, Range(2, 16)] int steps = 5;

    [Header("Outline")]
    [SerializeField] Color outlineColor = Color.black;
    [SerializeField, Range(0f, 4f)] float outlineThickness = 1f;
    [SerializeField, Range(0.01f, 1f)] float outlineThreshold = 0.1f;

    Material material;
    ToonPass pass;

    public override void Create()
    {
        CoreUtils.Destroy(material);

        if (shader)
        {
            material = CoreUtils.CreateEngineMaterial(shader);
            material.SetFloat("Steps", steps);
            material.SetColor("OutlineColor", outlineColor);
            material.SetFloat("OutlineThickness", outlineThickness);
            material.SetFloat("OutlineThreshold", outlineThreshold);

            pass = new ToonPass(material) { renderPassEvent = passEvent };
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

    class ToonPass : ScriptableRenderPass
    {
        readonly Material material;

        public ToonPass(Material material)
        {
            this.material = material;
            requiresIntermediateTexture = true;
            ConfigureInput(ScriptableRenderPassInput.Depth);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            TextureHandle source = resources.activeColorTexture;

            TextureDesc desc = source.GetDescriptor(renderGraph);
            desc.name = "ToonTexture";
            desc.clearBuffer = false;

            TextureHandle destination = renderGraph.CreateTexture(desc);

            var parameters = new RenderGraphUtils.BlitMaterialParameters(source, destination, material, 0);
            renderGraph.AddBlitPass(parameters, "Toon");

            // Later passes use the toon image, so no copy back is needed
            resources.cameraColor = destination;
        }
    }
}