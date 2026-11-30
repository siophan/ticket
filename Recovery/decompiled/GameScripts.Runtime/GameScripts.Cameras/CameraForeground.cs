using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Cameras;

public class CameraForeground : MonoBehaviour
{
	private class ForegroundObject
	{
		public readonly Renderer[] Renderers;

		public readonly HashSet<object> Sources;

		public ForegroundObject(Renderer[] renderers)
		{
			HashSet<object> sources = (HashSet<object>)(object)new HashSet<System.__Canon>();
			Sources = sources;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			Renderers = renderers;
		}
	}

	private RenderingLayerMask layer;

	private readonly Dictionary<GameObject, ForegroundObject> foregroundObjects;

	private readonly List<GameObject> targetsToHide;

	public bool IsVisible
	{
		get
		{
			//IL_00a9: Expected I4, but got Obj
			if (foregroundObjects != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816B5470");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public uint Layer
	{
		get
		{
			//IL_000c: Expected I4, but got VT
			return (uint)(int)layer;
		}
	}

	public void Show(GameObject target, object source)
	{
		//IL_0130: Expected Obj, but got I
		//IL_0093: Expected Obj, but got I
		//IL_00ae: Expected Obj, but got I
		//IL_00b7: Expected Obj, but got I4
		//IL_00c0: Expected Obj, but got I4
		//IL_00c9: Expected Obj, but got I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected I4, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_0109: Expected Obj, but got I4
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)foregroundObjects).TryGetValue((System.__Canon)(object)target, out System.__Canon _);
		object item = source;
		if (!flag)
		{
			Renderer[] componentsInChildren = target.GetComponentsInChildren<Renderer>(includeInactive: true);
			ForegroundObject foregroundObject = new ForegroundObject(null);
			HashSet<object> sources = (HashSet<object>)(object)new HashSet<System.__Canon>();
			foregroundObject.Sources = sources;
			foregroundObject.Renderers = componentsInChildren;
			((Dictionary<System.__Canon, System.__Canon>)(object)foregroundObjects).Add((System.__Canon)(object)target, (System.__Canon)(object)foregroundObject);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (GameScripts.Cameras.CameraForeground+ForegroundObject)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (GameScripts.Cameras.CameraForeground+ForegroundObject)+10]");
			object obj2 = (nint)0 + (nint)32;
			object obj3 = 0;
			object obj4 = 0;
			object obj5 = 0;
			while (true)
			{
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r14_v7+18]");
				if ((nint)obj6 >= 0)
				{
					break;
				}
				uint renderingLayerMask = ((Renderer)obj2).renderingLayerMask;
				if (obj5 == null)
				{
					obj5 = 1;
				}
				int renderingLayerMask2 = (int)(layer | renderingLayerMask);
				((Renderer)obj2).renderingLayerMask = (uint)renderingLayerMask2;
				obj3++;
				obj2 += 8;
				obj4 = obj3;
			}
			item = source;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (GameScripts.Cameras.CameraForeground+ForegroundObject)+18]");
		bool flag2 = ((HashSet<object>)0).Add(item);
	}

	public void Hide(GameObject target, object source)
	{
		//IL_004a: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I
		//IL_00c9: Expected Obj, but got I
		//IL_00e4: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I4
		//IL_00f6: Expected Obj, but got I4
		//IL_00ff: Expected Obj, but got I4
		//IL_0108: Expected Obj, but got I4
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_013b: Expected Obj, but got I4
		//IL_01dc: Expected Obj, but got VT
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected I4, but got Unknown
		//IL_017b: Expected Obj, but got I4
		if (!((Dictionary<System.__Canon, System.__Canon>)(object)foregroundObjects).TryGetValue((System.__Canon)(object)target, out System.__Canon _))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+18]");
		if (!((HashSet<System.__Canon>)0).Remove((System.__Canon)source))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+18]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rcx_v6+20]");
		if ((nint)0 > (nint)0)
		{
			return;
		}
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)foregroundObjects).Remove((System.__Canon)(object)target);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+10]");
		object obj3 = (nint)0 + (nint)32;
		object obj4 = 0;
		object obj5 = 0;
		object obj6 = 0;
		object obj7 = 0;
		while (true)
		{
			object obj8 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r15_v5+18]");
			if ((nint)obj8 >= 0)
			{
				break;
			}
			if (obj7 == null)
			{
				obj7 = 1;
			}
			if ((UnityEngine.Object)obj3 != null)
			{
				uint renderingLayerMask = ((Renderer)obj3).renderingLayerMask;
				if (obj6 == null)
				{
					obj6 = 1;
				}
				object obj9 = ~layer;
				int renderingLayerMask2 = (int)(obj9 & renderingLayerMask);
				((Renderer)obj3).renderingLayerMask = (uint)renderingLayerMask2;
			}
			obj4++;
			obj3 += 8;
			obj5 = obj4;
		}
	}

	public void HideAll(object source)
	{
		List<GameObject> list = targetsToHide;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		Dictionary<GameObject, ForegroundObject>.KeyCollection keys = foregroundObjects.Keys;
		((List<System.__Canon>)(object)targetsToHide).AddRange((IEnumerable<System.__Canon>)(object)keys);
		List<GameObject> list2 = targetsToHide;
		int num = 0;
		GameObject target = default;
		for (int num2 = 0; num2 < list2._size; num2 = num)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Hide(target, source);
			list2 = targetsToHide;
			num++;
		}
	}

	private void PutOnLayer(Renderer[] renderers)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_002e: Expected Obj, but got I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I4, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_006e: Expected Obj, but got I4
		object obj = renderers + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj4 < renderers.Length)
		{
			uint renderingLayerMask = ((Renderer)obj).renderingLayerMask;
			if (obj3 == null)
			{
				obj3 = 1;
			}
			int renderingLayerMask2 = (int)(layer | renderingLayerMask);
			((Renderer)obj).renderingLayerMask = (uint)renderingLayerMask2;
			obj2++;
			obj += 8;
			obj4 = obj2;
		}
	}

	private void TakeOffLayer(Renderer[] renderers)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_002e: Expected Obj, but got I4
		//IL_0037: Expected Obj, but got I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_006a: Expected Obj, but got I4
		//IL_010b: Expected Obj, but got VT
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected I4, but got Unknown
		//IL_00aa: Expected Obj, but got I4
		object obj = renderers + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		while ((nint)obj5 < renderers.Length)
		{
			if (obj4 == null)
			{
				obj4 = 1;
			}
			if ((UnityEngine.Object)obj != null)
			{
				uint renderingLayerMask = ((Renderer)obj).renderingLayerMask;
				if (obj3 == null)
				{
					obj3 = 1;
				}
				object obj6 = ~layer;
				int renderingLayerMask2 = (int)(obj6 & renderingLayerMask);
				((Renderer)obj).renderingLayerMask = (uint)renderingLayerMask2;
			}
			obj2++;
			obj += 8;
			obj5 = obj2;
		}
	}

	public CameraForeground()
	{
		Dictionary<GameObject, ForegroundObject> dictionary = new Dictionary<GameObject, ForegroundObject>();
		foregroundObjects = dictionary;
		targetsToHide = new List<GameObject>();
		base._002Ector();
	}
}
