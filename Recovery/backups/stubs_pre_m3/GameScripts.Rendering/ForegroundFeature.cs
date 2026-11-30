using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Foreground")]
	public class ForegroundFeature : ScriptableRendererFeature
	{
		private ForegroundPass pass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
