using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Brightness")]
	public class BrightnessFeature : ScriptableRendererFeature
	{
		private const float UnchangedExponentTolerance = 0.001f;

		[SerializeField]
		private Shader shader;

		private Material material;

		private BrightnessPass pass;

		private float exponent;

		public void SetExponent(float exponent)
		{
		}

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private static Tonemapping GetStackHdrTonemapping(CameraData camera)
		{
			return null;
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
