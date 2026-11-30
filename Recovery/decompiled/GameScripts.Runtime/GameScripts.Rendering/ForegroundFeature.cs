using System.Runtime.CompilerServices;
using GameScripts.Cameras;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class ForegroundFeature : ScriptableRendererFeature
{
	private ForegroundPass pass;

	public override void Create()
	{
		ForegroundPass foregroundPass = (ForegroundPass)new ScriptableRenderPass();
		((ScriptableRenderPass)foregroundPass).renderPassEvent__BackingField = RenderPassEvent.AfterRenderingOpaques;
		pass = foregroundPass;
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_00ac: Expected VT, but got Ref
		//IL_00b5: Expected Ref, but got VT
		CameraData cameraData = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		if (((CameraData*)cameraData)->camera.TryGetComponent<CameraForeground>(out var component) && component.IsVisible)
		{
			ForegroundPass foregroundPass = pass;
			uint layer = component.Layer;
			foregroundPass.layer = layer;
			renderer.EnqueuePass(pass);
		}
	}
}
