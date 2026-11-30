using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class VolumetricGodRaysPass : ScriptableRenderPass
{
	private class PassData
	{
		public Vector4 BlurParams;

		public Material Material;

		public int PassIndex;

		public Vector4 RayParams;

		public Vector4 RayParams2;

		public Vector4 Tint;

		public TextureHandle Source;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__13_0;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__14_0;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__15_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CRaymarch_003Eb__13_0(PassData data, RasterGraphContext context)
		{
			//IL_00f9: Expected I, but got Obj
			//IL_0015: Expected Obj, but got I
			//IL_002c: Expected VT, but got Ref
			//IL_002c: Expected I4, but got Obj
			//IL_003f: Expected I, but got Obj
			//IL_0050: Expected Obj, but got I
			//IL_006e: Expected VT, but got Ref
			//IL_0081: Expected I, but got Obj
			//IL_0091: Expected Obj, but got I
			//IL_00af: Expected VT, but got Ref
			//IL_00be: Expected VT, but got Ref
			//IL_00ea: Expected VT, but got Ref
			nint num = (nint)typeof(VolumetricGodRaysPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
			object obj = 0;
			Vector4 vector = default;
			context.cmd.SetGlobalVector((int)obj, (Vector4)(&vector));
			nint num2 = (nint)typeof(VolumetricGodRaysPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ rax_v6 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
			object obj2 = 0;
			RasterCommandBuffer cmd = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rdx_v6+4]");
			cmd.SetGlobalVector(0, (Vector4)(&vector));
			nint num3 = (nint)typeof(VolumetricGodRaysPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ rax_v8 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
			object obj3 = 0;
			RasterCommandBuffer cmd2 = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v195 @ rdx_v8+8]");
			cmd2.SetGlobalVector(0, (Vector4)(&vector));
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}

		internal unsafe void _003CBlur_003Eb__14_0(PassData data, RasterGraphContext context)
		{
			//IL_007d: Expected I, but got Obj
			//IL_0015: Expected Obj, but got I
			//IL_0033: Expected VT, but got Ref
			//IL_0042: Expected VT, but got Ref
			//IL_006e: Expected VT, but got Ref
			nint num = (nint)typeof(VolumetricGodRaysPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
			object obj = 0;
			RasterCommandBuffer cmd = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v3+C]");
			TextureHandle textureHandle = default;
			cmd.SetGlobalVector(0, (Vector4)(&textureHandle));
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}

		internal unsafe void _003CComposite_003Eb__15_0(PassData data, RasterGraphContext context)
		{
			//IL_0014: Expected VT, but got Ref
			//IL_0040: Expected VT, but got Ref
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}
	}

	private const int RaymarchPassIndex = 0;

	private const int BlurPassIndex = 1;

	private const int CompositePassIndex = 2;

	private static readonly int RayParamsId;

	private static readonly int RayParams2Id;

	private static readonly int RayTintId;

	private static readonly int BlurParamsId;

	private static readonly Vector4 FullscreenScaleBias;

	private readonly Material material;

	private readonly VolumetricGodRaysSettings settings;

	private new readonly ProfilingSampler profilingSampler;

	public VolumetricGodRaysPass(Material material, VolumetricGodRaysSettings settings)
	{
		ProfilingSampler profilingSampler = new ProfilingSampler("Volumetric God Rays");
		this.profilingSampler = profilingSampler;
		base._002Ector();
		this.material = material;
		this.settings = settings;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_0008: Expected VT, but got Ref
		//IL_0253: Expected I, but got Obj
		//IL_0285: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected I4, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected I4, but got Unknown
		//IL_0187: Expected VT, but got Ref
		//IL_019e: Expected VT, but got Ref
		//IL_01b0: Expected native int or pointer, but got VT
		//IL_01cb: Expected VT, but got Ref
		//IL_01cb: Expected VT, but got Ref
		//IL_01de: Expected VT, but got Ref
		//IL_01fe: Expected VT, but got Ref
		//IL_0210: Expected VT, but got Ref
		//IL_0210: Expected VT, but got Ref
		object obj = default;
		TextureHandle textureHandle = (TextureHandle)(&obj);
		_ = 0;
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
		TextureHandle cameraDepthTexture = universalResourceData.cameraDepthTexture;
		nint num = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj2 = default;
		if (obj2 == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v518 @ rax_v16 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
		object obj3 = 0;
		if (obj2 != obj3)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BACE0");
		object obj4 = default;
		if (obj4 != null)
		{
			TextureHandle texture = default;
			TextureDesc textureDesc = renderGraph.GetTextureDesc(ref texture);
			VolumetricGodRaysSettings volumetricGodRaysSettings = settings;
			_ = textureDesc.scale;
			_ = textureDesc.format;
			_ = textureDesc.enableRandomWrite;
			_ = textureDesc.bindTextureMS;
			_ = textureDesc.name;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v19 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v19 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
			_ = 0;
			object obj5 = (int)textureDesc.sizeMode >> 32;
			int num2 = obj5 / volumetricGodRaysSettings.Downsample__BackingField;
			if (num2 < 1)
			{
			}
			object obj6 = default;
			int num3 = obj6 / volumetricGodRaysSettings.Downsample__BackingField;
			TextureHandle textureHandle2 = default;
			TextureDesc desc = default;
			if (num3 >= 1)
			{
				_ = 48;
				_ = 1;
				_ = 1;
				_ = 0;
				textureHandle2 = renderGraph.CreateTexture(ref desc);
			}
			TextureHandle textureHandle3 = renderGraph.CreateTexture(ref desc);
			TextureHandle cameraDepth = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 16));
			UnityEngine.Rendering.RenderGraphModule.ResourceHandle resourceHandle = default;
			Raymarch(renderGraph, cameraDepth, (TextureHandle)(&resourceHandle));
			((TextureHandle*)(nint)textureHandle)->handle = textureHandle2.handle;
			Vector4 blurParams = default;
			Blur(renderGraph, (TextureHandle)(&obj), (TextureHandle)(&resourceHandle), blurParams);
			TextureHandle source = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16));
			_ = textureHandle3.handle;
			Blur(renderGraph, source, (TextureHandle)(&resourceHandle), blurParams);
			object obj7 = default;
			Composite(renderGraph, (TextureHandle)(&obj7), (TextureHandle)(&resourceHandle));
		}
	}

	private unsafe void Raymarch(RenderGraph renderGraph, TextureHandle cameraDepth, TextureHandle destination)
	{
		//IL_017b: Expected F4, but got VT
		//IL_01fb: Expected I, but got Obj
		//IL_0241: Expected Obj, but got I
		//IL_0279: Expected Obj, but got I
		//IL_0282: Expected Obj, but got I4
		//IL_0307: Expected I, but got Obj
		//IL_03e0: Expected Obj, but got I
		//IL_04e2: Expected Obj, but got I
		//IL_04f2: Expected Obj, but got I
		//IL_0515: Expected Obj, but got I4
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected Obj, but got Unknown
		//IL_0333: Expected I, but got Obj
		//IL_0343: Expected Obj, but got I
		//IL_0356: Expected I, but got Obj
		//IL_037d: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		IntPtr intPtr = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 32;
			if (num != 0)
			{
				_ = 0;
				if (num != 0)
				{
					_ = cameraDepth.handle;
					VolumetricGodRaysSettings volumetricGodRaysSettings = settings;
					if (settings != null)
					{
						if (num != 0)
						{
							_ = volumetricGodRaysSettings.Density__BackingField;
							VolumetricGodRaysSettings volumetricGodRaysSettings2 = settings;
							if (settings != null)
							{
								if (num != 0)
								{
									_ = volumetricGodRaysSettings2.StepCount__BackingField;
									VolumetricGodRaysSettings volumetricGodRaysSettings3 = settings;
									if (settings != null)
									{
										float num3 = Mathf.GammaToLinearSpace((float)volumetricGodRaysSettings3.Tint__BackingField);
										float value = default;
										float num4 = Mathf.GammaToLinearSpace(value);
										float num5 = Mathf.GammaToLinearSpace(value);
										if (num != 0)
										{
											if (intPtr != (IntPtr)0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
												bool flag = intPtr == (IntPtr)0;
												num2 = unchecked((nint)null);
												if (!flag)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
													bool flag2 = intPtr == (IntPtr)0;
													num2 = 2;
													if (!flag2)
													{
														object obj = (nint)intPtr;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v793 @ r9_v17+126]");
														if ((nint)0 >= (nint)0)
														{
															goto IL_02b9;
														}
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v793 @ r9_v17+90]");
														object obj2 = 0;
														object obj3 = 0;
														while (true)
														{
															object obj4 = obj3 + obj3;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v826 @ r8_v27+v853 @ rax_v67*8]");
															if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
															{
																break;
															}
															obj3++;
															object obj5 = obj3;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v793 @ r9_v17+126]");
															if ((nint)obj5 < 0)
															{
																continue;
															}
															goto IL_02b9;
														}
														object obj6 = obj3 + obj3;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v826 @ r8_v27+8+v884 @ rcx_v40*8]");
														object obj7 = (nint)0 + (nint)19;
														object obj8 = obj7 << 4;
														object obj9 = obj8 + obj;
														goto IL_02c8;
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
		IL_02b9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02c8;
		IL_02c8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v896 @ rax_v44] (should have been resolved before IL gen)");
		if (intPtr != (IntPtr)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
			nint num6 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v927 @ rcx_v28 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
			object CS_0024_003C_003E8__locals0 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v958 @ rax_v51+8]");
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v958 @ rax_v51+8]");
			bool flag3 = (nint)0 != 0;
			object obj10 = 1;
			if (!flag3)
			{
				BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
				{
					//IL_00f9: Expected I, but got Obj
					//IL_0015: Expected Obj, but got I
					//IL_002c: Expected VT, but got Ref
					//IL_002c: Expected I4, but got Obj
					//IL_003f: Expected I, but got Obj
					//IL_0050: Expected Obj, but got I
					//IL_006e: Expected VT, but got Ref
					//IL_0081: Expected I, but got Obj
					//IL_0091: Expected Obj, but got I
					//IL_00af: Expected VT, but got Ref
					//IL_00be: Expected VT, but got Ref
					//IL_00ea: Expected VT, but got Ref
					nint num9 = (nint)typeof(VolumetricGodRaysPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
					object obj12 = 0;
					Vector4 vector = default;
					context.cmd.SetGlobalVector((int)obj12, (Vector4)(&vector));
					nint num10 = (nint)typeof(VolumetricGodRaysPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ rax_v6 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
					object obj13 = 0;
					RasterCommandBuffer cmd = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rdx_v6+4]");
					cmd.SetGlobalVector(0, (Vector4)(&vector));
					nint num11 = (nint)typeof(VolumetricGodRaysPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ rax_v8 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
					object obj14 = 0;
					RasterCommandBuffer cmd2 = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v195 @ rdx_v8+8]");
					cmd2.SetGlobalVector(0, (Vector4)(&vector));
					TextureHandle textureHandle = default;
					RTHandle source = (TextureHandle)(&textureHandle);
					int pass = default;
					Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
				};
				nint num7 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v986 @ rax_v59 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
				object obj11 = 0;
				nint num8 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v988 @ rax_v60 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
				num6 = (nint)0 + (nint)8;
				baseRenderFunc = baseRenderFunc2;
				obj10 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
			if (intPtr != (IntPtr)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
		}
		throw new NullReferenceException();
	}

	private unsafe void Blur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, Vector4 blurParams)
	{
		//IL_00e8: Expected I, but got Obj
		//IL_00fe: Expected Obj, but got I
		//IL_0136: Expected Obj, but got I
		//IL_013f: Expected Obj, but got I4
		//IL_01c4: Expected I, but got Obj
		//IL_029d: Expected Obj, but got I
		//IL_035d: Expected Obj, but got I
		//IL_036d: Expected Obj, but got I
		//IL_0390: Expected Obj, but got I4
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_01f0: Expected I, but got Obj
		//IL_0200: Expected Obj, but got I
		//IL_0213: Expected I, but got Obj
		//IL_023a: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		IntPtr intPtr = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 32;
			if (num != 0)
			{
				_ = 1;
				if (num != 0)
				{
					_ = source.handle;
					if (num != 0)
					{
						if (intPtr != (IntPtr)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
							bool flag = intPtr == (IntPtr)0;
							num2 = unchecked((nint)null);
							if (!flag)
							{
								object obj = (nint)intPtr;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r9_v10+126]");
								if ((nint)0 >= (nint)0)
								{
									goto IL_0176;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r9_v10+90]");
								object obj2 = 0;
								object obj3 = 0;
								while (true)
								{
									object obj4 = obj3 + obj3;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v447 @ r8_v20+v452 @ rax_v49*8]");
									if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
									{
										break;
									}
									obj3++;
									object obj5 = obj3;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r9_v10+126]");
									if ((nint)obj5 < 0)
									{
										continue;
									}
									goto IL_0176;
								}
								object obj6 = obj3 + obj3;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v447 @ r8_v20+8+v507 @ rcx_v34*8]");
								object obj7 = (nint)0 + (nint)19;
								object obj8 = obj7 << 4;
								object obj9 = obj8 + obj;
								goto IL_0185;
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
		IL_0176:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0185;
		IL_0185:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v504 @ rax_v26] (should have been resolved before IL gen)");
		if (intPtr != (IntPtr)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
			nint num3 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v550 @ rcx_v22 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
			object CS_0024_003C_003E8__locals0 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ rax_v33+10]");
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ rax_v33+10]");
			bool flag2 = (nint)0 != 0;
			object obj10 = 1;
			if (!flag2)
			{
				BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
				{
					//IL_007d: Expected I, but got Obj
					//IL_0015: Expected Obj, but got I
					//IL_0033: Expected VT, but got Ref
					//IL_0042: Expected VT, but got Ref
					//IL_006e: Expected VT, but got Ref
					nint num6 = (nint)typeof(VolumetricGodRaysPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
					object obj12 = 0;
					RasterCommandBuffer cmd = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v3+C]");
					TextureHandle textureHandle = default;
					cmd.SetGlobalVector(0, (Vector4)(&textureHandle));
					RTHandle source2 = (TextureHandle)(&textureHandle);
					int pass = default;
					Blitter.BlitTexture(context.cmd, source2, (Vector4)(&textureHandle), data.Material, pass);
				};
				nint num4 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rax_v41 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
				object obj11 = 0;
				nint num5 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v609 @ rax_v42 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
				num3 = (nint)0 + (nint)16;
				baseRenderFunc = baseRenderFunc2;
				obj10 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
			if (intPtr != (IntPtr)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
		}
		throw new NullReferenceException();
	}

	private unsafe void Composite(RenderGraph renderGraph, TextureHandle source, TextureHandle cameraColor)
	{
		//IL_00c6: Expected I, but got Obj
		//IL_017b: Expected I, but got Obj
		//IL_0114: Expected Obj, but got I
		//IL_011d: Expected Obj, but got I4
		//IL_02fe: Expected Obj, but got I
		//IL_030e: Expected Obj, but got I
		//IL_0331: Expected Obj, but got I4
		//IL_0254: Expected Obj, but got I
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_01a7: Expected I, but got Obj
		//IL_01b7: Expected Obj, but got I
		//IL_01ca: Expected I, but got Obj
		//IL_01f1: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		object obj = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 32;
			if (num != 0)
			{
				_ = 2;
				if (num != 0)
				{
					_ = source.handle;
					if (obj != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
						bool flag = obj == null;
						num2 = unchecked((nint)null);
						if (!flag)
						{
							object obj2 = obj;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ r9_v9+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_0154;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ r9_v9+90]");
							object obj3 = 0;
							object obj4 = 0;
							while (true)
							{
								object obj5 = obj4 + obj4;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v407 @ r8_v17+v412 @ rax_v43*8]");
								if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
								{
									break;
								}
								obj4++;
								object obj6 = obj4;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ r9_v9+126]");
								if ((nint)obj6 < 0)
								{
									continue;
								}
								goto IL_0154;
							}
							object obj7 = obj4 + obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v407 @ r8_v17+8+v467 @ rcx_v30*8]");
							object obj8 = (nint)0 + (nint)19;
							object obj9 = obj8 << 4;
							object obj10 = obj9 + obj2;
							goto IL_0163;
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
		IL_0163:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v464 @ rax_v23] (should have been resolved before IL gen)");
		nint num3 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v18 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rax_v27+18]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rax_v27+18]");
		bool flag2 = (nint)0 != 0;
		object obj11 = 3;
		if (!flag2)
		{
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
			{
				//IL_0014: Expected VT, but got Ref
				//IL_0040: Expected VT, but got Ref
				TextureHandle textureHandle = default;
				RTHandle source2 = (TextureHandle)(&textureHandle);
				int pass = default;
				Blitter.BlitTexture(context.cmd, source2, (Vector4)(&textureHandle), data.Material, pass);
			};
			nint num4 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v534 @ rax_v35 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
			object obj12 = 0;
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ rax_v36 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass+<>c>)+98]");
			num3 = (nint)0 + (nint)24;
			baseRenderFunc = baseRenderFunc2;
			obj11 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_0154:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0163;
	}

	static VolumetricGodRaysPass()
	{
		//IL_00a1: Expected I, but got Obj
		//IL_00b1: Expected Obj, but got I
		//IL_00b9: Expected Obj, but got I4
		//IL_00d5: Expected I, but got Obj
		//IL_00e5: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0044: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_0067: Expected I, but got Obj
		//IL_0077: Expected Obj, but got I
		int num = Shader.PropertyToID("_VolumetricRayParams");
		nint num2 = (nint)typeof(VolumetricGodRaysPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_VolumetricRayParams2");
		nint num4 = (nint)typeof(VolumetricGodRaysPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v5 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
		object obj2 = 0;
		int num5 = Shader.PropertyToID("_VolumetricRayTint");
		nint num6 = (nint)typeof(VolumetricGodRaysPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v7 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
		object obj3 = 0;
		int num7 = Shader.PropertyToID("_VolumetricBlurParams");
		nint num8 = (nint)typeof(VolumetricGodRaysPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rcx_v9 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
		object obj4 = 0;
		nint num9 = (nint)typeof(VolumetricGodRaysPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6 (Il2CppClass<GameScripts.Rendering.VolumetricGodRaysPass>)+98]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A60]");
		_ = 0;
	}
}
