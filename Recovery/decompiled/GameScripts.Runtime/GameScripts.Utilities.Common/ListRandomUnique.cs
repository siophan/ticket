using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Common;

public class ListRandomUnique<T> : List<T>
{
	private List<T> shuffledList;

	public int CountUnique
	{
		get
		{
			//IL_004b: Expected I4, but got Obj
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.ListRandomUnique`1<T>)+28]");
			if ((nint)0 != 0)
			{
				nint num = 0;
				IntPtr intPtr = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v14 @ rdx_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::get_CountUnique>>)] (should have been resolved before IL gen)");
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public ListRandomUnique(IEnumerable<T> collection)
	{
		//IL_001b: Expected Obj, but got I
		//IL_003b: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rax_v3 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::.ctor>)+8]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v35 @ r8_v1] (should have been resolved before IL gen)");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::.ctor>)+18]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v40 @ rdx_v2] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public new unsafe void Add(T item)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0028: Expected Obj, but got I
		//IL_003e: Expected Obj, but got I
		//IL_00e3: Expected VT, but got Ref
		//IL_00f1: Expected Obj, but got Ref
		//IL_0101: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		//IL_00b0: Expected Obj, but got Ref
		//IL_014c: Expected Obj, but got Ref
		//IL_0161: Expected Obj, but got I
		//IL_0181: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Add>)+20]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ r9_v1+F4]");
		object obj4 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ r9_v1+F4]");
		object obj5 = default;
		T val;
		if ((nint)obj4 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 40));
			nint num2 = 0;
			obj5 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Add>)+20]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v1+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0129;
			}
		}
		val = item;
		goto IL_0129;
		IL_0129:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Add>)+20]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rcx_v3+28]");
		object obj8 = (nint)0 >> 31;
		bool flag = obj8 != null;
		object obj9 = (object)(&obj2);
		if (!flag)
		{
			obj9 = obj5;
		}
		nint num4 = 0;
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 40));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Add>)+28]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v94 @ rdx_v3+10] (should have been resolved before IL gen)");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v15 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Add>)+18]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v100 @ rdx_v4] (should have been resolved before IL gen)");
	}

	public new void AddRange(IEnumerable<T> collection)
	{
		// ILSpy could not decompile this member: Error decompiling @060002E2 GameScripts.Utilities.Common.ListRandomUnique.AddRange: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @060002E2 GameScripts.Utilities.Common.ListRandomUnique.AddRange
		// in assembly "recovered-assemblies/GameScripts.Runtime.dll"
		//  ---> System.IndexOutOfRangeException: Index was outside the bounds of the array.
		//    at Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException() in offset 5
		//    at ICSharpCode.Decompiler.Util.BitSet.get_Item(Int32 index) in BitSet.cs:line 65
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadBlock(ImportedBlock block, CancellationToken cancellationToken) in ILReader.cs:line 567
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadInstructions(CancellationToken cancellationToken) in ILReader.cs:line 506
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadIL(MethodDefinitionHandle method, MethodBodyBlock body, GenericContext genericContext, ILFunctionKind kind, CancellationToken cancellationToken) in ILReader.cs:line 726
		//    at ICSharpCode.Decompiler.CSharp.CSharpDecompiler.DecompileBody(IMethod method, EntityDeclaration entityDecl, DecompileRun decompileRun, ITypeResolveContext decompilationContext, ExtensionInfo extensionInfo) in CSharpDecompiler.cs:line 2412
		// -- continuing with outer exception (ICSharpCode.Decompiler.DecompilerException) --
		// 
	}

	public new unsafe bool Remove(T item)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0028: Expected Obj, but got I
		//IL_003e: Expected Obj, but got I
		//IL_0116: Expected VT, but got Ref
		//IL_0124: Expected Obj, but got Ref
		//IL_0134: Expected Obj, but got I
		//IL_00fe: Expected I4, but got Obj
		//IL_0080: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		//IL_00b0: Expected Obj, but got Ref
		//IL_0194: Expected Obj, but got Ref
		//IL_01a9: Expected Obj, but got I
		//IL_00e1: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Remove>)+20]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ r9_v1+F4]");
		object obj4 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ r9_v1+F4]");
		object obj5 = default;
		T val;
		if ((nint)obj4 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 40));
			nint num2 = 0;
			obj5 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Remove>)+20]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v1+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_015c;
			}
		}
		val = item;
		goto IL_015c;
		IL_015c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		if (this != null)
		{
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Remove>)+20]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rcx_v3+28]");
			object obj8 = (nint)0 >> 31;
			bool flag = obj8 != null;
			object obj9 = (object)(&obj2);
			if (!flag)
			{
				obj9 = obj5;
			}
			nint num4 = 0;
			object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Remove>)+38]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v95 @ rdx_v3+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+28]");
			if ((int)(~(nint)0) == 0)
			{
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rcx_v6 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Remove>)+18]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v111 @ rdx_v5] (should have been resolved before IL gen)");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+28]");
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public new void RemoveAt(int index)
	{
		// ILSpy could not decompile this member: Error decompiling @060002E4 GameScripts.Utilities.Common.ListRandomUnique.RemoveAt: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @060002E4 GameScripts.Utilities.Common.ListRandomUnique.RemoveAt
		// in assembly "recovered-assemblies/GameScripts.Runtime.dll"
		//  ---> System.IndexOutOfRangeException: Index was outside the bounds of the array.
		//    at Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException() in offset 5
		//    at ICSharpCode.Decompiler.Util.BitSet.get_Item(Int32 index) in BitSet.cs:line 65
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadBlock(ImportedBlock block, CancellationToken cancellationToken) in ILReader.cs:line 567
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadInstructions(CancellationToken cancellationToken) in ILReader.cs:line 506
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadIL(MethodDefinitionHandle method, MethodBodyBlock body, GenericContext genericContext, ILFunctionKind kind, CancellationToken cancellationToken) in ILReader.cs:line 726
		//    at ICSharpCode.Decompiler.CSharp.CSharpDecompiler.DecompileBody(IMethod method, EntityDeclaration entityDecl, DecompileRun decompileRun, ITypeResolveContext decompilationContext, ExtensionInfo extensionInfo) in CSharpDecompiler.cs:line 2412
		// -- continuing with outer exception (ICSharpCode.Decompiler.DecompilerException) --
		// 
	}

	public unsafe T GetRandomUnique()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0018: Expected Obj, but got I
		//IL_0032: Expected Obj, but got I
		//IL_0048: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I
		//IL_01e7: Expected VT, but got Obj
		//IL_00b9: Expected Obj, but got I
		//IL_00c9: Expected Obj, but got I
		//IL_00e8: Expected Obj, but got I
		//IL_0141: Expected Obj, but got I
		//IL_0154: Expected Obj, but got Ref
		//IL_0171: Expected Obj, but got I
		//IL_01b0: Expected Obj, but got I
		//IL_01c0: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rax_v1+20]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ r9_v1+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.ListRandomUnique`1<T>)+28]");
			if ((nint)0 == 0)
			{
				goto IL_01d9;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
		object obj6 = 0;
		object obj7 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v60 @ rdx_v2] (should have been resolved before IL gen)");
		object obj8 = default;
		if (obj8 == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rax_v23+18]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v140 @ rdx_v11] (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.ListRandomUnique`1<T>)+28]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
			object obj11 = 0;
			object obj12 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v145 @ rdx_v5] (should have been resolved before IL gen)");
			int maxExclusive = default;
			int num = UnityEngine.Random.Range(0, maxExclusive);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.ListRandomUnique`1<T>)+28]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
				object obj13 = 0;
				object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
				obj = obj14;
				_ = ref obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rcx_v6+48]");
				object obj15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v84 @ rdx_v8+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Common.ListRandomUnique`1<T>)+28]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
					object obj16 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rax_v19+40]");
					object obj17 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v193 @ r8_v4] (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					T result = default;
					return result;
				}
			}
		}
		goto IL_01d9;
		IL_01d9:
		NullReferenceException ex = new NullReferenceException();
		return (T)ex;
	}

	private void Refill()
	{
		//IL_0021: Expected Obj, but got I
		nint num = 0;
		object obj = null;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rdx_v1 (Il2CppMethodRgctx<GameScripts.Utilities.Common.ListRandomUnique`1::Refill>)+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v22 @ r8_v1] (should have been resolved before IL gen)");
	}
}
