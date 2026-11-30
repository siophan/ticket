using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class InFocusPass : ScriptableRenderPass
	{
		private class PassData
		{
			public float FocusDistance;

			public RendererListHandle Renderers;
		}

		private const int DepthTexturePass = 0;

		private const int ColorTexturePass = 1;

		private static readonly ShaderTagId DepthOnlyTagId;

		private static readonly int FocusDistanceId;

		private readonly Material material;

		private readonly uint layer;

		private float focusDistance;

		public InFocusPass(Material material, uint layer)
		{
		}

		public void Setup(float focusDistance)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}
	}
}
