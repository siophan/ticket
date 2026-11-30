using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public class OutlineFeature : ScriptableRendererFeature
{
	private Shader shader;

	private readonly List<CameraOutline> outlines;

	private readonly List<OutlinePass> passes;

	private Material material;

	public override void Create()
	{
		List<OutlinePass> list = passes;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		if (shader != null)
		{
			Material material = CoreUtils.CreateEngineMaterial(shader);
			this.material = material;
		}
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_0031: Expected VT, but got Ref
		//IL_003a: Expected Ref, but got VT
		if (!(material != null))
		{
			return;
		}
		CameraData cameraData = (CameraData)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderingData, 8));
		((CameraData*)cameraData)->camera.GetComponents(outlines);
		List<CameraOutline> list = outlines;
		int num = 0;
		CameraOutline cameraOutline = default;
		CameraOutline outline = default;
		for (int num2 = 0; num2 < list._size; num2 = num)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (cameraOutline.IsVisible)
			{
				OutlinePass pass = GetPass(num);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				pass.outline = outline;
				renderer.EnqueuePass(pass);
			}
			list = outlines;
			num++;
		}
	}

	private OutlinePass GetPass(int outlineIndex)
	{
		List<OutlinePass> list = passes;
		int num = default;
		OutlinePass result = default;
		while (true)
		{
			List<System.__Canon> list2 = (List<System.__Canon>)(object)passes;
			if (list._size <= outlineIndex)
			{
				OutlinePass outlinePass = new OutlinePass(material);
				((ScriptableRenderPass)outlinePass).renderPassEvent__BackingField = RenderPassEvent.AfterRenderingPostProcessing;
				int version = list2._version + 1;
				list2._version = version;
				System.__Canon[] items = list2._items;
				if (list2._size >= items.Length)
				{
					((List<System.__Canon>)(object)passes).AddWithResize((System.__Canon)(object)outlinePass);
				}
				else
				{
					int size = list2._size + 1;
					list2._size = size;
					if (list2._size >= items.Length)
					{
						break;
					}
					items[num] = (System.__Canon)(object)outlinePass;
				}
				list = passes;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			return result;
		}
		return (OutlinePass)(object)new IndexOutOfRangeException();
	}

	protected override void Dispose(bool disposing)
	{
		List<OutlinePass> list = passes;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		CoreUtils.Destroy(material);
		material = null;
	}

	public OutlineFeature()
	{
		List<CameraOutline> list = new List<CameraOutline>();
		outlines = list;
		passes = new List<OutlinePass>();
		base._002Ector();
	}
}
