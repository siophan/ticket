using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class ContactShadowPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Vector4 DepthSize;

			public Vector4 Gaps;

			public Material Material;

			public Vector4 Params;

			public int PassIndex;

			public TextureHandle Source;

			public Vector4 View;
		}

		private const int FactorPassIndex = 0;

		private const int CompositePassIndex = 1;

		private const float ReferenceHeight = 1080f;

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly int DepthSizeId = Shader.PropertyToID("_ContactShadowDepthSize");

		private static readonly int ViewId = Shader.PropertyToID("_ContactShadowView");

		private static readonly int ParamsId = Shader.PropertyToID("_ContactShadowParams");

		private static readonly int GapsId = Shader.PropertyToID("_ContactShadowGaps");

		private static readonly Vector4 FullscreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

		private readonly Material material;

		private readonly ContactShadowSettings settings;

		private new readonly ProfilingSampler profilingSampler;

		private float strength;

		// [recovered]
		public ContactShadowPass(Material material, ContactShadowSettings settings)
		{
			profilingSampler = new ProfilingSampler("Contact Shadow");
			strength = 1f;
			this.material = material;
			this.settings = settings;
		}

		// [recovered]
		public void SetStrength(float strength)
		{
			this.strength = strength;
		}

		// [recovered] a downsampled R8 shadow factor from the camera depth, then composited on the colour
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
			TextureDesc depthDesc = renderGraph.GetTextureDesc(cameraDepth);
			TextureDesc desc = renderGraph.GetTextureDesc(cameraColor);
			desc.width = Mathf.Max(1, desc.width / settings.Downsample);
			desc.height = Mathf.Max(1, desc.height / settings.Downsample);
			desc.format = GraphicsFormat.R8_UNorm;
			desc.msaaSamples = MSAASamples.None;
			desc.filterMode = FilterMode.Bilinear;
			desc.clearBuffer = false;
			desc.name = "_ContactShadow";
			TextureHandle factor = renderGraph.CreateTexture(desc);
			Matrix4x4 projection = frameData.Get<UniversalCameraData>().GetProjectionMatrix();
			int width = depthDesc.width;
			int height = depthDesc.height;
			Vector4 view = new Vector4(1f / Mathf.Abs(projection.m00), 1f / Mathf.Abs(projection.m11), Mathf.Abs(projection.m11), (float)height / ReferenceHeight);
			Vector4 depthSize = new Vector4(width, height, 1f / (float)width, 1f / (float)height);
			DrawFactor(renderGraph, cameraDepth, factor, depthSize, view);
			Composite(renderGraph, factor, cameraColor);
		}

		// [recovered]
		private void DrawFactor(RenderGraph renderGraph, TextureHandle cameraDepth, TextureHandle destination, Vector4 depthSize, Vector4 view)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Contact Shadow Factor", out PassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.PassIndex = FactorPassIndex;
				passData.Source = cameraDepth;
				passData.DepthSize = depthSize;
				passData.View = view;
				passData.Params = new Vector4(Mathf.Min(settings.Darkness * strength, 1f), settings.Width, settings.MinReach, settings.MaxReach);
				passData.Gaps = new Vector4(settings.MinGap, settings.MaxGap, 0f, 0f);
				builder.UseTexture(cameraDepth, AccessFlags.Read);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.AllowGlobalStateModification(true);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					context.cmd.SetGlobalVector(DepthSizeId, data.DepthSize);
					context.cmd.SetGlobalVector(ViewId, data.View);
					context.cmd.SetGlobalVector(ParamsId, data.Params);
					context.cmd.SetGlobalVector(GapsId, data.Gaps);
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, data.Material, data.PassIndex);
				});
			}
		}

		// [recovered]
		private void Composite(RenderGraph renderGraph, TextureHandle source, TextureHandle cameraColor)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Contact Shadow Composite", out PassData passData, profilingSampler))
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
