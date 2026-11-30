using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider;

public abstract class ConfigsContainerList<TConfig> : ScriptableObject, IConfig
{
	public List<TConfig> Configs
	{
		get
		{
			//IL_000d: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.ConfigsProvider.ConfigsContainerList`1<TConfig>)+18]");
			return (List<TConfig>)0;
		}
		private set
		{
		}
	}

	public unsafe bool Contains(TConfig config)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0023: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I
		//IL_00ec: Expected Obj, but got Ref
		//IL_0112: Expected VT, but got Ref
		//IL_0122: Expected Obj, but got I
		//IL_00d4: Expected I4, but got Obj
		//IL_007b: Expected Obj, but got I
		//IL_0091: Expected Obj, but got I
		//IL_00ab: Expected Obj, but got Ref
		//IL_0185: Expected Obj, but got Ref
		//IL_019a: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Services.ConfigsProvider.ConfigsContainerList`1::Contains>)+8]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r9_v1+F4]");
		object obj4 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r9_v1+F4]");
		object obj5 = default;
		TConfig val;
		if ((nint)obj4 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			nint num2 = 0;
			obj5 = (object)(&obj2);
			IntPtr intPtr = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ rcx_v1 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.ConfigsProvider.ConfigsContainerList`1::Contains>>)] (should have been resolved before IL gen)");
			nint num3 = 0;
			val = (TConfig)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v3 (Il2CppMethodRgctx<GameScripts.Services.ConfigsProvider.ConfigsContainerList`1::Contains>)+8]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r9_v2+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_014a;
			}
		}
		val = config;
		goto IL_014a;
		IL_014a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		object obj7 = default;
		if (obj7 != null)
		{
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rcx_v5 (Il2CppMethodRgctx<GameScripts.Services.ConfigsProvider.ConfigsContainerList`1::Contains>)+8]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v11+28]");
			object obj9 = (nint)0 >> 31;
			bool flag = obj9 != null;
			object obj10 = (object)(&obj2);
			if (!flag)
			{
				obj10 = obj5;
			}
			nint num5 = 0;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Services.ConfigsProvider.ConfigsContainerList`1::Contains>)+10]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v106 @ rdx_v4+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+38]");
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe TConfig GetRandomConfig()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0018: Expected Obj, but got I
		//IL_0032: Expected Obj, but got I
		//IL_0048: Expected Obj, but got I
		//IL_0141: Expected Obj, but got I
		//IL_0163: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I
		//IL_0087: Expected Obj, but got I
		//IL_0127: Expected VT, but got Obj
		//IL_00d0: Expected Obj, but got I
		//IL_00e3: Expected Obj, but got Ref
		//IL_0100: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rax_v1+8]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ r9_v1+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
			object obj6 = 0;
			object obj7 = obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v50 @ rcx_v1] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
			object obj8 = 0;
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v56 @ rdx_v2] (should have been resolved before IL gen)");
			object obj10 = default;
			if (obj10 == null)
			{
				goto IL_0119;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rcx_v6+18]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ rdx_v5] (should have been resolved before IL gen)");
		int maxExclusive = default;
		int num = UnityEngine.Random.Range(0, maxExclusive);
		object obj13 = default;
		if (obj13 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8+38]");
			object obj14 = 0;
			object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
			_ = ref obj2;
			obj = obj15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v9+20]");
			object obj16 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v110 @ rdx_v8+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			TConfig result = default;
			return result;
		}
		goto IL_0119;
		IL_0119:
		NullReferenceException ex = new NullReferenceException();
		return (TConfig)ex;
	}
}
