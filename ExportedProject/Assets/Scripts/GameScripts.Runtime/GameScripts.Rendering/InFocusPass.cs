using UnityEngine;
using UnityEngine.Experimental.Rendering;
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

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly ShaderTagId DepthOnlyTagId = new ShaderTagId("DepthOnly");

		private static readonly int FocusDistanceId = Shader.PropertyToID("_InFocusDistance");

		private readonly Material material;

		private readonly uint layer;

		private float focusDistance;

		// [recovered]
		public InFocusPass(Material material, uint layer)
		{
			this.material = material;
			this.layer = layer;
			profilingSampler = new ProfilingSampler("In Focus");
		}

		// [recovered]
		public void Setup(float focusDistance)
		{
			this.focusDistance = focusDistance;
		}

		// [recovered] redraws the in-focus layer into the camera depth texture with the override
		// material (pass 0 for a real depth format, pass 1 when the depth copy is a colour format)
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
			TextureHandle depth = resourceData.cameraDepthTexture;
			if (!depth.IsValid())
			{
				return;
			}
			bool isDepthFormat = GraphicsFormatUtility.IsDepthFormat(renderGraph.GetTextureDesc(depth).format);
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("In Focus", out PassData passData, profilingSampler))
			{
				UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
				UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
				UniversalLightData lightData = frameData.Get<UniversalLightData>();
				DrawingSettings drawing = RenderingUtils.CreateDrawingSettings(DepthOnlyTagId, renderingData, cameraData, lightData, SortingCriteria.CommonOpaque);
				drawing.overrideMaterial = material;
				drawing.overrideMaterialPassIndex = isDepthFormat ? DepthTexturePass : ColorTexturePass;
				FilteringSettings filtering = new FilteringSettings(RenderQueueRange.opaque, -1, layer, 0);
				RendererListParams renderers = new RendererListParams(renderingData.cullResults, drawing, filtering);
				passData.Renderers = renderGraph.CreateRendererList(renderers);
				passData.FocusDistance = focusDistance;
				builder.UseRendererList(passData.Renderers);
				if (!isDepthFormat)
				{
					builder.SetRenderAttachment(depth, 0, AccessFlags.ReadWrite);
				}
				else
				{
					builder.SetRenderAttachmentDepth(depth, AccessFlags.ReadWrite);
				}
				builder.AllowGlobalStateModification(true);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					context.cmd.SetGlobalFloat(FocusDistanceId, data.FocusDistance);
					context.cmd.DrawRendererList(data.Renderers);
				});
			}
		}
	}
}
