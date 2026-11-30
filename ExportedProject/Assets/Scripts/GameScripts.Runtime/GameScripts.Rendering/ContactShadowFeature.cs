using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Contact Shadow")]
	public class ContactShadowFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		// [recovered] initializers from the Cpp2IL .ctor
		[SerializeField]
		private ContactShadowSettings settings = new ContactShadowSettings();

		private Material material;

		private ContactShadowPass pass;

		private float strength = 1f;

		// [recovered]
		public void SetStrength(float strength)
		{
			this.strength = strength;
		}

		// [recovered]
		public override void Create()
		{
			if (shader != null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
				pass = new ContactShadowPass(material, settings);
			}
		}

		// [recovered]
		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (pass == null || material == null)
			{
				return;
			}
			CameraType cameraType = renderingData.cameraData.cameraType;
			if (cameraType == CameraType.Preview || cameraType == CameraType.Reflection)
			{
				return;
			}
			if (renderingData.cameraData.renderType == CameraRenderType.Overlay)
			{
				return;
			}
			pass.renderPassEvent = settings.RenderEvent;
			pass.SetStrength(strength);
			pass.ConfigureInput(ScriptableRenderPassInput.Depth);
			renderer.EnqueuePass(pass);
		}

		// [recovered]
		protected override void Dispose(bool disposing)
		{
			CoreUtils.Destroy(material);
			material = null;
		}
	}
}
