using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

internal class InFocusPass : ScriptableRenderPass
{
	private class PassData
	{
		public float FocusDistance;

		public RendererListHandle Renderers;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static BaseRenderFunc<PassData, RasterGraphContext> _003C_003E9__9_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Rendering.InFocusPass+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal unsafe void _003CRecordRenderGraph_003Eb__9_0(PassData data, RasterGraphContext context)
		{
			//IL_006c: Expected I, but got Obj
			//IL_0015: Expected Obj, but got I
			//IL_0042: Expected VT, but got Ref
			//IL_005d: Expected VT, but got Ref
			nint num = (nint)typeof(InFocusPass);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.InFocusPass>)+98]");
			object obj = 0;
			RasterCommandBuffer cmd = context.cmd;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rdx_v4+4]");
			cmd.SetGlobalFloat(0, data.FocusDistance);
			RendererListHandle rendererListHandle = default;
			RendererList rendererList = (RendererListHandle)(&rendererListHandle);
			context.cmd.DrawRendererList((RendererList)(&rendererListHandle));
		}
	}

	private const int DepthTexturePass = 0;

	private const int ColorTexturePass = 1;

	private static readonly ShaderTagId DepthOnlyTagId;

	private static readonly int FocusDistanceId;

	private readonly Material material;

	private readonly uint layer;

	private float focusDistance;

	public InFocusPass(Material material, uint layer)
	{
		this.material = material;
		this.layer = layer;
		ProfilingSampler profilingSampler = new ProfilingSampler("In Focus");
		profilingSampler._002Ector("In Focus");
		base.profilingSampler = profilingSampler;
	}

	public void Setup(float focusDistance)
	{
		this.focusDistance = focusDistance;
	}

	public unsafe override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
		//IL_08d1: Expected I, but got Obj
		//IL_0903: Expected Obj, but got I
		//IL_00b3: Expected I, but got Obj
		//IL_0932: Expected Obj, but got I
		//IL_00d1: Expected VT, but got Obj
		//IL_00dd: Expected Obj, but got Ref
		//IL_00ea: Expected Obj, but got VT
		//IL_0143: Expected Obj, but got Ref
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_01fb: Expected I4, but got Obj
		//IL_01fb: Expected I4, but got I8
		//IL_01fb: Expected VT, but got Ref
		//IL_0212: Expected VT, but got Ref
		//IL_0233: Expected Obj, but got Ref
		//IL_023b: Expected Obj, but got Ref
		//IL_029f: Expected Obj, but got Ref
		//IL_02ba: Expected Obj, but got Ref
		//IL_0318: Expected VT, but got Ref
		//IL_0318: Expected VT, but got Ref
		//IL_0318: Expected VT, but got Ref
		//IL_0326: Expected Obj, but got Ref
		//IL_032e: Expected Obj, but got Ref
		//IL_0969: Expected Obj, but got I
		//IL_097e: Expected VT, but got I
		//IL_0993: Expected VT, but got I
		//IL_09a8: Expected Obj, but got I
		//IL_09bd: Expected Obj, but got I
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Expected Obj, but got Unknown
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Expected Obj, but got Unknown
		//IL_09f2: Expected Obj, but got I4
		//IL_0373: Expected Obj, but got I
		//IL_0388: Expected VT, but got I
		//IL_039d: Expected VT, but got I
		//IL_0429: Invalid comparison between VT and I4
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected Obj, but got Unknown
		//IL_0552: Invalid comparison between VT and I4
		//IL_0561: Expected VT, but got I4
		//IL_04a8: Expected Obj, but got I
		//IL_04b1: Expected Obj, but got I4
		//IL_05b4: Expected Obj, but got I
		//IL_05bd: Expected Obj, but got I4
		//IL_0a40: Invalid comparison between VT and I4
		//IL_0529: Expected Obj, but got I
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected Obj, but got Unknown
		//IL_07c4: Expected Obj, but got I
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Expected Obj, but got Unknown
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Expected Obj, but got Unknown
		//IL_0623: Expected I, but got Obj
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Expected Obj, but got Unknown
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected Obj, but got Unknown
		//IL_0a9b: Expected Obj, but got I
		//IL_0aab: Expected Obj, but got I
		//IL_069e: Invalid comparison between VT and I4
		//IL_064f: Expected I, but got Obj
		//IL_065f: Expected Obj, but got I
		//IL_0672: Expected I, but got Obj
		//IL_0757: Expected Obj, but got I
		//IL_0779: Invalid comparison between VT and I4
		//IL_06fd: Expected Obj, but got I
		//IL_0706: Expected Obj, but got I4
		//IL_081c: Expected Obj, but got I
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Expected Obj, but got Unknown
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Expected Obj, but got Unknown
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		UniversalResourceData universalResourceData = frameData.Get<UniversalResourceData>();
		TextureHandle cameraDepthTexture = universalResourceData.cameraDepthTexture;
		nint num = (nint)typeof(UnityEngine.Rendering.RenderGraphModule.ResourceHandle);
		object obj = default;
		if (obj == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v466 @ rax_v14 (Il2CppClass<UnityEngine.Rendering.RenderGraphModule.ResourceHandle>)+98]");
		object obj2 = 0;
		if (obj != obj2)
		{
			return;
		}
		TextureHandle texture = default;
		bool flag = GraphicsFormatUtility.IsDepthFormat(renderGraph.GetTextureDesc(ref texture).format);
		ProfilingSampler profilingSampler = base.profilingSampler;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A0E900");
		UniversalRenderingData universalRenderingData = frameData.Get<UniversalRenderingData>();
		UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
		UniversalLightData universalLightData = frameData.Get<UniversalLightData>();
		nint num2 = (nint)typeof(InFocusPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v546 @ rbx_v6 (Il2CppClass<GameScripts.Rendering.InFocusPass>)+98]");
		object obj3 = 0;
		UniversalLightData universalLightData2 = default;
		SortingCriteria sortingCriteria = default;
		DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings((ShaderTagId)obj3, universalRenderingData, cameraData, universalLightData2, sortingCriteria);
		DrawingSettings drawingSettings2 = default;
		object obj4 = (object)(&drawingSettings2);
		obj4 = drawingSettings.m_SortingSettings;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v27 (UnityEngine.Rendering.DrawingSettings)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v27 (UnityEngine.Rendering.DrawingSettings)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v27 (UnityEngine.Rendering.DrawingSettings)+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v27 (UnityEngine.Rendering.DrawingSettings)+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v27 (UnityEngine.Rendering.DrawingSettings)+50]");
		_ = 0;
		_ = drawingSettings.shaderPassNames;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref drawingSettings2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v27 (UnityEngine.Rendering.DrawingSettings)+70]");
		_ = 0;
		object obj6 = drawingSettings - -128;
		obj5 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rax_v28+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rax_v28+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rax_v28+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rax_v28+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rax_v28+50]");
		_ = 0;
		drawingSettings2.overrideMaterial = material;
		RenderQueueRange opaque = RenderQueueRange.opaque;
		RenderQueueRange? renderQueueRange = opaque;
		RenderQueueRange? renderQueueRange2 = default;
		FilteringSettings filteringSettings = new FilteringSettings((RenderQueueRange?)(object)(&renderQueueRange2), -1, layer, (int)universalLightData2);
		bool flag2 = universalRenderingData == null;
		FilteringSettings filteringSettings2 = (FilteringSettings)(&filteringSettings);
		FilteringSettings filteringSettings4 = default;
		object obj33;
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			object obj8 = default;
			object obj7 = (object)(&obj8);
			object obj9 = (object)(&drawingSettings2);
			obj7 = obj9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+60]");
			_ = 0;
			object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v43+70]");
			_ = 0;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref drawingSettings2, 128));
			obj10 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v44+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v44+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v44+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v44+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v44+50]");
			_ = 0;
			CullingResults cullingResults = default;
			FilteringSettings filteringSettings3 = default;
			RendererListParams rendererListParams = new RendererListParams((CullingResults)(&cullingResults), (DrawingSettings)(&obj8), (FilteringSettings)(&filteringSettings3));
			object obj12 = (object)(&rendererListParams);
			RendererListParams desc = default;
			InFocusPass inFocusPass = (InFocusPass)(&desc);
			object obj13 = default;
			obj12 = obj13;
			inFocusPass = this;
			object obj14;
			do
			{
				inFocusPass = (InFocusPass)obj12;
				InFocusPass inFocusPass2 = inFocusPass;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+10]");
				((ScriptableRenderPass)inFocusPass2).renderPassEvent__BackingField = RenderPassEvent.BeforeRendering;
				InFocusPass inFocusPass3 = inFocusPass;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+20]");
				((ScriptableRenderPass)inFocusPass3).m_PassName = (string)0;
				InFocusPass inFocusPass4 = inFocusPass;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+30]");
				((ScriptableRenderPass)inFocusPass4).m_ColorAttachmentIndices = (NativeArray<int>)0;
				InFocusPass inFocusPass5 = inFocusPass;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+40]");
				((ScriptableRenderPass)inFocusPass5).m_InputAttachmentIndices = (NativeArray<int>)0;
				InFocusPass inFocusPass6 = inFocusPass;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+50]");
				((ScriptableRenderPass)inFocusPass6).renderTargetFormat__BackingField = (GraphicsFormat[])0;
				InFocusPass inFocusPass7 = inFocusPass;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+60]");
				inFocusPass7.material = (Material)0;
				inFocusPass = (InFocusPass)(inFocusPass + 128);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+70]");
				_ = 0;
				obj12 += 128;
				obj14 = !flag2;
			}
			while (obj14 != null);
			inFocusPass = (InFocusPass)obj12;
			InFocusPass inFocusPass8 = inFocusPass;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+10]");
			((ScriptableRenderPass)inFocusPass8).renderPassEvent__BackingField = RenderPassEvent.BeforeRendering;
			InFocusPass inFocusPass9 = inFocusPass;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+20]");
			((ScriptableRenderPass)inFocusPass9).m_PassName = (string)0;
			InFocusPass inFocusPass10 = inFocusPass;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+30]");
			((ScriptableRenderPass)inFocusPass10).m_ColorAttachmentIndices = (NativeArray<int>)0;
			InFocusPass inFocusPass11 = inFocusPass;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rax_v47+40]");
			((ScriptableRenderPass)inFocusPass11).m_InputAttachmentIndices = (NativeArray<int>)0;
			RendererListHandle rendererListHandle = renderGraph.CreateRendererList(ref desc);
			object obj15 = default;
			if (obj15 != null)
			{
				_ = rendererListHandle.type;
				_ = rendererListHandle.handle__BackingField;
				if (obj15 != null)
				{
					_ = focusDistance;
					if (obj15 != null)
					{
						if (filteringSettings4 != (FilteringSettings)(object)0)
						{
							object obj16 = obj15 + 20;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
							if (!flag)
							{
								RenderQueueRange renderQueueRange3 = filteringSettings4.m_RenderQueueRange;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v920 @ r10_v14 (UnityEngine.Rendering.RenderQueueRange)+126]");
								if ((nint)0 >= (nint)0)
								{
									goto IL_04e8;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v920 @ r10_v14 (UnityEngine.Rendering.RenderQueueRange)+90]");
								object obj17 = 0;
								object obj18 = 0;
								while (true)
								{
									object obj19 = obj18 + obj18;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v975 @ r8_v44+v978 @ rax_v110*8]");
									if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
									{
										break;
									}
									obj18++;
									object obj20 = obj18;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v920 @ r10_v14 (UnityEngine.Rendering.RenderQueueRange)+126]");
									if ((nint)obj20 < 0)
									{
										continue;
									}
									goto IL_04e8;
								}
								object obj21 = obj18 + obj18;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v975 @ r8_v44+8+v1110 @ rcx_v88*8]");
								object obj22 = (nint)0 + (nint)19;
								object obj23 = obj22 << 4;
								object obj24 = obj23 + renderQueueRange3;
								goto IL_04f7;
							}
							bool flag3 = filteringSettings4 == (FilteringSettings)(object)0;
							filteringSettings2 = (FilteringSettings)9;
							if (!flag3)
							{
								RenderQueueRange renderQueueRange4 = filteringSettings4.m_RenderQueueRange;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v937 @ r10_v13 (UnityEngine.Rendering.RenderQueueRange)+126]");
								if ((nint)0 >= (nint)0)
								{
									goto IL_05f4;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v937 @ r10_v13 (UnityEngine.Rendering.RenderQueueRange)+90]");
								object obj25 = 0;
								object obj26 = 0;
								while (true)
								{
									object obj27 = obj26 + obj26;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1049 @ r8_v39+v1052 @ rax_v101*8]");
									if (0 == (nint)typeof(IRenderAttachmentRenderGraphBuilder))
									{
										break;
									}
									obj26++;
									object obj28 = obj26;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v937 @ r10_v13 (UnityEngine.Rendering.RenderQueueRange)+126]");
									if ((nint)obj28 < 0)
									{
										continue;
									}
									goto IL_05f4;
								}
								object obj29 = obj26 + obj26;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1049 @ r8_v39+8+v1208 @ rcx_v77*8]");
								object obj30 = (nint)0 + (nint)2;
								object obj31 = obj30 + 19;
								object obj32 = obj31 << 4;
								obj33 = obj32 + renderQueueRange4;
								goto IL_0b0d;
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
		IL_0a37:
		object obj35;
		if (filteringSettings4 != (FilteringSettings)(object)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
			nint num3 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1022 @ rcx_v54 (Il2CppClass<GameScripts.Rendering.InFocusPass+<>c>)+98]");
			object CS_0024_003C_003E8__locals0 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1241 @ rax_v66+8]");
			BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc = (BaseRenderFunc<PassData, RasterGraphContext>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1241 @ rax_v66+8]");
			if ((nint)0 == 0)
			{
				BaseRenderFunc<PassData, RasterGraphContext> baseRenderFunc2 = (PassData data, RasterGraphContext context) =>
				{
					//IL_006c: Expected I, but got Obj
					//IL_0015: Expected Obj, but got I
					//IL_0042: Expected VT, but got Ref
					//IL_005d: Expected VT, but got Ref
					nint num8 = (nint)typeof(InFocusPass);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v2 (Il2CppClass<GameScripts.Rendering.InFocusPass>)+98]");
					object obj45 = 0;
					RasterCommandBuffer cmd = context.cmd;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rdx_v4+4]");
					cmd.SetGlobalFloat(0, data.FocusDistance);
					RendererListHandle rendererListHandle2 = default;
					RendererList rendererList = (RendererListHandle)(&rendererListHandle2);
					context.cmd.DrawRendererList((RendererList)(&rendererListHandle2));
				};
				nint num4 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1278 @ rax_v86 (Il2CppClass<GameScripts.Rendering.InFocusPass+<>c>)+98]");
				object obj34 = 0;
				nint num5 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1280 @ rax_v87 (Il2CppClass<GameScripts.Rendering.InFocusPass+<>c>)+98]");
				num3 = (nint)0 + (nint)8;
				baseRenderFunc = baseRenderFunc2;
			}
			if (filteringSettings4 != (FilteringSettings)(object)0)
			{
				nint num6 = 0;
				RenderQueueRange renderQueueRange5 = filteringSettings4.m_RenderQueueRange;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1265 @ r9_v20 (UnityEngine.Rendering.RenderQueueRange)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_073d;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1265 @ r9_v20 (UnityEngine.Rendering.RenderQueueRange)+90]");
				obj35 = 0;
				object obj36 = 0;
				while (true)
				{
					object obj37 = obj36 + obj36;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1337 @ r8_v26+v1287 @ rax_v77*8]");
					if ((nint)0 == 0)
					{
						break;
					}
					obj36++;
					object obj38 = obj36;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1265 @ r9_v20 (UnityEngine.Rendering.RenderQueueRange)+126]");
					if ((nint)obj38 < 0)
					{
						continue;
					}
					goto IL_073d;
				}
				object obj39 = obj36 + obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1337 @ r8_v26+8+v1339 @ rdx_v41*8]");
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r14_v12 (Il2CppMethodInfo)+50]");
				object obj40 = num7 + 0;
				object obj41 = obj40 + 19;
				object obj42 = obj41 << 4;
				object obj43 = obj42 + renderQueueRange5;
				goto IL_075c;
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
		IL_05f4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj44 = default;
		obj33 = obj44;
		goto IL_0b0d;
		IL_04f7:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1107 @ rax_v103] (should have been resolved before IL gen)");
		goto IL_0a37;
		IL_073d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r14_v12 (Il2CppMethodInfo)+50]");
		obj35 = 0;
		goto IL_075c;
		IL_04e8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_04f7;
		IL_075c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1355 @ rax_v69+8] (should have been resolved before IL gen)");
		if (filteringSettings4 != (FilteringSettings)(object)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		return;
		IL_0b0d:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1215 @ r9_v26] (should have been resolved before IL gen)");
		goto IL_0a37;
	}

	static InFocusPass()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_003a: Expected Obj, but got I4
		//IL_0056: Expected I, but got Obj
		//IL_0066: Expected Obj, but got I
		ShaderTagId shaderTagId = new ShaderTagId("DepthOnly");
		nint num = (nint)typeof(InFocusPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v3 (Il2CppClass<GameScripts.Rendering.InFocusPass>)+98]");
		object obj = 0;
		obj = 0;
		int num2 = Shader.PropertyToID("_InFocusDistance");
		nint num3 = (nint)typeof(InFocusPass);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rcx_v5 (Il2CppClass<GameScripts.Rendering.InFocusPass>)+98]");
		object obj2 = 0;
	}
}
