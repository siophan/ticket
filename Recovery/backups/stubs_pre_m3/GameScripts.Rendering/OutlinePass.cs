using GameScripts.Cameras;
using UnityEngine;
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

		private static readonly ShaderTagId DepthOnlyTagId;

		private static readonly int OutlineColorId;

		private static readonly int OutlineFillColorId;

		private static readonly int OutlineParamsId;

		private static readonly Vector4 FullscreenScaleBias;

		private readonly Material material;

		private new readonly ProfilingSampler profilingSampler;

		private CameraOutline outline;

		public OutlinePass(Material material)
		{
		}

		public void Setup(CameraOutline outline)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void DrawMask(RenderGraph renderGraph, ContextContainer frameData, TextureHandle mask, TextureHandle cameraDepth)
		{
		}

		private void Composite(RenderGraph renderGraph, TextureHandle mask, TextureHandle cameraColor, Rect drawnArea, Vector4 outlineParams)
		{
		}

		private Rect GetDrawnArea(Camera camera, Vector2 maskSize, float width)
		{
			return default;
		}
	}
}
