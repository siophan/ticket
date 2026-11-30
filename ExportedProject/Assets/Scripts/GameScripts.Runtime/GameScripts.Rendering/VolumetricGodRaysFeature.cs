using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Volumetric God Rays")]
	public class VolumetricGodRaysFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		// [recovered] initializer from the Cpp2IL .ctor (same values as the settings' own defaults)
		[SerializeField]
		private VolumetricGodRaysSettings settings = new VolumetricGodRaysSettings();

		private Material material;

		private VolumetricGodRaysPass pass;

		// [recovered]
		public override void Create()
		{
			if (shader != null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
				pass = new VolumetricGodRaysPass(material, settings);
			}
		}

		// [recovered] (HasShadowedMainLight inlined in the original)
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
			if (HasShadowedMainLight(ref renderingData))
			{
				pass.renderPassEvent = settings.RenderEvent;
				pass.ConfigureInput(ScriptableRenderPassInput.Depth);
				renderer.EnqueuePass(pass);
			}
		}

		// [recovered]
		private static bool HasShadowedMainLight(ref RenderingData renderingData)
		{
			if (!renderingData.shadowData.supportsMainLightShadows || renderingData.lightData.mainLightIndex < 0)
			{
				return false;
			}
			Light light = renderingData.lightData.visibleLights[renderingData.lightData.mainLightIndex].light;
			if (light == null)
			{
				return false;
			}
			return light.shadows != LightShadows.None;
		}

		// [recovered]
		protected override void Dispose(bool disposing)
		{
			CoreUtils.Destroy(material);
			material = null;
		}
	}
}
