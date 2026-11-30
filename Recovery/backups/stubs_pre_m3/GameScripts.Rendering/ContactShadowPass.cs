using UnityEngine;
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

		private static readonly int DepthSizeId;

		private static readonly int ViewId;

		private static readonly int ParamsId;

		private static readonly int GapsId;

		private static readonly Vector4 FullscreenScaleBias;

		private readonly Material material;

		private readonly ContactShadowSettings settings;

		private new readonly ProfilingSampler profilingSampler;

		private float strength;

		public ContactShadowPass(Material material, ContactShadowSettings settings)
		{
		}

		public void SetStrength(float strength)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void DrawFactor(RenderGraph renderGraph, TextureHandle cameraDepth, TextureHandle destination, Vector4 depthSize, Vector4 view)
		{
		}

		private void Composite(RenderGraph renderGraph, TextureHandle source, TextureHandle cameraColor)
		{
		}
	}
}
