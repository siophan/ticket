using GameScripts.Cameras;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Foreground")]
	public class ForegroundFeature : ScriptableRendererFeature
	{
		private ForegroundPass pass;

		// [recovered]
		public override void Create()
		{
			pass = new ForegroundPass
			{
				renderPassEvent = RenderPassEvent.AfterRenderingOpaques
			};
		}

		// [recovered]
		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (renderingData.cameraData.camera.TryGetComponent<CameraForeground>(out CameraForeground foreground) && foreground.IsVisible)
			{
				pass.Setup(foreground.Layer);
				renderer.EnqueuePass(pass);
			}
		}
	}
}
