using System;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

namespace GameScripts.Vaults;

public class NumeralPlate : MonoBehaviour
{
	private static readonly (int, string)[] RomanNumerals;

	private TMP_Text label;

	public void Engrave(int number)
	{
		//IL_018c: Expected Obj, but got I4
		//IL_0195: Expected Obj, but got I4
		//IL_01a3: Expected I, but got Obj
		//IL_01ac: Expected Obj, but got I4
		//IL_01c9: Expected Obj, but got I
		//IL_0129: Expected I, but got Obj
		//IL_01df: Expected Obj, but got I4
		//IL_0140: Expected I, but got Obj
		//IL_0150: Expected Obj, but got I
		//IL_0160: Expected Obj, but got I
		//IL_01f4: Expected Obj, but got I
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_020a: Expected Obj, but got I4
		//IL_021f: Expected Obj, but got I
		//IL_00a9: Expected Obj, but got I
		//IL_00bb: Expected I, but got Obj
		//IL_00cb: Expected Obj, but got I
		//IL_00fb: Expected I, but got Obj
		//IL_0235: Expected Obj, but got I4
		while (true)
		{
			TMP_Text tMP_Text = label;
			StringBuilder stringBuilder = new StringBuilder();
			object obj = 32;
			object obj2 = 0;
			nint num = (nint)typeof(NumeralPlate);
			object obj3 = 0;
			int num2 = number;
			while (true)
			{
				if (obj3 == null)
				{
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rcx_v16 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
				object obj4 = 0;
				object obj5 = obj4;
				object obj6 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rdx_v3+18]");
				bool flag = (nint)obj6 >= 0;
				nint num3 = num;
				if (flag)
				{
					break;
				}
				while (true)
				{
					bool flag2 = obj3 != null;
					num = num3;
					if (!flag2)
					{
						num = num3;
						obj3 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rcx_v16 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
					object obj7 = 0;
					object obj8 = obj7;
					int num4 = num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rsi_v2+v87 @ rax_v16]");
					if ((nint)num4 < (nint)0)
					{
						break;
					}
					if (obj3 == null)
					{
						obj3 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rcx_v16 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
					object obj9 = 0;
					object obj10 = obj9;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ rdx_v7+8+v79 @ rsi_v2]");
					StringBuilder stringBuilder2 = stringBuilder.Append((string)0);
					nint num5 = (nint)typeof(NumeralPlate);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ rcx_v15 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
					object obj11 = 0;
					object obj12 = obj11;
					int num6 = num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rsi_v2+v184 @ rdx_v9]");
					num2 = (int)((nint)num6 - (nint)0);
					num3 = (nint)typeof(NumeralPlate);
				}
				obj2++;
				obj += 16;
			}
			nint num7 = (nint)stringBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v309 @ rdx_v10 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
			nint num8 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj13 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v379 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	private static string ToRomanNumeral(int number)
	{
		//IL_01ef: Expected Obj, but got I4
		//IL_01f8: Expected Obj, but got I4
		//IL_0201: Expected Obj, but got I4
		//IL_020f: Expected I, but got Obj
		//IL_022c: Expected Obj, but got I
		//IL_01b2: Expected I, but got Obj
		//IL_01c2: Expected Obj, but got I
		//IL_01d2: Expected Obj, but got I
		//IL_0242: Expected Obj, but got I4
		//IL_0257: Expected Obj, but got I
		//IL_026d: Expected Obj, but got I4
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_0290: Expected Obj, but got I
		//IL_02a6: Expected Obj, but got I4
		//IL_0102: Expected Obj, but got I
		//IL_0114: Expected I, but got Obj
		//IL_0124: Expected Obj, but got I
		//IL_0176: Expected Obj, but got I4
		//IL_0184: Expected I, but got Obj
		while (true)
		{
			StringBuilder stringBuilder = new StringBuilder();
			object obj = 0;
			object obj2 = 32;
			object obj3 = 0;
			nint num = (nint)typeof(NumeralPlate);
			int num2 = number;
			while (true)
			{
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ rcx_v15 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
				object obj4 = 0;
				object obj5 = obj4;
				object obj6 = obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rdx_v3+18]");
				if ((nint)obj6 >= 0)
				{
					break;
				}
				while (true)
				{
					if (obj == null)
					{
						obj = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ rcx_v15 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
					object obj7 = 0;
					object obj8 = obj7;
					object obj9 = obj3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v15+18]");
					if ((nint)obj9 < 0)
					{
						int num3 = num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rsi_v2+v56 @ rax_v15]");
						if ((nint)num3 < (nint)0)
						{
							break;
						}
						if (obj == null)
						{
							obj = 1;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ rcx_v15 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
						object obj10 = 0;
						object obj11 = obj10;
						object obj12 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rdx_v9+18]");
						if ((nint)obj12 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rdx_v9+8+v48 @ rsi_v2]");
							StringBuilder stringBuilder2 = stringBuilder.Append((string)0);
							nint num4 = (nint)typeof(NumeralPlate);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ rcx_v14 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
							object obj13 = 0;
							object obj14 = obj13;
							object obj15 = obj3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rdx_v11+18]");
							if ((nint)obj15 < 0)
							{
								int num5 = num2;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rsi_v2+v153 @ rdx_v11]");
								num2 = (int)((nint)num5 - (nint)0);
								object obj16 = 0;
								num = (nint)typeof(NumeralPlate);
								continue;
							}
						}
					}
					return (string)(object)new IndexOutOfRangeException();
				}
				obj3++;
				obj2 += 16;
			}
			nint num6 = (nint)stringBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v289 @ rdx_v6 (Il2CppClass<System.Text.StringBuilder>)+160]");
			object obj17 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v289 @ rdx_v6 (Il2CppClass<System.Text.StringBuilder>)+168]");
			object obj18 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v291 @ rax_v11 (should have been resolved before IL gen)");
		}
	}

	unsafe static NumeralPlate()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_02a2: Expected Obj, but got Ref
		//IL_0028: Expected Obj, but got Ref
		//IL_0058: Expected Obj, but got Ref
		//IL_0088: Expected Obj, but got Ref
		//IL_00b8: Expected Obj, but got Ref
		//IL_00e8: Expected Obj, but got Ref
		//IL_0118: Expected Obj, but got Ref
		//IL_0148: Expected Obj, but got Ref
		//IL_0178: Expected Obj, but got Ref
		//IL_01a8: Expected Obj, but got Ref
		//IL_01d8: Expected Obj, but got Ref
		//IL_0208: Expected Obj, but got Ref
		//IL_0238: Expected Obj, but got Ref
		//IL_0268: Expected I, but got Obj
		//IL_0278: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		(int, string)[] array = new (int, string)[13];
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 121));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-79]");
		_ = 0;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-69]");
		_ = 0;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-59]");
		_ = 0;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 73));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-49]");
		_ = 0;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-39]");
		_ = 0;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 41));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-29]");
		_ = 0;
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-19]");
		_ = 0;
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-9]");
		_ = 0;
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 7));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+7]");
		_ = 0;
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 23));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+17]");
		_ = 0;
		object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 39));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+27]");
		_ = 0;
		object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 55));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+37]");
		_ = 0;
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 71));
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+47]");
		_ = 0;
		nint num = (nint)typeof(NumeralPlate);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v32 (Il2CppClass<GameScripts.Vaults.NumeralPlate>)+98]");
		object obj16 = 0;
		obj16 = array;
	}
}
