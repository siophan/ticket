using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class BrightnessFeature : ScriptableRendererFeature
{
	private const float UnchangedExponentTolerance = 0.001f;

	private Shader shader;

	private Material material;

	private BrightnessPass pass;

	private float exponent = 1f;

	public void SetExponent(float exponent)
	{
		this.exponent = exponent;
	}

	public override void Create()
	{
		if (shader != null)
		{
			Material material = CoreUtils.CreateEngineMaterial(shader);
			this.material = material;
			BrightnessPass brightnessPass = (BrightnessPass)new ScriptableRenderPass();
			brightnessPass.material = this.material;
			ProfilingSampler profilingSampler = new ProfilingSampler("Brightness");
			profilingSampler._002Ector("Brightness");
			((ScriptableRenderPass)brightnessPass).profilingSampler = profilingSampler;
			((ScriptableRenderPass)brightnessPass).requiresIntermediateTexture__BackingField = true;
			((ScriptableRenderPass)brightnessPass).renderPassEvent__BackingField = RenderPassEvent.AfterRenderingPostProcessing;
			pass = brightnessPass;
		}
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00f2: Invalid comparison between F4 and Obj
		//IL_0170: Expected VT, but got Ref
		CameraData camera = default;
		if (pass == null || !(material != null) || camera.cameraType != CameraType.Game || !camera.postProcessEnabled)
		{
			return;
		}
		Tonemapping stackHdrTonemapping = GetStackHdrTonemapping(camera);
		if (stackHdrTonemapping == null)
		{
			float num = exponent - 1f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj = num & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				return;
			}
		}
		BrightnessPass brightnessPass = pass;
		brightnessPass.exponent = exponent;
		if (stackHdrTonemapping != null)
		{
			HDROutputUtils.HDRDisplayInformation hdrDisplayInformation = camera.hdrDisplayInformation;
			object obj2 = default;
			pass.SetHdrTonemapping(stackHdrTonemapping, (HDROutputUtils.HDRDisplayInformation)(&obj2));
		}
		renderer.EnqueuePass(pass);
	}

	private static Tonemapping GetStackHdrTonemapping(CameraData camera)
	{
		//IL_0240: Expected I, but got Obj
		CameraData cameraData = default;
		if (cameraData.renderType == CameraRenderType.Base && !cameraData.resolveFinalTarget)
		{
			ref Camera camera2 = ref cameraData.camera;
			if ((object)camera2 != null)
			{
				RenderTexture targetTexture = camera2.targetTexture;
				if ((bool)targetTexture || !cameraData.isHdrEnabled || !cameraData.allowHDROutput)
				{
					goto IL_026f;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE3C0");
				HDROutputSettings hDROutputSettings = default;
				if (hDROutputSettings != null)
				{
					if (!hDROutputSettings.available)
					{
						goto IL_026f;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE3C0");
					HDROutputSettings hDROutputSettings2 = default;
					if (hDROutputSettings2 != null)
					{
						if (!hDROutputSettings2.active)
						{
							goto IL_026f;
						}
						VolumeManager instance = VolumeManager.instance;
						if (instance != null && instance.stack__BackingField != null)
						{
							Tonemapping component = instance.stack__BackingField.GetComponent<Tonemapping>();
							if ((object)component != null)
							{
								TonemappingModeParameter mode = component.mode;
								if (component.mode != null)
								{
									nint num = (nint)mode;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v323 @ rdx_v13 (Il2CppClass<UnityEngine.Rendering.Universal.TonemappingModeParameter>)+210] (should have been resolved before IL gen)");
									object obj = default;
									if ((nint)obj == 1)
									{
										return component;
									}
									goto IL_026f;
								}
							}
						}
					}
				}
			}
			return (Tonemapping)(object)new NullReferenceException();
		}
		goto IL_026f;
		IL_026f:
		return null;
	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy(material);
		material = null;
	}
}
