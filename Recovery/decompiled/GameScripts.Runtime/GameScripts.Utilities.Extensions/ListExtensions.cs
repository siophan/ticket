using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class ListExtensions
{
	public static bool ContainsApproximate(List<Vector2> list, Vector2 item, float e = 0.001f)
	{
		//IL_0109: Expected I4, but got Obj
		//IL_0052: Expected Obj, but got VT
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_006f: Invalid comparison between F4 and Obj
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00ad: Invalid comparison between F4 and Obj
		if (list != null)
		{
			int num = 0;
			int num2 = 0;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				int num3 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [list @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if ((nint)num3 >= (nint)0)
				{
					break;
				}
				Vector2 vector = list.get_Item(num2);
				object obj = vector - item;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj2 = obj & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)e) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					object obj3 = obj4 - obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj6 = obj3 & 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)e) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
					{
						return true;
					}
				}
				num2++;
				num = num2;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool ContainsAll<T>(IList<T> source, IList<T> values)
	{
		//IL_0021: Expected Obj, but got I
		//IL_003b: Expected Obj, but got I4
		//IL_0181: Expected I4, but got Obj
		//IL_006e: Expected I, but got Obj
		//IL_0118: Expected Obj, but got I
		//IL_00a6: Expected Obj, but got I
		//IL_00af: Expected Obj, but got I4
		//IL_0145: Expected Obj, but got I
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rdx_v1 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
		object obj = (nint)0 & (nint)1;
		bool flag = obj == null;
		object obj2 = !flag;
		nint num2 = 0;
		if (obj2 == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			IntPtr intPtr = default;
			num2 = intPtr;
		}
		nint num3;
		object obj4 = default;
		if (source != null)
		{
			num3 = (nint)source;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v1 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00e6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v1 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
			object obj3 = 0;
			obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r9_v4+v84 @ rcx_v13*8]");
				if (0 == num2)
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v1 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00e6;
			}
			goto IL_0122;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00e6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00f5;
		IL_00f5:
		object obj7 = null;
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v204 @ rdx_v3 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		nint num5 = 0;
		object obj8 = num5;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v160 @ r9_v3 (should have been resolved before IL gen)");
		goto IL_0122;
		IL_0122:
		object obj9 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r9_v4+8+v139 @ rcx_v15*8]");
		object obj10 = (nint)0 + (nint)4;
		object obj11 = obj10 + 19;
		object obj12 = obj11 << 4;
		object obj13 = obj12 + num3;
		goto IL_00f5;
	}

	public unsafe static bool ContainsAllWithoutRepetition<T>(List<T> source, List<T> values)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002e: Expected Obj, but got I
		//IL_0300: Expected Obj, but got I
		//IL_0308: Expected Obj, but got Ref
		//IL_0347: Expected Obj, but got I
		//IL_034f: Expected Obj, but got Ref
		//IL_02e0: Expected I4, but got Obj
		//IL_015d: Expected Obj, but got I
		//IL_0177: Expected Obj, but got I
		//IL_0180: Expected Obj, but got I4
		//IL_0199: Expected Obj, but got Ref
		//IL_01b7: Expected Obj, but got Ref
		//IL_0226: Expected Obj, but got I
		//IL_0240: Expected Obj, but got Ref
		//IL_03b7: Expected Obj, but got Ref
		//IL_0281: Expected Obj, but got I
		//IL_029b: Expected Obj, but got Ref
		//IL_03ff: Expected Obj, but got Ref
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj5 = default;
		object obj7 = default;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
			object obj4 = (nint)0 + (nint)15;
			obj5 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
			if ((nint)obj4 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
			object obj6 = (nint)0 + (nint)15;
			obj7 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
			if ((nint)obj6 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			if (source == null)
			{
				goto IL_02d2;
			}
		}
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v127 @ rcx_v5 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		object obj8 = default;
		object obj10;
		if (obj8 == null)
		{
			if (values != null)
			{
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v213 @ rcx_v36 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
				object obj9 = default;
				if (obj9 != null)
				{
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v316 @ rcx_v38 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
					object obj11 = default;
					obj10 = obj11;
					goto IL_0119;
				}
				goto IL_02c4;
			}
		}
		else
		{
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v209 @ rcx_v34 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
			bool flag = values == null;
			object obj12 = default;
			obj10 = obj12;
			if (!flag)
			{
				goto IL_0119;
			}
		}
		goto IL_02d2;
		IL_0119:
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v247 @ rcx_v10 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		object obj13 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
		{
			goto IL_02c4;
		}
		object obj14 = null;
		nint num7 = 0;
		object obj15 = num7;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v386 @ r8_v5 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r9_v1 (Il2CppClass<T>)+F4]");
		obj = 0;
		object obj16 = 0;
		nint num8 = 0;
		object obj17 = default;
		while (true)
		{
			nint num9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v425 @ rcx_v17 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17))
			{
				object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
				_ = ref obj2;
				nint num10 = 0;
				object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 120));
				nint num11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v430 @ rdx_v11 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1+60]");
				if ((nint)0 == 0)
				{
					break;
				}
				nint num12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v442 @ rcx_v23 (Il2CppClass<T>)+28]");
				object obj20 = (nint)0 >> 31;
				bool flag2 = obj20 != null;
				object obj21 = (object)(&obj2);
				if (!flag2)
				{
					obj21 = obj7;
				}
				object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 120));
				nint num13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v322 @ rdx_v14 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1+60]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					nint num14 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v466 @ rcx_v28 (Il2CppClass<T>)+28]");
					object obj23 = (nint)0 >> 31;
					bool flag3 = obj23 != null;
					object obj24 = (object)(&obj2);
					if (!flag3)
					{
						obj24 = obj5;
					}
					obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 120));
					nint num15 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v394 @ rdx_v16 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
					obj16++;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1+60]");
					num8 = 0;
					continue;
				}
				goto IL_02c4;
			}
			return true;
		}
		goto IL_02d2;
		IL_02c4:
		return false;
		IL_02d2:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static string ListToString<T>(IList<T> list, string separator = null)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0056: Expected Obj, but got I
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected Obj, but got Unknown
		//IL_0095: Expected Obj, but got I4
		//IL_009e: Expected Obj, but got I4
		//IL_00a7: Expected Obj, but got I4
		//IL_0087: Expected Obj, but got I8
		//IL_0527: Expected Obj, but got I
		//IL_0541: Expected Obj, but got I4
		//IL_043f: Expected I, but got Obj
		//IL_00bf: Expected Obj, but got I4
		//IL_00dc: Expected Obj, but got I
		//IL_0401: Expected I, but got Obj
		//IL_0169: Expected Obj, but got Ref
		//IL_0177: Expected I4, but got Obj
		//IL_034c: Expected Obj, but got I
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_01dc: Expected Obj, but got I
		//IL_01f6: Expected Obj, but got I4
		//IL_04ad: Expected I, but got Obj
		//IL_0293: Expected Obj, but got Ref
		//IL_02ab: Expected Obj, but got I
		//IL_02be: Expected I, but got Obj
		//IL_0231: Expected Obj, but got I
		//IL_023a: Expected Obj, but got I4
		//IL_0397: Expected Obj, but got I
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected Obj, but got Unknown
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected Obj, but got Unknown
		//IL_03f4: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r8_v1 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rcx_v2 (Il2CppClass<T>)+F4]");
		if ((nint)obj4 <= 0)
		{
			obj3 = 1152921504606846960L;
		}
		object obj5 = obj3 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		StringBuilder stringBuilder = new StringBuilder();
		object obj6 = 0;
		object obj7 = 0;
		object obj8 = 0;
		IntPtr intPtr = default;
		object obj20 = default;
		IntPtr intPtr2 = default;
		string result = default;
		while (true)
		{
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ rdx_v3 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
			object obj9 = (nint)0 & (nint)1;
			bool flag = obj9 == null;
			object obj10 = !flag;
			nint num3 = 0;
			if (obj10 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				obj8 = 0;
				num3 = intPtr;
			}
			nint num4 = (nint)list;
			object obj11 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
			if ((nint)obj11 >= 0)
			{
				goto IL_0123;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
			object obj12 = 0;
			object obj13 = obj8;
			while (true)
			{
				object obj14 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r9_v11+v284 @ rax_v44*8]");
				if (0 == num3)
				{
					break;
				}
				obj13++;
				object obj15 = obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				bool flag2 = (nint)obj15 < 0;
				obj8 = obj12;
				if (flag2)
				{
					continue;
				}
				goto IL_0123;
			}
			object obj16 = obj13 + obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r9_v11+8+v340 @ rcx_v39*8]");
			object obj17 = (nint)0 + (nint)19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num4;
			obj8 = obj12;
			goto IL_0132;
			IL_0123:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0132;
			IL_0271:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0280;
			IL_0132:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v337 @ rax_v11] (should have been resolved before IL gen)");
			StringBuilder stringBuilder2;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
			{
				object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
				object arg = (int)obj21;
				string value = $"{arg}: ";
				if (stringBuilder == null)
				{
					break;
				}
				stringBuilder2 = stringBuilder.Append(value);
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ rdx_v11 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
				object obj22 = (nint)0 & (nint)1;
				bool flag3 = obj22 == null;
				object obj23 = !flag3;
				nint num6 = 0;
				if (obj23 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					num6 = intPtr2;
				}
				nint num7 = (nint)list;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0271;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
				obj8 = 0;
				object obj24 = 0;
				while (true)
				{
					object obj25 = obj24 + obj24;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ r9_v8+v454 @ rax_v34*8]");
					if (0 == num6)
					{
						break;
					}
					obj24++;
					object obj26 = obj24;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)obj26 < 0)
					{
						continue;
					}
					goto IL_0271;
				}
				object obj27 = obj24 + obj24;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ r9_v8+8+v509 @ rdx_v20*8]");
				object obj28 = (nint)0 + (nint)19;
				object obj29 = obj28 << 4;
				object obj30 = obj29 + num7;
				goto IL_0280;
			}
			nint num8 = (nint)stringBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v409 @ rdx_v6 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
			return result;
			IL_0280:
			_ = ref obj2;
			object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 96));
			obj = obj31;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ rax_v20+8]");
			object obj32 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v524 @ rdx_v14+10] (should have been resolved before IL gen)");
			object value2 = (IntPtr)obj2;
			if (stringBuilder2 == null)
			{
				break;
			}
			StringBuilder stringBuilder3 = stringBuilder2.Append(value2);
			string value3 = ((!string.IsNullOrEmpty(separator)) ? separator : Environment.NewLine);
			StringBuilder stringBuilder4 = stringBuilder3.Append(value3);
			obj7++;
			obj6 = obj7;
			obj8 = 0;
		}
		return (string)(object)new NullReferenceException();
	}

	public static void Shuffle<T>(IList<T> list)
	{
		//IL_0021: Expected Obj, but got I
		//IL_003b: Expected Obj, but got I4
		//IL_0076: Expected Obj, but got I4
		//IL_06c4: Expected Obj, but got I
		//IL_06de: Expected Obj, but got I4
		//IL_051d: Expected I, but got Obj
		//IL_0150: Expected Obj, but got I
		//IL_016a: Expected Obj, but got I4
		//IL_00d4: Expected Obj, but got I
		//IL_057d: Expected I, but got Obj
		//IL_0551: Expected Obj, but got I4
		//IL_03f9: Expected Obj, but got I4
		//IL_040f: Expected Obj, but got I
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Expected Obj, but got Unknown
		//IL_0221: Expected Obj, but got I
		//IL_023b: Expected Obj, but got I4
		//IL_01a5: Expected Obj, but got I
		//IL_05dd: Expected I, but got Obj
		//IL_05b1: Expected Obj, but got I4
		//IL_043c: Expected Obj, but got I4
		//IL_0452: Expected Obj, but got I
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Expected Obj, but got Unknown
		//IL_02d5: Expected Obj, but got I
		//IL_02fb: Expected Obj, but got I
		//IL_0315: Expected Obj, but got I4
		//IL_0276: Expected Obj, but got I
		//IL_027f: Expected Obj, but got I4
		//IL_063e: Expected I, but got Obj
		//IL_0495: Expected Obj, but got I
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected Obj, but got Unknown
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Expected Obj, but got Unknown
		//IL_03af: Expected Obj, but got I
		//IL_0350: Expected Obj, but got I
		//IL_0359: Expected Obj, but got I4
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected Obj, but got Unknown
		//IL_04e6: Expected Obj, but got I
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Expected Obj, but got Unknown
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Expected Obj, but got Unknown
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected Obj, but got Unknown
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v4 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
		object obj = (nint)0 & (nint)1;
		bool flag = obj == null;
		object obj2 = !flag;
		nint num2 = 0;
		if (obj2 == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		int num3 = default;
		object obj3 = num3 - 1;
		if ((nint)obj3 <= 0)
		{
			return;
		}
		int num4 = 0;
		int num5 = 0;
		IntPtr intPtr = default;
		object obj11 = default;
		bool flag3;
		object obj13 = default;
		IntPtr intPtr2 = default;
		IntPtr intPtr3 = default;
		IntPtr intPtr4 = default;
		do
		{
			int num6 = UnityEngine.Random.Range(num4, num3);
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rdx_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj4 = (nint)0 & (nint)1;
			bool flag2 = obj4 == null;
			object obj5 = !flag2;
			nint num8 = 0;
			if (obj5 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				num8 = intPtr;
			}
			nint num9 = (nint)list;
			int num10 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
			if ((nint)num10 >= (nint)0)
			{
				goto IL_0113;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
			object obj6 = 0;
			int num11 = num5;
			while (true)
			{
				object obj7 = num11 + num11;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r9_v17+v238 @ rax_v63*8]");
				if (0 == num8)
				{
					break;
				}
				num11++;
				int num12 = num11;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)num12 < (nint)0)
				{
					continue;
				}
				goto IL_0113;
			}
			object obj8 = num11 + num11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r9_v17+8+v295 @ rcx_v51*8]");
			object obj9 = (nint)0 + (nint)19;
			object obj10 = obj9 << 4;
			obj11 = obj10 + num9;
			goto IL_0122;
			IL_039f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ rax_v23+8]");
			obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v637 @ rax_v23] (should have been resolved before IL gen)");
			num4++;
			flag3 = num4 < (nint)obj3;
			num5 = 0;
			continue;
			IL_01f3:
			object obj12 = obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v405 @ rax_v14] (should have been resolved before IL gen)");
			nint num13 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ rdx_v11 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj14 = (nint)0 & (nint)1;
			bool flag4 = obj14 == null;
			object obj15 = !flag4;
			nint num14 = 0;
			if (obj15 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				num14 = intPtr2;
			}
			nint num15 = (nint)list;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_02b6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
			obj12 = 0;
			object obj16 = 0;
			while (true)
			{
				object obj17 = obj16 + obj16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ r9_v13+v466 @ rax_v41*8]");
				if (0 == num14)
				{
					break;
				}
				obj16++;
				object obj18 = obj16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)obj18 < 0)
				{
					continue;
				}
				goto IL_02b6;
			}
			object obj19 = obj16 + obj16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ r9_v13+8+v523 @ rcx_v37*8]");
			object obj20 = (nint)0 + (nint)1;
			object obj21 = obj20 + 19;
			object obj22 = obj21 << 4;
			object obj23 = obj22 + num15;
			goto IL_02c5;
			IL_02c5:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v18+8]");
			object obj24 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v520 @ rax_v18] (should have been resolved before IL gen)");
			nint num16 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v542 @ rdx_v14 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj25 = (nint)0 & (nint)1;
			bool flag5 = obj25 == null;
			object obj26 = !flag5;
			nint num17 = 0;
			if (obj26 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				num17 = intPtr3;
			}
			nint num18 = (nint)list;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ r10_v7 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0390;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ r10_v7 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
			obj24 = 0;
			object obj27 = 0;
			while (true)
			{
				object obj28 = obj27 + obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ r9_v11+v583 @ rax_v29*8]");
				if (0 == num17)
				{
					break;
				}
				obj27++;
				object obj29 = obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ r10_v7 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)obj29 < 0)
				{
					continue;
				}
				goto IL_0390;
			}
			object obj30 = obj27 + obj27;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ r9_v11+8+v640 @ rcx_v30*8]");
			object obj31 = (nint)0 + (nint)1;
			object obj32 = obj31 + 19;
			object obj33 = obj32 << 4;
			object obj34 = obj33 + num18;
			goto IL_039f;
			IL_0390:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_039f;
			IL_01e4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_01f3;
			IL_0113:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0122;
			IL_0122:
			object obj35 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v292 @ rax_v11] (should have been resolved before IL gen)");
			nint num19 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rdx_v8 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj36 = (nint)0 & (nint)1;
			bool flag6 = obj36 == null;
			object obj37 = !flag6;
			nint num20 = 0;
			if (obj37 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				num20 = intPtr4;
			}
			nint num21 = (nint)list;
			int num22 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
			if ((nint)num22 >= (nint)0)
			{
				goto IL_01e4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
			obj35 = 0;
			int num23 = num5;
			while (true)
			{
				object obj38 = num23 + num23;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ r9_v15+v351 @ rax_v53*8]");
				if (0 == num20)
				{
					break;
				}
				num23++;
				int num24 = num23;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)num24 < (nint)0)
				{
					continue;
				}
				goto IL_01e4;
			}
			object obj39 = num23 + num23;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ r9_v15+8+v408 @ rcx_v44*8]");
			object obj40 = (nint)0 + (nint)19;
			object obj41 = obj40 << 4;
			obj13 = obj41 + num21;
			goto IL_01f3;
			IL_02b6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02c5;
		}
		while (flag3);
	}

	public unsafe static void Shuffle<T>(T[] array)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0051: Expected Obj, but got I
		//IL_031a: Expected Obj, but got I
		//IL_007d: Expected Obj, but got I8
		//IL_035e: Expected Obj, but got I
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Expected Obj, but got Unknown
		//IL_0478: Expected Obj, but got Ref
		//IL_03a2: Expected Obj, but got I
		//IL_03e6: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I4
		//IL_0434: Expected Obj, but got I
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_00c4: Expected I, but got Obj
		//IL_00db: Expected I, but got Obj
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_012c: Expected I, but got Obj
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_019a: Expected I, but got Obj
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01ef: Expected I, but got Obj
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected Obj, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_024e: Expected I, but got Obj
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected Obj, but got Unknown
		//IL_0295: Expected I, but got Obj
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected Obj, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj8;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			object obj4 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj4 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			object obj5 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj5 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			object obj6 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj6 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			object obj7 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj7 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			obj8 = (nint)0 + (nint)15;
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj9 > 0)
			{
				goto IL_0458;
			}
		}
		obj8 = 1152921504606846960L;
		goto IL_0458;
		IL_0458:
		object obj10 = obj8 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		System.Random random = new System.Random();
		random._002Ector();
		object obj11 = array.Length;
		if (array.Length > 1)
		{
			object obj14 = default;
			bool flag;
			do
			{
				object obj12 = obj11 - 1;
				nint num2 = (nint)random;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v474 @ r8_v7 (Il2CppClass<System.Random>)+1A0] (should have been resolved before IL gen)");
				nint num3 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v476 @ rcx_v15 (Il2CppClass<T[]>)+FC]");
				object obj13 = 0 * obj14;
				object obj15 = obj13 + 32;
				object obj16 = obj15 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num4 = (nint)array;
				object obj17 = obj11 - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ rax_v45 (Il2CppClass<T[]>)+FC]");
				object obj18 = 0 * obj17;
				object obj19 = obj18 + 32;
				object obj20 = obj19 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num5 = (nint)array;
				object obj21 = obj11 - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v497 @ rax_v50 (Il2CppClass<T[]>)+FC]");
				object obj22 = 0 * obj21;
				object obj23 = obj22 + 32;
				object obj24 = obj23 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num6 = (nint)array;
				object obj25 = obj11 - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v502 @ rax_v53 (Il2CppClass<T[]>)+FC]");
				object obj26 = 0 * obj25;
				object obj27 = obj26 + 32;
				object obj28 = obj27 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031ED60");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num7 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ rax_v57 (Il2CppClass<T[]>)+FC]");
				object obj29 = 0 * obj14;
				object obj30 = obj29 + 32;
				object obj31 = obj30 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num8 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v516 @ rax_v59 (Il2CppClass<T[]>)+FC]");
				object obj32 = 0 * obj14;
				object obj33 = obj32 + 32;
				object obj34 = obj33 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031ED60");
				flag = (nint)obj12 > 1;
				obj11 = obj12;
			}
			while (flag);
		}
	}

	public static T GetClosest<T>(IList<T> objects, Vector3 target) where T : Component
	{
		//IL_0020: Expected Obj, but got I
		//IL_0030: Expected Obj, but got I
		//IL_006e: Expected Obj, but got I
		//IL_0098: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v3 (Il2CppClass<GameScripts.Utilities.Extensions.ListExtensions+<>c__6`1<T>>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v5+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v5+8]");
		if ((nint)0 == 0)
		{
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rcx_v7 (Il2CppClass<GameScripts.Utilities.Extensions.ListExtensions+<>c__6`1<T>>)+98]");
			object obj3 = 0;
			object obj4 = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818A91F0");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rcx_v11 (Il2CppClass<GameScripts.Utilities.Extensions.ListExtensions+<>c__6`1<T>>)+98]");
			object obj5 = 0;
			obj2 = obj4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1809A9ED0");
		T result = default;
		return result;
	}

	public static T GetClosest<T>(IList<T> objects, Vector3 target, Func<T, Vector3> itemPosition) where T : class
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1809A9ED0");
		T result = default;
		return result;
	}

	public static T GetClosest<T>(IList<T> objects, Vector3 target, Predicate<T> skipIf) where T : Component
	{
		//IL_0020: Expected Obj, but got I
		//IL_0030: Expected Obj, but got I
		//IL_006e: Expected Obj, but got I
		//IL_0098: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rcx_v3 (Il2CppClass<GameScripts.Utilities.Extensions.ListExtensions+<>c__8`1<T>>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v5+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v5+8]");
		if ((nint)0 == 0)
		{
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rcx_v7 (Il2CppClass<GameScripts.Utilities.Extensions.ListExtensions+<>c__8`1<T>>)+98]");
			object obj3 = 0;
			object obj4 = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818A91F0");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v11 (Il2CppClass<GameScripts.Utilities.Extensions.ListExtensions+<>c__8`1<T>>)+98]");
			object obj5 = 0;
			obj2 = obj4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1809A9ED0");
		T result = default;
		return result;
	}

	public static T GetClosest<T>(IList<T> objects, Vector3 target, Func<T, Vector3> itemPosition, Predicate<T> skipIf) where T : class
	{
		//IL_0064: Expected Obj, but got I
		//IL_0082: Expected Obj, but got I
		//IL_009c: Expected Obj, but got I4
		//IL_00f0: Expected Obj, but got I8
		//IL_00f9: Expected Obj, but got I4
		//IL_0102: Expected Obj, but got I4
		//IL_010b: Expected Obj, but got I4
		//IL_063b: Expected Obj, but got I
		//IL_0659: Expected Obj, but got I
		//IL_0673: Expected Obj, but got I4
		//IL_054e: Expected I, but got Obj
		//IL_0134: Expected Obj, but got I4
		//IL_0151: Expected Obj, but got I
		//IL_01e0: Expected Obj, but got I
		//IL_01f0: Expected Obj, but got I
		//IL_0206: Expected Obj, but got I
		//IL_0220: Expected Obj, but got I4
		//IL_0425: Expected Obj, but got I
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Expected Obj, but got Unknown
		//IL_04bd: Expected Obj, but got I
		//IL_04cd: Expected Obj, but got I
		//IL_04e3: Expected Obj, but got I
		//IL_04fd: Expected Obj, but got I4
		//IL_05ae: Expected I, but got Obj
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_0255: Expected Obj, but got I
		//IL_025e: Expected Obj, but got I4
		//IL_02db: Expected Obj, but got I
		//IL_0470: Expected Obj, but got I
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Expected Obj, but got Unknown
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected Obj, but got Unknown
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected Obj, but got Unknown
		//IL_0626: Expected Obj, but got I4
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		if (objects != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
			object obj = 0;
			object obj2 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ rax_v6+12D]");
			object obj3 = (nint)0 & (nint)1;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj5 = default;
			if ((nint)obj5 > 0)
			{
				object obj6 = 4294967295L;
				object obj7 = 0;
				object obj8 = 0;
				object obj9 = 0;
				float num = 3.4028235E+38f;
				IList<T> list = objects;
				object obj14 = default;
				object obj24 = default;
				object obj29 = default;
				object obj37 = default;
				object obj38 = default;
				object obj40 = default;
				IList<T> list2 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
					object obj10 = 0;
					object obj11 = obj10;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v352 @ rdx_v7+12D]");
					object obj12 = (nint)0 & (nint)1;
					bool flag2 = obj12 == null;
					object obj13 = !flag2;
					if (obj13 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						obj9 = 0;
						obj11 = obj14;
					}
					nint num2 = (nint)objects;
					object obj15 = obj9;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)obj15 >= 0)
					{
						goto IL_0198;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
					object obj16 = 0;
					object obj17 = obj9;
					while (true)
					{
						object obj18 = obj17 + obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v369 @ r9_v19+v372 @ rax_v45*8]");
						if (0 == (nint)obj11)
						{
							break;
						}
						obj17++;
						object obj19 = obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
						bool flag3 = (nint)obj19 < 0;
						obj9 = obj16;
						if (flag3)
						{
							continue;
						}
						goto IL_0198;
					}
					object obj20 = obj17 + obj17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v369 @ r9_v19+8+v428 @ rcx_v34*8]");
					object obj21 = (nint)0 + (nint)19;
					object obj22 = obj21 << 4;
					object obj23 = obj22 + num2;
					obj9 = obj16;
					goto IL_01a7;
					IL_01a7:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v425 @ rax_v14] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24))
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
					object obj25 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ rax_v21+10]");
					object obj26 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ rdx_v11+12D]");
					object obj27 = (nint)0 & (nint)1;
					bool flag4 = obj27 == null;
					object obj28 = !flag4;
					if (obj28 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						obj26 = obj29;
					}
					nint num3 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0295;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
					obj9 = 0;
					object obj30 = 0;
					while (true)
					{
						object obj31 = obj30 + obj30;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ r9_v16+v492 @ rax_v35*8]");
						if (0 == (nint)obj26)
						{
							break;
						}
						obj30++;
						object obj32 = obj30;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
						if ((nint)obj32 < 0)
						{
							continue;
						}
						goto IL_0295;
					}
					object obj33 = obj30 + obj30;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ r9_v16+8+v553 @ rcx_v27*8]");
					object obj34 = (nint)0 + (nint)19;
					object obj35 = obj34 << 4;
					object obj36 = obj35 + num3;
					goto IL_02a4;
					IL_0198:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_01a7;
					IL_0295:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_02a4;
					IL_0607:
					obj8++;
					obj7 = obj8;
					obj9 = 0;
					continue;
					IL_02a4:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v550 @ rax_v24] (should have been resolved before IL gen)");
					if (skipIf != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [skipIf @ r9 (System.Predicate`1<T>)+28]");
						list = (IList<T>)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [skipIf @ r9 (System.Predicate`1<T>)+18] (should have been resolved before IL gen)");
						if (obj37 != null)
						{
							goto IL_0607;
						}
					}
					if (itemPosition != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [itemPosition @ r8 (System.Func`2<T, UnityEngine.Vector3>)+18] (should have been resolved before IL gen)");
						float num4 = (float)obj38 - target.x;
						object obj39 = obj40 - obj40;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v625 @ rax_v29+8]");
						object obj41 = 0 - target.z;
						float num5 = num4 * num4;
						object obj42 = obj39 * obj39;
						object obj43 = obj41 * obj41;
						float num6 = (float)obj42 + num5;
						float num7 = num6 + (float)obj43;
						bool flag5 = !(num > num7);
						object obj44 = obj40;
						list = list2;
						if (!flag5)
						{
							obj44 = obj40;
							obj6 = obj8;
							num = num7;
							list = list2;
						}
						goto IL_0607;
					}
					goto IL_0538;
				}
				if ((nint)obj6 != -1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
					object obj45 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v486 @ rax_v16+10]");
					object obj46 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v522 @ rax_v18+12D]");
					object obj47 = (nint)0 & (nint)1;
					bool flag6 = obj47 == null;
					object obj48 = !flag6;
					if (obj48 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					T result = default;
					return result;
				}
			}
			return null;
		}
		goto IL_0538;
		IL_0538:
		return (T)(object)new NullReferenceException();
	}

	public unsafe static Vector3 GetClosest(IList<Vector3> objects, Vector3 target)
	{
		//IL_03ab: Expected VT, but got Obj
		//IL_0385: Expected native int or pointer, but got VT
		//IL_0393: Expected native int or pointer, but got VT
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_00d0: Expected Obj, but got I4
		//IL_00d9: Expected Obj, but got I4
		//IL_0462: Expected I, but got Obj
		//IL_00ee: Expected Obj, but got I
		//IL_00f7: Expected Obj, but got I4
		//IL_0363: Expected F4, but got Obj
		//IL_035e: Expected native int or pointer, but got VT
		//IL_0378: Expected F4, but got I
		//IL_0373: Expected native int or pointer, but got VT
		//IL_016e: Expected I, but got Obj
		//IL_02e9: Expected Obj, but got I
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected Obj, but got Unknown
		//IL_01a6: Expected Obj, but got I
		//IL_01af: Expected Obj, but got I4
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Expected Obj, but got Unknown
		//IL_032c: Expected Obj, but got I
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected Obj, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected Obj, but got Unknown
		if (objects != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			float num3 = default;
			Vector3 vector = default;
			if ((nint)obj > 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v5+8]");
				object obj2 = 0 - target.z;
				object obj3 = default;
				float num = (float)obj3 - target.x;
				float num2 = num3 - num3;
				object obj4 = obj2 * obj2;
				float num4 = num * num;
				float num5 = num2 * num2;
				float num6 = num5 + num4;
				float num7 = num6 + (float)obj4;
				float num8 = num3;
				object obj5 = 1;
				object obj6 = 0;
				object obj15 = default;
				object obj24 = default;
				while (true)
				{
					nint num9 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_012e;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+90]");
					object obj7 = 0;
					object obj8 = 0;
					while (true)
					{
						object obj9 = obj8 + obj8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ r8_v14+v288 @ rax_v30*8]");
						if (0 == (nint)typeof(ICollection<Vector3>))
						{
							break;
						}
						obj8++;
						object obj10 = obj8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
						if ((nint)obj10 < 0)
						{
							continue;
						}
						goto IL_012e;
					}
					object obj11 = obj8 + obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ r8_v14+8+v346 @ rcx_v22*8]");
					object obj12 = (nint)0 + (nint)19;
					object obj13 = obj12 << 4;
					object obj14 = obj13 + num9;
					goto IL_013d;
					IL_013d:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v343 @ rax_v7] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
					{
						break;
					}
					nint num10 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_01e6;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+90]");
					object obj16 = 0;
					object obj17 = 0;
					while (true)
					{
						object obj18 = obj17 + obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ r8_v11+v386 @ rax_v21*8]");
						if (0 == (nint)typeof(IList<Vector3>))
						{
							break;
						}
						obj17++;
						object obj19 = obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
						if ((nint)obj19 < 0)
						{
							continue;
						}
						goto IL_01e6;
					}
					object obj20 = obj17 + obj17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ r8_v11+8+v445 @ rcx_v16*8]");
					object obj21 = (nint)0 + (nint)19;
					object obj22 = obj21 << 4;
					object obj23 = obj22 + num10;
					goto IL_01f5;
					IL_01e6:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_01f5;
					IL_01f5:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v442 @ rax_v12] (should have been resolved before IL gen)");
					float num11 = (float)obj24 - target.x;
					float num12 = num3 - num3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v457 @ rax_v13+8]");
					object obj25 = 0 - target.z;
					num4 = num11 * num11;
					float num13 = num12 * num12;
					obj4 = obj25 * obj25;
					float num14 = num13 + num4;
					float num15 = num14 + (float)obj4;
					bool flag = !(num7 > num15);
					float num16 = num7;
					if (!flag)
					{
						num16 = num15;
					}
					bool flag2 = num7 > num15;
					object obj26 = obj5;
					if (!flag2)
					{
						obj26 = obj6;
					}
					obj5++;
					num7 = num16;
					num8 = num3;
					obj6 = obj26;
					continue;
					IL_012e:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_013d;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014EE0");
				object obj27 = default;
				((Vector3*)(nint)vector)->x = (float)obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9+8]");
				((Vector3*)(nint)vector)->z = 0f;
				return vector;
			}
			((Vector3*)(nint)vector)->x = num3;
			((Vector3*)(nint)vector)->z = 0f;
			return vector;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public static Vector2 GetClosest(IList<Vector2> objects, Vector2 target)
	{
		//IL_02dc: Expected VT, but got Obj
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0083: Expected Obj, but got I4
		//IL_008c: Expected Obj, but got I4
		//IL_0393: Expected I, but got Obj
		//IL_00a1: Expected Obj, but got I
		//IL_00aa: Expected Obj, but got I4
		//IL_0121: Expected I, but got Obj
		//IL_0257: Expected Obj, but got I
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_0159: Expected Obj, but got I
		//IL_0162: Expected Obj, but got I4
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected Obj, but got Unknown
		//IL_029a: Expected Obj, but got I
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		if (objects != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if ((nint)obj > 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj3 = default;
				object obj2 = obj3 - target;
				object obj5 = default;
				object obj6 = default;
				object obj4 = obj5 - obj6;
				object obj7 = obj2 * obj2;
				object obj8 = obj4 * obj4;
				object obj9 = obj8 + obj7;
				object obj10 = 1;
				object obj11 = 0;
				object obj20 = default;
				object obj30 = default;
				while (true)
				{
					nint num = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00e1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+90]");
					object obj12 = 0;
					object obj13 = 0;
					while (true)
					{
						object obj14 = obj13 + obj13;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r8_v14+v256 @ rax_v28*8]");
						if (0 == (nint)typeof(ICollection<Vector2>))
						{
							break;
						}
						obj13++;
						object obj15 = obj13;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj15 < 0)
						{
							continue;
						}
						goto IL_00e1;
					}
					object obj16 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r8_v14+8+v314 @ rcx_v22*8]");
					object obj17 = (nint)0 + (nint)19;
					object obj18 = obj17 << 4;
					object obj19 = obj18 + num;
					goto IL_00f0;
					IL_00f0:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v311 @ rax_v7] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
					{
						break;
					}
					nint num2 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0199;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+90]");
					object obj21 = 0;
					object obj22 = 0;
					while (true)
					{
						object obj23 = obj22 + obj22;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ r8_v11+v352 @ rax_v19*8]");
						if (0 == (nint)typeof(IList<Vector2>))
						{
							break;
						}
						obj22++;
						object obj24 = obj22;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj24 < 0)
						{
							continue;
						}
						goto IL_0199;
					}
					object obj25 = obj22 + obj22;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ r8_v11+8+v410 @ rcx_v16*8]");
					object obj26 = (nint)0 + (nint)19;
					object obj27 = obj26 << 4;
					object obj28 = obj27 + num2;
					goto IL_01a8;
					IL_0199:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_01a8;
					IL_01a8:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v407 @ rax_v10] (should have been resolved before IL gen)");
					object obj29 = obj30 - target;
					object obj31 = obj5 - obj6;
					obj7 = obj29 * obj29;
					object obj32 = obj31 * obj31;
					object obj33 = obj32 + obj7;
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33);
					object obj34 = obj9;
					if (!flag)
					{
						obj34 = obj33;
					}
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33);
					object obj35 = obj10;
					if (!flag2)
					{
						obj35 = obj11;
					}
					obj10++;
					obj9 = obj34;
					obj11 = obj35;
					continue;
					IL_00e1:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_00f0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				Vector2 result = default;
				return result;
			}
			Vector2 result2 = default;
			return result2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public static int GetClosestIndex(IList<Vector3> objects, Vector3 target)
	{
		//IL_0361: Expected I4, but got Obj
		//IL_0353: Expected I4, but got I8
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0418: Expected I, but got Obj
		//IL_00ea: Expected Obj, but got I
		//IL_038b: Expected Obj, but got I4
		//IL_016a: Expected I, but got Obj
		//IL_02cb: Expected Obj, but got I4
		//IL_02e1: Expected Obj, but got I
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected Obj, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_01a2: Expected Obj, but got I
		//IL_03c2: Expected Obj, but got I4
		//IL_030e: Expected Obj, but got I4
		//IL_0324: Expected Obj, but got I
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected Obj, but got Unknown
		if (objects != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if ((nint)obj > 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ rax_v5+8]");
				object obj2 = 0 - target.z;
				object obj3 = default;
				float num = (float)obj3 - target.x;
				object obj5 = default;
				object obj4 = obj5 - obj5;
				object obj6 = obj2 * obj2;
				float num2 = num * num;
				object obj7 = obj4 * obj4;
				float num3 = (float)obj7 + num2;
				float num4 = num3 + (float)obj6;
				object obj8 = obj5;
				int num5 = 1;
				int num6 = 0;
				object obj15 = default;
				object obj22 = default;
				while (true)
				{
					nint num7 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_012a;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+90]");
					object obj9 = 0;
					int num8 = 0;
					while (true)
					{
						object obj10 = num8 + num8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v13+v269 @ rax_v28*8]");
						if (0 == (nint)typeof(ICollection<Vector3>))
						{
							break;
						}
						num8++;
						int num9 = num8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
						if ((nint)num9 < (nint)0)
						{
							continue;
						}
						goto IL_012a;
					}
					object obj11 = num8 + num8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v13+8+v327 @ rcx_v21*8]");
					object obj12 = (nint)0 + (nint)19;
					object obj13 = obj12 << 4;
					object obj14 = obj13 + num7;
					goto IL_0139;
					IL_0139:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v324 @ rax_v7] (should have been resolved before IL gen)");
					if (num5 >= (nint)obj15)
					{
						break;
					}
					nint num10 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_01e2;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+90]");
					object obj16 = 0;
					int num11 = 0;
					while (true)
					{
						object obj17 = num11 + num11;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ r8_v10+v363 @ rax_v19*8]");
						if (0 == (nint)typeof(IList<Vector3>))
						{
							break;
						}
						num11++;
						int num12 = num11;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector3>>)+126]");
						if ((nint)num12 < (nint)0)
						{
							continue;
						}
						goto IL_01e2;
					}
					object obj18 = num11 + num11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ r8_v10+8+v421 @ rcx_v15*8]");
					object obj19 = (nint)0 + (nint)19;
					object obj20 = obj19 << 4;
					object obj21 = obj20 + num10;
					goto IL_01f1;
					IL_01e2:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_01f1;
					IL_01f1:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v418 @ rax_v10] (should have been resolved before IL gen)");
					float num13 = (float)obj22 - target.x;
					object obj23 = obj5 - obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v433 @ rax_v11+8]");
					object obj24 = 0 - target.z;
					num2 = num13 * num13;
					object obj25 = obj23 * obj23;
					obj6 = obj24 * obj24;
					float num14 = (float)obj25 + num2;
					float num15 = num14 + (float)obj6;
					bool flag = !(num4 > num15);
					float num16 = num4;
					if (!flag)
					{
						num16 = num15;
					}
					bool flag2 = num4 > num15;
					int num17 = num5;
					if (!flag2)
					{
						num17 = num6;
					}
					num5++;
					num4 = num16;
					obj8 = obj5;
					num6 = num17;
					continue;
					IL_012a:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0139;
				}
				return num6;
			}
			return -1;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public static T GetFurthest<T>(IList<T> objects, Vector3 target) where T : Component
	{
		//IL_003e: Expected Obj, but got I
		//IL_0058: Expected Obj, but got I4
		//IL_00b2: Expected Obj, but got I8
		//IL_00bb: Expected Obj, but got I4
		//IL_00c4: Expected Obj, but got I4
		//IL_0592: Expected Obj, but got I
		//IL_05ac: Expected Obj, but got I4
		//IL_0498: Expected I, but got Obj
		//IL_0101: Expected Obj, but got I
		//IL_010a: Expected Obj, but got I4
		//IL_0195: Expected Obj, but got I
		//IL_01af: Expected Obj, but got I4
		//IL_038b: Expected Obj, but got I
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected Obj, but got Unknown
		//IL_0427: Expected Obj, but got I
		//IL_0441: Expected Obj, but got I4
		//IL_04f9: Expected I, but got Obj
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_01ea: Expected Obj, but got I
		//IL_01f3: Expected Obj, but got I4
		//IL_03ce: Expected Obj, but got I
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Expected Obj, but got Unknown
		if (objects != null)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v5 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
			object obj = (nint)0 & (nint)1;
			bool flag = obj == null;
			object obj2 = !flag;
			nint num2 = 0;
			if (obj2 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			if ((nint)obj3 > 0)
			{
				object obj4 = 4294967295L;
				object obj5 = 0;
				object obj6 = 0;
				float num3 = -3.4028235E+38f;
				IList<T> list = objects;
				IntPtr intPtr = default;
				object obj17 = default;
				IntPtr intPtr2 = default;
				object obj26 = default;
				Component component = default;
				object obj28 = default;
				while (true)
				{
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v343 @ rdx_v6 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
					object obj7 = (nint)0 & (nint)1;
					bool flag2 = obj7 == null;
					object obj8 = !flag2;
					nint num5 = 0;
					if (obj8 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						num5 = intPtr;
					}
					nint num6 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0141;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
					object obj9 = 0;
					object obj10 = 0;
					while (true)
					{
						object obj11 = obj10 + obj10;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ r9_v9+v395 @ rax_v44*8]");
						if (0 == num5)
						{
							break;
						}
						obj10++;
						object obj12 = obj10;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
						if ((nint)obj12 < 0)
						{
							continue;
						}
						goto IL_0141;
					}
					object obj13 = obj10 + obj10;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ r9_v9+8+v451 @ rcx_v32*8]");
					object obj14 = (nint)0 + (nint)19;
					object obj15 = obj14 << 4;
					object obj16 = obj15 + num6;
					goto IL_0150;
					IL_0141:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0150;
					IL_022a:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0239;
					IL_0150:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v448 @ rax_v14] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17))
					{
						break;
					}
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v479 @ rdx_v10 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
					object obj18 = (nint)0 & (nint)1;
					bool flag3 = obj18 == null;
					object obj19 = !flag3;
					nint num8 = 0;
					if (obj19 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						num8 = intPtr2;
					}
					nint num9 = (nint)objects;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_022a;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
					obj9 = 0;
					object obj20 = 0;
					while (true)
					{
						object obj21 = obj20 + obj20;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ r9_v9+v514 @ rax_v34*8]");
						if (0 == num8)
						{
							break;
						}
						obj20++;
						object obj22 = obj20;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
						if ((nint)obj22 < 0)
						{
							continue;
						}
						goto IL_022a;
					}
					object obj23 = obj20 + obj20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ r9_v9+8+v575 @ rcx_v25*8]");
					object obj24 = (nint)0 + (nint)19;
					object obj25 = obj24 << 4;
					obj26 = obj25 + num9;
					goto IL_0239;
					IL_0239:
					obj9 = obj26;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v572 @ rax_v23] (should have been resolved before IL gen)");
					if ((object)component != null)
					{
						UnityEngine.Transform transform = component.transform;
						if ((object)transform != null)
						{
							Vector3 position = transform.position;
							float num10 = position.x - target.x;
							float num11 = position.z - target.z;
							object obj27 = obj28 - obj28;
							float num12 = num10 * num10;
							float num13 = num11 * num11;
							object obj29 = obj27 * obj27;
							float num14 = (float)obj29 + num12;
							float num15 = num14 + num13;
							bool flag4 = !(num15 > num3);
							float num16 = num3;
							if (!flag4)
							{
								num16 = num15;
							}
							bool flag5 = num15 > num3;
							object obj30 = obj6;
							if (!flag5)
							{
								obj30 = obj4;
							}
							obj6++;
							obj4 = obj30;
							obj5 = obj6;
							num3 = num16;
							list = null;
							continue;
						}
					}
					goto IL_0482;
				}
				if ((nint)obj4 != -1)
				{
					nint num17 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v509 @ rax_v17 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
					object obj31 = (nint)0 & (nint)1;
					bool flag6 = obj31 == null;
					object obj32 = !flag6;
					nint num18 = 0;
					if (obj32 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					T result = default;
					return result;
				}
			}
			return null;
		}
		goto IL_0482;
		IL_0482:
		return (T)(object)new NullReferenceException();
	}

	public static bool IsListsEqual<T>(List<T> listA, List<T> listB, bool orderMatters = false)
	{
		//IL_00be: Expected I4, but got Obj
		nint num3;
		if (!orderMatters)
		{
			if (listA != null)
			{
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v61 @ rcx_v7 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
				if (listB != null)
				{
					nint num2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v128 @ rdx_v6 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
					object obj = default;
					object obj2 = default;
					if (obj == obj2)
					{
						num3 = 0;
						goto IL_00be;
					}
					return false;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		num3 = 0;
		goto IL_00be;
		IL_00be:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v97 @ rcx_v3 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		bool result = default;
		return result;
	}

	public static bool HasElement<T>(IList<T> list, int index)
	{
		//IL_014b: Expected I4, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected I4, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected I4, but got Unknown
		if (index < 0)
		{
			return false;
		}
		if (list != null)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v4 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
			object obj = (nint)0 & (nint)1;
			bool flag = obj == null;
			object obj2 = !flag;
			nint num2 = 0;
			if (obj2 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj4 = default;
			object obj3 = obj4 - 1;
			object obj5 = index - obj3;
			int num3 = index ^ obj3;
			int num4 = index ^ obj5;
			int num5 = num3 & num4;
			bool flag2 = num5 < 0;
			bool flag3 = (nint)obj5 < 0;
			bool flag4 = obj5 == null;
			bool flag5 = flag3 != flag2;
			return flag5 | flag4;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static bool ContainsDuplicates<T>(T[] array)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002e: Expected Obj, but got I
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_02ae: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I8
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected Obj, but got Unknown
		//IL_0305: Expected Obj, but got I
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected Obj, but got Unknown
		//IL_0080: Expected Obj, but got I4
		//IL_008b: Expected Obj, but got I4
		//IL_0072: Expected Obj, but got I8
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_035e: Expected I4, but got Obj
		//IL_00ff: Expected I, but got Obj
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_01a2: Expected I, but got Obj
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_01e5: Expected I, but got Obj
		//IL_01fe: Expected Obj, but got I
		//IL_020f: Expected Obj, but got I
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v2 (Il2CppClass<T>)+F4]");
			obj5 = (nint)0 + (nint)15;
			_ = ref obj2;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj6 > 0)
			{
				goto IL_02d7;
			}
		}
		obj5 = 1152921504606846960L;
		goto IL_02d7;
		IL_02d7:
		object obj7 = obj5 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v2 (Il2CppClass<T>)+F4]");
		if ((nint)obj9 <= 0)
		{
			obj8 = 1152921504606846960L;
		}
		object obj10 = obj8 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		object obj11 = 0;
		object obj12 = 0;
		object obj14 = default;
		object obj28 = default;
		while ((nint)obj12 < array.Length)
		{
			object obj13 = obj11 + 1;
			while ((nint)obj13 < array.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803206D0");
				if ((nint)obj11 < array.Length)
				{
					bool flag = obj14 == null;
					nint num2 = (nint)array;
					if (!flag)
					{
						object obj15 = obj11;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v29 (Il2CppClass<T[]>)+FC]");
						object obj16 = obj15 * 0;
						object obj17 = obj16 + 32;
						object obj18 = obj17 + (object)array;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ rax_v29 (Il2CppClass<T[]>)+FC]");
						object obj19 = 0 * obj11;
						object obj20 = obj19 + 32;
						object obj21 = obj20 + (object)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
						_ = ref obj2;
					}
					nint num3 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v31 (Il2CppClass<T[]>)+FC]");
					object obj22 = 0 * obj13;
					object obj23 = obj22 + 32;
					object obj24 = obj23 + (object)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					object obj25 = (IntPtr)obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+58]");
					object obj26 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ rcx_v24+38]");
					object obj27 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FEE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v410 @ rax_v36 (should have been resolved before IL gen)");
					if (obj28 == null)
					{
						obj13++;
						continue;
					}
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			obj11++;
			obj12 = obj11;
		}
		return false;
	}

	public unsafe static bool ContainsDuplicates<T>(List<T> list)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0023: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_023f: Expected Obj, but got I
		//IL_006b: Expected Obj, but got I8
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected Obj, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected Obj, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected Obj, but got Unknown
		//IL_007d: Expected Obj, but got I8
		//IL_021f: Expected I4, but got Obj
		//IL_008f: Expected Obj, but got I8
		//IL_00a2: Expected Obj, but got I4
		//IL_00ab: Expected Obj, but got I4
		//IL_0385: Expected Obj, but got I
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_0346: Expected Obj, but got I
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_00e9: Expected Obj, but got Ref
		//IL_0119: Expected Obj, but got Ref
		//IL_0137: Expected Obj, but got Ref
		//IL_0155: Expected I, but got Obj
		//IL_0172: Expected Obj, but got Ref
		//IL_018d: Expected Obj, but got I
		//IL_01c7: Expected Obj, but got I
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r8_v1 (Il2CppClass<T>)+F4]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r8_v1 (Il2CppClass<T>)+F4]");
		object obj4 = (nint)0 + (nint)16;
		object obj5 = obj4 + 15;
		object obj6;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r8_v1 (Il2CppClass<T>)+F4]");
			obj6 = (nint)0 + (nint)15;
			_ = ref obj2;
			object obj7 = obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r8_v1 (Il2CppClass<T>)+F4]");
			if ((nint)obj7 > 0)
			{
				goto IL_0268;
			}
		}
		obj6 = 1152921504606846960L;
		goto IL_0268;
		IL_0268:
		object obj8 = obj6 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj9 = obj3 + 15;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			obj9 = 1152921504606846960L;
		}
		object obj10 = obj9 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj11 = obj3 + 15;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			obj11 = 1152921504606846960L;
		}
		object obj12 = obj11 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		if (list != null)
		{
			object obj13 = 0;
			object obj14 = 0;
			object obj15 = obj3;
			object obj17 = default;
			object obj20 = default;
			object obj26 = default;
			while (true)
			{
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ rax_v20 (Il2CppMethodRgctx<GameScripts.Utilities.Extensions.ListExtensions::ContainsDuplicates>)+18]");
				object obj16 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v199 @ rcx_v14] (should have been resolved before IL gen)");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17))
				{
					break;
				}
				object obj18 = obj14 + 1;
				while (true)
				{
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v26 (Il2CppMethodRgctx<GameScripts.Utilities.Extensions.ListExtensions::ContainsDuplicates>)+18]");
					object obj19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v303 @ rcx_v18] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
					{
						break;
					}
					_ = ref obj2;
					nint num4 = 0;
					object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
					obj = obj21;
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v319 @ rdx_v8 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
					_ = ref obj2;
					nint num6 = 0;
					object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v334 @ rdx_v10 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
					object obj24 = (IntPtr)obj2;
					nint num8 = 0;
					object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FEE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
					obj15 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v350 @ rax_v42 (should have been resolved before IL gen)");
					if (obj26 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+98]");
						obj3 = 0;
						obj18++;
						continue;
					}
					return true;
				}
				obj14++;
				obj13 = obj14;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static Dictionary<TKey, TValue> Merge<TKey, TValue>(Dictionary<TKey, TValue>[] dictionaries)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_03ea: Expected Obj, but got I
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected Obj, but got Unknown
		//IL_0750: Expected Obj, but got I
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Expected Obj, but got Unknown
		//IL_042f: Expected Obj, but got Ref
		//IL_0450: Expected Obj, but got I
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected Obj, but got Unknown
		//IL_0494: Expected Obj, but got Ref
		//IL_04af: Expected Obj, but got I
		//IL_001a: Expected Obj, but got I8
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected Obj, but got Unknown
		//IL_0506: Expected Obj, but got I
		//IL_002c: Expected Obj, but got I8
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Expected Obj, but got Unknown
		//IL_055d: Expected Obj, but got I
		//IL_003e: Expected Obj, but got I8
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Expected Obj, but got Unknown
		//IL_05be: Expected Obj, but got I
		//IL_0050: Expected Obj, but got I8
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Expected Obj, but got Unknown
		//IL_0619: Expected Obj, but got I
		//IL_0629: Expected Obj, but got I
		//IL_0062: Expected Obj, but got I8
		//IL_0089: Expected Obj, but got I
		//IL_0099: Expected Obj, but got I
		//IL_00a9: Expected Obj, but got I
		//IL_00db: Expected Obj, but got I4
		//IL_0074: Expected Obj, but got I8
		//IL_0169: Expected Obj, but got I
		//IL_0179: Expected Obj, but got I
		//IL_0189: Expected Obj, but got I
		//IL_0199: Expected Obj, but got I
		//IL_01bb: Expected Obj, but got Ref
		//IL_01ce: Expected Obj, but got Ref
		//IL_01e1: Expected Obj, but got Ref
		//IL_01fa: Expected Obj, but got Ref
		//IL_06bc: Expected Obj, but got I
		//IL_06cc: Expected Obj, but got I
		//IL_06dc: Expected Obj, but got I
		//IL_0382: Expected Obj, but got Ref
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Expected Obj, but got Unknown
		//IL_020f: Expected Obj, but got I
		//IL_021f: Expected Obj, but got I
		//IL_022f: Expected Obj, but got I
		//IL_0237: Expected Obj, but got Ref
		//IL_025b: Expected Obj, but got I
		//IL_026b: Expected Obj, but got I
		//IL_027b: Expected Obj, but got I
		//IL_0283: Expected Obj, but got Ref
		//IL_029d: Expected Obj, but got I
		//IL_02ad: Expected Obj, but got I
		//IL_02bd: Expected Obj, but got I
		//IL_02c5: Expected Obj, but got Ref
		//IL_02fc: Expected Obj, but got I
		//IL_030c: Expected Obj, but got I
		//IL_031c: Expected Obj, but got I
		//IL_0332: Expected Obj, but got I
		//IL_034c: Expected Obj, but got Ref
		//IL_065e: Expected Obj, but got I
		//IL_066e: Expected Obj, but got I
		//IL_0684: Expected Obj, but got I
		//IL_069e: Expected Obj, but got Ref
		//IL_0784: Expected Obj, but got I
		//IL_0794: Expected Obj, but got I
		//IL_07ac: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v2 (Il2CppClass<System.Collections.Generic.Dictionary`2<TKey, TValue>+Enumerator<TKey, TValue>>)+F4]");
		_ = 0;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v3 (Il2CppClass<System.Collections.Generic.KeyValuePair`2<TKey, TValue>>)+F4]");
		_ = 0;
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v4 (Il2CppClass<System.Collections.Generic.Dictionary`2<TKey, TValue>+Enumerator<TKey, TValue>>)+F4]");
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v6 (Il2CppClass<TKey>)+F4]");
			obj5 = (nint)0 + (nint)15;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v6 (Il2CppClass<TKey>)+F4]");
			if ((nint)obj6 <= 0)
			{
				obj5 = 1152921504606846960L;
			}
		}
		object obj7 = obj5 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj8 = (object)(&obj2);
		_ = ref obj2;
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v10 (Il2CppClass<TValue>)+F4]");
		object obj9 = (nint)0 + (nint)15;
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v10 (Il2CppClass<TValue>)+F4]");
		if ((nint)obj10 <= 0)
		{
			obj9 = 1152921504606846960L;
		}
		object obj11 = obj9 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj12 = (object)(&obj2);
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v2 (Il2CppClass<System.Collections.Generic.Dictionary`2<TKey, TValue>+Enumerator<TKey, TValue>>)+F4]");
		object obj13 = (nint)0 + (nint)15;
		object obj14 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v2 (Il2CppClass<System.Collections.Generic.Dictionary`2<TKey, TValue>+Enumerator<TKey, TValue>>)+F4]");
		if ((nint)obj14 <= 0)
		{
			obj13 = 1152921504606846960L;
		}
		object obj15 = obj13 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v3 (Il2CppClass<System.Collections.Generic.KeyValuePair`2<TKey, TValue>>)+F4]");
		object obj16 = (nint)0 + (nint)15;
		object obj17 = obj16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v3 (Il2CppClass<System.Collections.Generic.KeyValuePair`2<TKey, TValue>>)+F4]");
		if ((nint)obj17 <= 0)
		{
			obj16 = 1152921504606846960L;
		}
		object obj18 = obj16 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v2 (Il2CppClass<System.Collections.Generic.Dictionary`2<TKey, TValue>+Enumerator<TKey, TValue>>)+F4]");
		object obj19 = (nint)0 + (nint)15;
		object obj20 = obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v2 (Il2CppClass<System.Collections.Generic.Dictionary`2<TKey, TValue>+Enumerator<TKey, TValue>>)+F4]");
		if ((nint)obj20 <= 0)
		{
			obj19 = 1152921504606846960L;
		}
		object obj21 = obj19 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v3 (Il2CppClass<System.Collections.Generic.KeyValuePair`2<TKey, TValue>>)+F4]");
		object obj22 = (nint)0 + (nint)15;
		object obj23 = obj22;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v3 (Il2CppClass<System.Collections.Generic.KeyValuePair`2<TKey, TValue>>)+F4]");
		if ((nint)obj23 <= 0)
		{
			obj22 = 1152921504606846960L;
		}
		object obj24 = obj22 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
		object obj25 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ rax_v28+38]");
		object obj26 = 0;
		Dictionary<TKey, TValue> dictionary = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
		object obj27 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rax_v30+38]");
		object obj28 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rdx_v5+8]");
		object obj29 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v229 @ rcx_v30] (should have been resolved before IL gen)");
		_ = 0;
		bool flag = dictionaries == null;
		object obj30 = 0;
		Dictionary<TKey, TValue> dictionary2 = dictionary;
		if (!flag)
		{
			object obj41 = default;
			while (true)
			{
				if ((nint)obj30 < dictionaries.Length)
				{
					if ((nint)obj30 < dictionaries.Length)
					{
						if (dictionaries[obj30] == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
						object obj31 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v36+38]");
						object obj32 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ rax_v44+10]");
						object obj33 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+10]");
						obj = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v413 @ rdx_v11+10] (should have been resolved before IL gen)");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
						object obj34 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 232));
						object obj35 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
						object obj36 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
						_ = 0;
						_ = 0;
						object obj37 = (object)(&obj2);
						while (true)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
							object obj38 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ rax_v52+38]");
							object obj39 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v479 @ rdx_v14+58]");
							object obj40 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v256 @ r8_v10] (should have been resolved before IL gen)");
							if (obj41 == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
							object obj42 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ rcx_v42+38]");
							object obj43 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ rax_v56+20]");
							object obj44 = 0;
							obj = (object)(&obj2);
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v485 @ rdx_v16+10] (should have been resolved before IL gen)");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
							object obj45 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v496 @ rcx_v45+38]");
							object obj46 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v497 @ rax_v60+30]");
							object obj47 = 0;
							obj = (object)(&obj2);
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v498 @ rdx_v18+10] (should have been resolved before IL gen)");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
							object obj48 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v505 @ rcx_v47+38]");
							object obj49 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rax_v63+40]");
							object obj50 = 0;
							obj = (object)(&obj2);
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v427 @ rdx_v19+10] (should have been resolved before IL gen)");
							if (dictionary != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
								object obj51 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v508 @ r8_v15+38]");
								object obj52 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v509 @ rax_v66+48]");
								object obj53 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ rcx_v49+28]");
								object obj54 = (nint)0 >> 31;
								bool flag2 = obj54 != null;
								object obj55 = (object)(&obj2);
								if (!flag2)
								{
									obj55 = obj12;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v508 @ r8_v15+38]");
								object obj56 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v527 @ rcx_v50+38]");
								object obj57 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v528 @ rdx_v20+28]");
								object obj58 = (nint)0 >> 31;
								bool flag3 = obj58 != null;
								object obj59 = (object)(&obj2);
								if (!flag3)
								{
									obj59 = obj8;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v508 @ r8_v15+38]");
								object obj60 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v534 @ rcx_v53+50]");
								object obj61 = 0;
								obj37 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 120));
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v452 @ rdx_v21+10] (should have been resolved before IL gen)");
								continue;
							}
							throw new NullReferenceException();
						}
						dictionary2 = (Dictionary<TKey, TValue>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180867040");
						obj30++;
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				return dictionary;
			}
		}
		throw new NullReferenceException();
	}

	public unsafe static bool TryAdd<T>(List<T> list, T item)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002e: Expected Obj, but got I
		//IL_012d: Expected VT, but got Ref
		//IL_0135: Expected Obj, but got Ref
		//IL_0115: Expected I4, but got Obj
		//IL_0076: Expected Obj, but got I
		//IL_0090: Expected Obj, but got Ref
		//IL_019d: Expected Obj, but got Ref
		//IL_00b9: Expected VT, but got Ref
		//IL_01fb: Expected Obj, but got I
		//IL_0215: Expected Obj, but got Ref
		//IL_0231: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj4 = default;
		T val;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
			obj4 = (object)(&obj2);
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rcx_v2 (Il2CppClass<T>)+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0163;
			}
		}
		val = item;
		goto IL_0163;
		IL_0163:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		if (list != null)
		{
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rcx_v4 (Il2CppClass<T>)+28]");
			object obj5 = (nint)0 >> 31;
			bool flag = obj5 != null;
			object obj6 = (object)(&obj2);
			if (!flag)
			{
				obj6 = obj4;
			}
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v117 @ rdx_v3 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+30]");
			if ((nint)0 == 0)
			{
				T val2 = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ rcx_v8 (Il2CppClass<T>)+28]");
				if ((nint)0 < (nint)0)
				{
					val2 = item;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ rcx_v10 (Il2CppClass<T>)+28]");
				object obj8 = (nint)0 >> 31;
				bool flag2 = obj8 != null;
				object obj9 = (object)(&obj2);
				if (!flag2)
				{
					obj9 = obj4;
				}
				object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v168 @ rdx_v6 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
				return true;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static TValue GetRandomValue<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_03a6: Expected Obj, but got I
		//IL_03b6: Expected Obj, but got I
		//IL_03d3: Expected Obj, but got I
		//IL_03e9: Expected Obj, but got I
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected Obj, but got Unknown
		//IL_06fa: Expected Obj, but got I
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected Obj, but got Unknown
		//IL_0441: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Expected Obj, but got Unknown
		//IL_0498: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I8
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Expected Obj, but got Unknown
		//IL_04f9: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I8
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Expected Obj, but got Unknown
		//IL_053d: Expected Obj, but got Ref
		//IL_055d: Expected Obj, but got I
		//IL_0088: Expected Obj, but got I8
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Expected Obj, but got Unknown
		//IL_05b9: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I8
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Expected Obj, but got Unknown
		//IL_0623: Expected Obj, but got Ref
		//IL_00ac: Expected Obj, but got I8
		//IL_00be: Expected Obj, but got I8
		//IL_00d3: Expected Obj, but got I
		//IL_00e3: Expected Obj, but got I
		//IL_0385: Expected Obj, but got I
		//IL_0122: Expected Obj, but got I
		//IL_0132: Expected Obj, but got I
		//IL_0166: Expected Obj, but got I
		//IL_0176: Expected Obj, but got I
		//IL_0186: Expected Obj, but got I
		//IL_01bd: Expected Obj, but got I
		//IL_01cd: Expected Obj, but got I
		//IL_01dd: Expected Obj, but got I
		//IL_01f8: Expected Obj, but got Ref
		//IL_021a: Expected Obj, but got Ref
		//IL_0232: Expected Obj, but got Ref
		//IL_0641: Expected Obj, but got I
		//IL_0651: Expected Obj, but got I
		//IL_0661: Expected Obj, but got I
		//IL_032d: Expected Obj, but got I
		//IL_033b: Expected Obj, but got Ref
		//IL_0343: Expected Obj, but got Ref
		//IL_06bb: Expected Obj, but got I
		//IL_0258: Expected Obj, but got I
		//IL_0268: Expected Obj, but got I
		//IL_0278: Expected Obj, but got I
		//IL_028b: Expected Obj, but got Ref
		//IL_02e7: Expected Obj, but got Ref
		//IL_0310: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ r8+38]");
		bool flag = (nint)0 != 0;
		object obj4 = default;
		object obj3 = obj4;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
			obj3 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v386 @ r9_v4+38]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v2+8]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v2+20]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v2+F4]");
		object obj8 = (nint)0 + (nint)16;
		object obj9 = obj8 + 15;
		object obj10 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
			obj10 = (nint)0 + (nint)15;
			object obj11 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
			if ((nint)obj11 <= 0)
			{
				obj10 = 1152921504606846960L;
			}
		}
		object obj12 = obj10 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v2+F4]");
		object obj13 = (nint)0 + (nint)15;
		object obj14 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v2+F4]");
		if ((nint)obj14 <= 0)
		{
			obj13 = 1152921504606846960L;
		}
		object obj15 = obj13 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		object obj16 = (nint)0 + (nint)15;
		object obj17 = obj16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		if ((nint)obj17 <= 0)
		{
			obj16 = 1152921504606846960L;
		}
		object obj18 = obj16 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v2+F4]");
		object obj19 = (nint)0 + (nint)15;
		object obj20 = obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rcx_v2+F4]");
		if ((nint)obj20 <= 0)
		{
			obj19 = 1152921504606846960L;
		}
		object obj21 = obj19 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		object obj22 = (nint)0 + (nint)15;
		object obj23 = obj22;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		if ((nint)obj23 <= 0)
		{
			obj22 = 1152921504606846960L;
		}
		object obj24 = obj22 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		object obj25 = (nint)0 + (nint)15;
		object obj26 = obj25;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
		if ((nint)obj26 <= 0)
		{
			obj25 = 1152921504606846960L;
		}
		object obj27 = obj25 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
		bool flag2 = (nint)0 == 0;
		object obj28 = (object)(&obj2);
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
			object obj29 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ rax_v31+38]");
			object obj30 = 0;
			object obj31 = obj30;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v239 @ rax_v32] (should have been resolved before IL gen)");
			object obj32 = default;
			if (obj32 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
				object obj33 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rax_v38+38]");
				object obj34 = 0;
				object obj35 = obj34;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v292 @ rax_v39] (should have been resolved before IL gen)");
				int maxExclusive = default;
				int num = UnityEngine.Random.Range(0, maxExclusive);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
				object obj36 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v305 @ rcx_v36+38]");
				object obj37 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rdx_v14+10]");
				object obj38 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v260 @ r8_v14] (should have been resolved before IL gen)");
				object obj39 = default;
				if (obj39 == null)
				{
					goto IL_038a;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
				object obj40 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ r8_v15+38]");
				object obj41 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rcx_v38+18]");
				object obj42 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+8]");
				_ = 0;
				obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 192));
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v314 @ rdx_v16+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				object obj43 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 208));
				_ = ref obj2;
				object obj44 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
				_ = 0;
				_ = 0;
				object obj48 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
					object obj45 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ rax_v49+38]");
					object obj46 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v415 @ rdx_v19+30]");
					object obj47 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v416 @ r8_v19] (should have been resolved before IL gen)");
					object obj53;
					if (obj48 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+D0]");
						object obj49 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rcx_v47+38]");
						object obj50 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v437 @ rax_v59+28]");
						object obj51 = 0;
						_ = ref obj2;
						obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 192));
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v438 @ rdx_v26+10] (should have been resolved before IL gen)");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
						if (num == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
							object obj52 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 40));
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18098BAF0");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
							obj53 = 0;
							break;
						}
						continue;
					}
					object obj54 = obj43;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v444 @ rax_v52+38]");
					object obj55 = 0;
					obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
					object obj56 = (object)(&obj2);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FEE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v452 @ rax_v55 (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
					obj53 = 0;
					break;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r8_v1+F4]");
				object obj53 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			TValue result = default;
			return result;
		}
		goto IL_038a;
		IL_038a:
		throw new NullReferenceException();
	}

	public unsafe static KeyValuePair<TKey, TValue> GetRandomKeyValuePair<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0309: Expected Obj, but got I
		//IL_0319: Expected Obj, but got I
		//IL_0329: Expected Obj, but got I
		//IL_034c: Expected Obj, but got I
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected Obj, but got Unknown
		//IL_051e: Expected Obj, but got I
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Expected Obj, but got Unknown
		//IL_03a4: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected Obj, but got Unknown
		//IL_03fb: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I8
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		//IL_043f: Expected Obj, but got Ref
		//IL_045f: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I8
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Expected Obj, but got Unknown
		//IL_0088: Expected Obj, but got I8
		//IL_00af: Expected Obj, but got I
		//IL_00bf: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I8
		//IL_02f4: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		//IL_0142: Expected Obj, but got I
		//IL_0152: Expected Obj, but got I
		//IL_0162: Expected Obj, but got I
		//IL_017d: Expected Obj, but got Ref
		//IL_01a4: Expected Obj, but got Ref
		//IL_01bc: Expected Obj, but got Ref
		//IL_01d6: Expected Obj, but got I4
		//IL_0238: Expected Obj, but got I
		//IL_0248: Expected Obj, but got I
		//IL_0258: Expected Obj, but got I
		//IL_026b: Expected Obj, but got Ref
		//IL_0297: Expected Obj, but got I
		//IL_02a5: Expected Obj, but got Ref
		//IL_02ad: Expected Obj, but got Ref
		//IL_01eb: Expected Obj, but got I
		//IL_01fb: Expected Obj, but got I
		//IL_020b: Expected Obj, but got I
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_04e5: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ r8+38]");
		bool flag = (nint)0 != 0;
		object obj4 = default;
		object obj3 = obj4;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
			obj3 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ r9_v3+38]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v2+18]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v2+8]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v1+F4]");
		object obj8 = (nint)0 + (nint)16;
		object obj9 = obj8 + 15;
		object obj10 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v1+F4]");
			obj10 = (nint)0 + (nint)15;
			object obj11 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v1+F4]");
			if ((nint)obj11 <= 0)
			{
				obj10 = 1152921504606846960L;
			}
		}
		object obj12 = obj10 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
		object obj13 = (nint)0 + (nint)15;
		object obj14 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
		if ((nint)obj14 <= 0)
		{
			obj13 = 1152921504606846960L;
		}
		object obj15 = obj13 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v1+F4]");
		object obj16 = (nint)0 + (nint)15;
		object obj17 = obj16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v1+F4]");
		if ((nint)obj17 <= 0)
		{
			obj16 = 1152921504606846960L;
		}
		object obj18 = obj16 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
		object obj19 = (nint)0 + (nint)15;
		object obj20 = obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
		if ((nint)obj20 <= 0)
		{
			obj19 = 1152921504606846960L;
		}
		object obj21 = obj19 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
		object obj22 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v24+38]");
		object obj23 = 0;
		object obj24 = obj23;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v187 @ rax_v25] (should have been resolved before IL gen)");
		object obj25 = default;
		if (obj25 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
			object obj26 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ rax_v31+38]");
			object obj27 = 0;
			object obj28 = obj27;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v32] (should have been resolved before IL gen)");
			int maxExclusive = default;
			int num = UnityEngine.Random.Range(0, maxExclusive);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
			object obj29 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r8_v11+38]");
			object obj30 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ rcx_v27+10]");
			object obj31 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+8]");
			_ = 0;
			object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v221 @ rdx_v10+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			object obj33 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 192));
			_ = ref obj2;
			object obj34 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
			_ = 0;
			_ = 0;
			object obj35 = 0;
			while ((nint)obj35 <= num)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
				object obj36 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rax_v50+38]");
				object obj37 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ rdx_v19+20]");
				object obj38 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ rcx_v37] (should have been resolved before IL gen)");
				obj35++;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rbp_v1+C0]");
			object obj39 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ rcx_v31+38]");
			object obj40 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rax_v40+28]");
			object obj41 = 0;
			_ = ref obj2;
			object obj42 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 176));
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v314 @ rdx_v13+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			object obj43 = obj33;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ rax_v44+38]");
			object obj44 = 0;
			obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
			object obj45 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FEE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v348 @ rax_v47 (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
			object obj46 = 0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2+F4]");
			object obj46 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		KeyValuePair<TKey, TValue> result = default;
		return result;
	}

	public unsafe static List<Vector3> ToList3XZ(List<Vector2> points)
	{
		//IL_0073: Expected Obj, but got I
		//IL_00e3: Expected Obj, but got I
		//IL_00b2: Expected VT, but got Ref
		//IL_012d: Expected Obj, but got I
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		List<Vector3> list = new List<Vector3>();
		int num = 0;
		int num2 = 0;
		float num5 = default;
		while (true)
		{
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			if ((nint)num3 < (nint)0)
			{
				Vector2 vector = points.get_Item(num);
				Vector3 vector2 = VectorExtensions.ToVector3XZ(vector);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rdx_v7+18]");
				if (num4 >= 0)
				{
					list.AddWithResize((Vector3)(&num5));
					num++;
					num2 = num;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				object obj2 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rdx_v7+18]");
				if (num6 >= 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				object obj3 = (nint)0 * (nint)2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				object obj4 = 0 + obj3;
				num++;
				_ = vector2.x;
				_ = vector2.z;
				num2 = num;
				continue;
			}
			return list;
		}
		return (List<Vector3>)(object)new IndexOutOfRangeException();
	}

	public static Vector3[] ToArray3XZ(List<Vector2> points)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_00a3: Expected Obj, but got F4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
		Vector3[] array = new Vector3[0];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
		if ((nint)0 > (nint)0)
		{
			object obj = array + 32;
			int num = 0;
			int num2 = 0;
			int num3;
			do
			{
				Vector2 vector = points.get_Item(num2);
				Vector3 vector2 = VectorExtensions.ToVector3XZ(vector);
				if (num2 < array.Length)
				{
					num2++;
					obj = vector2.x;
					num++;
					_ = vector2.z;
					obj += 12;
					num3 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
					continue;
				}
				return (Vector3[])(object)new IndexOutOfRangeException();
			}
			while ((nint)num3 < (nint)0);
		}
		return array;
	}

	public static List<Vector2> ToList2XZ(List<Vector3> points)
	{
		//IL_015a: Expected Obj, but got I4
		//IL_0163: Expected Obj, but got I4
		//IL_0069: Expected Obj, but got I
		//IL_00e1: Expected Obj, but got I
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		List<Vector2> list = new List<Vector2>();
		object obj = 0;
		object obj2 = 0;
		Vector2 item = default;
		object obj6 = default;
		while (true)
		{
			object obj3 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
			if ((nint)obj3 < 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C31790");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805BAEB0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rdx_v7+18]");
				object obj5;
				if (num >= 0)
				{
					list.AddWithResize(item);
					obj++;
					obj5 = obj6;
					obj2 = obj;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				object obj7 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rdx_v7+18]");
				if (num2 >= 0)
				{
					break;
				}
				obj++;
				obj5 = obj6;
				obj2 = obj;
				continue;
			}
			return list;
		}
		return (List<Vector2>)(object)new IndexOutOfRangeException();
	}

	public static Vector2[] ToArray2XZ(List<Vector3> points)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0059: Expected Obj, but got I4
		//IL_0062: Expected Obj, but got I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
		Vector2[] array = new Vector2[0];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
		if ((nint)0 > (nint)0)
		{
			object obj = array + 32;
			object obj2 = 0;
			object obj3 = 0;
			object obj4 = default;
			bool flag;
			object obj7 = default;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C31790");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805BAEB0");
				if ((nint)obj3 < array.Length)
				{
					obj3++;
					obj2++;
					obj = obj4;
					obj += 8;
					object obj5 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
					flag = (nint)obj5 < 0;
					object obj6 = obj7;
					continue;
				}
				return (Vector2[])(object)new IndexOutOfRangeException();
			}
			while (flag);
		}
		return array;
	}

	public unsafe static bool ExtractFirstNot<T>(IList<T> list, T excludee, out T item)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0029: Expected Obj, but got I
		//IL_02e6: Expected Obj, but got I
		//IL_034c: Expected Obj, but got I4
		//IL_0355: Expected Obj, but got I4
		//IL_02c6: Expected I4, but got Obj
		//IL_03eb: Expected Obj, but got I
		//IL_0405: Expected Obj, but got I4
		//IL_009c: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I4
		//IL_00f1: Expected Obj, but got Ref
		//IL_012f: Expected Obj, but got I
		//IL_0150: Expected Obj, but got I
		//IL_01cf: Expected Obj, but got I
		//IL_01e9: Expected Obj, but got I4
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_024b: Expected Obj, but got I
		//IL_0265: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1 (Il2CppClass<T>)+F4]");
		if ((nint)obj3 <= 0)
		{
			goto IL_0048;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1 (Il2CppClass<T>)+F4]");
		object obj4 = (nint)0 + (nint)15;
		ref T reference = ref *(T*)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1 (Il2CppClass<T>)+F4]");
		if ((nint)obj4 <= 0)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		nint num2 = 0;
		nint num3 = (nint)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v92 @ rdx_v1 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		bool flag = list == null;
		object obj5 = 0;
		object obj6 = 0;
		nint num4 = 0;
		if (flag)
		{
			goto IL_02b8;
		}
		goto IL_03cf;
		IL_03cf:
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ rax_v14 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
		object obj7 = (nint)0 & (nint)1;
		bool flag2 = obj7 == null;
		object obj8 = !flag2;
		nint num6 = 0;
		if (obj8 == null)
		{
			goto IL_0048;
		}
		goto IL_0057;
		IL_02b8:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0048:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
		goto IL_0057;
		IL_0057:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj9 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
		{
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ rax_v21 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj10 = (nint)0 & (nint)1;
			bool flag3 = obj10 == null;
			object obj11 = !flag3;
			nint num8 = 0;
			if (obj11 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18001E1B0");
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 88));
			nint num9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ rcx_v13 (Il2CppClass<T>)+28]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+58]");
				obj12 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+68]");
			num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+68]");
			if ((nint)0 == 0)
			{
				goto IL_02b8;
			}
			nint num10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ rcx_v15 (Il2CppClass<T>)+28]");
			object obj13 = (nint)0 >> 31;
			if (obj13 != null)
			{
				nint num11 = (nint)(&obj2);
				ref T reference2 = ref *(T*)(&obj2);
			}
			else
			{
				ref T reference2 = ref *(T*)System.Runtime.CompilerServices.Unsafe.As<T, object>(ref reference);
				nint num11 = num3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180018FC0");
			object obj14 = default;
			if (obj14 != null)
			{
				obj6++;
				obj5 = obj6;
				goto IL_03cf;
			}
			nint num12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rax_v31 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj15 = (nint)0 & (nint)1;
			bool flag4 = obj15 == null;
			object obj16 = !flag4;
			nint num13 = 0;
			if (obj16 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18001E1B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031ED60");
			nint num14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ rax_v37 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
			object obj17 = (nint)0 & (nint)1;
			bool flag5 = obj17 == null;
			object obj18 = !flag5;
			nint num15 = 0;
			if (obj18 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			return true;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		return false;
	}

	public unsafe static void Add<T>(ref T[] array, T item)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0038: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I4
		//IL_006c: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I4
		//IL_00db: Expected I, but got Obj
		//IL_00e3: Expected Obj, but got I
		//IL_01d1: Expected VT, but got Ref
		//IL_00ba: Expected Obj, but got I
		//IL_00c2: Expected Obj, but got I
		//IL_00cc: Expected Obj, but got I4
		//IL_00d1: Expected I, but got Obj
		//IL_0103: Expected I, but got Obj
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_014a: Expected I, but got Obj
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r9_v1 (Il2CppClass<T>)+F4]");
		T[] array2 = default;
		Array array3;
		nint num3;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			array2 = array;
			if (array == null)
			{
				nint num2 = unchecked((nint)null);
				array3 = (Array)num2;
				num3 = 0;
				goto IL_01c3;
			}
		}
		object obj4 = array2.Length + 1;
		nint num4 = unchecked((nint)null);
		bool flag = array2.Length <= 0;
		array3 = (Array)num4;
		array2 = (T[])array2.Length;
		num3 = 0;
		if (!flag)
		{
			Array.Copy(array, (Array)num4, array2.Length);
			array3 = (Array)num4;
			array2 = (T[])array2.Length;
			num3 = unchecked((nint)null);
		}
		goto IL_01c3;
		IL_01c3:
		T val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rcx_v5 (Il2CppClass<T>)+28]");
		if ((nint)0 < (nint)0)
		{
			val = item;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num6 = (nint)array3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rax_v13 (Il2CppClass<System.Array>)+FC]");
		object obj5 = 0 * array2;
		object obj6 = obj5 + 32;
		object obj7 = obj6 + (object)array3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num7 = (nint)array3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rax_v16 (Il2CppClass<System.Array>)+FC]");
		object obj8 = 0 * array2;
		object obj9 = obj8 + 32;
		object obj10 = obj9 + (object)array3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031ED60");
		ref T[] reference = ref *(T[]*)array3;
	}

	public unsafe static T[] Add<T>(T[] array, T item)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0038: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I4
		//IL_0076: Expected I, but got Obj
		//IL_0092: Expected Obj, but got I
		//IL_01f9: Expected VT, but got Ref
		//IL_00b9: Expected Obj, but got I
		//IL_00c1: Expected Obj, but got I
		//IL_00c6: Expected I, but got Obj
		//IL_0122: Expected I, but got Obj
		//IL_0137: Expected Obj, but got I
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0185: Expected I, but got Obj
		//IL_019a: Expected Obj, but got I
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r9_v1 (Il2CppClass<T>)+F4]");
		T[] array3;
		int num2;
		nint num3;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			if (array == null)
			{
				T[] array2 = null;
				array3 = array2;
				num2 = 0;
				num3 = 0;
				goto IL_01eb;
			}
		}
		num2 = array.Length;
		object obj4 = array.Length + 1;
		nint num4 = unchecked((nint)null);
		bool flag = array.Length <= 0;
		array3 = (T[])num4;
		num3 = 0;
		if (!flag)
		{
			Array.Copy(array, (Array)num4, array.Length);
			array3 = (T[])num4;
			num3 = unchecked((nint)null);
		}
		goto IL_01eb;
		IL_01eb:
		T val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rcx_v5 (Il2CppClass<T>)+28]");
		if ((nint)0 < (nint)0)
		{
			val = item;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		if (num2 < array3.Length)
		{
			nint num6 = (nint)array3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rax_v13 (Il2CppClass<T[]>)+FC]");
			object obj5 = (nint)0 * (nint)num2;
			object obj6 = obj5 + 32;
			object obj7 = obj6 + (object)array3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			if (num2 < array3.Length)
			{
				nint num7 = (nint)array3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rax_v16 (Il2CppClass<T[]>)+FC]");
				object obj8 = (nint)0 * (nint)num2;
				object obj9 = obj8 + 32;
				object obj10 = obj9 + (object)array3;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031ED60");
				return array3;
			}
		}
		return (T[])(object)new IndexOutOfRangeException();
	}

	public unsafe static void MoveToFront<T>(List<T> list, T element)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002e: Expected Obj, but got I
		//IL_0129: Expected VT, but got Ref
		//IL_0131: Expected Obj, but got Ref
		//IL_0076: Expected Obj, but got I
		//IL_0090: Expected Obj, but got Ref
		//IL_0181: Expected Obj, but got Ref
		//IL_00c9: Expected VT, but got Ref
		//IL_01df: Expected Obj, but got I
		//IL_01f9: Expected Obj, but got Ref
		//IL_0226: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r9_v1 (Il2CppClass<T>)+F4]");
		object obj4 = default;
		T val;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 72));
			obj4 = (object)(&obj2);
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rcx_v2 (Il2CppClass<T>)+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_015f;
			}
		}
		val = element;
		goto IL_015f;
		IL_015f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v4 (Il2CppClass<T>)+28]");
		object obj5 = (nint)0 >> 31;
		bool flag = obj5 != null;
		object obj6 = (object)(&obj2);
		if (!flag)
		{
			obj6 = obj4;
		}
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v118 @ rdx_v3 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+40]");
		if ((nint)0 > (nint)0)
		{
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v138 @ r8_v5 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
			T val2 = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 72));
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rcx_v10 (Il2CppClass<T>)+28]");
			if ((nint)0 < (nint)0)
			{
				val2 = element;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rcx_v12 (Il2CppClass<T>)+28]");
			object obj8 = (nint)0 >> 31;
			bool flag2 = obj8 != null;
			object obj9 = (object)(&obj2);
			if (!flag2)
			{
				obj9 = obj4;
			}
			_ = 0;
			nint num8 = 0;
			object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 72));
			obj = obj10;
			nint num9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v164 @ rdx_v8 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
		}
	}
}
