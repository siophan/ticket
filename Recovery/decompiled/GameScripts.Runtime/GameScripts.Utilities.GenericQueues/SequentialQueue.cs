using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Utilities.GenericQueues;

[Serializable]
public class SequentialQueue<T> : GenericQueue<T>
{
	public override void RefillIndices(int startIndex)
	{
		//IL_0092: Expected I, but got Obj
		//IL_0070: Expected Obj, but got I
		nint num = 0;
		IntPtr intPtr = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ rdx_v2 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.SequentialQueue`1::RefillIndices>>)] (should have been resolved before IL gen)");
		object obj = default;
		if (startIndex < (nint)obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BDF500");
			IntPtr intPtr2 = default;
			nint num2 = intPtr2;
			int num3 = startIndex;
			object obj2 = default;
			while (true)
			{
				nint num4 = 0;
				IntPtr intPtr3 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v178 @ rcx_v8 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.SequentialQueue`1::RefillIndices>>)] (should have been resolved before IL gen)");
				if (num3 < (nint)obj2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>)+18]");
					LinkedListNode<int> linkedListNode = ((LinkedList<int>)0).AddLast(num3);
					num3++;
					num2 = 0;
					continue;
				}
				break;
			}
		}
		else
		{
			nint num5 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v104 @ rdx_v5 (Il2CppClass<GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>>)+170] (should have been resolved before IL gen)");
		}
	}

	public override void RefillIndices()
	{
		//IL_0032: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BDF500");
		int num = 0;
		object obj = default;
		while (true)
		{
			nint num2 = 0;
			IntPtr intPtr = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ rcx_v5 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.SequentialQueue`1::RefillIndices>>)] (should have been resolved before IL gen)");
			if (num < (nint)obj)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>)+18]");
				LinkedListNode<int> linkedListNode = ((LinkedList<int>)0).AddLast(num);
				num++;
				continue;
			}
			break;
		}
	}

	public unsafe override T GetNext()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_01be: Expected Obj, but got I
		//IL_01ce: Expected Obj, but got I
		//IL_01e4: Expected Obj, but got I
		//IL_0213: Expected Obj, but got I
		//IL_002c: Expected Obj, but got I
		//IL_003c: Expected Obj, but got I
		//IL_0107: Expected Obj, but got I
		//IL_00a6: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I
		//IL_011c: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I
		//IL_0086: Expected Obj, but got I
		//IL_0226: Expected VT, but got Obj
		//IL_00e8: Expected I, but got Obj
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0183: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+18]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r9_v1+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8+38]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v11+8]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v73 @ rcx_v4] (should have been resolved before IL gen)");
			object obj8 = default;
			if (obj8 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8+38]");
				object obj9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rax_v24+10]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v166 @ rdx_v13] (should have been resolved before IL gen)");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>)+18]");
			((LinkedList<int>)0).RemoveFirst();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>)+18]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v16+18]");
			if ((nint)0 == 0)
			{
				nint num = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v242 @ rdx_v11 (Il2CppClass<GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>>)+170] (should have been resolved before IL gen)");
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>)+18]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v18+10]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Utilities.GenericQueues.SequentialQueue`1<T>)+10]");
		object obj14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rcx_v9+28]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rdx_v7+18]");
		if (num2 < 0)
		{
			object obj15 = obj14;
			object obj16 = obj14 + 32;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rax_v19+FC]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rcx_v9+28]");
			object obj17 = num3 * 0;
			object obj18 = obj16 + obj17;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			T result = default;
			return result;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (T)ex;
	}

	public SequentialQueue()
	{
		//IL_0016: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppMethodRgctx<GameScripts.Utilities.GenericQueues.SequentialQueue`1::.ctor>)+20]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v3 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
