using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("In Focus")]
	public class InFocusFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		[SerializeField]
		private RenderingLayerMask layer;

		private Material material;

		private InFocusPass pass;

		// [recovered]
		public override void Create()
		{
			if (shader != null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
				pass = new InFocusPass(material, layer)
				{
					renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
				};
			}
		}

		// [recovered] only while the volume stack runs Bokeh depth of field
		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (pass == null || material == null)
			{
				return;
			}
			if (!renderingData.cameraData.postProcessEnabled || renderingData.cameraData.isSceneViewCamera)
			{
				return;
			}
			DepthOfField depthOfField = VolumeManager.instance.stack.GetComponent<DepthOfField>();
			if (depthOfField.IsActive() && depthOfField.mode.value == DepthOfFieldMode.Bokeh)
			{
				pass.Setup(depthOfField.focusDistance.value);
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
