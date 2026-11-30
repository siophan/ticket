using UnityEngine;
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

		private static readonly int ExponentId;

		private static readonly int HdrLuminanceId;

		private static readonly int HdrHueShiftId;

		private static readonly Vector4 FullscreenScaleBias;

		private readonly Material material;

		private Tonemapping sceneTonemapping;

		private Vector4 hdrLuminance;

		private float hdrHueShift;

		private float exponent;

		public BrightnessPass(Material material)
		{
		}

		public void SetExponent(float exponent)
		{
		}

		public void SetHdrTonemapping(Tonemapping tonemapping, HDROutputUtils.HDRDisplayInformation display)
		{
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void Brighten(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
		}

		private void CopyBack(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
		{
		}
	}
}
