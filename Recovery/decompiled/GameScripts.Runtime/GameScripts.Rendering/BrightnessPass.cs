using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class BrightnessPass : ScriptableRenderPass
{
	private class PassData
	{
		public float Exponent;

		public Vector4 HdrLuminance;

		public float HdrHueShift;

		public Material Material;

		public TextureHandle Source;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__15_0;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__16_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.BrightnessPass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CBrighten_003Eb__15_0(PassData data, RasterGraphContext context)
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			//IL_0043: Expected I4, but got Obj
			//IL_0056: Expected I, but got Obj
			//IL_0066: Expected Obj, but got I
			//IL_0084: Expected VT, but got Ref
			//IL_0097: Expected I, but got Obj
			//IL_00a7: Expected Obj, but got I
			//IL_00d9: Expected VT, but got Ref
			//IL_0105: Expected VT, but got Ref
			nint num = (nint)typeof(BrightnessPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rdx_v3 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
			object obj = 0;
			data.Material.SetFloatImpl((int)obj, data.Exponent);
			nint num2 = (nint)typeof(BrightnessPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rax_v6 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
			object obj2 = 0;
			Material material = data.Material;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rdx_v6+4]");
			TextureHandle textureHandle = default;
			material.SetVector(0, (Vector4)(&textureHandle));
			nint num3 = (nint)typeof(BrightnessPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rax_v8 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
			object obj3 = 0;
			Material material2 = data.Material;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ rdx_v8+8]");
			material2.SetFloatImpl(0, data.HdrHueShift);
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}

		internal unsafe void _003CCopyBack_003Eb__16_0(PassData data, RasterGraphContext context)
		{
			//IL_0014: Expected VT, but got Ref
			//IL_003c: Expected VT, but got Ref
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			bool bilinear = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), 0f, bilinear);
		}
	}

	private const int PqMaxNits = 10000;

	private static readonly int ExponentId;

	private static readonly int HdrLuminanceId;

	private static readonly int HdrHueShiftId;

	private static readonly Vector4 FullscreenScaleBias;

	private readonly Material material;

	private Tonemapping sceneTonemapping;

	private Vector4 hdrLuminance;

	private float hdrHueShift;

	private float exponent;

	public BrightnessPass(Material material)
	{
		this.material = material;
		ProfilingSampler profilingSampler = new ProfilingSampler("Brightness");
		profilingSampler._002Ector("Brightness");
		base.profilingSampler = profilingSampler;
		base.requiresIntermediateTexture__BackingField = true;
	}

	public void SetExponent(float exponent)
	{
		this.exponent = exponent;
	}

	public void SetHdrTonemapping(Tonemapping tonemapping, HDROutputUtils.HDRDisplayInformation display)
	{
		//IL_0029: Expected I, but got Obj
		//IL_00ae: Expected I, but got Obj
		//IL_006b: Invalid comparison between F4 and I4
		//IL_00cd: Expected I, but got Obj
		//IL_0150: Expected I, but got Obj
		//IL_0107: Expected Obj, but got I4
		//IL_016f: Expected I, but got Obj
		//IL_0131: Expected F4, but got I4
		//IL_01f1: Expected I, but got Obj
		//IL_01b7: Expected F4, but got I4
		//IL_0208: Expected I, but got Obj
		//IL_01d2: Expected F4, but got I4
		//IL_022a: Expected I, but got Obj
		//IL_0267: Expected I, but got Obj
		//IL_0277: Expected Obj, but got I
		//IL_0287: Expected Obj, but got I
		sceneTonemapping = tonemapping;
		BoolParameter detectPaperWhite = tonemapping.detectPaperWhite;
		nint num = (nint)detectPaperWhite;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v211 @ rdx_v2 (Il2CppClass<UnityEngine.Rendering.BoolParameter>)+210] (should have been resolved before IL gen)");
		object obj = default;
		float num2 = default;
		float num3;
		if (obj != null)
		{
			num2 = display.paperWhiteNits;
			if (display.paperWhiteNits > 0f)
			{
				num3 = display.paperWhiteNits;
				goto IL_0291;
			}
		}
		ClampedFloatParameter paperWhite = tonemapping.paperWhite;
		nint num4 = (nint)paperWhite;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v283 @ rdx_v20 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		num3 = num2;
		goto IL_0291;
		IL_0291:
		object obj2 = default;
		object obj4 = default;
		Vector4 vector = default;
		ClampedFloatParameter hueShiftAmount = default;
		float num12 = default;
		while (true)
		{
			BoolParameter detectBrightnessLimits = tonemapping.detectBrightnessLimits;
			nint num5 = (nint)detectBrightnessLimits;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v299 @ rdx_v5 (Il2CppClass<UnityEngine.Rendering.BoolParameter>)+210] (should have been resolved before IL gen)");
			float num6;
			if (obj2 != null)
			{
				object obj3 = display.maxToneMapLuminance - 1;
				if ((nint)obj3 <= 9998)
				{
					num6 = display.maxToneMapLuminance;
					goto IL_02a3;
				}
			}
			ClampedFloatParameter maxNits = tonemapping.maxNits;
			nint num7 = (nint)maxNits;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v339 @ rdx_v18 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
			num6 = num2;
			goto IL_02a3;
			IL_02a3:
			BoolParameter detectBrightnessLimits2 = tonemapping.detectBrightnessLimits;
			nint num8 = (nint)detectBrightnessLimits2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v355 @ rdx_v8 (Il2CppClass<UnityEngine.Rendering.BoolParameter>)+210] (should have been resolved before IL gen)");
			if (obj4 != null)
			{
				bool flag = display.minToneMapLuminance < 0;
				num2 = display.minToneMapLuminance;
				if (!flag)
				{
					num2 = display.minToneMapLuminance;
					goto IL_02b5;
				}
			}
			ClampedFloatParameter minNits = tonemapping.minNits;
			nint num9 = (nint)minNits;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v393 @ rdx_v16 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
			goto IL_02b5;
			IL_02b5:
			NeutralRangeReductionModeParameter neutralHDRRangeReductionMode = tonemapping.neutralHDRRangeReductionMode;
			nint num10 = (nint)neutralHDRRangeReductionMode;
			if (!(num6 < num3))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v409 @ rdx_v11 (Il2CppClass<UnityEngine.Rendering.Universal.NeutralRangeReductionModeParameter>)+210] (should have been resolved before IL gen)");
				hdrLuminance = vector;
				hueShiftAmount = tonemapping.hueShiftAmount;
			}
			nint num11 = (nint)hueShiftAmount;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v446 @ rdx_v13 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
			Tonemapping tonemapping2 = sceneTonemapping;
			hdrHueShift = num12;
			TonemappingModeParameter mode = tonemapping2.mode;
			nint num13 = (nint)mode;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ r8_v1 (Il2CppClass<UnityEngine.Rendering.Universal.TonemappingModeParameter>)+220]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ r8_v1 (Il2CppClass<UnityEngine.Rendering.Universal.TonemappingModeParameter>)+228]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v274 @ rax_v17 (should have been resolved before IL gen)");
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		//IL_007b: Expected I, but got Obj
		//IL_008b: Expected Obj, but got I
		//IL_00a0: Expected VT, but got Obj
		//IL_0057: Expected I, but got Obj
		if (sceneTonemapping != null)
		{
			Tonemapping tonemapping = sceneTonemapping;
			TonemappingModeParameter mode = tonemapping.mode;
			nint num = (nint)mode;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v133 @ r8_v3 (Il2CppClass<UnityEngine.Rendering.Universal.TonemappingModeParameter>)+220] (should have been resolved before IL gen)");
			sceneTonemapping = null;
		}
		nint num2 = (nint)typeof(Vector4);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v5 (Il2CppClass<UnityEngine.Vector4>)+98]");
		object obj = 0;
		hdrHueShift = 0f;
		hdrLuminance = (Vector4)obj;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0152: Expected I, but got Obj
		//IL_0184: Expected Obj, but got I
		//IL_00e6: Expected VT, but got Ref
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
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ rax_v15 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
				_ = 0;
				_ = 0;
				TextureDesc desc = default;
				TextureHandle textureHandle = renderGraph.CreateTexture(ref desc);
				TextureHandle source = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 32));
				UnityEngine.Rendering.RenderGraphModule.ResourceHandle resourceHandle = default;
				Brighten(renderGraph, source, (TextureHandle)(&resourceHandle));
				object obj5 = default;
				CopyBack(renderGraph, (TextureHandle)(&obj5), (TextureHandle)(&resourceHandle));
			}
		}
	}

	private unsafe void Brighten(RenderGraph renderGraph, TextureHandle source, TextureHandle destination)
	{
		//IL_010f: Expected I, but got Obj
		//IL_01c4: Expected I, but got Obj
		//IL_015d: Expected Obj, but got I
		//IL_0166: Expected Obj, but got I4
		//IL_0373: Expected Obj, but got I
		//IL_0383: Expected Obj, but got I
		//IL_03a6: Expected Obj, but got I4
		//IL_029d: Expected Obj, but got I
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_01f0: Expected I, but got Obj
		//IL_0200: Expected Obj, but got I
		//IL_0213: Expected I, but got Obj
		//IL_023a: Expected Obj, but got I4
		ProfilingSampler profilingSampler = base.profilingSampler;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		object obj = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 40;
			if (num != 0)
			{
				_ = source.handle;
				if (num != 0)
				{
					_ = exponent;
					if (num != 0)
					{
						_ = hdrLuminance;
						if (num != 0)
						{
							_ = hdrHueShift;
							if (obj != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
								bool flag = obj == null;
								num2 = unchecked((nint)null);
								if (!flag)
								{
									object obj2 = obj;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v457 @ r9_v11+126]");
									if ((nint)0 >= (nint)0)
									{
										goto IL_019d;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v457 @ r9_v11+90]");
									object obj3 = 0;
									object obj4 = 0;
									while (true)
									{
										object obj5 = obj4 + obj4;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ r8_v20+v493 @ rax_v49*8]");
										if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
										{
											break;
										}
										obj4++;
										object obj6 = obj4;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v457 @ r9_v11+126]");
										if ((nint)obj6 < 0)
										{
											continue;
										}
										goto IL_019d;
									}
									object obj7 = obj4 + obj4;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ r8_v20+8+v548 @ rcx_v33*8]");
									object obj8 = (nint)0 + (nint)19;
									object obj9 = obj8 << 4;
									object obj10 = obj9 + obj2;
									goto IL_01ac;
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
		}
		throw new NullReferenceException();
		IL_01ac:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v545 @ rax_v29] (should have been resolved before IL gen)");
		nint num3 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ rcx_v21 (Il2CppClass<GameScripts.Rendering.BrightnessPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v587 @ rax_v33+8]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v587 @ rax_v33+8]");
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
				//IL_0097: Expected I, but got Obj
				//IL_00a7: Expected Obj, but got I
				//IL_00d9: Expected VT, but got Ref
				//IL_0105: Expected VT, but got Ref
				nint num6 = (nint)typeof(BrightnessPass);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rdx_v3 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
				object obj13 = 0;
				data.Material.SetFloatImpl((int)obj13, data.Exponent);
				nint num7 = (nint)typeof(BrightnessPass);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rax_v6 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
				object obj14 = 0;
				Material material = data.Material;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rdx_v6+4]");
				TextureHandle textureHandle = default;
				material.SetVector(0, (Vector4)(&textureHandle));
				nint num8 = (nint)typeof(BrightnessPass);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rax_v8 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
				object obj15 = 0;
				Material material2 = data.Material;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ rdx_v8+8]");
				material2.SetFloatImpl(0, data.HdrHueShift);
				RTHandle source2 = (TextureHandle)(&textureHandle);
				int pass = default;
				Blitter.BlitTexture(context.cmd, source2, (Vector4)(&textureHandle), data.Material, pass);
			};
			nint num4 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v615 @ rax_v41 (Il2CppClass<GameScripts.Rendering.BrightnessPass+<>c>)+98]");
			object obj12 = 0;
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v617 @ rax_v42 (Il2CppClass<GameScripts.Rendering.BrightnessPass+<>c>)+98]");
			num3 = (nint)0 + (nint)8;
			baseRenderFunc = baseRenderFunc2;
			obj11 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_019d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01ac;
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rcx_v14 (Il2CppClass<GameScripts.Rendering.BrightnessPass+<>c>)+98]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v466 @ rax_v29 (Il2CppClass<GameScripts.Rendering.BrightnessPass+<>c>)+98]");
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

	static BrightnessPass()
	{
		//IL_0070: Expected I, but got Obj
		//IL_0080: Expected Obj, but got I
		//IL_0088: Expected Obj, but got I4
		//IL_00a4: Expected I, but got Obj
		//IL_00b4: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0036: Expected I, but got Obj
		//IL_0046: Expected Obj, but got I
		int num = Shader.PropertyToID("_BrightnessExponent");
		nint num2 = (nint)typeof(BrightnessPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_BrightnessHdrLuminance");
		nint num4 = (nint)typeof(BrightnessPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v5 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
		object obj2 = 0;
		int num5 = Shader.PropertyToID("_BrightnessHdrHueShift");
		nint num6 = (nint)typeof(BrightnessPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rcx_v7 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
		object obj3 = 0;
		nint num7 = (nint)typeof(BrightnessPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v5 (Il2CppClass<GameScripts.Rendering.BrightnessPass>)+98]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A60]");
		_ = 0;
	}
}
