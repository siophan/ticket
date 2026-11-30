using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class VolumetricGodRaysPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Vector4 BlurParams;

			public Material Material;

			public int PassIndex;

			public Vector4 RayParams;

			public Vector4 RayParams2;

			public Vector4 Tint;

			public TextureHandle Source;
		}

		private const int RaymarchPassIndex = 0;

		private const int BlurPassIndex = 1;

		private const int CompositePassIndex = 2;

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly int RayParamsId = Shader.PropertyToID("_VolumetricRayParams");

		private static readonly int RayParams2Id = Shader.PropertyToID("_VolumetricRayParams2");

		private static readonly int RayTintId = Shader.PropertyToID("_VolumetricRayTint");

		private static readonly int BlurParamsId = Shader.PropertyToID("_VolumetricBlurParams");

		private static readonly Vector4 FullscreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

		private readonly Material material;

		private readonly VolumetricGodRaysSettings settings;

		private new readonly ProfilingSampler profilingSampler;

		// [recovered]
		public VolumetricGodRaysPass(Material material, VolumetricGodRaysSettings settings)
		{
			profilingSampler = new ProfilingSampler("Volumetric God Rays");
			this.material = material;
			this.settings = settings;
		}

		// [recovered] downsampled raymarch from the camera depth, separable blur (horizontal then
		// vertical, ping-ponging the two textures), composite onto the camera colour
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
			if (resourceData.isActiveTargetBackBuffer)
			{
				return;
			}
			TextureHandle cameraColor = resourceData.activeColorTexture;
			TextureHandle cameraDepth = resourceData.cameraDepthTexture;
			if (!cameraColor.IsValid() || !cameraDepth.IsValid())
			{
				return;
			}
			TextureDesc desc = renderGraph.GetTextureDesc(cameraColor);
			desc.width = Mathf.Max(1, desc.width / settings.Downsample);
			desc.height = Mathf.Max(1, desc.height / settings.Downsample);
			desc.format = GraphicsFormat.R16G16B16A16_SFloat;
			desc.msaaSamples = MSAASamples.None;
			desc.filterMode = FilterMode.Bilinear;
			desc.clearBuffer = false;
			desc.name = "_VolumetricGodRays";
			TextureHandle rays = renderGraph.CreateTexture(desc);
			desc.name = "_VolumetricGodRaysBlurred";
			TextureHandle blurred = renderGraph.CreateTexture(desc);
			float texelWidth = 1f / (float)desc.width;
			float texelHeight = 1f / (float)desc.height;
			Raymarch(renderGraph, cameraDepth, rays);
			Blur(renderGraph, rays, blurred, new Vector4(texelWidth, texelHeight, settings.BlurSize, 0f));
			Blur(renderGraph, blurred, rays, new Vector4(texelWidth, texelHeight, 0f, settings.BlurSize));
			Composite(renderGraph, rays, cameraColor);
		}

		// [recovered]
		private void Raymarch(RenderGraph renderGraph, TextureHandle cameraDepth, TextureHandle destination)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("God Rays Raymarch", out PassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.PassIndex = RaymarchPassIndex;
				passData.Source = cameraDepth;
				passData.RayParams = new Vector4(settings.Density, settings.Intensity, settings.Scattering, settings.MaxDistance);
				passData.RayParams2 = new Vector4(settings.StepCount, settings.HeightFalloff, settings.HeightStart, 0f);
				passData.Tint = settings.Tint.linear;
				builder.UseTexture(cameraDepth, AccessFlags.Read);
				builder.UseAllGlobalTextures(true);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.AllowGlobalStateModification(true);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					context.cmd.SetGlobalVector(RayParamsId, data.RayParams);
					context.cmd.SetGlobalVector(RayParams2Id, data.RayParams2);
					context.cmd.SetGlobalVector(RayTintId, data.Tint);
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, data.Material, data.PassIndex);
				});
			}
		}

		// [recovered]
		private void Blur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, Vector4 blurParams)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("God Rays Blur", out PassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.PassIndex = BlurPassIndex;
				passData.Source = source;
				passData.BlurParams = blurParams;
				builder.UseTexture(source, AccessFlags.Read);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.AllowGlobalStateModification(true);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					context.cmd.SetGlobalVector(BlurParamsId, data.BlurParams);
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, data.Material, data.PassIndex);
				});
			}
		}

		// [recovered]
		private void Composite(RenderGraph renderGraph, TextureHandle source, TextureHandle cameraColor)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("God Rays Composite", out PassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.PassIndex = CompositePassIndex;
				passData.Source = source;
				builder.UseTexture(source, AccessFlags.Read);
				builder.SetRenderAttachment(cameraColor, 0, AccessFlags.ReadWrite);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, data.Material, data.PassIndex);
				});
			}
		}
	}
}
