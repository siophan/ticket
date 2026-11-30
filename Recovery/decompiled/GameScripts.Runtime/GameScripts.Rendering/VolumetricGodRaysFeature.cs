using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class VolumetricGodRaysFeature : ScriptableRendererFeature
{
	private Shader shader;

	private VolumetricGodRaysSettings settings;

	private Material material;

	private VolumetricGodRaysPass pass;

	public override void Create()
	{
		if (shader != null)
		{
			Material material = CoreUtils.CreateEngineMaterial(shader);
			this.material = material;
			VolumetricGodRaysPass volumetricGodRaysPass = (VolumetricGodRaysPass)new ScriptableRenderPass();
			ProfilingSampler profilingSampler = new ProfilingSampler("Volumetric God Rays");
			volumetricGodRaysPass.profilingSampler = profilingSampler;
			volumetricGodRaysPass.material = this.material;
			volumetricGodRaysPass.settings = settings;
			pass = volumetricGodRaysPass;
		}
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_0036: Expected VT, but got Ref
		//IL_003f: Expected Ref, but got VT
		//IL_0095: Expected VT, but got Ref
		//IL_009e: Expected Ref, but got VT
		//IL_020f: Expected VT, but got Ref
		//IL_0218: Expected Ref, but got VT
		if (pass == null || !(material != null))
		{
			return;
		}
		CameraData cameraData = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		ref CameraType cameraType = ref ((CameraData*)cameraData)->cameraType;
		if (cameraType == CameraType.Preview || cameraType == CameraType.Reflection)
		{
			return;
		}
		CameraData cameraData2 = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		if (((CameraData*)cameraData2)->renderType == CameraRenderType.Overlay)
		{
			return;
		}
		ShadowData shadowData = (ShadowData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 24));
		LightData lightData = default;
		if (((ShadowData*)shadowData)->supportsMainLightShadows && lightData.mainLightIndex >= 0)
		{
			ref NativeArray<VisibleLight> visibleLights = ref lightData.visibleLights;
			ref int mainLightIndex = ref lightData.mainLightIndex;
			VisibleLight visibleLight = default;
			Light light = visibleLight.light;
			if (light != null && light.shadows != LightShadows.None)
			{
				VolumetricGodRaysSettings volumetricGodRaysSettings = settings;
				VolumetricGodRaysPass volumetricGodRaysPass = pass;
				((ScriptableRenderPass)volumetricGodRaysPass).renderPassEvent__BackingField = volumetricGodRaysSettings.RenderEvent__BackingField;
				VolumetricGodRaysPass volumetricGodRaysPass2 = pass;
				((ScriptableRenderPass)volumetricGodRaysPass2).m_Input = ScriptableRenderPassInput.Depth;
				renderer.EnqueuePass(pass);
			}
		}
	}

	private unsafe static bool HasShadowedMainLight(ref RenderingData renderingData)
	{
		//IL_00f8: Expected VT, but got Ref
		//IL_0101: Expected Ref, but got VT
		//IL_00e9: Expected I4, but got Obj
		ShadowData shadowData = (ShadowData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 24));
		LightData lightData = default;
		if (((ShadowData*)shadowData)->supportsMainLightShadows && lightData.mainLightIndex >= 0)
		{
			ref NativeArray<VisibleLight> visibleLights = ref lightData.visibleLights;
			ref int mainLightIndex = ref lightData.mainLightIndex;
			VisibleLight visibleLight = default;
			Light light = visibleLight.light;
			if (light != null)
			{
				if ((object)light != null)
				{
					LightShadows shadows = light.shadows;
					bool flag = shadows == LightShadows.None;
					return !flag;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}
		return false;
	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy(material);
		material = null;
	}

	public VolumetricGodRaysFeature()
	{
		//IL_009a: Expected VT, but got I
		VolumetricGodRaysSettings volumetricGodRaysSettings = new VolumetricGodRaysSettings
		{
			RenderEvent__BackingField = RenderPassEvent.BeforeRenderingTransparents,
			Downsample__BackingField = 2,
			StepCount__BackingField = 40,
			Density__BackingField = 0.01f,
			Intensity__BackingField = 1f,
			Scattering__BackingField = 0.45f,
			MaxDistance__BackingField = 30f,
			HeightFalloff__BackingField = 0.08f
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		volumetricGodRaysSettings.Tint__BackingField = (Color)0;
		volumetricGodRaysSettings.BlurSize__BackingField = 1f;
		settings = volumetricGodRaysSettings;
		base._002Ector();
	}
}
