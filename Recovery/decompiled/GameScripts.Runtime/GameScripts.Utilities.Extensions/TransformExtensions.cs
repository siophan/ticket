using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class TransformExtensions
{
	public unsafe static T GetComponentInTopChildren<T>(UnityEngine.Transform transform)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0064: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_008a: Expected Obj, but got I
		//IL_01d4: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I8
		//IL_021d: Expected Obj, but got I
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		//IL_01b4: Expected VT, but got Obj
		//IL_01a1: Expected Obj, but got I
		//IL_0125: Expected Obj, but got I
		//IL_0182: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ r8 (UnityEngine.Transform)+38]");
		bool flag = (nint)0 != 0;
		UnityEngine.Transform transform2 = transform;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			UnityEngine.Transform transform3 = default;
			transform2 = transform3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ r8 (UnityEngine.Transform)+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v2+8]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v4+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v4+F4]");
		object obj7;
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v4+F4]");
			object obj6 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v4+F4]");
			if ((nint)obj6 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v4+F4]");
			obj7 = (nint)0 + (nint)15;
			object obj8 = obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v4+F4]");
			if ((nint)obj8 > 0)
			{
				goto IL_0241;
			}
		}
		obj7 = 1152921504606846960L;
		goto IL_0241;
		IL_0241:
		object obj9 = obj7 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		bool flag2 = (object)transform == null;
		int num = 0;
		int num2 = 0;
		if (!flag2)
		{
			object obj12 = default;
			T result = default;
			while (true)
			{
				int childCount = transform.childCount;
				if (num < childCount)
				{
					UnityEngine.Transform child = transform.GetChild(num2);
					if ((object)child == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ r8 (UnityEngine.Transform)+38]");
					object obj10 = 0;
					object obj11 = obj10;
					obj4 = obj11;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v272 @ rdx_v11] (should have been resolved before IL gen)");
					if (obj12 == null)
					{
						num2++;
						num = num2;
						continue;
					}
					object obj13 = (object)(&obj2);
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+40]");
					object obj13 = 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (T)ex;
	}

	public static UnityEngine.Transform GetRootTransform(UnityEngine.Transform transform)
	{
		//IL_006b: Expected Obj, but got I4
		//IL_0013: Expected Obj, but got I4
		object obj = 0;
		UnityEngine.Transform transform2 = transform;
		while (true)
		{
			if (obj == null)
			{
				obj = 1;
			}
			if (transform2 != null)
			{
				if ((object)transform2 == null)
				{
					break;
				}
				UnityEngine.Transform parent = transform2.parent;
				transform2 = parent;
				continue;
			}
			return transform2;
		}
		return (UnityEngine.Transform)(object)new NullReferenceException();
	}

	public static List<UnityEngine.Transform> FindChildren(UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
	{
		List<UnityEngine.Transform> list = new List<UnityEngine.Transform>();
		bool flag = (object)parent == null;
		int num = 0;
		int num2 = 0;
		if (!flag)
		{
			object obj = default;
			while (true)
			{
				int childCount = parent.childCount;
				if (num < childCount)
				{
					UnityEngine.Transform child = parent.GetChild(num2);
					if (match == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [match @ rdx (System.Predicate`1<UnityEngine.Transform>)+18] (should have been resolved before IL gen)");
					if (obj != null)
					{
						if (list == null)
						{
							break;
						}
						list.Add(child);
					}
					num2++;
					num = num2;
					continue;
				}
				return list;
			}
		}
		return (List<UnityEngine.Transform>)(object)new NullReferenceException();
	}

	public static UnityEngine.Transform FindChild(UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
	{
		bool flag = (object)parent == null;
		int num = 0;
		int num2 = 0;
		if (!flag)
		{
			object obj = default;
			while (true)
			{
				int childCount = parent.childCount;
				UnityEngine.Transform result;
				if (num < childCount)
				{
					result = parent.GetChild(num2);
					if (match == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [match @ rdx (System.Predicate`1<UnityEngine.Transform>)+18] (should have been resolved before IL gen)");
					if (obj == null)
					{
						num2++;
						num = num2;
						continue;
					}
				}
				else
				{
					result = null;
				}
				return result;
			}
		}
		return (UnityEngine.Transform)(object)new NullReferenceException();
	}

	public unsafe static void ForEachChildRecursively(UnityEngine.Transform transform, Action<UnityEngine.Transform> action, bool reverseOrder = false)
	{
		//IL_001a: Expected Obj, but got Ref
		//IL_0022: Expected Obj, but got Ref
		//IL_035f: Expected I, but got Obj
		//IL_016f: Expected I4, but got Obj
		//IL_017f: Expected Obj, but got I
		//IL_01ab: Expected I, but got Obj
		//IL_01b9: Expected I, but got Obj
		//IL_0139: Expected Obj, but got I
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_01df: Expected Obj, but got I
		//IL_0214: Expected I, but got Obj
		//IL_0222: Expected I, but got Obj
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_03a1: Expected I, but got Obj
		//IL_0272: Expected I, but got Obj
		//IL_027a: Expected I, but got Obj
		//IL_0297: Expected I, but got Obj
		UnityEngine.Transform transform2 = default;
		IEnumerator enumerator = transform2.GetEnumerator();
		object obj2 = default;
		object obj = (object)(&obj2);
		UnityEngine.Transform transform3 = default;
		object obj3 = (object)(&transform3);
		object obj4 = default;
		object obj12 = default;
		UnityEngine.Transform transform6;
		object obj13 = default;
		UnityEngine.Transform transform7 = default;
		UnityEngine.Transform transform8;
		while (true)
		{
			object obj11;
			bool flag2;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (obj4 != null)
				{
					bool flag = obj2 == null;
					transform2 = null;
					if (flag)
					{
						goto IL_02ef;
					}
					object obj5 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r10_v5+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00ec;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r10_v5+90]");
					flag2 = false;
					UnityEngine.Transform transform4 = null;
					while (true)
					{
						object obj6 = (object)transform4 + (object)transform4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ r8_v10 (System.Boolean)+v314 @ rax_v37*8]");
						if (0 == (nint)typeof(IEnumerator))
						{
							break;
						}
						transform4 = (UnityEngine.Transform)(transform4 + 1);
						UnityEngine.Transform transform5 = transform4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r10_v5+126]");
						if ((nint)transform5 < 0)
						{
							continue;
						}
						goto IL_00ec;
					}
					object obj7 = (object)transform4 + (object)transform4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ r8_v10 (System.Boolean)+8+v377 @ rcx_v27*8]");
					object obj8 = (nint)0 + (nint)1;
					object obj9 = obj8 + 19;
					object obj10 = obj9 << 4;
					obj11 = obj10 + obj5;
					goto IL_0347;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				obj3 = obj12;
				if (obj12 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				return;
			}
			throw new NullReferenceException();
			IL_0238:
			if (!reverseOrder)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [action @ rdx (System.Action`1<UnityEngine.Transform>)+18] (should have been resolved before IL gen)");
			}
			ForEachChildRecursively(transform6, action);
			bool flag3 = !reverseOrder;
			nint num = unchecked((nint)null);
			nint num2;
			nint num3;
			if (!flag3)
			{
				bool flag4 = action == null;
				flag2 = false;
				num2 = unchecked((nint)null);
				num3 = (nint)action;
				if (flag4)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [action @ rdx (System.Action`1<UnityEngine.Transform>)+18] (should have been resolved before IL gen)");
				num = unchecked((nint)null);
			}
			continue;
			IL_00ec:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			flag2 = true;
			obj11 = obj13;
			goto IL_0347;
			IL_02ef:
			throw new NullReferenceException();
			IL_0347:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v385 @ rdx_v11] (should have been resolved before IL gen)");
			nint num4 = (nint)typeof(UnityEngine.Transform);
			if ((object)transform7 == null)
			{
				transform6 = null;
				goto IL_0238;
			}
			flag2 = (byte)(int)transform7 != 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ rdx_v13 (Il2CppClass<UnityEngine.Transform>)+128]");
			object obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ r8_v10 (System.Boolean)+128]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ rdx_v13 (Il2CppClass<UnityEngine.Transform>)+128]");
			bool flag5 = num5 < 0;
			num2 = (nint)typeof(IEnumerator);
			num3 = (nint)typeof(UnityEngine.Transform);
			transform8 = transform7;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ r8_v10 (System.Boolean)+A8]");
				object obj15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v433 @ rax_v32+FFFFFFF8+v418 @ rax_v31*8]");
				bool flag6 = 0 != (nint)typeof(UnityEngine.Transform);
				transform6 = transform7;
				num2 = (nint)typeof(IEnumerator);
				num3 = (nint)typeof(UnityEngine.Transform);
				transform8 = transform7;
				if (!flag6)
				{
					goto IL_0238;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			goto IL_02ef;
		}
		transform8 = transform6;
		throw new NullReferenceException();
	}

	public static UnityEngine.Transform FindChildRecursive(UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
	{
		//IL_0047: Expected Obj, but got I4
		//IL_00ee: Expected Obj, but got I4
		if (match != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [match @ rdx (System.Predicate`1<UnityEngine.Transform>)+18] (should have been resolved before IL gen)");
			object obj = default;
			UnityEngine.Transform result;
			if (obj == null)
			{
				bool flag = (object)parent == null;
				object obj2 = 0;
				result = null;
				int num = 0;
				int num2 = 0;
				if (flag)
				{
					goto IL_0123;
				}
				object obj3 = default;
				while (true)
				{
					int childCount = parent.childCount;
					if (num >= childCount)
					{
						break;
					}
					UnityEngine.Transform child = parent.GetChild(num2);
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [match @ rdx (System.Predicate`1<UnityEngine.Transform>)+18] (should have been resolved before IL gen)");
					bool flag2 = obj3 != null;
					result = child;
					if (flag2)
					{
						break;
					}
					UnityEngine.Transform transform = FindChildRecursive(child, match);
					if (obj2 == null)
					{
						obj2 = 1;
					}
					bool flag3 = transform == null;
					result = transform;
					if (flag3)
					{
						num2++;
						result = transform;
						num = num2;
						continue;
					}
					break;
				}
			}
			else
			{
				result = parent;
			}
			return result;
		}
		goto IL_0123;
		IL_0123:
		return (UnityEngine.Transform)(object)new NullReferenceException();
	}

	public static Vector3[] GetPositionsArray(IList<UnityEngine.Transform> transforms)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0038: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_02ee: Expected I, but got Obj
		//IL_0056: Expected Obj, but got I
		//IL_005f: Expected Obj, but got I4
		//IL_00d6: Expected I, but got Obj
		//IL_0202: Expected Obj, but got I
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_010e: Expected Obj, but got I
		//IL_0117: Expected Obj, but got I4
		//IL_0245: Expected Obj, but got I
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected Obj, but got Unknown
		//IL_01ba: Expected Obj, but got F4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		Vector3[] array = new Vector3[obj];
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		object obj13 = default;
		UnityEngine.Transform transform = default;
		while (true)
		{
			nint num = (nint)transforms;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Transform>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0096;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Transform>>)+90]");
			object obj5 = 0;
			object obj6 = 0;
			while (true)
			{
				object obj7 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v195 @ r8_v15+v198 @ rax_v29*8]");
				if (0 == (nint)typeof(ICollection<UnityEngine.Transform>))
				{
					break;
				}
				obj6++;
				object obj8 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Transform>>)+126]");
				if ((nint)obj8 < 0)
				{
					continue;
				}
				goto IL_0096;
			}
			object obj9 = obj6 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v195 @ r8_v15+8+v301 @ rcx_v24*8]");
			object obj10 = (nint)0 + (nint)19;
			object obj11 = obj10 << 4;
			object obj12 = obj11 + num;
			goto IL_00a5;
			IL_00a5:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v298 @ rax_v9] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
			{
				nint num2 = (nint)transforms;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Transform>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_014e;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Transform>>)+90]");
				object obj14 = 0;
				object obj15 = 0;
				while (true)
				{
					object obj16 = obj15 + obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ r8_v12+v338 @ rcx_v17*8]");
					if (0 == (nint)typeof(IList<UnityEngine.Transform>))
					{
						break;
					}
					obj15++;
					object obj17 = obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Transform>>)+126]");
					if ((nint)obj17 < 0)
					{
						continue;
					}
					goto IL_014e;
				}
				object obj18 = obj15 + obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ r8_v12+8+v394 @ rcx_v19*8]");
				object obj19 = (nint)0 + (nint)19;
				object obj20 = obj19 << 4;
				object obj21 = obj20 + num2;
				goto IL_015d;
			}
			return array;
			IL_015d:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v391 @ rax_v13] (should have been resolved before IL gen)");
			Vector3 position = transform.position;
			if ((nint)obj4 >= array.Length)
			{
				break;
			}
			obj4++;
			obj2 = position.x;
			_ = position.z;
			obj2 += 12;
			obj3 = obj4;
			continue;
			IL_014e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_015d;
			IL_0096:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00a5;
		}
		return (Vector3[])(object)new IndexOutOfRangeException();
	}
}
