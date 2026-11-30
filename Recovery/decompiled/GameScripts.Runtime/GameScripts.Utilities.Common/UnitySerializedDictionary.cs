using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Common;

public class UnitySerializedDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
	private List<TKey> keyData;

	private List<TValue> valueData;

	public new unsafe void Add(TKey key, TValue value)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0036: Expected Obj, but got I
		//IL_00fd: Expected Obj, but got I
		//IL_0105: Expected Obj, but got Ref
		//IL_011b: Expected Obj, but got I
		//IL_0152: Expected VT, but got Ref
		//IL_0160: Expected Obj, but got Ref
		//IL_01ae: Expected VT, but got Ref
		//IL_01be: Expected Obj, but got I
		//IL_0085: Expected Obj, but got I
		//IL_009b: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got Ref
		//IL_0219: Expected Obj, but got I
		//IL_0233: Expected Obj, but got Ref
		//IL_0264: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		IntPtr intPtr = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ r10_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ r10_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>>)+F4]");
		object obj5 = default;
		object obj7 = default;
		TKey val;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>)+8]");
			object obj4 = 0;
			obj5 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v1+F4]");
			object obj6 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v1+F4]");
			if ((nint)obj6 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (TKey)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 72));
			nint num3 = 0;
			obj7 = (object)(&obj2);
			IntPtr intPtr2 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v2 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>>)+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0190;
			}
		}
		val = key;
		goto IL_0190;
		IL_0190:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num4 = 0;
		TValue val2 = (TValue)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v13 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>)+8]");
		object obj8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rcx_v4+28]");
		if ((nint)0 < (nint)0)
		{
			val2 = value;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v16 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>)+8]");
		object obj9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rcx_v6+28]");
		object obj10 = (nint)0 >> 31;
		bool flag = obj10 != null;
		object obj11 = (object)(&obj2);
		if (!flag)
		{
			obj11 = obj7;
		}
		nint num6 = 0;
		IntPtr intPtr3 = num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ rcx_v7 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>>)+28]");
		object obj12 = (nint)0 >> 31;
		bool flag2 = obj12 != null;
		object obj13 = (object)(&obj2);
		if (!flag2)
		{
			obj13 = obj5;
		}
		nint num7 = 0;
		obj = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v22 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::Add>)+10]");
		object obj14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v162 @ rdx_v6+10] (should have been resolved before IL gen)");
	}

	unsafe void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0036: Expected Obj, but got I
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		//IL_026f: Expected Obj, but got I
		//IL_0277: Expected Obj, but got Ref
		//IL_028d: Expected Obj, but got I
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected Obj, but got Unknown
		//IL_02d1: Expected Obj, but got Ref
		//IL_0067: Expected Obj, but got I8
		//IL_0094: Expected Obj, but got I
		//IL_00ae: Expected Obj, but got I
		//IL_00b7: Expected Obj, but got I4
		//IL_00c0: Expected Obj, but got I4
		//IL_0079: Expected Obj, but got I8
		//IL_0338: Expected Obj, but got I
		//IL_00db: Expected Obj, but got I
		//IL_0124: Expected Obj, but got I
		//IL_0132: Expected Obj, but got Ref
		//IL_0150: Expected Obj, but got I
		//IL_0173: Expected Obj, but got Ref
		//IL_018d: Expected Obj, but got I
		//IL_019b: Expected Obj, but got Ref
		//IL_01b6: Expected Obj, but got I
		//IL_01d6: Expected Obj, but got I
		//IL_01ec: Expected Obj, but got I
		//IL_0206: Expected Obj, but got Ref
		//IL_02fa: Expected Obj, but got I
		//IL_0314: Expected Obj, but got Ref
		//IL_0375: Expected Obj, but got Ref
		//IL_038f: Expected Obj, but got I
		//IL_03a9: Expected Obj, but got I
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected Obj, but got Unknown
		//IL_023b: Expected I, but got Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		nint num2 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r8_v3 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r8_v3 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>>)+F4]");
		if ((nint)obj4 <= 0)
		{
			obj3 = 1152921504606846960L;
		}
		object obj5 = obj3 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v5 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+8]");
		object obj6 = 0;
		object obj7 = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v4+F4]");
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v4+F4]");
		if ((nint)obj9 <= 0)
		{
			obj8 = 1152921504606846960L;
		}
		object obj10 = obj8 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj11 = (object)(&obj2);
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v11 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+18]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v85 @ rcx_v9] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.UnitySerializedDictionary`2<TKey, TValue>)+50]");
		object obj13 = 0;
		object obj14 = 0;
		object obj15 = 0;
		object obj17 = default;
		object obj19 = default;
		while (true)
		{
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rax_v15 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+38]");
			object obj16 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v206 @ rdx_v5] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17))
			{
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ rax_v19 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+40]");
				object obj18 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rdx_v8] (should have been resolved before IL gen)");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
				{
					nint num7 = 0;
					_ = ref obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ rax_v22 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+20]");
					object obj20 = 0;
					object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 96));
					obj = obj21;
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v24 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+20]");
					object obj22 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v183 @ rdx_v10+10] (should have been resolved before IL gen)");
					nint num9 = 0;
					object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
					_ = ref obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rax_v27 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+28]");
					object obj24 = 0;
					object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 96));
					nint num10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rax_v29 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+28]");
					object obj26 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v290 @ rdx_v11+10] (should have been resolved before IL gen)");
					nint num11 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ rax_v32 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+8]");
					object obj27 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v299 @ rcx_v19+28]");
					object obj28 = (nint)0 >> 31;
					bool flag = obj28 != null;
					object obj29 = (object)(&obj2);
					if (!flag)
					{
						obj29 = obj11;
					}
					nint num12 = 0;
					IntPtr intPtr = num12;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v316 @ rcx_v20 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>>)+28]");
					object obj30 = (nint)0 >> 31;
					bool flag2 = obj30 != null;
					object obj31 = (object)(&obj2);
					if (!flag2)
					{
						obj31 = obj7;
					}
					nint num13 = 0;
					object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ rax_v38 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>)+30]");
					object obj33 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v184 @ rdx_v12+10] (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.UnitySerializedDictionary`2<TKey, TValue>)+50]");
					obj13 = 0;
					obj15++;
					obj14 = obj15;
					num2 = (nint)this;
					continue;
				}
				break;
			}
			break;
		}
	}

	unsafe void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_001e: Expected Obj, but got I
		//IL_002e: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0423: Expected Obj, but got I
		//IL_0093: Expected Obj, but got I8
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Expected Obj, but got Unknown
		//IL_0467: Expected Obj, but got Ref
		//IL_047d: Expected Obj, but got I
		//IL_0493: Expected Obj, but got I
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Expected Obj, but got Unknown
		//IL_04d7: Expected Obj, but got Ref
		//IL_04ed: Expected Obj, but got I
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected Obj, but got Unknown
		//IL_0531: Expected Obj, but got Ref
		//IL_0547: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I8
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected Obj, but got Unknown
		//IL_0599: Expected Obj, but got I
		//IL_00b7: Expected Obj, but got I8
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Expected Obj, but got Unknown
		//IL_05fa: Expected Obj, but got I
		//IL_00c9: Expected Obj, but got I8
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Expected Obj, but got Unknown
		//IL_00db: Expected Obj, but got I8
		//IL_0102: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I
		//IL_0122: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I8
		//IL_0141: Expected Obj, but got I
		//IL_0151: Expected Obj, but got I
		//IL_0161: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I
		//IL_018b: Expected Obj, but got I
		//IL_019b: Expected Obj, but got I
		//IL_01c5: Expected Obj, but got Ref
		//IL_01d8: Expected Obj, but got Ref
		//IL_01eb: Expected Obj, but got Ref
		//IL_0204: Expected Obj, but got Ref
		//IL_0729: Expected Obj, but got I
		//IL_0739: Expected Obj, but got I
		//IL_0749: Expected Obj, but got I
		//IL_03c2: Expected Obj, but got I
		//IL_03d0: Expected Obj, but got Ref
		//IL_0219: Expected Obj, but got I
		//IL_0229: Expected Obj, but got I
		//IL_0239: Expected Obj, but got I
		//IL_0241: Expected Obj, but got Ref
		//IL_0265: Expected Obj, but got I
		//IL_0275: Expected Obj, but got I
		//IL_0285: Expected Obj, but got I
		//IL_028d: Expected Obj, but got Ref
		//IL_02cc: Expected Obj, but got I
		//IL_02dc: Expected Obj, but got I
		//IL_02fa: Expected Obj, but got I
		//IL_0314: Expected Obj, but got Ref
		//IL_0669: Expected Obj, but got I
		//IL_0679: Expected Obj, but got I
		//IL_069b: Expected Obj, but got I
		//IL_06ab: Expected Obj, but got I
		//IL_06bb: Expected Obj, but got I
		//IL_06c3: Expected Obj, but got Ref
		//IL_033f: Expected Obj, but got I
		//IL_034f: Expected Obj, but got I
		//IL_035f: Expected Obj, but got I
		//IL_0375: Expected Obj, but got I
		//IL_038f: Expected Obj, but got Ref
		//IL_06e2: Expected Obj, but got I
		//IL_06f2: Expected Obj, but got I
		//IL_070c: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize>)+60]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize>)+70]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8_v2+F4]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize>)+60]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ r8_v3+F4]");
		object obj6 = (nint)0 + (nint)16;
		object obj7 = obj6 + 15;
		object obj8;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			nint num2 = 0;
			IntPtr intPtr = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rcx_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize>>)+F4]");
			obj8 = (nint)0 + (nint)15;
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rcx_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize>>)+F4]");
			if ((nint)obj9 > 0)
			{
				goto IL_0447;
			}
		}
		obj8 = 1152921504606846960L;
		goto IL_0447;
		IL_0447:
		object obj10 = obj8 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj11 = (object)(&obj2);
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v13 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize>)+8]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rcx_v5+F4]");
		object obj13 = (nint)0 + (nint)15;
		object obj14 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rcx_v5+F4]");
		if ((nint)obj14 <= 0)
		{
			obj13 = 1152921504606846960L;
		}
		object obj15 = obj13 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		object obj16 = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ r8_v1+F4]");
		object obj17 = (nint)0 + (nint)15;
		object obj18 = obj17;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ r8_v1+F4]");
		if ((nint)obj18 <= 0)
		{
			obj17 = 1152921504606846960L;
		}
		object obj19 = obj17 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8_v2+F4]");
		object obj20 = (nint)0 + (nint)15;
		object obj21 = obj20;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8_v2+F4]");
		if ((nint)obj21 <= 0)
		{
			obj20 = 1152921504606846960L;
		}
		object obj22 = obj20 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ r8_v1+F4]");
		object obj23 = (nint)0 + (nint)15;
		object obj24 = obj23;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ r8_v1+F4]");
		if ((nint)obj24 <= 0)
		{
			obj23 = 1152921504606846960L;
		}
		object obj25 = obj23 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8_v2+F4]");
		object obj26 = (nint)0 + (nint)15;
		object obj27 = obj26;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8_v2+F4]");
		if ((nint)obj27 <= 0)
		{
			obj26 = 1152921504606846960L;
		}
		object obj28 = obj26 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
		object obj29 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ rax_v30+38]");
		object obj30 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rdx_v4+48]");
		object obj31 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v217 @ r8_v8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
		object obj32 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v33+38]");
		object obj33 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ rdx_v6+50]");
		object obj34 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v274 @ r8_v9] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
		object obj35 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rcx_v26+38]");
		object obj36 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ rax_v36+58]");
		object obj37 = 0;
		obj = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rdx_v8+10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		object obj38 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 152));
		object obj39 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 160));
		object obj40 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 168));
		_ = 0;
		_ = 0;
		object obj41 = (object)(&obj2);
		object obj45 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
			object obj42 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v381 @ rax_v41+38]");
			object obj43 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rdx_v11+98]");
			object obj44 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v383 @ r8_v13] (should have been resolved before IL gen)");
			if (obj45 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
				object obj46 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ rcx_v33+38]");
				object obj47 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v389 @ rax_v49+68]");
				object obj48 = 0;
				obj = (object)(&obj2);
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v390 @ rdx_v16+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
				object obj49 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rcx_v36+38]");
				object obj50 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rax_v53+78]");
				object obj51 = 0;
				obj = (object)(&obj2);
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v412 @ rdx_v18+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.UnitySerializedDictionary`2<TKey, TValue>)+50]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
				object obj52 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v429 @ r9_v8+38]");
				object obj53 = 0;
				object obj54 = obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rcx_v39+28]");
				object obj55 = (nint)0 >> 31;
				bool flag = obj55 != null;
				object obj56 = (object)(&obj2);
				if (!flag)
				{
					obj56 = obj11;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v429 @ r9_v8+38]");
				object obj57 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v472 @ rax_v63+80]");
				object obj58 = 0;
				obj = obj56;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v473 @ rdx_v20+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
				object obj59 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ rcx_v41+38]");
				object obj60 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rax_v66+88]");
				object obj61 = 0;
				obj = (object)(&obj2);
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v448 @ rdx_v21+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+98]");
				object obj62 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v485 @ r9_v11+38]");
				object obj63 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v486 @ rax_v70+8]");
				object obj64 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v487 @ rcx_v43+28]");
				object obj65 = (nint)0 >> 31;
				bool flag2 = obj65 != null;
				object obj66 = (object)(&obj2);
				if (!flag2)
				{
					obj66 = obj16;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v485 @ r9_v11+38]");
				object obj67 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v493 @ rax_v73+90]");
				object obj68 = 0;
				obj = obj66;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v351 @ rdx_v22+10] (should have been resolved before IL gen)");
				obj41 = (object)(&obj2);
				continue;
			}
			object obj69 = obj38;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ rax_v44+38]");
			object obj70 = 0;
			object obj71 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 160));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FEE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v408 @ rax_v47 (should have been resolved before IL gen)");
			return;
		}
		throw new NullReferenceException();
	}

	public UnitySerializedDictionary()
	{
		//IL_0021: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I
		nint num = 0;
		object obj = null;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ r8_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::.ctor>)+B0]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v22 @ rdx_v1] (should have been resolved before IL gen)");
		nint num3 = 0;
		object obj3 = null;
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v7 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::.ctor>)+C0]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v32 @ rdx_v3] (should have been resolved before IL gen)");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v7 (Il2CppMethodRgctx<GameScripts.Utilities.Common.UnitySerializedDictionary`2::.ctor>)+C8]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v40 @ rdx_v5] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
