using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Speed Blur")]
	public class SpeedBlurFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		private Material material;

		private SpeedBlurPass pass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
