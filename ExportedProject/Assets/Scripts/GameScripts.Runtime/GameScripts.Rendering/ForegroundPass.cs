using System.Collections.Generic;
using Unity.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class ForegroundPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle Renderers;
		}

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly ShaderTagId DepthOnlyTagId = new ShaderTagId("DepthOnly");

		private static readonly List<ShaderTagId> LitTagIds = new List<ShaderTagId>
		{
			new ShaderTagId("UniversalForward"),
			new ShaderTagId("UniversalForwardOnly"),
			new ShaderTagId("SRPDefaultUnlit")
		};

		private uint layer;

		// [recovered]
		public void Setup(uint layer)
		{
			this.layer = layer;
		}

		// [recovered] opaque renderers on the foreground rendering layer: first their depth is forced
		// over the world (DepthOnly, ZTest Always), then they draw normally on top
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
			UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
			UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
			UniversalLightData lightData = frameData.Get<UniversalLightData>();
			FilteringSettings filtering = new FilteringSettings(RenderQueueRange.opaque, -1, layer, 0);
			DrawingSettings depthDrawing = RenderingUtils.CreateDrawingSettings(DepthOnlyTagId, renderingData, cameraData, lightData, SortingCriteria.CommonOpaque);
			RendererListParams depthRenderers = new RendererListParams(renderingData.cullResults, depthDrawing, filtering);
			TakeDepthBack(renderGraph, resourceData, depthRenderers);
			DrawingSettings litDrawing = RenderingUtils.CreateDrawingSettings(LitTagIds, renderingData, cameraData, lightData, SortingCriteria.CommonOpaque);
			RendererListParams litRenderers = new RendererListParams(renderingData.cullResults, litDrawing, filtering);
			DrawOverWorld(renderGraph, resourceData, litRenderers);
		}

		// [recovered]
		private static void TakeDepthBack(RenderGraph renderGraph, UniversalResourceData resourceData, RendererListParams renderers)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Foreground: Take Depth Back", out PassData passData))
			{
				NativeArray<ShaderTagId> tagValues = new NativeArray<ShaderTagId>(1, Allocator.Temp);
				tagValues[0] = ShaderTagId.none;
				renderers.tagValues = tagValues;
				NativeArray<RenderStateBlock> stateBlocks = new NativeArray<RenderStateBlock>(1, Allocator.Temp);
				RenderStateBlock stateBlock = new RenderStateBlock(RenderStateMask.Depth);
				stateBlock.depthState = new DepthState(true, CompareFunction.Always);
				stateBlocks[0] = stateBlock;
				renderers.stateBlocks = stateBlocks;
				renderers.isPassTagName = false;
				passData.Renderers = renderGraph.CreateRendererList(renderers);
				builder.UseRendererList(passData.Renderers);
				builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.ReadWrite);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					context.cmd.DrawRendererList(data.Renderers);
				});
			}
		}

		// [recovered]
		private static void DrawOverWorld(RenderGraph renderGraph, UniversalResourceData resourceData, RendererListParams renderers)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Foreground: Draw", out PassData passData))
			{
				passData.Renderers = renderGraph.CreateRendererList(renderers);
				builder.UseRendererList(passData.Renderers);
				builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
				builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.ReadWrite);
				UseIfValid(builder, resourceData.mainShadowsTexture);
				UseIfValid(builder, resourceData.additionalShadowsTexture);
				UseIfValid(builder, resourceData.ssaoTexture);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					context.cmd.DrawRendererList(data.Renderers);
				});
			}
		}

		// [recovered]
		private static void UseIfValid(IRasterRenderGraphBuilder builder, TextureHandle texture)
		{
			if (texture.IsValid())
			{
				builder.UseTexture(texture, AccessFlags.Read);
			}
		}
	}
}
