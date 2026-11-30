using UnityEngine;
using UnityEngine.Rendering;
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

		// [recovered] initializer from the Cpp2IL .ctor
		private float exponent = 1f;

		// [recovered]
		public void SetExponent(float exponent)
		{
			this.exponent = exponent;
		}

		// [recovered]
		public override void Create()
		{
			if (shader != null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
				pass = new BrightnessPass(material)
				{
					renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
				};
			}
		}

		// [recovered]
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
			Tonemapping tonemapping = GetStackHdrTonemapping(camera);
			if (tonemapping == null && Mathf.Abs(exponent - 1f) < UnchangedExponentTolerance)
			{
				return;
			}
			pass.SetExponent(exponent);
			if (tonemapping != null)
			{
				pass.SetHdrTonemapping(tonemapping, camera.hdrDisplayInformation);
			}
			renderer.EnqueuePass(pass);
		}

		// [recovered] a base camera with an overlay stack, HDR output active and the volume stack's
		// tonemapping in Neutral mode: the pass takes that tonemapping over (see BrightnessPass)
		private static Tonemapping GetStackHdrTonemapping(CameraData camera)
		{
			if (camera.renderType != CameraRenderType.Base || camera.resolveFinalTarget)
			{
				return null;
			}
			if ((bool)camera.camera.targetTexture || !camera.isHdrEnabled || !camera.allowHDROutput)
			{
				return null;
			}
			if (!HDROutputSettings.main.available || !HDROutputSettings.main.active)
			{
				return null;
			}
			Tonemapping component = VolumeManager.instance.stack.GetComponent<Tonemapping>();
			if (component.mode.value == TonemappingMode.Neutral)
			{
				return component;
			}
			return null;
		}

		// [recovered]
		protected override void Dispose(bool disposing)
		{
			CoreUtils.Destroy(material);
			material = null;
		}
	}
}
