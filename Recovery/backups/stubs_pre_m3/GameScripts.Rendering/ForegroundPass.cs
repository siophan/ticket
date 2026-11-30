using System.Collections.Generic;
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

		private static readonly ShaderTagId DepthOnlyTagId;

		private static readonly List<ShaderTagId> LitTagIds;

		private uint layer;

		public void Setup(uint layer)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void TakeDepthBack(RenderGraph renderGraph, UniversalResourceData resourceData, RendererListParams renderers)
		{
		}

		private static void DrawOverWorld(RenderGraph renderGraph, UniversalResourceData resourceData, RendererListParams renderers)
		{
		}

		private static void UseIfValid(IRasterRenderGraphBuilder builder, TextureHandle texture)
		{
		}
	}
}
