using GameScripts.Cameras;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class OutlinePass : ScriptableRenderPass
	{
		private class MaskPassData
		{
			public RendererListHandle Renderers;
		}

		private class CompositePassData
		{
			public Color Color;

			public Color FillColor;

			public Rect DrawnArea;

			public TextureHandle Mask;

			public Material Material;

			public Vector4 Params;
		}

		private const float ReferenceHeight = 720f;

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly ShaderTagId DepthOnlyTagId = new ShaderTagId("DepthOnly");

		private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");

		private static readonly int OutlineFillColorId = Shader.PropertyToID("_OutlineFillColor");

		private static readonly int OutlineParamsId = Shader.PropertyToID("_OutlineParams");

		private static readonly Vector4 FullscreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

		private readonly Material material;

		private new readonly ProfilingSampler profilingSampler;

		private CameraOutline outline;

		// [recovered]
		public OutlinePass(Material material)
		{
			profilingSampler = new ProfilingSampler("Outline");
			this.material = material;
		}

		// [recovered]
		public void Setup(CameraOutline outline)
		{
			this.outline = outline;
		}

		// [recovered] the outlined renderers' depth goes into an R16 mask (camera-depth sized), then
		// the composite draws outline and fill within the outline's screen area (scissored)
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
			if (resourceData.isActiveTargetBackBuffer)
			{
				return;
			}
			TextureHandle cameraColor = resourceData.activeColorTexture;
			TextureHandle cameraDepth = resourceData.activeDepthTexture;
			if (!cameraColor.IsValid() || !cameraDepth.IsValid())
			{
				return;
			}
			TextureDesc desc = renderGraph.GetTextureDesc(cameraDepth);
			desc.format = GraphicsFormat.R16_SFloat;
			desc.filterMode = FilterMode.Point;
			desc.msaaSamples = MSAASamples.None;
			desc.clearBuffer = true;
			desc.clearColor = Color.clear;
			desc.name = "_OutlineMask";
			TextureHandle mask = renderGraph.CreateTexture(desc);
			Vector2 maskSize = new Vector2(desc.width, desc.height);
			float width = maskSize.y * outline.Width / ReferenceHeight;
			Camera camera = frameData.Get<UniversalCameraData>().camera;
			DrawMask(renderGraph, frameData, mask, cameraDepth);
			Rect drawnArea = GetDrawnArea(camera, maskSize, width);
			Composite(renderGraph, mask, cameraColor, drawnArea, new Vector4(width, maskSize.x, maskSize.y, 0f));
		}

		// [recovered]
		private void DrawMask(RenderGraph renderGraph, ContextContainer frameData, TextureHandle mask, TextureHandle cameraDepth)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<MaskPassData>("Outline Mask", out MaskPassData passData, profilingSampler))
			{
				UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
				UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
				UniversalLightData lightData = frameData.Get<UniversalLightData>();
				DrawingSettings drawing = RenderingUtils.CreateDrawingSettings(DepthOnlyTagId, renderingData, cameraData, lightData, SortingCriteria.CommonOpaque);
				FilteringSettings filtering = new FilteringSettings(RenderQueueRange.opaque, -1, outline.Layer, 0);
				RendererListParams renderers = new RendererListParams(renderingData.cullResults, drawing, filtering);
				passData.Renderers = renderGraph.CreateRendererList(renderers);
				builder.UseRendererList(passData.Renderers);
				builder.SetRenderAttachment(mask, 0, AccessFlags.Write);
				builder.SetRenderAttachmentDepth(cameraDepth, AccessFlags.ReadWrite);
				builder.SetRenderFunc(static (MaskPassData data, RasterGraphContext context) =>
				{
					context.cmd.DrawRendererList(data.Renderers);
				});
			}
		}

		// [recovered]
		private void Composite(RenderGraph renderGraph, TextureHandle mask, TextureHandle cameraColor, Rect drawnArea, Vector4 outlineParams)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<CompositePassData>("Outline Composite", out CompositePassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.Mask = mask;
				passData.Color = outline.DrawnColor.linear;
				passData.FillColor = outline.DrawnFillColor.linear;
				passData.Params = outlineParams;
				passData.DrawnArea = drawnArea;
				builder.UseTexture(mask, AccessFlags.Read);
				builder.SetRenderAttachment(cameraColor, 0, AccessFlags.ReadWrite);
				builder.AllowGlobalStateModification(true);
				builder.SetRenderFunc(static (CompositePassData data, RasterGraphContext context) =>
				{
					context.cmd.SetGlobalVector(OutlineColorId, data.Color);
					context.cmd.SetGlobalVector(OutlineFillColorId, data.FillColor);
					context.cmd.SetGlobalVector(OutlineParamsId, data.Params);
					context.cmd.EnableScissorRect(data.DrawnArea);
					Blitter.BlitTexture(context.cmd, data.Mask, FullscreenScaleBias, data.Material, 0);
					context.cmd.DisableScissorRect();
				});
			}
		}

		// [recovered] the outline's viewport area in mask pixels, padded by the outline width + 1
		private Rect GetDrawnArea(Camera camera, Vector2 maskSize, float width)
		{
			Rect area = outline.GetViewportArea(camera);
			float padding = Mathf.Ceil(width) + 1f;
			float xMin = Mathf.Clamp(Mathf.Floor(maskSize.x * area.x - padding), 0f, maskSize.x);
			float yMin = Mathf.Clamp(Mathf.Floor(maskSize.y * area.y - padding), 0f, maskSize.y);
			float xMax = Mathf.Clamp(Mathf.Ceil((area.width + area.x) * maskSize.x + padding), 0f, maskSize.x);
			float yMax = Mathf.Clamp(Mathf.Ceil((area.height + area.y) * maskSize.y + padding), 0f, maskSize.y);
			return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
		}
	}
}
