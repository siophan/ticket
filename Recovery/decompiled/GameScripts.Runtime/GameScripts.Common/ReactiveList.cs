using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveList<T> : List<T>
{
	private Action m_OnChanged;

	// C# has no syntax for parameterized property 'Item'.
	public unsafe T get_Item(int index)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0018: Expected Obj, but got I
		//IL_0032: Expected Obj, but got I
		//IL_0048: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I
		//IL_0091: Expected Obj, but got I
		//IL_009f: Expected Obj, but got Ref
		//IL_00b7: Expected Obj, but got I
		//IL_00c7: Expected Obj, but got I
		//IL_00ee: Expected VT, but got Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rax_v1+28]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r10_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r10_v1+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			if (this == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (T)ex;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj6 = 0;
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v7+20]");
		object obj7 = 0;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
		obj = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v9+20]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v57 @ rdx_v1+10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		T result = default;
		return result;
	}

	public unsafe void set_Item(int index, T value)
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
		//IL_0158: Expected Obj, but got I
		//IL_0166: Expected Obj, but got Ref
		//IL_0184: Expected Obj, but got I
		//IL_01a4: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::set_Item>)+28]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r10_v1+F4]");
		object obj4 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r10_v1+F4]");
		object obj5 = default;
		T val;
		if ((nint)obj4 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
			nint num2 = 0;
			obj5 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::set_Item>)+28]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v1+28]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0129;
			}
		}
		val = value;
		goto IL_0129;
		IL_0129:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::set_Item>)+28]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v3+28]");
		object obj8 = (nint)0 >> 31;
		bool flag = obj8 != null;
		object obj9 = (object)(&obj2);
		if (!flag)
		{
			obj9 = obj5;
		}
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::set_Item>)+30]");
		object obj10 = 0;
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
		obj = obj11;
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v14 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::set_Item>)+30]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v97 @ rdx_v3+10] (should have been resolved before IL gen)");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v17 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::set_Item>)+38]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v106 @ rcx_v6] (should have been resolved before IL gen)");
	}

	public event Action OnChanged
	{
		add
		{
			//IL_00e2: Expected Obj, but got I
			//IL_00a0: Expected Obj, but got I
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Expected Obj, but got Unknown
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
			Delegate obj = (Delegate)0;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				Delegate obj4 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
				bool flag3 = (object)obj4 == null;
				Delegate obj5 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
				Delegate obj6;
				if ((object)obj5 == null)
				{
					obj6 = obj;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
					obj6 = (Delegate)0;
				}
				object obj7 = this + 40;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj6;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00e2: Expected Obj, but got I
			//IL_00a0: Expected Obj, but got I
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Expected Obj, but got Unknown
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
			Delegate obj = (Delegate)0;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				Delegate obj4 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
				bool flag3 = (object)obj4 == null;
				Delegate obj5 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
				Delegate obj6;
				if ((object)obj5 == null)
				{
					obj6 = obj;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
					obj6 = (Delegate)0;
				}
				object obj7 = this + 40;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj6;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public ReactiveList()
	{
		//IL_001b: Expected Obj, but got I
		nint num = 0;
		IntPtr intPtr = num;
		object obj = (nint)intPtr;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v32 @ rax_v4 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public ReactiveList(int capacity)
	{
		//IL_001b: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rax_v3 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::.ctor>)+10]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v36 @ rax_v4 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public ReactiveList(IEnumerable<T> collection)
	{
		//IL_001b: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rax_v3 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::.ctor>)+18]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v36 @ rax_v4 (should have been resolved before IL gen)");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Add>)+28]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Add>)+28]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Add>)+28]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Add>)+40]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v94 @ rdx_v3+10] (should have been resolved before IL gen)");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v15 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Add>)+38]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v100 @ rcx_v5] (should have been resolved before IL gen)");
	}

	public new void AddRange(IEnumerable<T> collection)
	{
		//IL_0016: Expected Obj, but got I
		//IL_0036: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rax_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::AddRange>)+48]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v26 @ r9_v1] (should have been resolved before IL gen)");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ r9_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::AddRange>)+50]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v37 @ r8_v1] (should have been resolved before IL gen)");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rcx_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::AddRange>)+48]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ rdx_v3] (should have been resolved before IL gen)");
		object obj4 = default;
		object obj5 = default;
		if (obj4 != obj5)
		{
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v8 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::AddRange>)+38]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v61 @ rcx_v5] (should have been resolved before IL gen)");
		}
	}

	public new unsafe void Insert(int index, T item)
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
		//IL_0158: Expected Obj, but got I
		//IL_0166: Expected Obj, but got Ref
		//IL_0184: Expected Obj, but got I
		//IL_01a4: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Insert>)+28]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r10_v1+F4]");
		object obj4 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ r10_v1+F4]");
		object obj5 = default;
		T val;
		if ((nint)obj4 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
			nint num2 = 0;
			obj5 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Insert>)+28]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rcx_v1+28]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Insert>)+28]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v3+28]");
		object obj8 = (nint)0 >> 31;
		bool flag = obj8 != null;
		object obj9 = (object)(&obj2);
		if (!flag)
		{
			obj9 = obj5;
		}
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Insert>)+58]");
		object obj10 = 0;
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
		obj = obj11;
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v14 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Insert>)+58]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v97 @ rdx_v3+10] (should have been resolved before IL gen)");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v17 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Insert>)+38]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v106 @ rcx_v6] (should have been resolved before IL gen)");
	}

	public new void InsertRange(int index, IEnumerable<T> collection)
	{
		//IL_0016: Expected Obj, but got I
		//IL_0036: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rax_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::InsertRange>)+48]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v30 @ r10_v1] (should have been resolved before IL gen)");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ r9_v1 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::InsertRange>)+60]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ r9_v2] (should have been resolved before IL gen)");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::InsertRange>)+48]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rdx_v3] (should have been resolved before IL gen)");
		object obj4 = default;
		object obj5 = default;
		if (obj4 != obj5)
		{
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v8 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::InsertRange>)+38]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v65 @ rcx_v5] (should have been resolved before IL gen)");
		}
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Remove>)+28]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Remove>)+28]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Remove>)+28]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v12 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Remove>)+68]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v95 @ rdx_v3+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+28]");
			if ((int)(~(nint)0) == 0)
			{
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rcx_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Remove>)+38]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v111 @ rdx_v5] (should have been resolved before IL gen)");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+28]");
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public new int RemoveAll(Predicate<T> match)
	{
		//IL_008d: Expected I4, but got Obj
		//IL_0030: Expected Obj, but got I
		//IL_0070: Expected Obj, but got I
		if (this != null)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r8_v1 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::RemoveAll>)+70]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v21 @ r9_v1] (should have been resolved before IL gen)");
			int num2 = default;
			if (num2 > 0)
			{
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::RemoveAll>)+38]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v47 @ rdx_v2] (should have been resolved before IL gen)");
			}
			return num2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public new void RemoveAt(int index)
	{
		// ILSpy could not decompile this member: Error decompiling @06001A0D GameScripts.Common.ReactiveList.RemoveAt: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @06001A0D GameScripts.Common.ReactiveList.RemoveAt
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

	public new void RemoveRange(int index, int count)
	{
		//IL_0016: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rax_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::RemoveRange>)+80]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v23 @ r9_v1] (should have been resolved before IL gen)");
		if (count > 0)
		{
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::RemoveRange>)+38]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v47 @ rcx_v2] (should have been resolved before IL gen)");
		}
	}

	public new void Clear()
	{
		//IL_0016: Expected Obj, but got I
		//IL_0053: Expected Obj, but got I
		//IL_0073: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rax_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Clear>)+48]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v20 @ r8_v1] (should have been resolved before IL gen)");
		object obj2 = default;
		if (obj2 != null)
		{
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Clear>)+88]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v3] (should have been resolved before IL gen)");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Clear>)+38]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v47 @ rcx_v3] (should have been resolved before IL gen)");
		}
	}

	public new void Sort()
	{
		//IL_0016: Expected Obj, but got I
		//IL_0036: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rax_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Sort>)+90]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ rdx_v1] (should have been resolved before IL gen)");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ rax_v5 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Sort>)+38]");
		object obj2 = 0;
		object obj3 = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v31 @ rax_v6 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public new void Sort(Comparison<T> comparison)
	{
		// ILSpy could not decompile this member: Error decompiling @06001A11 GameScripts.Common.ReactiveList.Sort: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @06001A11 GameScripts.Common.ReactiveList.Sort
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

	public new void Sort(IComparer<T> comparer)
	{
		// ILSpy could not decompile this member: Error decompiling @06001A12 GameScripts.Common.ReactiveList.Sort: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @06001A12 GameScripts.Common.ReactiveList.Sort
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

	public new void Sort(int index, int count, IComparer<T> comparer)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0020: Expected Obj, but got I
		//IL_003a: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ stack_28+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rax_v2+A8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r10_v1] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ stack_28+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rax_v5+38]");
		object obj4 = 0;
		object obj5 = obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v33 @ rax_v6 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public new void Reverse()
	{
		//IL_0016: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rax_v2 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Reverse>)+48]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v20 @ r8_v1] (should have been resolved before IL gen)");
		object obj2 = default;
		if ((nint)obj2 > 1)
		{
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Reverse>)+B0]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ rdx_v3] (should have been resolved before IL gen)");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Reverse>)+38]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v50 @ rcx_v3] (should have been resolved before IL gen)");
		}
	}

	public new void Reverse(int index, int count)
	{
		//IL_0036: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		if (count > 1)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v3 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Reverse>)+B8]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ r9_v2] (should have been resolved before IL gen)");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Common.ReactiveList`1::Reverse>)+38]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v68 @ rcx_v2] (should have been resolved before IL gen)");
		}
	}

	public void NotifyChanged()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0045: Expected Obj, but got I
		//IL_0055: Expected Obj, but got I
		//IL_0065: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveList`1<T>)+28]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1+28]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1+40]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (should have been resolved before IL gen)");
		}
	}
}
