using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class OutlinePass : ScriptableRenderPass
{
	private class MaskPassData
	{
		public RendererListHandle Renderers;
	}

	private class CompositePassData
	{
		public Color Color;

		public Color FillColor;

		public Rect DrawnArea;

		public TextureHandle Mask;

		public Material Material;

		public Vector4 Params;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static BaseRenderFunc<MaskPassData, RasterGraphContext> _003C_003E9__12_0;

		public static BaseRenderFunc<CompositePassData, RasterGraphContext> _003C_003E9__13_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.OutlinePass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CDrawMask_003Eb__12_0(MaskPassData data, RasterGraphContext context)
		{
			//IL_000a: Expected VT, but got Ref
			//IL_0025: Expected VT, but got Ref
			RendererListHandle rendererListHandle = default;
			RendererList rendererList = (RendererListHandle)(&rendererListHandle);
			context.cmd.DrawRendererList((RendererList)(&rendererListHandle));
		}

		internal unsafe void _003CComposite_003Eb__13_0(CompositePassData data, RasterGraphContext context)
		{
			//IL_012a: Expected I, but got Obj
			//IL_0015: Expected Obj, but got I
			//IL_0033: Expected VT, but got Ref
			//IL_0046: Expected I, but got Obj
			//IL_0056: Expected Obj, but got I
			//IL_0074: Expected VT, but got Ref
			//IL_0087: Expected I, but got Obj
			//IL_0098: Expected Obj, but got I
			//IL_00b6: Expected VT, but got Ref
			//IL_00cd: Expected VT, but got Ref
			//IL_00dc: Expected VT, but got Ref
			//IL_0108: Expected VT, but got Ref
			nint num = (nint)typeof(OutlinePass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
			object obj = 0;
			RasterCommandBuffer cmd = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rdx_v4+4]");
			Vector4 vector = default;
			cmd.SetGlobalVector(0, (Vector4)(&vector));
			nint num2 = (nint)typeof(OutlinePass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v288 @ rax_v6 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
			object obj2 = 0;
			RasterCommandBuffer cmd2 = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rdx_v6+8]");
			cmd2.SetGlobalVector(0, (Vector4)(&vector));
			nint num3 = (nint)typeof(OutlinePass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ rax_v8 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
			object obj3 = 0;
			RasterCommandBuffer cmd3 = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rdx_v8+C]");
			cmd3.SetGlobalVector(0, (Vector4)(&vector));
			context.cmd.EnableScissorRect((Rect)(&vector));
			TextureHandle textureHandle = default;
			RTHandle source = (TextureHandle)(&textureHandle);
			int pass = default;
			Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
			context.cmd.DisableScissorRect();
		}
	}

	private const float ReferenceHeight = 720f;

	private static readonly ShaderTagId DepthOnlyTagId;

	private static readonly int OutlineColorId;

	private static readonly int OutlineFillColorId;

	private static readonly int OutlineParamsId;

	private static readonly Vector4 FullscreenScaleBias;

	private readonly Material material;

	private new readonly ProfilingSampler profilingSampler;

	private CameraOutline outline;

	public OutlinePass(Material material)
	{
		ProfilingSampler profilingSampler = new ProfilingSampler("Outline");
		this.profilingSampler = profilingSampler;
		base._002Ector();
		this.material = material;
	}

	public void Setup(CameraOutline outline)
	{
		this.outline = outline;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0318: Expected Obj, but got I4
		//IL_032c: Expected I, but got Obj
		//IL_035e: Expected Obj, but got I
		//IL_010f: Expected Obj, but got I
		//IL_0118: Expected Obj, but got I4
		//IL_0165: Expected Obj, but got I
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_01c6: Expected VT, but got Ref
		//IL_023d: Invalid comparison between I4 and F4
		//IL_0261: Invalid comparison between F4 and Obj
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected Obj, but got Unknown
		//IL_03b4: Invalid comparison between I4 and F4
		//IL_0288: Invalid comparison between F4 and I
		//IL_0410: Invalid comparison between I4 and F4
		//IL_02a7: Invalid comparison between F4 and Obj
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Expected Obj, but got Unknown
		//IL_046b: Invalid comparison between I4 and F4
		//IL_02c9: Invalid comparison between F4 and I
		//IL_048d: Expected VT, but got Ref
		//IL_04b4: Expected VT, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		UniversalResourceData universalResourceData = frameData.Get<UniversalResourceData>();
		if (universalResourceData.isActiveTargetBackBuffer)
		{
			return;
		}
		_ = universalResourceData.activeColorTexture.handle;
		TextureHandle activeDepthTexture = universalResourceData.activeDepthTexture;
		nint num = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj3 = default;
		if (obj3 == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ rax_v14 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
		object obj4 = 0;
		if (obj3 != obj4)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BACE0");
		object obj5 = default;
		if (obj5 == null)
		{
			return;
		}
		TextureHandle texture = default;
		TextureDesc textureDesc = renderGraph.GetTextureDesc(ref texture);
		_ = textureDesc.sizeMode;
		_ = textureDesc.scale;
		_ = textureDesc.format;
		_ = textureDesc.enableRandomWrite;
		_ = textureDesc.bindTextureMS;
		_ = textureDesc.name;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ rax_v17 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+60]");
		_ = 0;
		_ = 45;
		_ = 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ rax_v17 (UnityEngine.Rendering.RenderGraphModule.TextureDesc)+70]");
		obj = 0;
		obj = 0;
		_ = 1;
		_ = 0;
		TextureHandle textureHandle = renderGraph.CreateTexture(ref System.Runtime.CompilerServices.Unsafe.As<object, TextureDesc>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112)));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-70]");
		object obj6 = (nint)0 >> 32;
		CameraOutline cameraOutline = outline;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-68]");
		object obj7 = 0 * cameraOutline.Width__BackingField;
		float num2 = (float)obj7 / 720f;
		UniversalCameraData universalCameraData = frameData.Get<UniversalCameraData>();
		object obj8 = default;
		TextureHandle textureHandle2 = default;
		DrawMask(renderGraph, frameData, (TextureHandle)(&obj8), textureHandle2);
		Rect viewportArea = outline.GetViewportArea(universalCameraData.camera);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
		float num3 = num2 + 1f;
		float num4 = (float)obj6 * viewportArea.m_XMin;
		float num5 = num4 - num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE640");
		object obj10 = default;
		if (0f > num5 || System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-68]");
			object obj9 = 0 * obj10;
			float num6 = (float)obj9 - num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE640");
			if (!(0f > num6))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-68]");
				if (num6 > 0f)
				{
					goto IL_0427;
				}
			}
		}
		float num7 = (float)obj10 + viewportArea.m_XMin;
		float num8 = num7 * (float)obj6;
		float num9 = num8 + num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
		if (!(0f > num9) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
		{
			goto IL_02b9;
		}
		goto IL_0427;
		IL_02b9:
		float num11 = default;
		float num10 = num11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-68]");
		if (!(num10 > 0f))
		{
		}
		goto IL_047f;
		IL_0427:
		object obj11 = obj10 + obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-68]");
		object obj12 = obj11 * 0;
		num11 = (float)obj12 + num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
		if (!(0f > num11))
		{
			goto IL_02b9;
		}
		goto IL_047f;
		IL_047f:
		TextureHandle cameraColor = (TextureHandle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-80]");
		_ = 0;
		UnityEngine.Rendering.RenderGraphModule.ResourceHandle resourceHandle = default;
		Vector4 outlineParams = default;
		Composite(renderGraph, (TextureHandle)(&resourceHandle), cameraColor, (Rect)textureHandle2, outlineParams);
	}

	private unsafe void DrawMask(RenderGraph renderGraph, ContextContainer frameData, TextureHandle mask, TextureHandle cameraDepth)
	{
		//IL_0066: Expected I, but got Obj
		//IL_08cc: Expected Obj, but got I
		//IL_0084: Expected VT, but got Obj
		//IL_0090: Expected Obj, but got Ref
		//IL_009d: Expected Obj, but got VT
		//IL_00f6: Expected Obj, but got Ref
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_01c6: Expected I4, but got Obj
		//IL_01c6: Expected I4, but got I8
		//IL_01c6: Expected VT, but got Ref
		//IL_01e2: Expected Obj, but got Ref
		//IL_0203: Expected Obj, but got Ref
		//IL_020b: Expected Obj, but got Ref
		//IL_026f: Expected Obj, but got Ref
		//IL_028a: Expected Obj, but got Ref
		//IL_02e8: Expected VT, but got Ref
		//IL_02e8: Expected VT, but got Ref
		//IL_02e8: Expected VT, but got Ref
		//IL_02f6: Expected Obj, but got Ref
		//IL_02fe: Expected Obj, but got Ref
		//IL_0903: Expected Obj, but got I
		//IL_0918: Expected VT, but got I
		//IL_092d: Expected VT, but got I
		//IL_0942: Expected Obj, but got I
		//IL_0957: Expected Obj, but got I
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Expected Obj, but got Unknown
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Expected Obj, but got Unknown
		//IL_098c: Expected Obj, but got I4
		//IL_0343: Expected Obj, but got I
		//IL_0358: Expected VT, but got I
		//IL_036d: Expected VT, but got I
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected Obj, but got Unknown
		//IL_03ff: Expected I, but got Obj
		//IL_0437: Expected Obj, but got I
		//IL_0440: Expected Obj, but got I4
		//IL_0496: Expected I, but got Obj
		//IL_0733: Expected Obj, but got I
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Expected Obj, but got Unknown
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Expected Obj, but got Unknown
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Expected Obj, but got Unknown
		//IL_04ce: Expected Obj, but got I
		//IL_04d7: Expected Obj, but got I4
		//IL_054c: Expected I, but got Obj
		//IL_0784: Expected Obj, but got I
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Expected Obj, but got Unknown
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected Obj, but got Unknown
		//IL_0b00: Expected I, but got Obj
		//IL_0584: Expected Obj, but got I
		//IL_058d: Expected Obj, but got I4
		//IL_0a5a: Expected Obj, but got I
		//IL_0a6a: Expected Obj, but got I
		//IL_0634: Expected I, but got Obj
		//IL_07c7: Expected Obj, but got I
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Expected Obj, but got Unknown
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Expected Obj, but got Unknown
		//IL_06c6: Expected Obj, but got I
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Expected Obj, but got Unknown
		//IL_066c: Expected Obj, but got I
		//IL_0675: Expected Obj, but got I4
		//IL_0602: Expected I, but got Obj
		//IL_0612: Expected Obj, but got I
		//IL_081f: Expected Obj, but got I
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Expected Obj, but got Unknown
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Expected Obj, but got Unknown
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		RenderGraph renderGraph3 = default;
		object obj24;
		if (frameData != null)
		{
			UniversalRenderingData universalRenderingData = frameData.Get<UniversalRenderingData>();
			UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
			UniversalLightData universalLightData = frameData.Get<UniversalLightData>();
			nint num = (nint)typeof(OutlinePass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v346 @ rbx_v5 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
			object obj = 0;
			UniversalLightData universalLightData2 = default;
			SortingCriteria sortingCriteria = default;
			DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings((ShaderTagId)obj, universalRenderingData, cameraData, universalLightData2, sortingCriteria);
			object obj3 = default;
			object obj2 = (object)(&obj3);
			obj2 = drawingSettings.m_SortingSettings;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+50]");
			_ = 0;
			_ = drawingSettings.shaderPassNames;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+70]");
			_ = 0;
			object obj5 = drawingSettings - -128;
			obj4 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v387 @ rax_v18+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v387 @ rax_v18+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v387 @ rax_v18+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v387 @ rax_v18+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v387 @ rax_v18+50]");
			_ = 0;
			RenderQueueRange opaque = RenderQueueRange.opaque;
			RenderQueueRange? renderQueueRange = opaque;
			if ((object)outline != null)
			{
				uint layer = outline.Layer;
				RenderQueueRange? renderQueueRange2 = default;
				FilteringSettings filteringSettings = new FilteringSettings((RenderQueueRange?)(object)(&renderQueueRange2), -1, layer, (int)universalLightData2);
				bool flag = universalRenderingData == null;
				RenderGraph renderGraph2 = (RenderGraph)(&filteringSettings);
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
					object obj7 = default;
					object obj6 = (object)(&obj7);
					object obj8 = (object)(&obj3);
					obj6 = obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+60]");
					_ = 0;
					object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 128));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v29+70]");
					_ = 0;
					object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 128));
					obj9 = obj10;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v530 @ rax_v30+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v530 @ rax_v30+20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v530 @ rax_v30+30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v530 @ rax_v30+40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v530 @ rax_v30+50]");
					_ = 0;
					CullingResults cullingResults = default;
					FilteringSettings filteringSettings2 = default;
					RendererListParams rendererListParams = new RendererListParams((CullingResults)(&cullingResults), (DrawingSettings)(&obj7), (FilteringSettings)(&filteringSettings2));
					object obj11 = (object)(&rendererListParams);
					RendererListParams desc = default;
					OutlinePass outlinePass = (OutlinePass)(&desc);
					object obj12 = default;
					obj11 = obj12;
					outlinePass = this;
					object obj13;
					do
					{
						outlinePass = (OutlinePass)obj11;
						OutlinePass outlinePass2 = outlinePass;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+10]");
						((ScriptableRenderPass)outlinePass2).renderPassEvent__BackingField = RenderPassEvent.BeforeRendering;
						OutlinePass outlinePass3 = outlinePass;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+20]");
						((ScriptableRenderPass)outlinePass3).m_PassName = (string)0;
						OutlinePass outlinePass4 = outlinePass;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+30]");
						((ScriptableRenderPass)outlinePass4).m_ColorAttachmentIndices = (NativeArray<int>)0;
						OutlinePass outlinePass5 = outlinePass;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+40]");
						((ScriptableRenderPass)outlinePass5).m_InputAttachmentIndices = (NativeArray<int>)0;
						OutlinePass outlinePass6 = outlinePass;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+50]");
						((ScriptableRenderPass)outlinePass6).renderTargetFormat__BackingField = (GraphicsFormat[])0;
						OutlinePass outlinePass7 = outlinePass;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+60]");
						outlinePass7.material = (Material)0;
						outlinePass = (OutlinePass)(outlinePass + 128);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+70]");
						_ = 0;
						obj11 += 128;
						obj13 = !flag;
					}
					while (obj13 != null);
					outlinePass = (OutlinePass)obj11;
					OutlinePass outlinePass8 = outlinePass;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+10]");
					((ScriptableRenderPass)outlinePass8).renderPassEvent__BackingField = RenderPassEvent.BeforeRendering;
					OutlinePass outlinePass9 = outlinePass;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+20]");
					((ScriptableRenderPass)outlinePass9).m_PassName = (string)0;
					OutlinePass outlinePass10 = outlinePass;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+30]");
					((ScriptableRenderPass)outlinePass10).m_ColorAttachmentIndices = (NativeArray<int>)0;
					OutlinePass outlinePass11 = outlinePass;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rax_v33+40]");
					((ScriptableRenderPass)outlinePass11).m_InputAttachmentIndices = (NativeArray<int>)0;
					RendererListHandle rendererListHandle = renderGraph.CreateRendererList(ref desc);
					object obj14 = default;
					if (obj14 != null)
					{
						_ = rendererListHandle.type;
						_ = rendererListHandle.handle__BackingField;
						if (obj14 != null)
						{
							object obj15 = obj14 + 16;
							if (renderGraph3 != null)
							{
								nint num2 = (nint)renderGraph3;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v658 @ r10_v8 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
								if ((nint)0 >= (nint)0)
								{
									goto IL_0477;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v658 @ r10_v8 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+90]");
								object obj16 = 0;
								object obj17 = 0;
								while (true)
								{
									object obj18 = obj17 + obj17;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ r8_v41+v699 @ rax_v102*8]");
									if (0 == (nint)typeof(IBaseRenderGraphBuilder))
									{
										break;
									}
									obj17++;
									object obj19 = obj17;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v658 @ r10_v8 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
									if ((nint)obj19 < 0)
									{
										continue;
									}
									goto IL_0477;
								}
								object obj20 = obj17 + obj17;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ r8_v41+8+v755 @ rcx_v82*8]");
								object obj21 = (nint)0 + (nint)9;
								object obj22 = obj21 + 19;
								object obj23 = obj22 << 4;
								obj24 = obj23 + num2;
								goto IL_0ac1;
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
		IL_05c4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj26 = default;
		object obj25 = obj26;
		goto IL_0ae8;
		IL_0ae8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1033 @ r9_v19] (should have been resolved before IL gen)");
		nint num3 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1069 @ rcx_v49 (Il2CppClass<GameScripts.Rendering.OutlinePass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1071 @ rax_v59+8]");
		BaseRenderFunc<MaskPassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<MaskPassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1071 @ rax_v59+8]");
		if ((nint)0 == 0)
		{
			BaseRenderFunc<MaskPassData, RasterGraphContext> baseRenderFunc2 = (MaskPassData data, RasterGraphContext context) =>
			{
				//IL_000a: Expected VT, but got Ref
				//IL_0025: Expected VT, but got Ref
				RendererListHandle rendererListHandle2 = default;
				RendererList rendererList = (RendererListHandle)(&rendererListHandle2);
				context.cmd.DrawRendererList((RendererList)(&rendererListHandle2));
			};
			nint num4 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1110 @ rax_v80 (Il2CppClass<GameScripts.Rendering.OutlinePass+<>c>)+98]");
			object obj27 = 0;
			baseRenderFunc = baseRenderFunc2;
		}
		nint num5 = 0;
		nint num6 = (nint)renderGraph3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1097 @ r9_v22 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_06ac;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1097 @ r9_v22 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+90]");
		object obj28 = 0;
		object obj29 = 0;
		while (true)
		{
			object obj30 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1172 @ r8_v25+v1119 @ rax_v71*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj29++;
			object obj31 = obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1097 @ r9_v22 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
			if ((nint)obj31 < 0)
			{
				continue;
			}
			goto IL_06ac;
		}
		object obj32 = obj29 + obj29;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1172 @ r8_v25+8+v1171 @ rdx_v42*8]");
		nint num7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1095 @ r14_v12 (Il2CppMethodInfo)+50]");
		object obj33 = num7 + 0;
		object obj34 = obj33 + 19;
		object obj35 = obj34 << 4;
		object obj36 = obj35 + num6;
		goto IL_06cb;
		IL_0477:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj37 = default;
		obj24 = obj37;
		goto IL_0ac1;
		IL_0ac1:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v763 @ r8_v16] (should have been resolved before IL gen)");
		if (renderGraph3 != null)
		{
			nint num8 = (nint)renderGraph3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v794 @ r10_v10 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_050e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v794 @ r10_v10 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+90]");
			object obj38 = 0;
			object obj39 = 0;
			while (true)
			{
				object obj40 = obj39 + obj39;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v831 @ r8_v37+v834 @ rax_v93*8]");
				if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
				{
					break;
				}
				obj39++;
				object obj41 = obj39;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v794 @ r10_v10 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
				if ((nint)obj41 < 0)
				{
					continue;
				}
				goto IL_050e;
			}
			object obj42 = obj39 + obj39;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v831 @ r8_v37+8+v892 @ rcx_v76*8]");
			object obj43 = (nint)0 + (nint)19;
			object obj44 = obj43 << 4;
			object obj45 = obj44 + num8;
			goto IL_051d;
		}
		throw new NullReferenceException();
		IL_050e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_051d;
		IL_06ac:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1095 @ r14_v12 (Il2CppMethodInfo)+50]");
		obj28 = 0;
		goto IL_06cb;
		IL_051d:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v889 @ rax_v49] (should have been resolved before IL gen)");
		if (renderGraph3 != null)
		{
			nint num9 = (nint)renderGraph3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v931 @ r10_v13 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_05c4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v931 @ r10_v13 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+90]");
			object obj46 = 0;
			object obj47 = 0;
			while (true)
			{
				object obj48 = obj47 + obj47;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v965 @ r8_v34+v968 @ rax_v88*8]");
				if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
				{
					break;
				}
				obj47++;
				object obj49 = obj47;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v931 @ r10_v13 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.RenderGraph>)+126]");
				if ((nint)obj49 < 0)
				{
					continue;
				}
				goto IL_05c4;
			}
			object obj50 = obj47 + obj47;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v965 @ r8_v34+8+v1024 @ rcx_v68*8]");
			object obj51 = (nint)0 + (nint)2;
			object obj52 = obj51 + 19;
			object obj53 = obj52 << 4;
			obj25 = obj53 + num9;
			goto IL_0ae8;
		}
		throw new NullReferenceException();
		IL_06cb:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1188 @ rax_v63+8] (should have been resolved before IL gen)");
		if (renderGraph3 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private unsafe void Composite(RenderGraph renderGraph, TextureHandle mask, TextureHandle cameraColor, Rect drawnArea, Vector4 outlineParams)
	{
		//IL_0224: Expected I, but got Obj
		//IL_023a: Expected Obj, but got I
		//IL_0272: Expected Obj, but got I
		//IL_027b: Expected Obj, but got I4
		//IL_0300: Expected I, but got Obj
		//IL_047f: Expected Obj, but got I
		//IL_05c3: Expected Obj, but got I
		//IL_05d3: Expected Obj, but got I
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_0380: Expected Obj, but got I
		//IL_0412: Expected Obj, but got I
		//IL_03b8: Expected Obj, but got I
		//IL_03c1: Expected Obj, but got I4
		//IL_032c: Expected I, but got Obj
		//IL_033c: Expected Obj, but got I
		//IL_034f: Expected I, but got Obj
		//IL_04c9: Expected Obj, but got I
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Expected Obj, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		nint num = default;
		IntPtr intPtr = default;
		if (num != 0)
		{
			_ = material;
			nint num2 = num + 80;
			if (num != 0)
			{
				_ = mask.handle;
				if ((object)outline != null)
				{
					float num3 = Mathf.GammaToLinearSpace(outline.DrawnColor.r);
					float value = default;
					float num4 = Mathf.GammaToLinearSpace(value);
					float num5 = Mathf.GammaToLinearSpace(value);
					bool flag = num == 0;
					float num6 = default;
					num2 = (nint)(&num6);
					if (!flag)
					{
						bool flag2 = (object)outline == null;
						num2 = (nint)(&num6);
						if (!flag2)
						{
							float num7 = Mathf.GammaToLinearSpace(outline.DrawnFillColor.r);
							float num8 = Mathf.GammaToLinearSpace(value);
							float num9 = Mathf.GammaToLinearSpace(value);
							bool flag3 = num == 0;
							num2 = (nint)(&num6);
							if (!flag3)
							{
								if (num != 0)
								{
									if (num != 0)
									{
										if (intPtr != (IntPtr)0)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
											bool flag4 = intPtr == (IntPtr)0;
											num2 = unchecked((nint)null);
											if (!flag4)
											{
												object obj = (nint)intPtr;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v714 @ r10_v12+126]");
												if ((nint)0 >= (nint)0)
												{
													goto IL_02b2;
												}
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v714 @ r10_v12+90]");
												object obj2 = 0;
												object obj3 = 0;
												while (true)
												{
													object obj4 = obj3 + obj3;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ r8_v30+v776 @ rax_v73*8]");
													if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
													{
														break;
													}
													obj3++;
													object obj5 = obj3;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v714 @ r10_v12+126]");
													if ((nint)obj5 < 0)
													{
														continue;
													}
													goto IL_02b2;
												}
												object obj6 = obj3 + obj3;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ r8_v30+8+v808 @ rcx_v47*8]");
												object obj7 = (nint)0 + (nint)19;
												object obj8 = obj7 << 4;
												object obj9 = obj8 + obj;
												goto IL_02c1;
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
		IL_02c1:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v820 @ rax_v37] (should have been resolved before IL gen)");
		object obj12;
		if (intPtr != (IntPtr)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
			nint num10 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v851 @ rcx_v29 (Il2CppClass<GameScripts.Rendering.OutlinePass+<>c>)+98]");
			object CS_0024_003C_003E8__locals0 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v884 @ rax_v44+10]");
			BaseRenderFunc<CompositePassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<CompositePassData, RasterGraphContext>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v884 @ rax_v44+10]");
			if ((nint)0 == 0)
			{
				BaseRenderFunc<CompositePassData, RasterGraphContext> baseRenderFunc2 = (CompositePassData data, RasterGraphContext context) =>
				{
					//IL_012a: Expected I, but got Obj
					//IL_0015: Expected Obj, but got I
					//IL_0033: Expected VT, but got Ref
					//IL_0046: Expected I, but got Obj
					//IL_0056: Expected Obj, but got I
					//IL_0074: Expected VT, but got Ref
					//IL_0087: Expected I, but got Obj
					//IL_0098: Expected Obj, but got I
					//IL_00b6: Expected VT, but got Ref
					//IL_00cd: Expected VT, but got Ref
					//IL_00dc: Expected VT, but got Ref
					//IL_0108: Expected VT, but got Ref
					nint num15 = (nint)typeof(OutlinePass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
					object obj21 = 0;
					RasterCommandBuffer cmd = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rdx_v4+4]");
					Vector4 vector = default;
					cmd.SetGlobalVector(0, (Vector4)(&vector));
					nint num16 = (nint)typeof(OutlinePass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v288 @ rax_v6 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
					object obj22 = 0;
					RasterCommandBuffer cmd2 = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rdx_v6+8]");
					cmd2.SetGlobalVector(0, (Vector4)(&vector));
					nint num17 = (nint)typeof(OutlinePass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ rax_v8 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
					object obj23 = 0;
					RasterCommandBuffer cmd3 = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rdx_v8+C]");
					cmd3.SetGlobalVector(0, (Vector4)(&vector));
					context.cmd.EnableScissorRect((Rect)(&vector));
					TextureHandle textureHandle = default;
					RTHandle source = (TextureHandle)(&textureHandle);
					int pass = default;
					Blitter.BlitTexture(context.cmd, source, (Vector4)(&textureHandle), data.Material, pass);
					context.cmd.DisableScissorRect();
				};
				nint num11 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v923 @ rax_v65 (Il2CppClass<GameScripts.Rendering.OutlinePass+<>c>)+98]");
				object obj10 = 0;
				nint num12 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v925 @ rax_v66 (Il2CppClass<GameScripts.Rendering.OutlinePass+<>c>)+98]");
				num10 = (nint)0 + (nint)16;
				baseRenderFunc = baseRenderFunc2;
			}
			nint num13 = 0;
			object obj11 = (nint)intPtr;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v910 @ r9_v19+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03f8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v910 @ r9_v19+90]");
			obj12 = 0;
			object obj13 = 0;
			while (true)
			{
				object obj14 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v985 @ r8_v21+v954 @ rax_v56*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj13++;
				object obj15 = obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v910 @ r9_v19+126]");
				if ((nint)obj15 < 0)
				{
					continue;
				}
				goto IL_03f8;
			}
			object obj16 = obj13 + obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v985 @ r8_v21+8+v984 @ rdx_v36*8]");
			nint num14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v908 @ r14_v15 (Il2CppMethodInfo)+50]");
			object obj17 = num14 + 0;
			object obj18 = obj17 + 19;
			object obj19 = obj18 << 4;
			object obj20 = obj19 + obj11;
			goto IL_0417;
		}
		throw new NullReferenceException();
		IL_02b2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02c1;
		IL_0417:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1001 @ rax_v48+8] (should have been resolved before IL gen)");
		if (intPtr != (IntPtr)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_03f8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v908 @ r14_v15 (Il2CppMethodInfo)+50]");
		obj12 = 0;
		goto IL_0417;
	}

	private unsafe Rect GetDrawnArea(Camera camera, Vector2 maskSize, float width)
	{
		//IL_010e: Expected VT, but got Obj
		//IL_0072: Invalid comparison between I4 and F4
		//IL_0096: Invalid comparison between VT and F4
		//IL_015e: Invalid comparison between I4 and F4
		//IL_00b5: Invalid comparison between Obj and F4
		//IL_01ba: Invalid comparison between I4 and F4
		//IL_00d4: Invalid comparison between VT and F4
		//IL_0211: Invalid comparison between I4 and F4
		//IL_00ee: Invalid comparison between Obj and F4
		//IL_022d: Expected native int or pointer, but got VT
		if ((object)outline == null)
		{
			goto IL_0100;
		}
		Rect viewportArea = outline.GetViewportArea(camera);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
		object obj = default;
		float num = (float)obj + 1f;
		float num2 = (float)maskSize * viewportArea.m_XMin;
		float num3 = num2 - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE640");
		object obj2 = default;
		float num5 = default;
		if (0f > num3 || maskSize <= (object)num3)
		{
			float num4 = (float)obj2 * num5;
			float num6 = num4 - num;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE640");
			if (!(0f > num6) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6))
			{
				goto IL_01d1;
			}
		}
		float num7 = num5 + viewportArea.m_XMin;
		float num8 = num7 * (float)maskSize;
		float num9 = num8 + num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
		if (!(0f > num9) && maskSize > (object)num9)
		{
			goto IL_00e6;
		}
		goto IL_01d1;
		IL_0100:
		NullReferenceException ex = new NullReferenceException();
		return (Rect)ex;
		IL_00e6:
		float num10 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10))
		{
			goto IL_0100;
		}
		goto IL_0225;
		IL_01d1:
		float num11 = num5 + num5;
		float num12 = num11 * (float)obj2;
		num10 = num12 + num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
		if (!(0f > num10))
		{
			goto IL_00e6;
		}
		goto IL_0225;
		IL_0225:
		Rect rect = default;
		((Rect*)(nint)rect)->m_XMin = num5;
		return rect;
	}

	static OutlinePass()
	{
		//IL_00a1: Expected I, but got Obj
		//IL_00b1: Expected Obj, but got I
		//IL_00ba: Expected Obj, but got I4
		//IL_00d6: Expected I, but got Obj
		//IL_00e6: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0044: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_0067: Expected I, but got Obj
		//IL_0077: Expected Obj, but got I
		ShaderTagId shaderTagId = new ShaderTagId("DepthOnly");
		nint num = (nint)typeof(OutlinePass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v3 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
		object obj = 0;
		obj = 0;
		int num2 = Shader.PropertyToID("_OutlineColor");
		nint num3 = (nint)typeof(OutlinePass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rcx_v5 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
		object obj2 = 0;
		int num4 = Shader.PropertyToID("_OutlineFillColor");
		nint num5 = (nint)typeof(OutlinePass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rcx_v7 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
		object obj3 = 0;
		int num6 = Shader.PropertyToID("_OutlineParams");
		nint num7 = (nint)typeof(OutlinePass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v9 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
		object obj4 = 0;
		nint num8 = (nint)typeof(OutlinePass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v8 (Il2CppClass<GameScripts.Rendering.OutlinePass>)+98]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A60]");
		_ = 0;
	}
}
