using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Cameras;

public class CameraOutline : MonoBehaviour
{
	private class OutlinedObject
	{
		public readonly HashSet<object> Sources;

		public readonly MeshRenderer[] Renderers;

		public OutlinedObject(MeshRenderer[] renderers)
		{
			HashSet<object> sources = (HashSet<object>)(object)new HashSet<System.__Canon>();
			Sources = sources;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			Renderers = renderers;
		}
	}

	private RenderingLayerMask layer;

	private float boundsPadding;

	private readonly Dictionary<GameObject, OutlinedObject> outlinedObjects;

	public unsafe Color Color
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			Color color = default;
			((Color*)(nint)color)->r = (float)field;
			return color;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			field = (Color)value.r;
		}
	}

	public unsafe Color FillColor
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			Color color = default;
			((Color*)(nint)color)->r = (float)field;
			return color;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			field = (Color)value.r;
		}
	}

	public float Width
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool IsVisible
	{
		get
		{
			//IL_00a9: Expected I4, but got Obj
			if (outlinedObjects != null)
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

	public float Opacity
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public float FillOpacity
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public unsafe Color DrawnColor
	{
		get
		{
			//IL_0008: Expected native int or pointer, but got VT
			Color color = default;
			float r = default;
			((Color*)(nint)color)->r = r;
			return color;
		}
	}

	public unsafe Color DrawnFillColor
	{
		get
		{
			//IL_0008: Expected native int or pointer, but got VT
			Color color = default;
			float r = default;
			((Color*)(nint)color)->r = r;
			return color;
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
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)outlinedObjects).TryGetValue((System.__Canon)(object)target, out System.__Canon _);
		object item = source;
		if (!flag)
		{
			MeshRenderer[] componentsInChildren = target.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			OutlinedObject outlinedObject = new OutlinedObject(null);
			HashSet<object> sources = (HashSet<object>)(object)new HashSet<System.__Canon>();
			outlinedObject.Sources = sources;
			outlinedObject.Renderers = componentsInChildren;
			((Dictionary<System.__Canon, System.__Canon>)(object)outlinedObjects).Add((System.__Canon)(object)target, (System.__Canon)(object)outlinedObject);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (GameScripts.Cameras.CameraOutline+OutlinedObject)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (GameScripts.Cameras.CameraOutline+OutlinedObject)+18]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (GameScripts.Cameras.CameraOutline+OutlinedObject)+10]");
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
		if (!((Dictionary<System.__Canon, System.__Canon>)(object)outlinedObjects).TryGetValue((System.__Canon)(object)target, out System.__Canon _))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+10]");
		if (!((HashSet<System.__Canon>)0).Remove((System.__Canon)source))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+10]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rcx_v6+20]");
		if ((nint)0 > (nint)0)
		{
			return;
		}
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)outlinedObjects).Remove((System.__Canon)(object)target);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+18]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ stack_10_v3 (System.__Canon)+18]");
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

	public unsafe Rect GetViewportArea(Camera viewer)
	{
		//IL_0042: Expected VT, but got I4
		//IL_004f: Expected VT, but got I8
		//IL_0059: Expected VT, but got I4
		//IL_0062: Expected Obj, but got I4
		//IL_006b: Expected Obj, but got I4
		//IL_0088: Expected Obj, but got I4
		//IL_0091: Expected Obj, but got Ref
		//IL_023f: Expected native int or pointer, but got VT
		//IL_00af: Expected Obj, but got I
		//IL_02b9: Expected Obj, but got I
		//IL_02c6: Expected Obj, but got I4
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_0150: Expected Obj, but got I4
		//IL_018b: Expected Obj, but got I
		//IL_01d6: Expected VT, but got Ref
		//IL_01e3: Expected Obj, but got Ref
		//IL_0210: Expected F4, but got I
		//IL_020b: Expected native int or pointer, but got VT
		Dictionary<GameObject, OutlinedObject>.ValueCollection values = outlinedObjects.Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		Vector2 min = (Vector2)2139095039;
		Vector2 max = (Vector2)4286578687L;
		Bounds bounds = (Bounds)0;
		object obj = 0;
		object obj2 = 0;
		object obj3 = default;
		object obj4 = default;
		Bounds bounds2 = default;
		Bounds bounds4 = default;
		Rect rect = default;
		float xMin = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj3 != null)
			{
				bool flag = obj4 == null;
				object obj5 = 0;
				Dictionary<GameObject, OutlinedObject> dictionary = (Dictionary<GameObject, OutlinedObject>)(&bounds2);
				if (!flag)
				{
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ stack_-A0+18]");
						object obj6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ stack_-A0+18]");
						if ((nint)0 != 0)
						{
							object obj7 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v26+18]");
							if ((nint)obj7 >= 0)
							{
								break;
							}
							object obj8 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v26+18]");
							if ((nint)obj8 < 0)
							{
								if (obj == null)
								{
									obj = 1;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v26+20+v117 @ rsi_v9*8]");
								bool flag2 = (UnityEngine.Object)0 != null;
								obj2 = 0;
								if (flag2)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v26+20+v117 @ rsi_v9*8]");
									if ((nint)0 != 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v26+20+v117 @ rsi_v9*8]");
										Bounds bounds3 = ((Renderer)0).bounds;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v647 @ stack_10+48]");
										float num = 0f;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v647 @ stack_10+48]");
										float amount = num + 0f;
										bounds.Expand(amount);
										bool flag3 = TryEncloseInViewport(viewer, (Bounds)(&bounds4), ref min, ref max);
										obj2 = (object)(&min);
										if (flag3)
										{
											goto IL_0215;
										}
										goto IL_01f1;
									}
									throw new NullReferenceException();
								}
								goto IL_0215;
							}
							throw new IndexOutOfRangeException();
						}
						throw new NullReferenceException();
						IL_0215:
						obj5++;
					}
					continue;
				}
				throw new NullReferenceException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			((Rect*)(nint)rect)->m_XMin = xMin;
			break;
			IL_01f1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C40]");
			((Rect*)(nint)rect)->m_XMin = 0f;
			break;
		}
		return rect;
	}

	private unsafe static Color FadeBy(Color color, float opacity)
	{
		//IL_0021: Expected native int or pointer, but got VT
		//IL_0033: Expected native int or pointer, but got VT
		//IL_0045: Expected native int or pointer, but got VT
		//IL_0052: Expected native int or pointer, but got VT
		float a = opacity * color.a;
		Color color2 = default;
		((Color*)(nint)color2)->r = color.r;
		((Color*)(nint)color2)->g = color.g;
		((Color*)(nint)color2)->b = color.b;
		((Color*)(nint)color2)->a = a;
		return color2;
	}

	private unsafe static bool TryEncloseInViewport(Camera viewer, Bounds bounds, ref Vector2 min, ref Vector2 max)
	{
		//IL_004d: Expected Obj, but got I4
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		//IL_022b: Expected Obj, but got I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_015a: Expected Obj, but got I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_0190: Expected Obj, but got I4
		//IL_0132: Expected I4, but got Obj
		//IL_006e: Expected VT, but got Ref
		//IL_0080: Invalid comparison between I4 and F4
		//IL_00a4: Expected F4, but got VT
		//IL_00b6: Invalid comparison between F4 and VT
		//IL_0246: Expected Ref, but got F4
		//IL_0258: Expected F4, but got VT
		//IL_026a: Invalid comparison between VT and F4
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected Obj, but got Unknown
		//IL_0294: Expected Ref, but got F4
		Vector3 vector = bounds.m_Center;
		object obj = 0;
		object obj8 = default;
		object obj9 = default;
		object obj11 = default;
		Vector3 vector3 = default;
		while (true)
		{
			object obj2 = obj & 1;
			bool flag = obj2 == null;
			object obj3 = !flag;
			if (obj3 == null)
			{
			}
			object obj4 = obj & 2;
			bool flag2 = obj4 == null;
			object obj5 = !flag2;
			if (obj5 == null)
			{
			}
			object obj6 = obj & 4;
			bool flag3 = obj6 == null;
			object obj7 = !flag3;
			if (obj7 == null)
			{
			}
			if ((object)viewer == null)
			{
				break;
			}
			Vector3 vector2 = viewer.WorldToViewportPoint((Vector3)(&vector));
			if (0f < vector2.z)
			{
				float num = (float)min;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)vector2.x) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref min))
				{
					num = vector2.x;
				}
				bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
				object obj10 = obj9;
				if (!flag4)
				{
					obj10 = obj8;
				}
				ref Vector2 reference = ref *(Vector2*)num;
				float num2 = (float)max;
				if (max <= (object)vector2.x)
				{
					num2 = vector2.x;
				}
				bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
				object obj12 = obj9;
				if (!flag5)
				{
					obj12 = obj11;
				}
				obj++;
				ref Vector2 reference2 = ref *(Vector2*)num2;
				bool flag6 = (nint)obj < 8;
				vector = vector3;
				if (!flag6)
				{
					return true;
				}
				continue;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void PutOnLayer(MeshRenderer[] renderers)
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

	private void TakeOffLayer(MeshRenderer[] renderers)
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

	public CameraOutline()
	{
		//IL_0034: Expected VT, but got I
		//IL_0055: Expected VT, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53760]");
		Color__BackingField = (Color)0;
		Width__BackingField = 2f;
		boundsPadding = 0.1f;
		FillColor__BackingField = (Color)0;
		Dictionary<GameObject, OutlinedObject> dictionary = new Dictionary<GameObject, OutlinedObject>();
		outlinedObjects = dictionary;
		Opacity__BackingField = 1f;
		FillOpacity__BackingField = 1f;
		base._002Ector();
	}
}
