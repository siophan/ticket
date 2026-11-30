using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	internal class BrightnessPass : ScriptableRenderPass
	{
		private class PassData
		{
			public float Exponent;

			public Vector4 HdrLuminance;

			public float HdrHueShift;

			public Material Material;

			public TextureHandle Source;
		}

		private const int PqMaxNits = 10000;

		// [recovered] static initializers from the Cpp2IL .cctor
		private static readonly int ExponentId = Shader.PropertyToID("_BrightnessExponent");

		private static readonly int HdrLuminanceId = Shader.PropertyToID("_BrightnessHdrLuminance");

		private static readonly int HdrHueShiftId = Shader.PropertyToID("_BrightnessHdrHueShift");

		private static readonly Vector4 FullscreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

		private readonly Material material;

		private Tonemapping sceneTonemapping;

		private Vector4 hdrLuminance;

		private float hdrHueShift;

		private float exponent;

		// [recovered]
		public BrightnessPass(Material material)
		{
			this.material = material;
			profilingSampler = new ProfilingSampler("Brightness");
			requiresIntermediateTexture = true;
		}

		// [recovered]
		public void SetExponent(float exponent)
		{
			this.exponent = exponent;
		}

		// [recovered] takes over the stack's Neutral HDR tonemapping: computes the luminance
		// parameters as URP does (display values when detected and sane, else the volume's), passes
		// them to the shader as (paperWhite, minNits, maxNits, rangeReductionMode) and switches the
		// scene tonemapping off until OnCameraCleanup
		public void SetHdrTonemapping(Tonemapping tonemapping, HDROutputUtils.HDRDisplayInformation display)
		{
			sceneTonemapping = tonemapping;
			float paperWhite = (tonemapping.detectPaperWhite.value && display.paperWhiteNits > 0f) ? display.paperWhiteNits : tonemapping.paperWhite.value;
			float maxNits = (tonemapping.detectBrightnessLimits.value && display.maxToneMapLuminance > 0 && display.maxToneMapLuminance < PqMaxNits) ? (float)display.maxToneMapLuminance : tonemapping.maxNits.value;
			float minNits = (tonemapping.detectBrightnessLimits.value && display.minToneMapLuminance >= 0) ? (float)display.minToneMapLuminance : tonemapping.minNits.value;
			maxNits = Mathf.Max(maxNits, paperWhite);
			hdrLuminance = new Vector4(paperWhite, minNits, maxNits, (float)(int)tonemapping.neutralHDRRangeReductionMode.value);
			hdrHueShift = tonemapping.hueShiftAmount.value;
			sceneTonemapping.mode.value = TonemappingMode.None;
		}

		// [recovered]
		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			if (sceneTonemapping != null)
			{
				sceneTonemapping.mode.value = TonemappingMode.Neutral;
				sceneTonemapping = null;
			}
			hdrLuminance = Vector4.zero;
			hdrHueShift = 0f;
		}

		// [recovered]
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
			if (resourceData.isActiveTargetBackBuffer)
			{
				return;
			}
			TextureHandle source = resourceData.activeColorTexture;
			if (!source.IsValid())
			{
				return;
			}
			TextureDesc desc = renderGraph.GetTextureDesc(source);
			desc.name = "_BrightenedColor";
			desc.clearBuffer = false;
			desc.msaaSamples = MSAASamples.None;
			desc.filterMode = FilterMode.Point;
			TextureHandle destination = renderGraph.CreateTexture(desc);
			Brighten(renderGraph, source, destination);
			CopyBack(renderGraph, destination, source);
		}

		// [recovered]
		private void Brighten(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Brightness", out PassData passData, profilingSampler))
			{
				passData.Material = material;
				passData.Source = source;
				passData.Exponent = exponent;
				passData.HdrLuminance = hdrLuminance;
				passData.HdrHueShift = hdrHueShift;
				builder.UseTexture(source, AccessFlags.Read);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					data.Material.SetFloat(ExponentId, data.Exponent);
					data.Material.SetVector(HdrLuminanceId, data.HdrLuminance);
					data.Material.SetFloat(HdrHueShiftId, data.HdrHueShift);
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, data.Material, 0);
				});
			}
		}

		// [recovered]
		private void CopyBack(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
			using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Brightness Copy Back", out PassData passData, profilingSampler))
			{
				passData.Source = source;
				builder.UseTexture(source, AccessFlags.Read);
				builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
				builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
				{
					Blitter.BlitTexture(context.cmd, data.Source, FullscreenScaleBias, 0f, false);
				});
			}
		}
	}
}
