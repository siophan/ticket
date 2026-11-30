using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Effects;

public class ShineSweep : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static DOGetter<float> _003C_003E9__16_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Effects.ShineSweep+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal float _003CPlay_003Eb__16_0()
		{
			//IL_0006: Expected F4, but got I4
			return 0f;
		}
	}

	private static readonly int ShineLocationId;

	private static readonly int BaseMapId;

	private Material shineMaterial;

	private float duration = 0.9f;

	private Ease ease = Ease.Linear;

	private Renderer shinyRenderer;

	private Material[] ownMaterials;

	private MaterialPropertyBlock shineProperties;

	private Tween sweep;

	public bool IsPlaying
	{
		get
		{
			bool flag = (nint)ownMaterials < 0;
			bool flag2 = ownMaterials == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private Renderer ShinyRenderer
	{
		get
		{
			if ((bool)shinyRenderer)
			{
				return shinyRenderer;
			}
			return shinyRenderer = GetComponent<Renderer>();
		}
	}

	private int ShineMaterialIndex
	{
		get
		{
			//IL_003e: Expected I4, but got Obj
			Material[] array = ownMaterials;
			if (ownMaterials != null)
			{
				return array.Length;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void OnDisable()
	{
		StopNow();
	}

	public void Play()
	{
		//IL_0166: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0029: Expected I4, but got Obj
		//IL_006a: Expected I, but got Obj
		//IL_017b: Expected Obj, but got I
		//IL_018b: Expected Obj, but got I
		//IL_0096: Expected I, but got Obj
		//IL_00a6: Expected Obj, but got I
		StopNow();
		AddShineMaterial();
		nint num = (nint)typeof(ShineSweep);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rdx_v4 (Il2CppClass<GameScripts.Effects.ShineSweep>)+98]");
		object obj = 0;
		shineProperties.SetFloatImpl((int)obj, 0f);
		Renderer renderer = ShinyRenderer;
		Material[] array = ownMaterials;
		renderer.Internal_SetPropertyBlockMaterialIndex(shineProperties, array.Length);
		nint num2 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rcx_v11 (Il2CppClass<GameScripts.Effects.ShineSweep+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v12+8]");
		DOGetter<float> getter = (DOGetter<float>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v12+8]");
		if ((nint)0 == 0)
		{
			DOGetter<float> dOGetter = () =>
			{
				//IL_0006: Expected F4, but got I4
				return 0f;
			};
			nint num3 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ rax_v28 (Il2CppClass<GameScripts.Effects.ShineSweep+<>c>)+98]");
			object obj2 = 0;
			getter = dOGetter;
		}
		DOSetter<float> setter = ApplyShineLocation;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, 1f, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenCallback tweenCallback = StopNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		sweep = tween;
	}

	private void AddShineMaterial()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0068: Expected Obj, but got I
		//IL_0105: Expected Obj, but got I4
		//IL_0169: Expected I, but got Obj
		//IL_0179: Expected Obj, but got I
		//IL_0407: Expected Obj, but got I
		//IL_02e0: Expected Obj, but got I
		//IL_0362: Expected Obj, but got I
		Renderer renderer = ShinyRenderer;
		bool flag = (object)renderer == null;
		Array array = null;
		ShineSweep shineSweep = this;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA3120");
			shineSweep = (ShineSweep)(this + 56);
			Material[] array2 = default;
			ownMaterials = array2;
			array = ownMaterials;
			if (ownMaterials != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rdx_v3 (System.Array)+18]");
				array = (Array)((nint)0 + (nint)1);
				Material[] array3 = new Material[(object)array];
				bool flag2 = ownMaterials == null;
				shineSweep = (ShineSweep)(object)ownMaterials;
				if (!flag2)
				{
					ownMaterials.CopyTo(array3, 0);
					Material[] array4 = ownMaterials;
					bool flag3 = ownMaterials == null;
					int num = 0;
					Material material = null;
					array = array3;
					shineSweep = (ShineSweep)(object)ownMaterials;
					if (!flag3)
					{
						object obj = array4.Length;
						bool flag4 = array3 == null;
						num = 0;
						material = null;
						array = array3;
						shineSweep = (ShineSweep)(object)ownMaterials;
						if (!flag4)
						{
							if ((object)shineMaterial != null)
							{
								nint num2 = (nint)array3;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v322 @ rdx_v22 (Il2CppClass<System.Array>)+40]");
								array = (Array)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
								object obj2 = default;
								bool flag5 = obj2 == null;
								num = 0;
								material = null;
								shineSweep = (ShineSweep)(object)shineMaterial;
								if (flag5)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
									object obj3 = default;
									throw obj3;
								}
							}
							array3[obj] = shineMaterial;
							Renderer renderer2 = ShinyRenderer;
							bool flag6 = (object)renderer2 == null;
							num = 0;
							material = null;
							array = null;
							shineSweep = this;
							if (!flag6)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA38A0");
								bool flag7 = shineProperties != null;
								array = array3;
								if (!flag7)
								{
									array = (Array)(object)(shineProperties = new MaterialPropertyBlock());
								}
								bool flag8 = shineProperties == null;
								num = 0;
								material = null;
								shineSweep = (ShineSweep)(object)shineProperties;
								if (!flag8)
								{
									shineProperties.Clear();
									shineSweep = (ShineSweep)(object)typeof(ShineSweep);
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ rcx_v4 (GameScripts.Effects.ShineSweep)+98]");
									object obj4 = 0;
									Material[] array5 = ownMaterials;
									bool flag9 = ownMaterials == null;
									num = 0;
									material = null;
									array = null;
									if (!flag9)
									{
										material = array5[0];
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ rcx_v4 (GameScripts.Effects.ShineSweep)+98]");
										object obj5 = 0;
										bool flag10 = (object)array5[0] == null;
										num = 0;
										array = null;
										if (!flag10)
										{
											Material material2 = array5[0];
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v24+4]");
											Texture texture = material2.GetTexture(0);
											bool flag11 = shineProperties == null;
											num = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v24+4]");
											array = (Array)0;
											shineSweep = (ShineSweep)(object)array5[0];
											if (!flag11)
											{
												MaterialPropertyBlock materialPropertyBlock = shineProperties;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v22+4]");
												materialPropertyBlock.SetTextureImpl(0, texture);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private void ApplyShineLocation(float location)
	{
		//IL_006a: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0028: Expected I4, but got Obj
		nint num = (nint)typeof(ShineSweep);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdx_v2 (Il2CppClass<GameScripts.Effects.ShineSweep>)+98]");
		object obj = 0;
		shineProperties.SetFloatImpl((int)obj, location);
		Renderer renderer = ShinyRenderer;
		Material[] array = ownMaterials;
		renderer.Internal_SetPropertyBlockMaterialIndex(shineProperties, array.Length);
	}

	private void StopNow()
	{
		if (sweep != null)
		{
			TweenExtensions.Kill(sweep);
		}
		sweep = null;
		if ((nint)ownMaterials > 0)
		{
			Renderer renderer = ShinyRenderer;
			Material[] array = ownMaterials;
			renderer.Internal_SetPropertyBlockMaterialIndex((MaterialPropertyBlock)null, array.Length);
			Renderer renderer2 = ShinyRenderer;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA38A0");
			ownMaterials = null;
		}
	}

	static ShineSweep()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		//IL_0055: Expected I, but got Obj
		//IL_0065: Expected Obj, but got I
		int num = Shader.PropertyToID("_ShineLocation");
		nint num2 = (nint)typeof(ShineSweep);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Effects.ShineSweep>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_BaseMap");
		nint num4 = (nint)typeof(ShineSweep);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v5 (Il2CppClass<GameScripts.Effects.ShineSweep>)+98]");
		object obj2 = 0;
	}
}
