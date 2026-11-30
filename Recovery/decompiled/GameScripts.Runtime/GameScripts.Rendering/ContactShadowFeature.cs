using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class ContactShadowFeature : ScriptableRendererFeature
{
	private Shader shader;

	private ContactShadowSettings settings = new ContactShadowSettings
	{
		RenderEvent__BackingField = RenderPassEvent.AfterRenderingSkybox,
		Downsample__BackingField = 2,
		Darkness__BackingField = 0.3f,
		Width__BackingField = 0.016f,
		MinReach__BackingField = 0.75f,
		MaxReach__BackingField = 6f,
		MinGap__BackingField = 0.003f,
		MaxGap__BackingField = 0.25f
	};

	private Material material;

	private ContactShadowPass pass;

	private float strength = 1f;

	public void SetStrength(float strength)
	{
		this.strength = strength;
	}

	public override void Create()
	{
		if (shader != null)
		{
			Material material = CoreUtils.CreateEngineMaterial(shader);
			this.material = material;
			ContactShadowPass contactShadowPass = (ContactShadowPass)new ScriptableRenderPass();
			ProfilingSampler profilingSampler = new ProfilingSampler("Contact Shadow");
			contactShadowPass.profilingSampler = profilingSampler;
			contactShadowPass.strength = 1f;
			contactShadowPass.material = this.material;
			contactShadowPass.settings = settings;
			pass = contactShadowPass;
		}
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_0036: Expected VT, but got Ref
		//IL_003f: Expected Ref, but got VT
		//IL_0095: Expected VT, but got Ref
		//IL_009e: Expected Ref, but got VT
		if (pass == null || !(material != null))
		{
			return;
		}
		CameraData cameraData = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		ref CameraType cameraType = ref ((CameraData*)cameraData)->cameraType;
		if (cameraType != CameraType.Preview && cameraType != CameraType.Reflection)
		{
			CameraData cameraData2 = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
			if (((CameraData*)cameraData2)->renderType != CameraRenderType.Overlay)
			{
				ContactShadowSettings contactShadowSettings = settings;
				ContactShadowPass contactShadowPass = pass;
				((ScriptableRenderPass)contactShadowPass).renderPassEvent__BackingField = contactShadowSettings.RenderEvent__BackingField;
				ContactShadowPass contactShadowPass2 = pass;
				contactShadowPass2.strength = strength;
				ContactShadowPass contactShadowPass3 = pass;
				((ScriptableRenderPass)contactShadowPass3).m_Input = ScriptableRenderPassInput.Depth;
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
