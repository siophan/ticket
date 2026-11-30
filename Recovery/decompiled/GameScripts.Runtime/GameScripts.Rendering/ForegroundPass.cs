using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class ForegroundPass : ScriptableRenderPass
{
	private class PassData
	{
		public RendererListHandle Renderers;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__5_0;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__6_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.ForegroundPass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CTakeDepthBack_003Eb__5_0(PassData data, RasterGraphContext context)
		{
			//IL_000a: Expected VT, but got Ref
			//IL_0025: Expected VT, but got Ref
			RendererListHandle rendererListHandle = default;
			RendererList rendererList = (RendererListHandle)(&rendererListHandle);
			context.cmd.DrawRendererList((RendererList)(&rendererListHandle));
		}

		internal unsafe void _003CDrawOverWorld_003Eb__6_0(PassData data, RasterGraphContext context)
		{
			//IL_000a: Expected VT, but got Ref
			//IL_0025: Expected VT, but got Ref
			RendererListHandle rendererListHandle = default;
			RendererList rendererList = (RendererListHandle)(&rendererListHandle);
			context.cmd.DrawRendererList((RendererList)(&rendererListHandle));
		}
	}

	private static readonly ShaderTagId DepthOnlyTagId;

	private static readonly List<ShaderTagId> LitTagIds;

	private uint layer;

	public void Setup(uint layer)
	{
		this.layer = layer;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_008b: Expected I4, but got I8
		//IL_008b: Expected VT, but got Ref
		//IL_0099: Expected I, but got Obj
		//IL_06c2: Expected Obj, but got I
		//IL_00b7: Expected Obj, but got I4
		//IL_00b7: Expected VT, but got Obj
		//IL_00dd: Expected Obj, but got Ref
		//IL_00ea: Expected Obj, but got VT
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_01b5: Expected Obj, but got Ref
		//IL_01cd: Expected Obj, but got Ref
		//IL_01db: Expected Obj, but got Ref
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0210: Expected VT, but got Ref
		//IL_021e: Expected VT, but got Ref
		//IL_02d5: Expected VT, but got Ref
		//IL_02ea: Expected VT, but got Ref
		//IL_02e5: Expected native int or pointer, but got VT
		//IL_02fd: Expected Obj, but got Ref
		//IL_030b: Expected Obj, but got Ref
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected Obj, but got Unknown
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected Obj, but got Unknown
		//IL_074f: Expected Obj, but got I4
		//IL_032d: Expected VT, but got Ref
		//IL_035f: Expected Obj, but got I
		//IL_0374: Expected VT, but got I
		//IL_0389: Expected VT, but got I
		//IL_03a8: Expected I, but got Obj
		//IL_03b8: Expected Obj, but got I
		//IL_03d9: Expected Obj, but got I4
		//IL_03d9: Expected Obj, but got I
		//IL_03f1: Expected Obj, but got Ref
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected Obj, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected Obj, but got Unknown
		//IL_04c6: Expected Obj, but got Ref
		//IL_04de: Expected Obj, but got Ref
		//IL_04ec: Expected Obj, but got Ref
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Expected Obj, but got Unknown
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Expected Obj, but got Unknown
		//IL_0577: Expected VT, but got Ref
		//IL_0592: Expected VT, but got Ref
		//IL_05e9: Expected VT, but got Ref
		//IL_05fe: Expected VT, but got Ref
		//IL_05f9: Expected native int or pointer, but got VT
		//IL_0611: Expected Obj, but got Ref
		//IL_061f: Expected Obj, but got Ref
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Expected Obj, but got Unknown
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Expected Obj, but got Unknown
		//IL_07e5: Expected Obj, but got I4
		//IL_0644: Expected VT, but got Ref
		//IL_0661: Expected Obj, but got I
		//IL_0676: Expected Obj, but got I
		//IL_068b: Expected Obj, but got I
		//IL_06a0: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
		UniversalRenderingData universalRenderingData = frameData.Get<UniversalRenderingData>();
		UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
		UniversalLightData universalLightData = frameData.Get<UniversalLightData>();
		RenderQueueRange opaque = RenderQueueRange.opaque;
		RenderQueueRange? renderQueueRange = opaque;
		RenderQueueRange? renderQueueRange2 = default;
		int num = default;
		FilteringSettings filteringSettings = new FilteringSettings((RenderQueueRange?)(object)(&renderQueueRange2), -1, layer, num);
		nint num2 = (nint)typeof(ForegroundPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ rbx_v4 (Il2CppClass<GameScripts.Rendering.ForegroundPass>)+98]");
		object obj3 = 0;
		SortingCriteria sortingCriteria = default;
		DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings((ShaderTagId)obj3, universalRenderingData, cameraData, (UniversalLightData)num, sortingCriteria);
		bool flag = universalRenderingData == null;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
		obj4 = drawingSettings.m_SortingSettings;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+50]");
		_ = 0;
		_ = drawingSettings.shaderPassNames;
		object obj5 = obj4 + 128;
		object obj6 = drawingSettings - -128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v17 (UnityEngine.Rendering.DrawingSettings)+70]");
		_ = 0;
		obj5 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+50]");
		_ = 0;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 688));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		object obj10 = obj9 + 128;
		object obj11 = obj8 + 128;
		_ = 0;
		FilteringSettings filteringSettings2 = (FilteringSettings)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
		DrawingSettings drawSettings = (DrawingSettings)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-70]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21-10]");
		_ = 0;
		obj10 = obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v21+50]");
		_ = 0;
		RendererListParams rendererListParams = (RendererListParams)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 688));
		*(RendererListParams*)(nint)rendererListParams = new RendererListParams((CullingResults)(&renderQueueRange2), drawSettings, filteringSettings2);
		ForegroundPass foregroundPass = (ForegroundPass)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 352));
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 688));
		object obj13 = default;
		obj12 = obj13;
		foregroundPass = this;
		object obj14;
		do
		{
			foregroundPass = (ForegroundPass)(foregroundPass + 128);
			obj12 += 128;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24-60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24-50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24-40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24-30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24-20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24-10]");
			_ = 0;
			obj14 = !flag;
		}
		while (obj14 != null);
		RendererListParams renderers = (RendererListParams)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 352));
		foregroundPass = (ForegroundPass)obj12;
		ForegroundPass foregroundPass2 = foregroundPass;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24+10]");
		((ScriptableRenderPass)foregroundPass2).renderPassEvent__BackingField = RenderPassEvent.BeforeRendering;
		ForegroundPass foregroundPass3 = foregroundPass;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24+20]");
		((ScriptableRenderPass)foregroundPass3).m_PassName = (string)0;
		ForegroundPass foregroundPass4 = foregroundPass;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24+30]");
		((ScriptableRenderPass)foregroundPass4).m_ColorAttachmentIndices = (NativeArray<int>)0;
		ForegroundPass foregroundPass5 = foregroundPass;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v24+40]");
		((ScriptableRenderPass)foregroundPass5).m_InputAttachmentIndices = (NativeArray<int>)0;
		TakeDepthBack(renderGraph, resourceData, renderers);
		nint num3 = (nint)typeof(ForegroundPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ rax_v28 (Il2CppClass<GameScripts.Rendering.ForegroundPass>)+98]");
		object obj15 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rdx_v15+8]");
		DrawingSettings drawingSettings2 = RenderingUtils.CreateDrawingSettings((List<ShaderTagId>)0, universalRenderingData, cameraData, (UniversalLightData)num, sortingCriteria);
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		object obj17 = obj16 + 128;
		_ = drawingSettings2.m_SortingSettings;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v29 (UnityEngine.Rendering.DrawingSettings)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v29 (UnityEngine.Rendering.DrawingSettings)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v29 (UnityEngine.Rendering.DrawingSettings)+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v29 (UnityEngine.Rendering.DrawingSettings)+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v29 (UnityEngine.Rendering.DrawingSettings)+50]");
		_ = 0;
		object obj18 = drawingSettings2 - -128;
		_ = drawingSettings2.shaderPassNames;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v29 (UnityEngine.Rendering.DrawingSettings)+70]");
		_ = 0;
		obj17 = obj18;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v30+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v30+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v30+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v30+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v30+50]");
		_ = 0;
		object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 1024));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
		_ = 0;
		obj21 = obj20;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+60]");
		_ = 0;
		object obj22 = obj21 + 128;
		object obj23 = obj20 + 128;
		FilteringSettings filteringSettings3 = (FilteringSettings)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32+70]");
		_ = 0;
		DrawingSettings drawSettings2 = (DrawingSettings)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
		obj22 = obj23;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ rax_v33+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ rax_v33+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ rax_v33+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ rax_v33+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ rax_v33+50]");
		_ = 0;
		RendererListParams rendererListParams2 = (RendererListParams)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 1024));
		CullingResults cullingResults = default;
		*(RendererListParams*)(nint)rendererListParams2 = new RendererListParams((CullingResults)(&cullingResults), drawSettings2, filteringSettings3);
		RenderGraph renderGraph2 = (RenderGraph)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 352));
		object obj24 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 1024));
		renderGraph2 = renderGraph;
		obj24 = obj13;
		object obj25;
		do
		{
			renderGraph2 = (RenderGraph)(renderGraph2 + 128);
			obj24 += 128;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36-60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36-50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36-40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36-30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36-20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36-10]");
			_ = 0;
			obj25 = !flag;
		}
		while (obj25 != null);
		RendererListParams renderers2 = (RendererListParams)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 352));
		renderGraph2 = (RenderGraph)obj24;
		RenderGraph renderGraph3 = renderGraph2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36+10]");
		renderGraph3.nativeCompiler = (UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler.NativePassCompiler)0;
		RenderGraph renderGraph4 = renderGraph2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36+20]");
		renderGraph4.m_Resources = (UnityEngine.Rendering.RenderGraphModule.RenderGraphResourceRegistry)0;
		RenderGraph renderGraph5 = renderGraph2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36+30]");
		renderGraph5.m_builderInstance = (UnityEngine.Rendering.RenderGraphModule.RenderGraphBuilders)0;
		RenderGraph renderGraph6 = renderGraph2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rax_v36+40]");
		renderGraph6.m_RenderPasses = (List<UnityEngine.Rendering.RenderGraphModule.RenderGraphPass>)0;
		DrawOverWorld(renderGraph, resourceData, renderers2);
	}

	private unsafe static void TakeDepthBack(RenderGraph renderGraph, UniversalResourceData resourceData, RendererListParams renderers)
	{
		//IL_0059: Expected I, but got Obj
		//IL_0069: Expected Obj, but got I
		//IL_0083: Expected native int or pointer, but got VT
		//IL_00cb: Expected Obj, but got VT
		//IL_0107: Expected native int or pointer, but got VT
		//IL_011b: Expected native int or pointer, but got VT
		//IL_012d: Expected Ref, but got VT
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_045b: Expected Obj, but got I
		//IL_0473: Expected I, but got Obj
		//IL_0252: Expected Obj, but got I
		//IL_0413: Expected Obj, but got I
		//IL_0423: Expected Obj, but got I
		//IL_03d9: Expected Obj, but got I4
		//IL_0345: Expected Obj, but got I4
		//IL_035b: Expected Obj, but got I
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Expected Obj, but got Unknown
		//IL_02d0: Expected I, but got Obj
		//IL_02e0: Expected Obj, but got I
		//IL_02f8: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0EB20");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		nint num = (nint)typeof(ShaderTagId);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rax_v9 (Il2CppClass<UnityEngine.Rendering.ShaderTagId>)+98]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DCD0");
		NativeArray<ShaderTagId>? tagValues = default;
		((RendererListParams*)(nint)renderers)->tagValues = tagValues;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E069E0");
		RenderStateBlock renderStateBlock = new RenderStateBlock(RenderStateMask.Depth);
		DepthState depthState = new DepthState(writeEnabled: true, CompareFunction.Always);
		object obj3 = renderStateBlock;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DCD0");
		NativeArray<RenderStateBlock>? stateBlocks = default;
		((RendererListParams*)(nint)renderers)->stateBlocks = stateBlocks;
		_ = 0;
		((RendererListParams*)(nint)renderers)->isPassTagName = false;
		RendererListHandle rendererListHandle = renderGraph.CreateRendererList(ref *(RendererListParams*)renderers);
		object obj4 = default;
		object obj5 = default;
		object obj14;
		if (obj4 != null)
		{
			_ = rendererListHandle.type;
			_ = rendererListHandle.handle__BackingField;
			if (obj4 != null)
			{
				if (obj5 != null)
				{
					object obj6 = obj4 + 16;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
					bool flag = resourceData == null;
					int num2 = 9;
					if (!flag)
					{
						TextureHandle activeDepthTexture = resourceData.activeDepthTexture;
						bool flag2 = obj5 == null;
						UnityEngine.Rendering.RenderGraphModule.ResourceHandle resourceHandle = default;
						num2 = (int)(&resourceHandle);
						if (!flag2)
						{
							object obj7 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v7+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_0292;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v7+90]");
							object obj8 = 0;
							bool flag3 = false;
							while (true)
							{
								object obj9 = (flag3 ? 1 : 0) + (flag3 ? 1 : 0);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v558 @ r8_v25+v585 @ rax_v56*8]");
								if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
								{
									break;
								}
								flag3 = (byte)((flag3 ? 1u : 0u) + 1u) != 0;
								bool flag4 = flag3;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v7+126]");
								if ((nint)(flag4 ? 1 : 0) < (nint)0)
								{
									continue;
								}
								goto IL_0292;
							}
							object obj10 = (flag3 ? 1 : 0) + (flag3 ? 1 : 0);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v558 @ r8_v25+8+v616 @ rcx_v37*8]");
							object obj11 = (nint)0 + (nint)2;
							object obj12 = obj11 + 19;
							object obj13 = obj12 << 4;
							obj14 = obj13 + obj7;
							goto IL_044b;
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
		IL_044b:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v625 @ r9_v14+8]");
		object obj15 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v625 @ r9_v14] (should have been resolved before IL gen)");
		nint num3 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v658 @ rcx_v24 (Il2CppClass<GameScripts.Rendering.ForegroundPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v661 @ rax_v40+8]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v661 @ rax_v40+8]");
		if ((nint)0 == 0)
		{
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
			{
				//IL_000a: Expected VT, but got Ref
				//IL_0025: Expected VT, but got Ref
				RendererListHandle rendererListHandle2 = default;
				RendererList rendererList = (RendererListHandle)(&rendererListHandle2);
				context.cmd.DrawRendererList((RendererList)(&rendererListHandle2));
			};
			nint num4 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v689 @ rax_v48 (Il2CppClass<GameScripts.Rendering.ForegroundPass+<>c>)+98]");
			object obj16 = 0;
			baseRenderFunc = baseRenderFunc2;
			obj15 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
		if (obj5 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_0292:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj17 = default;
		obj14 = obj17;
		goto IL_044b;
	}

	private unsafe static void DrawOverWorld(RenderGraph renderGraph, UniversalResourceData resourceData, RendererListParams renderers)
	{
		//IL_001c: Expected Ref, but got VT
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0141: Expected Obj, but got I
		//IL_014a: Expected Obj, but got I4
		//IL_0558: Expected Obj, but got I
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_0998: Expected Obj, but got I
		//IL_020d: Expected Obj, but got I
		//IL_0216: Expected Obj, but got I4
		//IL_059b: Expected Obj, but got I
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Expected Obj, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected Obj, but got Unknown
		//IL_0777: Expected I, but got Obj
		//IL_07a9: Expected Obj, but got I
		//IL_081d: Expected I, but got Obj
		//IL_084f: Expected Obj, but got I
		//IL_09c5: Expected Obj, but got I
		//IL_02d1: Expected Obj, but got I
		//IL_02da: Expected Obj, but got I4
		//IL_08b8: Expected I, but got Obj
		//IL_05ec: Expected Obj, but got I
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected Obj, but got Unknown
		//IL_0a65: Expected I, but got Obj
		//IL_0950: Expected Obj, but got I
		//IL_0960: Expected Obj, but got I
		//IL_08ea: Expected Obj, but got I
		//IL_09e4: Expected Obj, but got I
		//IL_0390: Expected Obj, but got I
		//IL_0399: Expected Obj, but got I4
		//IL_04cd: Expected I, but got Obj
		//IL_04dd: Expected Obj, but got I
		//IL_04f5: Expected Obj, but got I4
		//IL_062f: Expected Obj, but got I
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected Obj, but got Unknown
		//IL_0a03: Expected Obj, but got I
		//IL_044f: Expected Obj, but got I
		//IL_0458: Expected Obj, but got I4
		//IL_0672: Expected Obj, but got I
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0EB20");
		RendererListHandle rendererListHandle = renderGraph.CreateRendererList(ref *(RendererListParams*)renderers);
		object obj = default;
		object obj2 = default;
		UnityEngine.Rendering.RenderGraphModule.ResourceHandle resourceHandle = default;
		int num;
		if (obj != null)
		{
			_ = rendererListHandle.type;
			_ = rendererListHandle.handle__BackingField;
			if (obj != null)
			{
				if (obj2 != null)
				{
					object obj3 = obj + 16;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
					bool flag = resourceData == null;
					num = 9;
					if (!flag)
					{
						TextureHandle activeColorTexture = resourceData.activeColorTexture;
						bool flag2 = obj2 == null;
						num = (int)(&resourceHandle);
						if (!flag2)
						{
							object obj4 = obj2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r10_v7+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_0181;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r10_v7+90]");
							object obj5 = 0;
							object obj6 = 0;
							while (true)
							{
								object obj7 = obj6 + obj6;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r8_v50+v439 @ rax_v145*8]");
								if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
								{
									break;
								}
								obj6++;
								object obj8 = obj6;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r10_v7+126]");
								if ((nint)obj8 < 0)
								{
									continue;
								}
								goto IL_0181;
							}
							object obj9 = obj6 + obj6;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r8_v50+8+v497 @ rcx_v115*8]");
							object obj10 = (nint)0 + (nint)19;
							object obj11 = obj10 << 4;
							object obj12 = obj11 + obj4;
							goto IL_0190;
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
		IL_0181:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0190;
		IL_09f3:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1549 @ r9_v22+8]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1549 @ r9_v22] (should have been resolved before IL gen)");
		goto IL_0a57;
		IL_09b5:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1109 @ r9_v41+8]");
		obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1109 @ r9_v41] (should have been resolved before IL gen)");
		goto IL_0a29;
		IL_0190:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v494 @ rax_v22] (should have been resolved before IL gen)");
		TextureHandle activeDepthTexture = resourceData.activeDepthTexture;
		bool flag3 = obj2 == null;
		num = (int)(&resourceHandle);
		object obj23;
		if (!flag3)
		{
			object obj14 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ r10_v10+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_024d;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ r10_v10+90]");
			object obj15 = 0;
			object obj16 = 0;
			while (true)
			{
				object obj17 = obj16 + obj16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v578 @ r8_v47+v581 @ rax_v140*8]");
				if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
				{
					break;
				}
				obj16++;
				object obj18 = obj16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ r10_v10+126]");
				if ((nint)obj18 < 0)
				{
					continue;
				}
				goto IL_024d;
			}
			object obj19 = obj16 + obj16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v578 @ r8_v47+8+v637 @ rcx_v107*8]");
			object obj20 = (nint)0 + (nint)2;
			object obj21 = obj20 + 19;
			object obj22 = obj21 << 4;
			obj23 = obj22 + obj14;
			goto IL_0988;
		}
		throw new NullReferenceException();
		IL_03d0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj25 = default;
		object obj24 = obj25;
		goto IL_09d4;
		IL_0a29:
		TextureHandle additionalShadowsTexture = resourceData.additionalShadowsTexture;
		nint num2 = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj26 = default;
		if (obj26 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1186 @ rax_v89 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
			object obj27 = 0;
			if (obj26 == obj27)
			{
				if (obj2 != null)
				{
					object obj28 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1140 @ r10_v15+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_03d0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1140 @ r10_v15+90]");
					object obj29 = 0;
					object obj30 = 0;
					while (true)
					{
						object obj31 = obj30 + obj30;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1244 @ r8_v36+v1247 @ rax_v98*8]");
						if (0 == (nint)typeof(IBaseRenderGraphBuilder))
						{
							break;
						}
						obj30++;
						object obj32 = obj30;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1140 @ r10_v15+126]");
						if ((nint)obj32 < 0)
						{
							continue;
						}
						goto IL_03d0;
					}
					object obj33 = obj30 + obj30;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1244 @ r8_v36+8+v1335 @ rcx_v76*8]");
					object obj34 = (nint)0 + (nint)19;
					object obj35 = obj34 << 4;
					obj24 = obj35 + obj28;
					goto IL_09d4;
				}
				throw new NullReferenceException();
			}
		}
		goto IL_0a40;
		IL_09d4:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1342 @ r9_v30+8]");
		obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1342 @ r9_v30] (should have been resolved before IL gen)");
		goto IL_0a40;
		IL_0a40:
		TextureHandle ssaoTexture = resourceData.ssaoTexture;
		nint num3 = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj36 = default;
		object obj46;
		if (obj36 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1431 @ rax_v69 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
			object obj37 = 0;
			if (obj36 == obj37)
			{
				if (obj2 != null)
				{
					object obj38 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1374 @ r10_v14+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_048f;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1374 @ r10_v14+90]");
					object obj39 = 0;
					object obj40 = 0;
					while (true)
					{
						object obj41 = obj40 + obj40;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1478 @ r8_v31+v1483 @ rax_v78*8]");
						if (0 == (nint)typeof(IBaseRenderGraphBuilder))
						{
							break;
						}
						obj40++;
						object obj42 = obj40;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1374 @ r10_v14+126]");
						if ((nint)obj42 < 0)
						{
							continue;
						}
						goto IL_048f;
					}
					object obj43 = obj40 + obj40;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1478 @ r8_v31+8+v1543 @ rcx_v61*8]");
					object obj44 = (nint)0 + (nint)19;
					object obj45 = obj44 << 4;
					obj46 = obj45 + obj38;
					goto IL_09f3;
				}
				throw new NullReferenceException();
			}
		}
		goto IL_0a57;
		IL_024d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj47 = default;
		obj23 = obj47;
		goto IL_0988;
		IL_0a57:
		nint num4 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1435 @ rcx_v44 (Il2CppClass<GameScripts.Rendering.ForegroundPass+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1437 @ rax_v57+10]");
		BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1437 @ rax_v57+10]");
		if ((nint)0 == 0)
		{
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
			{
				//IL_000a: Expected VT, but got Ref
				//IL_0025: Expected VT, but got Ref
				RendererListHandle rendererListHandle2 = default;
				RendererList rendererList = (RendererListHandle)(&rendererListHandle2);
				context.cmd.DrawRendererList((RendererList)(&rendererListHandle2));
			};
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1509 @ rax_v65 (Il2CppClass<GameScripts.Rendering.ForegroundPass+<>c>)+98]");
			object obj48 = 0;
			baseRenderFunc = baseRenderFunc2;
			obj13 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800178E0");
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_0988:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v646 @ r9_v15+8]");
		obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v646 @ r9_v15] (should have been resolved before IL gen)");
		TextureHandle mainShadowsTexture = resourceData.mainShadowsTexture;
		nint num6 = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj58;
		if (obj36 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v843 @ rax_v115 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
			object obj49 = 0;
			if (obj36 == obj49)
			{
				if (obj2 != null)
				{
					object obj50 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v790 @ r10_v19+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0311;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v790 @ r10_v19+90]");
					object obj51 = 0;
					object obj52 = 0;
					while (true)
					{
						object obj53 = obj52 + obj52;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v953 @ r8_v44+v956 @ rax_v124*8]");
						if (0 == (nint)typeof(IBaseRenderGraphBuilder))
						{
							break;
						}
						obj52++;
						object obj54 = obj52;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v790 @ r10_v19+126]");
						if ((nint)obj54 < 0)
						{
							continue;
						}
						goto IL_0311;
					}
					object obj55 = obj52 + obj52;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v953 @ r8_v44+8+v1102 @ rcx_v95*8]");
					object obj56 = (nint)0 + (nint)19;
					object obj57 = obj56 << 4;
					obj58 = obj57 + obj50;
					goto IL_09b5;
				}
				throw new NullReferenceException();
			}
		}
		goto IL_0a29;
		IL_048f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj59 = default;
		obj46 = obj59;
		goto IL_09f3;
		IL_0311:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj60 = default;
		obj58 = obj60;
		goto IL_09b5;
	}

	private static void UseIfValid(IRasterRenderGraphBuilder builder, TextureHandle texture)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BACE0");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800161E0");
		}
	}

	static ForegroundPass()
	{
		//IL_019e: Expected I, but got Obj
		//IL_01ae: Expected Obj, but got I
		//IL_01b7: Expected Obj, but got I4
		//IL_003c: Expected Obj, but got I
		//IL_0097: Expected Obj, but got I
		//IL_007c: Expected VT, but got I4
		//IL_01f8: Expected Obj, but got I
		//IL_0102: Expected Obj, but got I
		//IL_00e7: Expected VT, but got I4
		//IL_022f: Expected Obj, but got I
		//IL_016d: Expected Obj, but got I
		//IL_0152: Expected VT, but got I4
		//IL_0242: Expected I, but got Obj
		//IL_0252: Expected Obj, but got I
		ShaderTagId shaderTagId = new ShaderTagId("DepthOnly");
		nint num = (nint)typeof(ForegroundPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v3 (Il2CppClass<GameScripts.Rendering.ForegroundPass>)+98]");
		object obj = 0;
		obj = 0;
		List<ShaderTagId> list = new List<ShaderTagId>();
		ShaderTagId shaderTagId2 = new ShaderTagId("UniversalForward");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+18]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r8_v5+18]");
		if (num2 >= 0)
		{
			list.AddWithResize((ShaderTagId)0);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+18]");
			object obj3 = (nint)0 + (nint)1;
			_ = 0;
		}
		ShaderTagId shaderTagId3 = new ShaderTagId("UniversalForwardOnly");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+10]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+18]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ r8_v8+18]");
		if (num3 >= 0)
		{
			list.AddWithResize((ShaderTagId)0);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+18]");
			object obj5 = (nint)0 + (nint)1;
			_ = 0;
		}
		ShaderTagId shaderTagId4 = new ShaderTagId("SRPDefaultUnlit");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+10]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+18]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ r8_v11+18]");
		if (num4 >= 0)
		{
			list.AddWithResize((ShaderTagId)0);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (System.Collections.Generic.List`1<UnityEngine.Rendering.ShaderTagId>)+18]");
			object obj7 = (nint)0 + (nint)1;
			_ = 0;
		}
		nint num5 = (nint)typeof(ForegroundPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rax_v20 (Il2CppClass<GameScripts.Rendering.ForegroundPass>)+98]");
		object obj8 = 0;
	}
}
