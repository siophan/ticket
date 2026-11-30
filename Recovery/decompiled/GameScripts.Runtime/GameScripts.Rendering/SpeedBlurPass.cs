using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class SpeedBlurPass : ScriptableRenderPass
{
	private class PassData
	{
		public Material Material;

		public TextureHandle Source;

		public float Strength;

		public Vector2 Clear;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__9_0;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__10_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CBlur_003Eb__9_0(PassData data, RasterGraphContext context)
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			//IL_0043: Expected I4, but got Obj
			//IL_0056: Expected I, but got Obj
			//IL_0066: Expected Obj, but got I
			//IL_0084: Expected VT, but got Ref
			//IL_0093: Expected VT, but got Ref
			//IL_00bf: Expected VT, but got Ref
			nint num = (nint)typeof(SpeedBlurPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v3 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
			object obj = 0;
			data.Material.SetFloatImpl((int)obj, data.Strength);
			nint num2 = (nint)typeof(SpeedBlurPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rax_v6 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
			object obj2 = 0;
			Material material = data.Material;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rdx_v6+4]");
			TextureHandle textureHandle = default;
			material.SetVector(0, (Vector4)(&textureHandle));
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}

		internal unsafe void _003CCopyBack_003Eb__10_0(PassData data, RasterGraphContext context)
		{
			//IL_0014: Expected VT, but got Ref
			//IL_003c: Expected VT, but got Ref
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			bool bilinear = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), 0f, bilinear);
		}
	}

	private static readonly int StrengthId;

	private static readonly int ClearId;

	private static readonly Vector4 FullscreenScaleBias;

	private readonly Material material;

	private float strength;

	private Vector2 clear;

	public SpeedBlurPass(Material material)
	{
		this.material = material;
		ProfilingSampler profilingSampler = new ProfilingSampler("Speed Blur");
		profilingSampler._002Ector("Speed Blur");
		base.profilingSampler = profilingSampler;
		base.requiresIntermediateTexture__BackingField = true;
	}

	public void Setup(SpeedBlur blur)
	{
		//IL_001a: Expected I, but got Obj
		//IL_003e: Expected I, but got Obj
		//IL_007b: Expected I, but got Obj
		//IL_009f: Expected I, but got Obj
		//IL_00b3: Expected VT, but got F4
		ClampedFloatParameter intensity = blur.intensity;
		nint num = (nint)intensity;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v96 @ rdx_v2 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		ClampedFloatParameter length = blur.length;
		nint num2 = (nint)length;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ rdx_v4 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		object obj = default;
		float num3 = (strength = (float)obj * (float)obj);
		ClampedFloatParameter clearRadius = blur.clearRadius;
		nint num4 = (nint)clearRadius;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v122 @ rdx_v6 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		ClampedFloatParameter clearFalloff = blur.clearFalloff;
		nint num5 = (nint)clearFalloff;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v124 @ rdx_v8 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		clear = (Vector2)num3;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0152: Expected I, but got Obj
		//IL_0184: Expected Obj, but got I
		//IL_00eb: Expected VT, but got Ref
		//IL_00fe: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		UniversalResourceData universalResourceData = frameData.Get<UniversalResourceData>();
		if (universalResourceData.isActiveTargetBackBuffer)
		{
			return;
		}
		TextureHandle activeColorTexture = universalResourceData.activeColorTexture;
		nint num = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj3 = default;
		if (obj3 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rax_v13 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
			object obj4 = 0;
			if (obj3 == obj4)
			{
				TextureHandle texture = default;
				TextureDesc textureDesc = renderGraph.GetTextureDesc(ref texture);
				_ = textureDesc.format;
				_ = textureDesc.enableRandomWrite;
				_ = textureDesc.bindTextureMS;
				_ = textureDesc.name;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ rax_v15 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+60]");
				_ = 0;
				_ = 1;
				_ = 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ rax_v15 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
				_ = 0;
				_ = 0;
				TextureDesc desc = default;
				TextureHandle textureHandle = renderGraph.CreateTexture(ref desc);
				TextureHandle source = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 32));
				UnityEngine.Rendering.RenderGraphModule.ResourceHandle resourceHandle = default;
				Blur(renderGraph, source, (TextureHandle)(&resourceHandle));
				object obj5 = default;
				CopyBack(renderGraph, (TextureHandle)(&obj5), (TextureHandle)(&resourceHandle));
			}
		}
	}

	private unsafe void Blur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
	{
		//IL_00f8: Expected I, but got Obj
		//IL_01ad: Expected I, but got Obj
		//IL_0146: Expected Obj, but got I
		//IL_014f: Expected Obj, but got I4
		//IL_0351: Expected Obj, but got I
		//IL_0361: Expected Obj, but got I
		//IL_0384: Expected Obj, but got I4
		//IL_0286: Expected Obj, but got I
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_01d9: Expected I, but got Obj
		//IL_01e9: Expected Obj, but got I
		//IL_01fc: Expected I, but got Obj
		//IL_0223: Expected Obj, but got I4
		ProfilingSampler profilingSampler = base.profilingSampler;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		object obj = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 16;
			if (num != 0)
			{
				_ = source.handle;
				if (num != 0)
				{
					_ = strength;
					if (num != 0)
					{
						_ = clear;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Rendering.SpeedBlurPass)+70]");
						_ = 0;
						if (obj != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
							bool flag = obj == null;
							num2 = unchecked((nint)null);
							if (!flag)
							{
								object obj2 = obj;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ r9_v10+126]");
								if ((nint)0 >= (nint)0)
								{
									goto IL_0186;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ r9_v10+90]");
								object obj3 = 0;
								object obj4 = 0;
								while (true)
								{
									object obj5 = obj4 + obj4;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v454 @ r8_v19+v459 @ rax_v46*8]");
									if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
									{
										break;
									}
									obj4++;
									object obj6 = obj4;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ r9_v10+126]");
									if ((nint)obj6 < 0)
									{
										continue;
									}
									goto IL_0186;
								}
								object obj7 = obj4 + obj4;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v454 @ r8_v19+8+v514 @ rcx_v32*8]");
								object obj8 = (nint)0 + (nint)19;
								object obj9 = obj8 << 4;
								object obj10 = obj9 + obj2;
								goto IL_0195;
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
		IL_0186:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0195;
		IL_0195:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v511 @ rax_v26] (should have been resolved before IL gen)");
		nint num3 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ rcx_v20 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ rax_v30+8]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ rax_v30+8]");
		bool flag2 = (nint)0 != 0;
		object obj11 = 2;
		if (!flag2)
		{
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
			{
				//IL_0013: Expected I, but got Obj
				//IL_0028: Expected Obj, but got I
				//IL_0043: Expected I4, but got Obj
				//IL_0056: Expected I, but got Obj
				//IL_0066: Expected Obj, but got I
				//IL_0084: Expected VT, but got Ref
				//IL_0093: Expected VT, but got Ref
				//IL_00bf: Expected VT, but got Ref
				nint num6 = (nint)typeof(SpeedBlurPass);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v3 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
				object obj13 = 0;
				data.Material.SetFloatImpl((int)obj13, data.Strength);
				nint num7 = (nint)typeof(SpeedBlurPass);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rax_v6 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
				object obj14 = 0;
				Material material = data.Material;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rdx_v6+4]");
				TextureHandle textureHandle = default;
				material.SetVector(0, (Vector4)(&textureHandle));
				RTHandle source2 = (TextureHandle)(&textureHandle);
				int pass = default;
				Blitter.BlitTexture(context.cmd, source2, (Vector4)(&textureHandle), data.Material, pass);
			};
			nint num4 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rax_v38 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass+<>c>)+98]");
			object obj12 = 0;
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v583 @ rax_v39 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass+<>c>)+98]");
			num3 = (nint)0 + (nint)8;
			baseRenderFunc = baseRenderFunc2;
			obj11 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private unsafe void CopyBack(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
	{
		//IL_0126: Expected I, but got Obj
		//IL_00bf: Expected Obj, but got I
		//IL_00c8: Expected Obj, but got I4
		//IL_0287: Expected Obj, but got I
		//IL_0297: Expected Obj, but got I
		//IL_02ba: Expected Obj, but got I4
		//IL_01dd: Expected Obj, but got I
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_0152: Expected I, but got Obj
		//IL_0162: Expected Obj, but got I
		//IL_017a: Expected Obj, but got I4
		ProfilingSampler profilingSampler = base.profilingSampler;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		object obj = default;
		object obj2 = default;
		if (obj != null)
		{
			_ = source.handle;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
				bool flag = obj2 == null;
				RenderGraph renderGraph2 = null;
				if (!flag)
				{
					object obj3 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ r9_v7+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00ff;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ r9_v7+90]");
					object obj4 = 0;
					object obj5 = 0;
					while (true)
					{
						object obj6 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ r8_v16+v344 @ rax_v37*8]");
						if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
						{
							break;
						}
						obj5++;
						object obj7 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ r9_v7+126]");
						if ((nint)obj7 < 0)
						{
							continue;
						}
						goto IL_00ff;
					}
					object obj8 = obj5 + obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ r8_v16+8+v399 @ rcx_v27*8]");
					object obj9 = (nint)0 + (nint)19;
					object obj10 = obj9 << 4;
					object obj11 = obj10 + obj3;
					goto IL_010e;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
		IL_010e:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v396 @ rax_v17] (should have been resolved before IL gen)");
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rcx_v14 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v438 @ rax_v21+10]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v438 @ rax_v21+10]");
		bool flag2 = (nint)0 != 0;
		object obj12 = 2;
		if (!flag2)
		{
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
			{
				//IL_0014: Expected VT, but got Ref
				//IL_003c: Expected VT, but got Ref
				TextureHandle textureHandle = default;
				RTHandle source2 = (TextureHandle)(&textureHandle);
				bool bilinear = default;
				Blitter.BlitTexture(context.cmd, source2, (Vector4)(&textureHandle), 0f, bilinear);
			};
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v466 @ rax_v29 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass+<>c>)+98]");
			object obj13 = 0;
			baseRenderFunc = baseRenderFunc2;
			obj12 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_00ff:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_010e;
	}

	static SpeedBlurPass()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		//IL_0055: Expected I, but got Obj
		//IL_0065: Expected Obj, but got I
		//IL_0078: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I
		int num = Shader.PropertyToID("_SpeedBlurStrength");
		nint num2 = (nint)typeof(SpeedBlurPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_SpeedBlurClear");
		nint num4 = (nint)typeof(SpeedBlurPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v5 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
		object obj2 = 0;
		nint num5 = (nint)typeof(SpeedBlurPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v4 (Il2CppClass<GameScripts.Rendering.SpeedBlurPass>)+98]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A60]");
		_ = 0;
	}
}
