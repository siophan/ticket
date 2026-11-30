using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class ContactShadowPass : ScriptableRenderPass
{
	private class PassData
	{
		public Vector4 DepthSize;

		public Vector4 Gaps;

		public Material Material;

		public Vector4 Params;

		public int PassIndex;

		public TextureHandle Source;

		public Vector4 View;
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CDrawFactor_003Eb__15_0(PassData data, RasterGraphContext context)
		{
			//IL_013b: Expected I, but got Obj
			//IL_0015: Expected Obj, but got I
			//IL_002c: Expected VT, but got Ref
			//IL_002c: Expected I4, but got Obj
			//IL_003f: Expected I, but got Obj
			//IL_0050: Expected Obj, but got I
			//IL_006e: Expected VT, but got Ref
			//IL_0081: Expected I, but got Obj
			//IL_0092: Expected Obj, but got I
			//IL_00b0: Expected VT, but got Ref
			//IL_00c3: Expected I, but got Obj
			//IL_00d3: Expected Obj, but got I
			//IL_00f1: Expected VT, but got Ref
			//IL_0100: Expected VT, but got Ref
			//IL_012c: Expected VT, but got Ref
			nint num = (nint)typeof(ContactShadowPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
			object obj = 0;
			Vector4 vector = default;
			context.cmd.SetGlobalVector((int)obj, (Vector4)(&vector));
			nint num2 = (nint)typeof(ContactShadowPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v6 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
			object obj2 = 0;
			RasterCommandBuffer cmd = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ rdx_v6+4]");
			cmd.SetGlobalVector(0, (Vector4)(&vector));
			nint num3 = (nint)typeof(ContactShadowPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rax_v8 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
			object obj3 = 0;
			RasterCommandBuffer cmd2 = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ rdx_v8+8]");
			cmd2.SetGlobalVector(0, (Vector4)(&vector));
			nint num4 = (nint)typeof(ContactShadowPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ rax_v10 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
			object obj4 = 0;
			RasterCommandBuffer cmd3 = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rdx_v10+C]");
			cmd3.SetGlobalVector(0, (Vector4)(&vector));
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}

		internal unsafe void _003CComposite_003Eb__16_0(PassData data, RasterGraphContext context)
		{
			//IL_0014: Expected VT, but got Ref
			//IL_0040: Expected VT, but got Ref
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
		}
	}

	private const int FactorPassIndex = 0;

	private const int CompositePassIndex = 1;

	private const float ReferenceHeight = 1080f;

	private static readonly int DepthSizeId;

	private static readonly int ViewId;

	private static readonly int ParamsId;

	private static readonly int GapsId;

	private static readonly Vector4 FullscreenScaleBias;

	private readonly Material material;

	private readonly ContactShadowSettings settings;

	private new readonly ProfilingSampler profilingSampler;

	private float strength;

	public ContactShadowPass(Material material, ContactShadowSettings settings)
	{
		ProfilingSampler profilingSampler = new ProfilingSampler("Contact Shadow");
		this.profilingSampler = profilingSampler;
		strength = 1f;
		base._002Ector();
		this.material = material;
		this.settings = settings;
	}

	public void SetStrength(float strength)
	{
		this.strength = strength;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0332: Expected Obj, but got I4
		//IL_034c: Expected I, but got Obj
		//IL_037e: Expected Obj, but got I
		//IL_0158: Expected Obj, but got I
		//IL_01c9: Expected Obj, but got I4
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected I4, but got Unknown
		//IL_027d: Expected VT, but got Ref
		//IL_028b: Expected VT, but got Ref
		//IL_02d1: Expected VT, but got Ref
		//IL_02df: Expected VT, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		_ = 0;
		UniversalResourceData universalResourceData = frameData.Get<UniversalResourceData>();
		if (universalResourceData.isActiveTargetBackBuffer)
		{
			return;
		}
		TextureHandle activeColorTexture = universalResourceData.activeColorTexture;
		TextureHandle cameraDepthTexture = universalResourceData.cameraDepthTexture;
		nint num = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj3 = default;
		if (obj3 == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v471 @ rax_v14 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
		object obj4 = 0;
		if (obj3 != obj4)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BACE0");
		object obj5 = default;
		if (obj5 != null)
		{
			TextureHandle texture = default;
			TextureDesc textureDesc = renderGraph.GetTextureDesc(ref texture);
			_ = textureDesc.scale;
			_ = textureDesc.format;
			_ = textureDesc.enableRandomWrite;
			_ = textureDesc.bindTextureMS;
			_ = textureDesc.name;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rax_v17 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rax_v17 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
			_ = 0;
			TextureHandle texture2 = default;
			TextureDesc textureDesc2 = renderGraph.GetTextureDesc(ref texture2);
			ContactShadowSettings contactShadowSettings = settings;
			_ = textureDesc2.sizeMode;
			_ = textureDesc2.scale;
			_ = textureDesc2.format;
			_ = textureDesc2.enableRandomWrite;
			_ = textureDesc2.bindTextureMS;
			_ = textureDesc2.name;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v18 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+60]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v18 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
			_ = 0;
			_ = textureDesc2.scale;
			_ = textureDesc2.format;
			_ = textureDesc2.enableRandomWrite;
			_ = textureDesc2.bindTextureMS;
			_ = textureDesc2.name;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v18 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v18 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
			_ = 0;
			object obj6 = (int)textureDesc2.sizeMode >> 32;
			int num2 = obj6 / contactShadowSettings.Downsample__BackingField;
			if (num2 < 1)
			{
				num2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-58]");
			int num3 = (int)((nint)0 / (nint)contactShadowSettings.Downsample__BackingField);
			_ = 5;
			_ = 1;
			if (num3 < 1)
			{
				num3 = 1;
			}
			_ = 1;
			_ = 0;
			TextureHandle textureHandle = renderGraph.CreateTexture(ref System.Runtime.CompilerServices.Unsafe.As<object, TextureDesc>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96)));
			UniversalCameraData universalCameraData = frameData.Get<UniversalCameraData>();
			Matrix4x4 projectionMatrix = universalCameraData.GetProjectionMatrix();
			TextureHandle destination = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
			TextureHandle cameraDepth = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
			_ = textureHandle.handle;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,8\"");
			Vector4 depthSize = default;
			Vector4 view = default;
			DrawFactor(renderGraph, cameraDepth, destination, depthSize, view);
			TextureHandle cameraColor = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
			TextureHandle source = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
			_ = textureHandle.handle;
			Composite(renderGraph, source, cameraColor);
		}
	}

	private unsafe void DrawFactor(RenderGraph renderGraph, TextureHandle cameraDepth, TextureHandle destination, Vector4 depthSize, Vector4 view)
	{
		//IL_01c9: Expected I, but got Obj
		//IL_01df: Expected Obj, but got I
		//IL_0217: Expected Obj, but got I
		//IL_0220: Expected Obj, but got I4
		//IL_02a5: Expected I, but got Obj
		//IL_037e: Expected Obj, but got I
		//IL_0492: Expected Obj, but got I
		//IL_04a2: Expected Obj, but got I
		//IL_04c5: Expected Obj, but got I4
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_02d1: Expected I, but got Obj
		//IL_02e1: Expected Obj, but got I
		//IL_02f4: Expected I, but got Obj
		//IL_031b: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		IntPtr intPtr = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 48;
			if (num != 0)
			{
				_ = 0;
				if (num != 0)
				{
					_ = cameraDepth.handle;
					if (num != 0)
					{
						if (num != 0)
						{
							ContactShadowSettings contactShadowSettings = settings;
							if (settings != null)
							{
								float num3 = contactShadowSettings.Darkness__BackingField * strength;
								if (!(1f > num3))
								{
									num3 = 1f;
								}
								if (num != 0)
								{
									ContactShadowSettings contactShadowSettings2 = settings;
									if (settings != null)
									{
										if (num != 0)
										{
											_ = contactShadowSettings2.MinGap__BackingField;
											if (intPtr != (IntPtr)0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
												bool flag = intPtr == (IntPtr)0;
												num2 = unchecked((nint)null);
												if (!flag)
												{
													object obj = (nint)intPtr;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ r9_v15+126]");
													if ((nint)0 >= (nint)0)
													{
														goto IL_0257;
													}
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ r9_v15+90]");
													object obj2 = 0;
													object obj3 = 0;
													while (true)
													{
														object obj4 = obj3 + obj3;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v706 @ r8_v25+v711 @ rax_v64*8]");
														if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
														{
															break;
														}
														obj3++;
														object obj5 = obj3;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ r9_v15+126]");
														if ((nint)obj5 < 0)
														{
															continue;
														}
														goto IL_0257;
													}
													object obj6 = obj3 + obj3;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v706 @ r8_v25+8+v766 @ rcx_v40*8]");
													object obj7 = (nint)0 + (nint)19;
													object obj8 = obj7 << 4;
													object obj9 = obj8 + obj;
													goto IL_0266;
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
		IL_0257:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0266;
		IL_0266:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v763 @ rax_v41] (should have been resolved before IL gen)");
		if (intPtr != (IntPtr)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
			nint num4 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v809 @ rcx_v28 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
			object CS_0024_003C_003E8__locals0 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v838 @ rax_v48+8]");
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v838 @ rax_v48+8]");
			bool flag2 = (nint)0 != 0;
			object obj10 = 1;
			if (!flag2)
			{
				BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
				{
					//IL_013b: Expected I, but got Obj
					//IL_0015: Expected Obj, but got I
					//IL_002c: Expected VT, but got Ref
					//IL_002c: Expected I4, but got Obj
					//IL_003f: Expected I, but got Obj
					//IL_0050: Expected Obj, but got I
					//IL_006e: Expected VT, but got Ref
					//IL_0081: Expected I, but got Obj
					//IL_0092: Expected Obj, but got I
					//IL_00b0: Expected VT, but got Ref
					//IL_00c3: Expected I, but got Obj
					//IL_00d3: Expected Obj, but got I
					//IL_00f1: Expected VT, but got Ref
					//IL_0100: Expected VT, but got Ref
					//IL_012c: Expected VT, but got Ref
					nint num7 = (nint)typeof(ContactShadowPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
					object obj12 = 0;
					Vector4 vector = default;
					context.cmd.SetGlobalVector((int)obj12, (Vector4)(&vector));
					nint num8 = (nint)typeof(ContactShadowPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v6 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
					object obj13 = 0;
					RasterCommandBuffer cmd = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ rdx_v6+4]");
					cmd.SetGlobalVector(0, (Vector4)(&vector));
					nint num9 = (nint)typeof(ContactShadowPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rax_v8 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
					object obj14 = 0;
					RasterCommandBuffer cmd2 = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ rdx_v8+8]");
					cmd2.SetGlobalVector(0, (Vector4)(&vector));
					nint num10 = (nint)typeof(ContactShadowPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ rax_v10 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
					object obj15 = 0;
					RasterCommandBuffer cmd3 = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rdx_v10+C]");
					cmd3.SetGlobalVector(0, (Vector4)(&vector));
					TextureHandle textureHandle = default;
					RTHandle source = (TextureHandle)(&textureHandle);
					int pass = default;
					Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
				};
				nint num5 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v866 @ rax_v56 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
				object obj11 = 0;
				nint num6 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v868 @ rax_v57 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
				num4 = (nint)0 + (nint)8;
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
			nint num2 = num + 48;
			if (num != 0)
			{
				_ = 1;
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v18 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rax_v27+10]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rax_v27+10]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v534 @ rax_v35 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
			object obj12 = 0;
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ rax_v36 (Il2CppClass<GameScripts.Rendering.ContactShadowPass+<>c>)+98]");
			num3 = (nint)0 + (nint)16;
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

	static ContactShadowPass()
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
		int num = Shader.PropertyToID("_ContactShadowDepthSize");
		nint num2 = (nint)typeof(ContactShadowPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_ContactShadowView");
		nint num4 = (nint)typeof(ContactShadowPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v5 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
		object obj2 = 0;
		int num5 = Shader.PropertyToID("_ContactShadowParams");
		nint num6 = (nint)typeof(ContactShadowPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v7 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
		object obj3 = 0;
		int num7 = Shader.PropertyToID("_ContactShadowGaps");
		nint num8 = (nint)typeof(ContactShadowPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rcx_v9 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
		object obj4 = 0;
		nint num9 = (nint)typeof(ContactShadowPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6 (Il2CppClass<GameScripts.Rendering.ContactShadowPass>)+98]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A60]");
		_ = 0;
	}
}
