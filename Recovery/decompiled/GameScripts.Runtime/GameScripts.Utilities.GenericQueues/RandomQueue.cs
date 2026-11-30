using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Utilities.Extensions;

namespace GameScripts.Utilities.GenericQueues;

[Serializable]
public class RandomQueue<T> : GenericQueue<T>
{
	private int lastIndex;

	public override void RefillIndices(int startIndex)
	{
		//IL_0029: Expected Obj, but got I
		//IL_0043: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BDF500");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
		LinkedListNode<int> linkedListNode = ((LinkedList<int>)0).AddLast(startIndex);
		nint num = 0;
		IntPtr intPtr = num;
		object obj = (nint)intPtr;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v79 @ rax_v7 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public override void RefillIndices()
	{
		//IL_0035: Expected Obj, but got I
		//IL_007c: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BDF500");
		int num = lastIndex;
		nint num2 = 0;
		nint num3 = 0;
		IntPtr intPtr = num2;
		object obj = (nint)intPtr;
		IntPtr intPtr2 = num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v3 (System.Int32)+18]");
		if ((nint)0 <= (nint)1)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v67 @ rax_v6 (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+28]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v67 @ rax_v6 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void FillIndicesExcluding(int excludeIndex = -1)
	{
		//IL_001b: Expected Obj, but got I
		//IL_014c: Expected Obj, but got I
		//IL_00b6: Expected I, but got Obj
		//IL_00fd: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v5 (Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.RandomQueue`1::FillIndicesExcluding>)+8]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v58 @ rcx_v3] (should have been resolved before IL gen)");
		int capacity = default;
		List<int> list = new List<int>(capacity);
		int num2 = 0;
		int num3 = 0;
		object obj3 = default;
		while (true)
		{
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rcx_v8 (Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.RandomQueue`1::FillIndicesExcluding>)+8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rdx_v5] (should have been resolved before IL gen)");
			if (num2 >= (nint)obj3)
			{
				break;
			}
			if (num3 != excludeIndex)
			{
				list.Add(num3);
			}
			num3++;
			num2 = num3;
		}
		ListExtensions.Shuffle(list);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C450D0");
		nint num5 = unchecked((nint)null);
		object obj4 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816FE9A0");
			if (obj4 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ rax_v13+10]");
				LinkedListNode<int> linkedListNode = ((LinkedList<int>)num6).AddLast(0);
				num5 = 0;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	public unsafe override T GetNext()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_01e4: Expected Obj, but got I
		//IL_01f4: Expected Obj, but got I
		//IL_020a: Expected Obj, but got I
		//IL_0239: Expected Obj, but got I
		//IL_002c: Expected Obj, but got I
		//IL_003c: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I
		//IL_0086: Expected Obj, but got I
		//IL_00cd: Expected Obj, but got I
		//IL_00dd: Expected Obj, but got I
		//IL_024e: Expected Obj, but got I
		//IL_012e: Expected Obj, but got I
		//IL_010f: Expected I, but got Obj
		//IL_0261: Expected VT, but got Obj
		//IL_018c: Expected Obj, but got I4
		//IL_01a9: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+20]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r9_v1+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8+38]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v11+10]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v73 @ rcx_v4] (should have been resolved before IL gen)");
			object obj8 = default;
			if (obj8 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8+38]");
				object obj9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rax_v27+18]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v189 @ rdx_v13] (should have been resolved before IL gen)");
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v15+10]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v16+28]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
		((LinkedList<int>)0).RemoveFirst();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v19+18]");
		if ((nint)0 == 0)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v265 @ rdx_v11 (Il2CppClass<GameScripts.Utilities.GenericQueues.RandomQueue`1<T>>)+170] (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.RandomQueue`1<T>)+18]");
		object obj14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v21+10]");
		object obj15 = 0;
		int num2 = lastIndex;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v9+28]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rdx_v7 (System.Int32)+18]");
		if (num3 < 0)
		{
			int value = ((int*)num2)->m_value;
			object obj16 = num2 + 32;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ rax_v22 (System.Int32)+FC]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v9+28]");
			object obj17 = num4 * 0;
			object obj18 = obj16 + obj17;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			T result = default;
			return result;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (T)ex;
	}

	public RandomQueue()
	{
		//IL_0020: Expected Obj, but got I
		_ = 4294967295L;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.RandomQueue`1::.ctor>)+28]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v4 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
