using UnityEngine;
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

		private static readonly int RayParamsId;

		private static readonly int RayParams2Id;

		private static readonly int RayTintId;

		private static readonly int BlurParamsId;

		private static readonly Vector4 FullscreenScaleBias;

		private readonly Material material;

		private readonly VolumetricGodRaysSettings settings;

		private new readonly ProfilingSampler profilingSampler;

		public VolumetricGodRaysPass(Material material, VolumetricGodRaysSettings settings)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void Raymarch(RenderGraph renderGraph, TextureHandle cameraDepth, TextureHandle destination)
		{
		}

		private void Blur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, Vector4 blurParams)
		{
		}

		private void Composite(RenderGraph renderGraph, TextureHandle source, TextureHandle cameraColor)
		{
		}
	}
}
