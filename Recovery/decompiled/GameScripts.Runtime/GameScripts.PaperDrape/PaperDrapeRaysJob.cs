using Cpp2ILInjected;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape;

public struct PaperDrapeRaysJob : IJobParallelFor
{
	public NativeArray<PaperSheet> Sheets;

	public NativeArray<int> BatchSheets;

	public RaycastCommand Template;

	public float Reach;

	public NativeArray<RaycastCommand> Commands;

	public void Execute(int index)
	{
		//IL_0030: Expected Obj, but got I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0087: Expected Obj, but got I
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_0117: Expected Obj, but got I
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected Obj, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected Obj, but got Unknown
		//IL_0235: Expected Obj, but got I
		//IL_02a9: Expected I4, but got Obj
		//IL_02b7: Expected Obj, but got I4
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected VT, but got Unknown
		//IL_02d2: Expected I4, but got Obj
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		//IL_030e: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edi\"");
		object obj = index + index;
		object obj2 = obj >> 6;
		object obj3 = obj2 >> 31;
		object obj4 = obj2 + obj3;
		NativeArray<int> batchSheets = BatchSheets;
		object obj6 = default;
		object obj5 = obj6 - 472;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ rax_v4 (Unity.Collections.NativeArray`1<System.Int32>)+v22 @ rdx_v3*4]");
		object obj7 = (nint)0 * (nint)208;
		object obj8 = obj7 + Sheets;
		obj5 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+60]");
		_ = 0;
		object obj9 = obj5 - -128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+70]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+80]");
		obj9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edi\"");
		object obj10 = obj9 + index;
		object obj11 = obj10 >> 6;
		object obj12 = obj11 >> 31;
		object obj13 = obj11 + obj12;
		object obj14 = obj13 * 70;
		object obj15 = index - obj14;
		object obj16 = obj6 - 264;
		obj16 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+60]");
		_ = 0;
		object obj17 = obj16 - -128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+70]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+80]");
		obj17 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v2+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul r8d\"");
		object obj18 = obj13 + obj15;
		object obj19 = obj18 >> 2;
		object obj20 = obj19 >> 31;
		int num = (int)(obj19 + obj20);
		object obj21 = num * 7;
		PaperSheet sheet = (PaperSheet)(obj6 - 264);
		int column = obj15 - obj21;
		float3 float5 = PaperDrapeMath.NodeOnBackFace(sheet, column, num);
		object obj23 = default;
		object obj22 = obj23 + Reach;
		NativeArray<RaycastCommand> commands = Commands;
		object obj24 = index * 52;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.PaperDrape.PaperDrapeRaysJob)+50]");
		_ = 0;
	}
}
