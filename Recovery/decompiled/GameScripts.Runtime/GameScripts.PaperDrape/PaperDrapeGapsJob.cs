using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GameScripts.PaperDrape;

public struct PaperDrapeGapsJob : IJobParallelFor
{
	public NativeArray<PaperSheet> Sheets;

	public NativeArray<int> BatchSheets;

	public NativeArray<byte> BatchSettled;

	public NativeArray<int> SheetBatchIndices;

	public NativeArray<float> ColliderGaps;

	public NativeArray<float> PaperDistances;

	public NativeArray<int> PaperSheets;

	public NativeArray<float2> PaperPoints;

	public NativeArray<float> SlotNodes;

	public NativeArray<float> BatchNodes;

	public NativeArray<float> NodeCaps;

	public byte Settled;

	public float Clearance;

	public NativeArray<float> Gaps;

	public unsafe void Execute(int batchIndex)
	{
		//IL_0041: Expected Obj, but got I4
		//IL_0047: Expected VT, but got Ref
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Expected Obj, but got Unknown
		//IL_0405: Expected Obj, but got I4
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected Obj, but got Unknown
		//IL_0230: Expected F4, but got I4
		//IL_0353: Expected F4, but got I
		//IL_036d: Expected Obj, but got I8
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected Obj, but got Unknown
		//IL_0210: Invalid comparison between I4 and F4
		//IL_0121: Expected Obj, but got Ref
		//IL_0137: Expected Obj, but got I
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected I4, but got Unknown
		//IL_0308: Expected VT, but got Ref
		//IL_032b: Expected VT, but got Ref
		//IL_0255: Invalid comparison between F4 and I4
		//IL_026b: Invalid comparison between I and F4
		NativeArray<byte> nativeArray = BatchSettled;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rdx_v3 (System.Int32)+v109 @ r8_v4 (Unity.Collections.NativeArray`1<System.Byte>)]");
		if ((nint)0 != (int)Settled)
		{
			return;
		}
		int num = default;
		object obj = num * 280;
		PaperDrapeGapsJob paperDrapeGapsJob = (PaperDrapeGapsJob)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		object obj3 = default;
		object obj6 = default;
		NativeArray<float> nativeArray4 = default;
		float2 float6 = default;
		object obj10;
		do
		{
			bool flag = Settled == 0;
			NativeArray<float> nativeArray2;
			float2 float5;
			if (!flag)
			{
				NativeArray<float> paperDistances = PaperDistances;
				NativeArray<int> paperSheets = PaperSheets;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v9 (Unity.Collections.NativeArray`1<System.Single>)+v124 @ rdi_v3]");
				float num2 = 0f - Clearance;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v154 @ rax_v10 (Unity.Collections.NativeArray`1<System.Int32>)]");
				num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v154 @ rax_v10 (Unity.Collections.NativeArray`1<System.Int32>)]");
				bool flag2 = (nint)0 < (nint)0;
				nativeArray2 = (NativeArray<float>)paperDrapeGapsJob;
				float5 = (float2)nativeArray;
				if (!flag2)
				{
					NativeArray<int> sheetBatchIndices = SheetBatchIndices;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rax_v18 (Unity.Collections.NativeArray`1<System.Int32>)+v61 @ rdx_v3 (System.Int32)*4]");
					NativeArray<float> nativeArray3;
					if ((nint)0 >= (nint)0)
					{
						nativeArray3 = BatchNodes;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rax_v18 (Unity.Collections.NativeArray`1<System.Int32>)+v61 @ rdx_v3 (System.Int32)*4]");
						num = (int)((nint)0 * (nint)210);
					}
					else
					{
						object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 128));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v154 @ rax_v10 (Unity.Collections.NativeArray`1<System.Int32>)]");
						object obj4 = (nint)0 * (nint)208;
						object obj5 = obj4 + Sheets;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+10]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+20]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+30]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+40]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+50]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+60]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+70]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+80]");
						obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+90]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+A0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+B0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v8+C0]");
						_ = 0;
						nativeArray3 = SlotNodes;
						num = obj6 * 210;
					}
					float num3 = PaperDrapeMath.SampleSink((NativeArray<float>)(&nativeArray4), num, float6);
					num2 += num3;
					nativeArray4 = nativeArray3;
					nativeArray2 = (NativeArray<float>)(&nativeArray4);
					float5 = float6;
				}
				object obj7 = num2 & -2147483649L;
				if ((nint)obj7 > 2139095040 || 0f > num2)
				{
					num2 = 0f;
				}
				NativeArray<float> nodeCaps = NodeCaps;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v321 @ rax_v14 (Unity.Collections.NativeArray`1<System.Single>)]");
				float num4 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v321 @ rax_v14 (Unity.Collections.NativeArray`1<System.Single>)]");
				object obj8 = 0 & -2147483649L;
				object obj9 = obj8 - 2139095040;
				bool flag3 = obj9 == null;
				if ((nint)obj8 <= 2139095040)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v321 @ rax_v14 (Unity.Collections.NativeArray`1<System.Single>)]");
					float num5 = 0f - num2;
					flag3 = num5 == 0f;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v321 @ rax_v14 (Unity.Collections.NativeArray`1<System.Single>)]");
					bool flag4 = !(0f > num2);
					flag = flag3;
					if (flag4)
					{
						goto IL_03a7;
					}
				}
				num4 = num2;
				flag = flag3;
				goto IL_03a7;
			}
			NativeArray<float> colliderGaps = ColliderGaps;
			paperDrapeGapsJob = (PaperDrapeGapsJob)Gaps;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdi_v3+v167 @ rax_v7 (Unity.Collections.NativeArray`1<System.Single>)]");
			_ = 0;
			goto IL_03ea;
			IL_03ea:
			obj += 4;
			obj10 = !flag;
			continue;
			IL_03a7:
			NativeArray<float> gaps = Gaps;
			paperDrapeGapsJob = (PaperDrapeGapsJob)nativeArray2;
			nativeArray = (NativeArray<byte>)float5;
			goto IL_03ea;
		}
		while (obj10 != null);
	}
}
