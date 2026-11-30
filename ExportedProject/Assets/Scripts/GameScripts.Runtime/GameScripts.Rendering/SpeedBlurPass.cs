using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class SpeedBlurPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Material Material;

			public TextureHandle Source;

			public float Strength;

			public Vector2 Clear;
		}

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly int StrengthId = Shader.PropertyToID("_SpeedBlurStrength");

		private static readonly int ClearId = Shader.PropertyToID("_SpeedBlurClear");

		private static readonly Vector4 FullscreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

		private readonly Material material;

		private float strength;

		private Vector2 clear;

		// [recovered]
		public SpeedBlurPass(Material material)
		{
			this.material = material;
			profilingSampler = new ProfilingSampler("Speed Blur");
			requiresIntermediateTexture = true;
		}

		// [recovered]
		public void Setup(SpeedBlur blur)
		{
			strength = blur.intensity.value * blur.length.value;
			clear = new Vector2(blur.clearRadius.value, blur.clearFalloff.value);
		}

		// [recovered]
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
			if (resourceData.isActiveTargetBackBuffer)
			{
				return;
			}
			TextureHandle source = resourceData.activeColorTexture;
			if (!source.IsValid())
			{
				return;
			}
			TextureDesc desc = renderGraph.GetTextureDesc(source);
			desc.name = "_SpeedBlurredColor";
			desc.clearBuffer = false;
			desc.msaaSamples = MSAASamples.None;
			desc.filterMode = FilterMode.Bilinear;
			TextureHandle destination = renderGraph.CreateTexture(desc);
			Blur(renderGraph, source, destination);
			CopyBack(renderGraph, destination, source);
		}

		// [recovered]
		private void Blur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Speed Blur", out PassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.Source = source;
				passData.Strength = strength;
				passData.Clear = clear;
				builder.UseTexture(source, AccessFlags.Read);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					data.Material.SetFloat(StrengthId, data.Strength);
					data.Material.SetVector(ClearId, data.Clear);
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, data.Material, 0);
				});
			}
		}

		// [recovered]
		private void CopyBack(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Speed Blur Copy Back", out PassData passData, profilingSampler))
			{
				passData.Source = source;
				builder.UseTexture(source, AccessFlags.Read);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, 0f, false);
				});
			}
		}
	}
}
