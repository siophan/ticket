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

		private static readonly int StrengthId;

		private static readonly int ClearId;

		private static readonly Vector4 FullscreenScaleBias;

		private readonly Material material;

		private float strength;

		private Vector2 clear;

		public SpeedBlurPass(Material material)
		{
		}

		public void Setup(SpeedBlur blur)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void Blur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
		}

		private void CopyBack(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
		}
	}
}
