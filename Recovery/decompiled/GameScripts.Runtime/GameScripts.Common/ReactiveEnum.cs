using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveEnum<T> : ReactiveProperty<T> where T : Enum
{
	public unsafe ReactiveEnum(T value)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_003b: Expected Obj, but got I
		//IL_0082: Expected Obj, but got Ref
		//IL_0097: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		IntPtr intPtr = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ r9_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::.ctor>>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ r9_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::.ctor>>)+F4]");
		if ((nint)obj3 <= 0)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num2 = 0;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v7 (Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::.ctor>)+8]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ rdx_v1+10] (should have been resolved before IL gen)");
	}

	public unsafe static implicit operator T(ReactiveEnum<T> reactiveEnum)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0018: Expected Obj, but got I
		//IL_008c: Expected Obj, but got I
		//IL_00bb: Expected Obj, but got I
		//IL_00c9: Expected Obj, but got Ref
		//IL_00de: Expected Obj, but got I
		//IL_0105: Expected VT, but got Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8 (GameScripts.Common.ReactiveEnum`1<T>)+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8 (GameScripts.Common.ReactiveEnum`1<T>)+38]");
		bool flag = (nint)0 != 0;
		ReactiveEnum<T> reactiveEnum2 = reactiveEnum;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			ReactiveEnum<T> reactiveEnum3 = default;
			reactiveEnum2 = reactiveEnum3;
		}
		object obj4 = obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v3+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v3+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			if (reactiveEnum == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (T)ex;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8 (GameScripts.Common.ReactiveEnum`1<T>)+38]");
		object obj6 = 0;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rax_v9+10]");
		object obj8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v74 @ rdx_v1+10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		T result = default;
		return result;
	}

	public unsafe override string ToString()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0036: Expected Obj, but got I
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_010e: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I8
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_0160: Expected Obj, but got I
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_007a: Expected Obj, but got I8
		//IL_0093: Expected Obj, but got Ref
		//IL_00a8: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		IntPtr intPtr = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r8_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::ToString>>)+F4]");
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r8_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::ToString>>)+F4]");
			obj5 = (nint)0 + (nint)15;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r8_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::ToString>>)+F4]");
			if ((nint)obj6 > 0)
			{
				goto IL_0132;
			}
		}
		obj5 = 1152921504606846960L;
		goto IL_0132;
		IL_0132:
		object obj7 = obj5 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r8_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::ToString>>)+F4]");
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r8_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::ToString>>)+F4]");
		if ((nint)obj9 <= 0)
		{
			obj8 = 1152921504606846960L;
		}
		object obj10 = obj8 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		if (this != null)
		{
			nint num2 = 0;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v14 (Il2CppMethodRgctx<GameScripts.Common.ReactiveEnum`1::ToString>)+10]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v111 @ rdx_v3+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FEE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v126 @ rax_v18 (should have been resolved before IL gen)");
			string result = default;
			return result;
		}
		return (string)(object)new NullReferenceException();
	}
}
