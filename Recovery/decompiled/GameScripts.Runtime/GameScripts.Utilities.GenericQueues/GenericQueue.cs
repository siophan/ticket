using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Utilities.GenericQueues;

[Serializable]
public abstract class GenericQueue<T>
{
	protected T[] items;

	protected LinkedList<int> itemIndices;

	public unsafe T CurrentItem
	{
		get
		{
			//IL_0008: Expected Obj, but got Ref
			//IL_0018: Expected Obj, but got I
			//IL_0037: Expected Obj, but got I
			//IL_004d: Expected Obj, but got I
			//IL_0107: Expected Obj, but got I
			//IL_012c: Expected VT, but got Obj
			//IL_0095: Expected I, but got Obj
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected Obj, but got Unknown
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected Obj, but got Unknown
			object obj2 = default;
			object obj = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8+38]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rax_v1+8]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ r9_v1+F4]");
			object obj5 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ r9_v1+F4]");
			T[] array = default;
			if ((nint)obj5 > 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
				array = items;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8+38]");
				object obj6 = 0;
				object obj7 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rcx_v1] (should have been resolved before IL gen)");
			}
			object obj8 = default;
			if ((nint)obj8 < array.Length)
			{
				nint num = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v12 (Il2CppClass<T[]>)+FC]");
				object obj9 = obj8 * 0;
				object obj10 = obj9 + 32;
				object obj11 = obj10 + (object)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				T result = default;
				return result;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (T)ex;
		}
	}

	public int CurrentIndex
	{
		get
		{
			//IL_0079: Expected I4, but got Obj
			//IL_0039: Expected Obj, but got I
			LinkedList<int> linkedList = itemIndices;
			if (itemIndices != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.LinkedList`1<System.Int32>)+10]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.LinkedList`1<System.Int32>)+10]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rax_v4+28]");
					return 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public int Count
	{
		get
		{
			//IL_003e: Expected I4, but got Obj
			T[] array = items;
			if (items != null)
			{
				return array.Length;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool IsEmpty
	{
		get
		{
			//IL_004d: Expected I4, but got Obj
			T[] array = items;
			if (items != null)
			{
				return array.Length == 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool HasCurrentItem
	{
		get
		{
			//IL_008d: Expected I4, but got Obj
			LinkedList<int> linkedList = itemIndices;
			if (itemIndices != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.LinkedList`1<System.Int32>)+10]");
				bool flag = (nint)0 < (nint)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.LinkedList`1<System.Int32>)+10]");
				bool flag2 = (nint)0 == 0;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsInitialized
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

	public bool IsValidIndex(int index)
	{
		//IL_00c9: Expected I4, but got Obj
		//IL_005e: Expected Obj, but got I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		if (index < 0)
		{
			return false;
		}
		T[] array = items;
		if (items != null)
		{
			object obj = index - array.Length;
			int num = index ^ array.Length;
			int num2 = index ^ obj;
			int num3 = num & num2;
			bool flag = num3 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 != flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe T GetItem(int index)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0018: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		//IL_010f: Expected VT, but got Obj
		//IL_009a: Expected I, but got Obj
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00bd: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ r9+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3 @ rax_v1+8]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r9_v1+F4]");
		T[] array = default;
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			array = items;
		}
		if (index < array.Length)
		{
			nint num = (nint)array;
			object obj6 = array + 32;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v9 (Il2CppClass<T[]>)+FC]");
			object obj7 = (nint)0 * (nint)index;
			object obj8 = obj6 + obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			T result = default;
			return result;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (T)ex;
	}

	public void Initialize()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v8 @ rdx_v1 (Il2CppClass<GameScripts.Utilities.GenericQueues.GenericQueue`1<T>>)+170] (should have been resolved before IL gen)");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rax_v3 (Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.GenericQueue`1::Initialize>)+10]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v22 @ rax_v4 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void Initialize(int startIndex)
	{
		//IL_007e: Expected I, but got Obj
		//IL_009e: Expected Obj, but got I
		T[] array = items;
		int num = default;
		if (num < 0)
		{
			num = 0;
		}
		else
		{
			int num2 = array.Length - 1;
			if (num > num2)
			{
				num = num2;
			}
		}
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v67 @ r8_v1 (Il2CppClass<GameScripts.Utilities.GenericQueues.GenericQueue`1<T>>)+180] (should have been resolved before IL gen)");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v6 (Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.GenericQueue`1::Initialize>)+10]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v75 @ rax_v7 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public abstract void RefillIndices();

	public abstract void RefillIndices(int startIndex);

	public abstract T GetNext();

	public unsafe T SelectItemByIndex(int index)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0109: Expected Obj, but got I
		//IL_0119: Expected Obj, but got I
		//IL_012f: Expected Obj, but got I
		//IL_015c: Expected VT, but got Obj
		//IL_00ab: Expected I, but got Obj
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00ce: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ r9+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v2+8]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rcx_v2+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rcx_v2+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			if (itemIndices.Contains(index))
			{
				bool flag = itemIndices.Remove(index);
			}
			LinkedListNode<int> linkedListNode = itemIndices.AddFirst(index);
			T[] array = items;
			if (index < array.Length)
			{
				nint num = (nint)array;
				object obj6 = array + 32;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rax_v14 (Il2CppClass<T[]>)+FC]");
				object obj7 = (nint)0 * (nint)index;
				object obj8 = obj6 + obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				T result = default;
				return result;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (T)ex;
	}

	protected GenericQueue()
	{
		LinkedList<int> linkedList = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		itemIndices = linkedList;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
