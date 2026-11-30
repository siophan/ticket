using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class SpeedBlurFeature : ScriptableRendererFeature
{
	private Shader shader;

	private Material material;

	private SpeedBlurPass pass;

	public override void Create()
	{
		if (shader != null)
		{
			Material material = CoreUtils.CreateEngineMaterial(shader);
			this.material = material;
			SpeedBlurPass speedBlurPass = (SpeedBlurPass)new ScriptableRenderPass();
			speedBlurPass.material = this.material;
			ProfilingSampler profilingSampler = new ProfilingSampler("Speed Blur");
			profilingSampler._002Ector("Speed Blur");
			((ScriptableRenderPass)speedBlurPass).profilingSampler = profilingSampler;
			((ScriptableRenderPass)speedBlurPass).requiresIntermediateTexture__BackingField = true;
			((ScriptableRenderPass)speedBlurPass).renderPassEvent__BackingField = RenderPassEvent.AfterRenderingOpaques;
			pass = speedBlurPass;
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_00ea: Expected I, but got Obj
		//IL_012e: Expected I, but got Obj
		//IL_0181: Expected I, but got Obj
		//IL_01a5: Expected I, but got Obj
		//IL_01e5: Expected I, but got Obj
		//IL_0209: Expected I, but got Obj
		//IL_0220: Expected VT, but got F4
		CameraData cameraData = default;
		if (pass == null || !(material != null) || cameraData.cameraType != CameraType.Game || !cameraData.postProcessEnabled)
		{
			return;
		}
		VolumeManager instance = VolumeManager.instance;
		SpeedBlur component = instance.stack__BackingField.GetComponent<SpeedBlur>();
		if (!(component != null))
		{
			return;
		}
		ClampedFloatParameter intensity = component.intensity;
		nint num = (nint)intensity;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v417 @ rdx_v10 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj > 0)
		{
			ClampedFloatParameter length = component.length;
			nint num2 = (nint)length;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v421 @ rdx_v12 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
			if ((nint)obj > 0)
			{
				SpeedBlurPass speedBlurPass = pass;
				ClampedFloatParameter intensity2 = component.intensity;
				nint num3 = (nint)intensity2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v425 @ rdx_v14 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
				ClampedFloatParameter length2 = component.length;
				nint num4 = (nint)length2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v427 @ rdx_v16 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
				float num5 = (speedBlurPass.strength = (float)obj * (float)obj);
				ClampedFloatParameter clearRadius = component.clearRadius;
				nint num6 = (nint)clearRadius;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v429 @ rdx_v18 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
				ClampedFloatParameter clearFalloff = component.clearFalloff;
				nint num7 = (nint)clearFalloff;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v431 @ rdx_v20 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
				speedBlurPass.clear = (Vector2)num5;
				renderer.EnqueuePass(pass);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy(material);
		material = null;
	}
}
