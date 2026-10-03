using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine;


public class IntensityEffectFeature : ScriptableRendererFeature
{
    class PassData
    {
        public Material material;
        public float intensity;
        public TextureHandle source;
        public TextureHandle destination;
    }

    public Shader shader;
    private Material material;

    public override void Create()
    {
        material = CoreUtils.CreateEngineMaterial(shader);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(new MyRenderPass(material));
    }

    class MyRenderPass : ScriptableRenderPass
    {
        private readonly Material material;

        public MyRenderPass(Material material)
        {
            this.material = material;
            renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var volume = VolumeManager.instance.stack.GetComponent<IntensityEffectVolume>();
            if (volume == null || !volume.IsActive())
                return;

            var resources = frameData.Get<UniversalResourceData>();

            using var builder = renderGraph.AddRasterRenderPass<PassData>("IntensityEffect", out var passData);

            passData.material = material;
            passData.intensity = volume.intensity.value;
            passData.source = resources.activeColorTexture;

            var desc = renderGraph.GetTextureDesc(passData.source);
            passData.destination = renderGraph.CreateTexture(desc);

            builder.UseTexture(passData.source);
            builder.SetRenderAttachment(passData.destination, 0);

            builder.SetRenderFunc((PassData data, RasterGraphContext ctx) =>
            {
                data.material.SetFloat("_Intensity", data.intensity);
                Blitter.BlitTexture(ctx.cmd, data.source, Vector2.one, data.material, 0);
            });

            resources.cameraColor = passData.destination;
        }
    }
}