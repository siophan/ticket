using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class InFocusFeature : ScriptableRendererFeature
{
	private Shader shader;

	private RenderingLayerMask layer;

	private Material material;

	private InFocusPass pass;

	public override void Create()
	{
		//IL_00bb: Expected I4, but got VT
		if (shader != null)
		{
			Material material = CoreUtils.CreateEngineMaterial(shader);
			this.material = material;
			InFocusPass inFocusPass = (InFocusPass)new ScriptableRenderPass();
			inFocusPass.material = this.material;
			inFocusPass.layer = (uint)(int)layer;
			ProfilingSampler profilingSampler = new ProfilingSampler("In Focus");
			profilingSampler._002Ector("In Focus");
			((ScriptableRenderPass)inFocusPass).profilingSampler = profilingSampler;
			((ScriptableRenderPass)inFocusPass).renderPassEvent__BackingField = RenderPassEvent.BeforeRenderingPostProcessing;
			pass = inFocusPass;
		}
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_0036: Expected VT, but got Ref
		//IL_003f: Expected Ref, but got VT
		//IL_0073: Expected VT, but got Ref
		//IL_007c: Expected Ref, but got VT
		//IL_00f8: Expected I, but got Obj
		//IL_0146: Expected I, but got Obj
		if (pass == null || !(material != null))
		{
			return;
		}
		CameraData cameraData = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		if (!((CameraData*)cameraData)->postProcessEnabled)
		{
			return;
		}
		CameraData cameraData2 = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		if (((CameraData*)cameraData2)->isSceneViewCamera)
		{
			return;
		}
		VolumeManager instance = VolumeManager.instance;
		DepthOfField component = instance.stack__BackingField.GetComponent<DepthOfField>();
		if (component.IsActive())
		{
			DepthOfFieldModeParameter mode = component.mode;
			nint num = (nint)mode;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v308 @ rdx_v9 (Il2CppClass<UnityEngine.Rendering.Universal.DepthOfFieldModeParameter>)+210] (should have been resolved before IL gen)");
			object obj = default;
			if ((nint)obj == 2)
			{
				MinFloatParameter focusDistance = component.focusDistance;
				InFocusPass inFocusPass = pass;
				nint num2 = (nint)focusDistance;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ rdx_v11 (Il2CppClass<UnityEngine.Rendering.MinFloatParameter>)+210] (should have been resolved before IL gen)");
				float focusDistance2 = default;
				inFocusPass.focusDistance = focusDistance2;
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
