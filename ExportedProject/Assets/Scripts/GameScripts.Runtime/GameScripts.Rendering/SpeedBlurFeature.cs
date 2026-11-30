using UnityEngine;
using UnityEngine.Rendering;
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

		// [recovered]
		public override void Create()
		{
			if (shader != null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
				pass = new SpeedBlurPass(material)
				{
					renderPassEvent = RenderPassEvent.AfterRenderingOpaques
				};
			}
		}

		// [recovered] (SpeedBlur.IsActive and SpeedBlurPass.Setup inlined in the original)
		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (pass == null || material == null)
			{
				return;
			}
			CameraData camera = renderingData.cameraData;
			if (camera.cameraType != CameraType.Game || !camera.postProcessEnabled)
			{
				return;
			}
			SpeedBlur blur = VolumeManager.instance.stack.GetComponent<SpeedBlur>();
			if (blur != null && blur.IsActive())
			{
				pass.Setup(blur);
				renderer.EnqueuePass(pass);
			}
		}

		// [recovered]
		protected override void Dispose(bool disposing)
		{
			CoreUtils.Destroy(material);
			material = null;
		}
	}
}
