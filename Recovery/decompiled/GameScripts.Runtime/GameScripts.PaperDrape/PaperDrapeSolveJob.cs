using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using Unity.Jobs;

namespace GameScripts.PaperDrape;

public struct PaperDrapeSolveJob : IJobParallelFor
{
	private const float GravityAcceleration = 9.81f;

	private const float MinGravity = 0.05f;

	private const float MaxLift = 0.03f;

	private const float Overrelaxation = 1.5f;

	public NativeArray<PaperSheet> Sheets;

	public NativeArray<int> BatchSheets;

	public NativeArray<byte> BatchSettled;

	public NativeArray<float> Gaps;

	public byte Settled;

	public float Stiffness;

	public float MaxSink;

	public int Iterations;

	public NativeArray<float> BatchNodes;

	public unsafe void Execute(int batchIndex)
	{
		//IL_0008: Expected VT, but got Ref
		//IL_0071: Expected Obj, but got Ref
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0095: Expected Obj, but got I
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_0114: Expected Obj, but got I
		//IL_016b: Expected Obj, but got Ref
		//IL_0188: Expected VT, but got Ref
		//IL_0191: Expected Obj, but got I4
		//IL_01b0: Expected Obj, but got I4
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_04c2: Invalid comparison between I and F4
		//IL_023d: Expected Obj, but got Ref
		//IL_024b: Expected Obj, but got Ref
		//IL_0259: Expected VT, but got Ref
		//IL_026f: Expected VT, but got Ref
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02e8: Expected Obj, but got I
		//IL_0343: Expected VT, but got Ref
		//IL_0351: Expected Obj, but got Ref
		//IL_035f: Expected Obj, but got Ref
		//IL_036d: Expected VT, but got Ref
		//IL_0383: Expected VT, but got Ref
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected Obj, but got Unknown
		//IL_03fc: Expected Obj, but got I
		//IL_045b: Expected VT, but got Ref
		//IL_0470: Expected VT, but got I
		//IL_047a: Expected VT, but got Ref
		//IL_022a: Expected I8, but got I4
		//IL_049d: Expected VT, but got I
		//IL_04ab: Expected VT, but got Ref
		byte b = default;
		Span<float> span = (Span<float>)(&b);
		NativeArray<byte> batchSettled = BatchSettled;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [batchIndex @ rdx (System.Int32)+v8 @ r8_v1 (Unity.Collections.NativeArray`1<System.Byte>)]");
		if ((nint)0 == (int)Settled)
		{
			NativeArray<int> batchSheets = BatchSheets;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 32));
			object obj2 = obj + 128;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rax_v3 (Unity.Collections.NativeArray`1<System.Int32>)+batchIndex @ rdx (System.Int32)*4]");
			object obj3 = (nint)0 * (nint)208;
			object obj4 = obj3 + Sheets;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+80]");
			obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+A0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rdx_v3+C0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			_ = 0;
			_ = 70;
			_ = ref b;
			object obj5 = (object)(&b);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			_ = 70;
			span = (Span<float>)(&b);
			object obj6 = 0;
			do
			{
				NativeArray<float> gaps = Gaps;
				object obj7 = batchIndex * 70;
				object obj8 = obj7 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v15 (Unity.Collections.NativeArray`1<System.Single>)+v217 @ rcx_v7*4]");
				_ = 0;
				obj6++;
			}
			while ((nint)obj6 < 70);
			if (Settled == 1)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1 (System.Span`1<System.Single>)+E4]");
			if (0f < 0.05f)
			{
				System.SpanHelpers.ClearWithoutReferences(ref b, 280uL);
			}
			else
			{
				object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 32));
				object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 240));
				PaperSheet sheet = (PaperSheet)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 240));
				obj10 = obj9;
				Span<float> sink = (Span<float>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 16));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+60]");
				_ = 0;
				object obj11 = obj10 + 128;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+70]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+80]");
				obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+90]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+A0]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+B0]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v18+C0]");
				_ = 0;
				span = span;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1 (System.Span`1<System.Single>)+10]");
				_ = 0;
				DroopFromSupports(sink, (Span<float>)(&b), sheet);
				object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 32));
				object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 240));
				PaperSheet sheet2 = (PaperSheet)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 240));
				obj13 = obj12;
				Span<float> sink2 = (Span<float>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref b, 16));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+60]");
				_ = 0;
				object obj14 = obj13 + 128;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+70]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+80]");
				obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+90]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+A0]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+B0]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rax_v20+C0]");
				_ = 0;
				span = span;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1 (System.Span`1<System.Single>)+10]");
				_ = 0;
				float lowest = default;
				Relax(sink2, (Span<float>)(&b), sheet2, lowest);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1 (System.Span`1<System.Single>)+10]");
				span = (Span<float>)0;
				LimitSink((Span<float>)(&b));
			}
			int start = batchIndex * 210;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1 (System.Span`1<System.Single>)+10]");
			span = (Span<float>)0;
			WriteNodes((Span<float>)(&b), start);
		}
	}

	private unsafe void DroopFromSupports(Span<float> sink, Span<float> gaps, PaperSheet sheet)
	{
		//IL_0017: Expected Obj, but got Ref
		//IL_0024: Expected Obj, but got VT
		//IL_007d: Expected Obj, but got Ref
		//IL_0097: Expected Obj, but got VT
		//IL_010d: Expected Obj, but got I4
		//IL_0116: Expected Obj, but got I4
		//IL_0123: Expected Obj, but got VT
		//IL_012b: Expected Obj, but got VT
		//IL_013b: Expected F4, but got I
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_0184: Expected Obj, but got I4
		//IL_0296: Expected Obj, but got Ref
		//IL_02a3: Expected Obj, but got VT
		//IL_02fc: Expected Obj, but got Ref
		//IL_0320: Expected Obj, but got VT
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected Obj, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected Obj, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected Obj, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected Obj, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected Obj, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected Obj, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected Obj, but got Unknown
		//IL_0216: Expected Obj, but got VT
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		obj = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj3 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		float num = Stiffness * 8f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-24]");
		float num2 = 0f * 9.81f;
		float num3 = num2 / num;
		object obj4 = 0;
		object obj5 = 0;
		object obj25 = default;
		object obj32 = default;
		do
		{
			object obj6 = gaps;
			object obj7 = gaps;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rbx_v2+v108 @ rax_v5]");
			float num4 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul r10d\"");
			object obj8 = obj5 + sink;
			object obj9 = obj8 >> 2;
			object obj10 = obj9 >> 31;
			object obj11 = obj9 + obj10;
			object obj12 = 0;
			do
			{
				object obj13 = (object)(&obj2);
				obj13 = sheet.ModelToWorld;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
				_ = 0;
				_ = sheet.WorldToModel;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
				_ = 0;
				object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, -128));
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mul r8d\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
				_ = 0;
				obj14 = sheet.SinkDirection;
				object obj15 = obj12 - sink;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
				_ = 0;
				object obj16 = obj15 >> 1;
				object obj17 = obj16 + sink;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
				_ = 0;
				object obj18 = obj17 >> 2;
				object obj19 = obj18 - obj11;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
				_ = 0;
				object obj20 = obj19 * 7;
				object obj21 = obj20 - obj12;
				object obj22 = obj21 + obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mul r8d\"");
				object obj23 = obj12 - sink;
				object obj24 = obj22 * obj25;
				object obj26 = obj23 >> 1;
				object obj27 = obj26 + sink;
				object obj28 = obj27 >> 2;
				object obj29 = obj11 - obj28;
				object obj30 = obj24 * obj24;
				object obj31 = obj29 * obj32;
				object obj33 = obj31 * obj31;
				object obj34 = obj33 + obj30;
				float num5 = (float)obj34 * num3;
				float num6 = num5 * (float)obj34;
				float num7 = num6 + (float)obj7;
				object obj35 = num7 & -2147483649L;
				if ((nint)obj35 <= 2139095040 && !(num7 > num4))
				{
					num4 = num7;
				}
				obj12++;
				obj7 += 4;
			}
			while ((nint)obj12 < 70);
			object obj36 = sink;
			obj5++;
			obj4 += 4;
		}
		while ((nint)obj5 < 70);
	}

	private unsafe void Relax(Span<float> sink, Span<float> gaps, PaperSheet sheet, float lowest)
	{
		//IL_0012: Expected Obj, but got Ref
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_002d: Expected Obj, but got VT
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_00a8: Expected Obj, but got Ref
		//IL_00c2: Expected Obj, but got VT
		//IL_0165: Expected Obj, but got VT
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01c4: Expected Obj, but got I
		//IL_01e1: Expected Obj, but got VT
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		//IL_0254: Expected Obj, but got VT
		//IL_0296: Expected Obj, but got Ref
		//IL_0305: Expected Obj, but got VT
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected Obj, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected Obj, but got Unknown
		//IL_0372: Expected Obj, but got I
		//IL_03f1: Expected Obj, but got VT
		//IL_042d: Expected Obj, but got Ref
		//IL_043a: Expected Obj, but got VT
		//IL_0455: Expected Obj, but got Ref
		//IL_04ad: Expected Obj, but got VT
		//IL_04ef: Expected Obj, but got Ref
		//IL_050c: Expected Obj, but got I
		//IL_058b: Expected Obj, but got VT
		//IL_05a8: Expected F4, but got I
		//IL_05c5: Expected F4, but got I
		//IL_066f: Expected Obj, but got I4
		//IL_0684: Expected VT, but got Ref
		//IL_10af: Expected Obj, but got I4
		//IL_10b8: Expected Obj, but got I4
		//IL_10c1: Expected Obj, but got I4
		//IL_10ca: Expected Obj, but got I4
		//IL_10d3: Expected Obj, but got I4
		//IL_1098: Expected Obj, but got I4
		//IL_10a1: Expected Obj, but got I4
		//IL_1129: Unknown result type (might be due to invalid IL or missing references)
		//IL_112e: Expected Obj, but got Unknown
		//IL_1137: Unknown result type (might be due to invalid IL or missing references)
		//IL_113c: Expected Obj, but got Unknown
		//IL_1145: Unknown result type (might be due to invalid IL or missing references)
		//IL_114a: Expected Obj, but got Unknown
		//IL_1153: Unknown result type (might be due to invalid IL or missing references)
		//IL_1158: Expected I4, but got Unknown
		//IL_116f: Expected F4, but got I4
		//IL_1178: Expected F4, but got I4
		//IL_1181: Expected F4, but got I4
		//IL_118a: Expected F4, but got I4
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Expected Obj, but got Unknown
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Expected Obj, but got Unknown
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected Obj, but got Unknown
		//IL_10e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e6: Expected Obj, but got Unknown
		//IL_0697: Expected Obj, but got I4
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e51: Expected Obj, but got Unknown
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Expected Obj, but got Unknown
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6e: Expected Obj, but got Unknown
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Expected Obj, but got Unknown
		//IL_07cf: Expected Obj, but got VT
		//IL_07d7: Expected Obj, but got Ref
		//IL_07e4: Expected Obj, but got VT
		//IL_085c: Expected I4, but got VT
		//IL_08a0: Expected Obj, but got I
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Expected Obj, but got Unknown
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Expected Obj, but got Unknown
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Expected Obj, but got Unknown
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Expected VT, but got Unknown
		//IL_06dc: Expected VT, but got Obj
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Expected Obj, but got Unknown
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Expected Obj, but got Unknown
		//IL_06e9: Expected Obj, but got VT
		//IL_0706: Expected Obj, but got I
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Expected Obj, but got Unknown
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected Obj, but got Unknown
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Expected Obj, but got Unknown
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Expected Obj, but got Unknown
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Expected I4, but got Unknown
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb3: Expected Obj, but got Unknown
		//IL_0fea: Expected VT, but got Obj
		//IL_0ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffd: Expected Obj, but got Unknown
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Expected Obj, but got Unknown
		//IL_0be2: Expected Obj, but got VT
		//IL_0c01: Expected F4, but got I
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c67: Expected Obj, but got Unknown
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Expected Obj, but got Unknown
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Expected I4, but got Unknown
		//IL_0ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Expected Obj, but got Unknown
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae6: Expected Obj, but got Unknown
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af4: Expected Obj, but got Unknown
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Expected Obj, but got Unknown
		//IL_1027: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Expected Obj, but got Unknown
		//IL_0c94: Invalid comparison between F4 and I
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Expected Obj, but got Unknown
		//IL_0a05: Expected Obj, but got VT
		//IL_0a22: Expected Obj, but got I
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Expected Obj, but got Unknown
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Expected Obj, but got Unknown
		//IL_1052: Unknown result type (might be due to invalid IL or missing references)
		//IL_1057: Expected Obj, but got Unknown
		//IL_1060: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Expected Obj, but got Unknown
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf2: Expected Obj, but got Unknown
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d00: Expected Obj, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Expected Obj, but got Unknown
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d51: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		object obj4 = default;
		object obj3 = obj4 - 424;
		obj = sheet.ModelToWorld;
		object obj5 = obj3 + 128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj6 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		_ = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj5 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		object obj7 = obj4 - 424;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-EC]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-1BC]");
		object obj8 = num * 0;
		float num2 = 1f / (float)obj8;
		obj7 = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		object obj9 = obj7 + 128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj9 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		_ = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj10 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		object obj11 = obj4 - 424;
		object obj12 = obj11 + 128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-1B8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-E8]");
		object obj13 = num3 * 0;
		float num4 = 1f / (float)obj13;
		_ = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj12 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		object obj14 = (object)(&obj2);
		obj14 = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj15 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-1B8]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-EC]");
		object obj17 = num5 * 0;
		float num6 = 1f / (float)obj17;
		_ = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj16 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		float num7 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		float num8 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-1B4]");
		float num9 = 0f * 9.81f;
		float num10 = num9 / Stiffness;
		if (Iterations <= 0)
		{
			return;
		}
		object obj18 = 0;
		Span<float> span2 = default;
		Span<float> span = span2;
		PaperSheet paperSheet = sheet;
		PaperDrapeSolveJob paperDrapeSolveJob = (PaperDrapeSolveJob)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		float num16 = default;
		object obj46 = default;
		Span<float> span3 = default;
		float num37 = default;
		PaperSheet paperSheet2 = default;
		while (true)
		{
			object obj19 = 0;
			object obj20 = 0;
			object obj21 = 0;
			object obj22 = 0;
			object obj23 = 0;
			bool flag11;
			do
			{
				object obj24 = 0;
				object obj25 = 0;
				bool flag10;
				do
				{
					object obj26 = obj25 + 1;
					object obj27 = obj25 - 1;
					object obj28 = obj24 - 1;
					bool flag = (byte)(obj24 - 1) != 0;
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
					float num11 = 0f;
					float num12 = 0f;
					float num13 = 0f;
					float num14 = 0f;
					float num15 = num16;
					bool flag3 = flag;
					float num17 = num7;
					float num18 = num8;
					if (!flag2)
					{
						bool flag4;
						do
						{
							object obj29 = (flag ? 1 : 0) - 1;
							if ((nint)obj29 <= 4)
							{
								object obj30 = obj21 * 7;
								span2 = (Span<float>)(flag + obj22);
								paperDrapeSolveJob = (PaperDrapeSolveJob)(obj30 + obj27);
								object obj31 = sink;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v622 @ rax_v46+v504 @ r8_v18 (System.Span`1<System.Single>)*4]");
								nint num19 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v622 @ rax_v46+v504 @ r8_v18 (System.Span`1<System.Single>)*4]");
								object obj32 = num19 + 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v622 @ rax_v46+FFFFFFFC+v504 @ r8_v18 (System.Span`1<System.Single>)*4]");
								object obj33 = 0 - obj32;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v622 @ rax_v46+4+v504 @ r8_v18 (System.Span`1<System.Single>)*4]");
								object obj34 = obj33 + 0;
								num16 = (float)obj34 * num2;
								float num20 = (((flag ? 1 : 0) != (nint)obj24) ? 1f : (-2f));
								float num21 = num20 * num2;
								num7 = num21 * num21;
								num8 = num21 * num16;
								num12 += num7;
								num11 += num8;
							}
							obj27++;
							flag = (byte)((flag ? 1u : 0u) + 1u) != 0;
							flag4 = (flag ? 1 : 0) <= (nint)obj26;
							num13 = num11;
							num14 = num12;
							num15 = num16;
							flag3 = flag;
							num17 = num7;
							num18 = num8;
						}
						while (flag4);
					}
					object obj35 = obj21 - 1;
					object obj36 = obj22 + obj24;
					object obj37 = obj23 - 1;
					object obj38 = obj21 + 1;
					object obj39 = obj36 << 2;
					do
					{
						object obj40 = obj35 - 1;
						if ((nint)obj40 <= 7)
						{
							object obj41 = sink;
							object obj42 = (object)(&obj2);
							obj42 = paperSheet.ModelToWorld;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+30]");
							_ = 0;
							_ = paperSheet.WorldToModel;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+60]");
							_ = 0;
							flag3 = (byte)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, -128)) != 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+70]");
							_ = 0;
							((bool*)(flag3 ? 1 : 0))->m_value = (byte)(int)paperSheet.SinkDirection != 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v859 @ rax_v40+FFFFFFE4+v633 @ r8_v9]");
							nint num22 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v859 @ rax_v40+FFFFFFE4+v633 @ r8_v9]");
							object obj43 = num22 + 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ r12_v6 (GameScripts.PaperDrape.PaperSheet)+C0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v859 @ rax_v40+FFFFFFC8+v633 @ r8_v9]");
							object obj44 = 0 - obj43;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v633 @ r8_v9+v859 @ rax_v40]");
							object obj45 = obj44 + 0;
							float num23 = (float)obj45 * num4;
							num15 = num23 + (float)obj46;
							float num24 = ((obj37 != obj23) ? 1f : (-2f));
							float num25 = num24 * num4;
							num17 = num25 * num25;
							num18 = num25 * num15;
							num14 += num17;
							num13 += num18;
						}
						obj35++;
						obj37++;
						obj39 += 28;
					}
					while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj35) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj38));
					object obj47 = obj21 - 1;
					object obj48 = obj21 - 1;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj48) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23))
					{
						object obj49 = obj48 * 7;
						object obj50 = obj47 * 7;
						bool flag5 = (byte)(obj24 - 1) != 0;
						do
						{
							object obj51 = obj25 - 1;
							bool flag6 = flag5;
							do
							{
								if ((nint)obj47 <= 8 && (flag6 ? 1 : 0) <= 5)
								{
									object obj52 = obj50 + obj51;
									obj37 = flag6 + obj49;
									object obj53 = obj52 + 8;
									object obj54 = obj51 - obj25;
									bool flag7 = obj54 == null;
									object obj55 = sink;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1239 @ rax_v35+v1227 @ rax_v34*4]");
									nint num26 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1239 @ rax_v35+1C+v925 @ r10_v15*4]");
									object obj56 = num26 - 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1239 @ rax_v35+4+v925 @ r10_v15*4]");
									object obj57 = obj56 - 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1239 @ rax_v35+v925 @ r10_v15*4]");
									object obj58 = obj57 + 0;
									object obj59 = obj47 - obj21;
									bool flag8 = obj59 == null;
									float num27 = (float)obj58 * num6;
									bool flag9 = flag7 == flag8;
									num15 = num6;
									if (!flag9)
									{
										num15 = num6 ^ -0f;
									}
									float num28 = num15 + num15;
									num18 = num28 * num27;
									float num29 = num15 + num15;
									num13 += num18;
									num17 = num29 * num15;
									num14 += num17;
									flag3 = flag7;
									flag5 = flag8;
								}
								obj51++;
								flag6 = (byte)((flag6 ? 1u : 0u) + 1u) != 0;
							}
							while ((flag6 ? 1 : 0) <= (nint)obj24);
							obj47++;
							flag5 = (byte)(obj24 - 1) != 0;
							obj50 += 7;
							obj48++;
							obj49 += 7;
						}
						while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj48) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20));
						obj22 = obj19;
						obj23 = obj20;
						span = span3;
					}
					num16 = ((obj24 == null || (nint)obj24 == 6) ? 0.5f : 1f);
					float num30 = ((obj21 == null || (nint)obj21 == 9) ? 0.5f : 1f);
					paperDrapeSolveJob = (PaperDrapeSolveJob)(obj24 + obj22);
					object obj60 = 1E-06f & -2147483649L;
					if ((nint)obj60 <= 2139095040 && !(num14 > 1E-06f))
					{
						num14 = 1E-06f;
					}
					span2 = sink;
					object obj61 = span;
					float num31 = num30 * num16;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1201 @ rax_v19+v530 @ rdx_v19 (GameScripts.PaperDrape.PaperDrapeSolveJob)*4]");
					num7 = 0f;
					float num32 = num31 * num10;
					float num33 = num13 - num32;
					float num34 = num33 / num14;
					float num35 = num34 * 1.5f;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ r8_v18 (System.Span`1<System.Single>)+v530 @ rdx_v19 (GameScripts.PaperDrape.PaperDrapeSolveJob)*4]");
					num8 = 0f - num35;
					object obj62 = num8 & -2147483649L;
					if ((nint)obj62 <= 2139095040)
					{
						float num36 = num8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1201 @ rax_v19+v530 @ rdx_v19 (GameScripts.PaperDrape.PaperDrapeSolveJob)*4]");
						if (!(num36 > 0f))
						{
							goto IL_101a;
						}
					}
					num8 = num7;
					goto IL_101a;
					IL_101a:
					object obj63 = num8 & -2147483649L;
					if ((nint)obj63 > 2139095040 || num37 > num8)
					{
						num8 = num37;
					}
					obj25++;
					obj24++;
					flag10 = (nint)obj24 < 7;
					paperSheet = paperSheet2;
				}
				while (flag10);
				obj23++;
				obj22 += 7;
				obj21++;
				flag11 = (nint)obj21 < 10;
				obj19 = obj22;
				obj20 = obj23;
				paperSheet = paperSheet2;
			}
			while (flag11);
			object obj64 = obj18 + 1;
			if ((nint)obj64 < Iterations)
			{
				obj18 = obj64;
				paperSheet = paperSheet2;
				continue;
			}
			break;
		}
	}

	private void LimitSink(Span<float> sink)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got VT
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_006a: Expected Obj, but got VT
		object obj = 0;
		do
		{
			object obj2 = sink;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rbx_v2+v80 @ rax_v3]");
			if ((nint)0 > (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v3+v65 @ rbx_v2]");
				float num = 0f / MaxSink;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805BB700");
				object obj3 = sink;
				float num2 = num * MaxSink;
			}
			obj += 4;
		}
		while ((nint)obj < 280);
	}

	private void WriteNodes(Span<float> sink, int start)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_040d: Expected Obj, but got I4
		//IL_041a: Expected Obj, but got I8
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0340: Expected Obj, but got VT
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected Obj, but got Unknown
		//IL_00b7: Expected Obj, but got I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected Obj, but got Unknown
		//IL_0384: Expected Obj, but got VT
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected Obj, but got Unknown
		//IL_0138: Expected Obj, but got I4
		//IL_011d: Expected Obj, but got I4
		//IL_0145: Expected Obj, but got VT
		//IL_01fe: Expected Obj, but got I
		//IL_0206: Expected Obj, but got VT
		//IL_0223: Expected Obj, but got I
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected Obj, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected Obj, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected Obj, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		//IL_02e2: Expected Obj, but got I4
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected Obj, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Expected Obj, but got Unknown
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected Obj, but got Unknown
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected Obj, but got Unknown
		object obj = start * 4;
		object obj2 = 4;
		object obj3 = 7;
		object obj4 = -1;
		object obj5 = 0;
		object obj6 = 0;
		object obj7 = 0;
		while (true)
		{
			object obj8 = obj;
			object obj9 = obj5;
			object obj10 = 0;
			object obj11 = 4294967295L;
			while ((nint)obj11 > 0)
			{
				object obj12 = obj3 - 7;
				object obj13 = obj3 - 8;
				object obj14 = obj13 + obj10;
				if ((nint)obj11 <= 0)
				{
					obj14 = obj12;
				}
				object obj15 = sink;
				object obj16 = obj11 + 2;
				object obj17 = (((nint)obj16 >= 6) ? ((object)24) : (obj2 + obj9));
				object obj18 = obj17 + sink;
				object obj19 = obj7 - 1;
				if ((nint)obj19 <= 0)
				{
				}
				bool flag = (nint)obj19 > 0;
				object obj20 = obj4;
				if (!flag)
				{
					obj20 = 0;
				}
				object obj21 = obj20 * 7;
				object obj22 = sink;
				object obj23 = obj21 + obj10;
				object obj24 = obj7 + 1;
				object obj25 = (((nint)obj24 >= 9) ? ((object)63) : obj3);
				object obj26 = sink;
				object obj27 = obj25 + obj10;
				float num = ((obj10 == null || (nint)obj10 == 6) ? 1f : 2f);
				float num2 = ((obj7 == null || (nint)obj7 == 9) ? 1f : 2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v352 @ rcx_v9+v114 @ r13_v2]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ rax_v12+v284 @ rcx_v7*4]");
				object obj28 = num3 - 0;
				object obj29 = sink;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v408 @ rax_v23+v276 @ rcx_v20*4]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v389 @ rax_v20+v390 @ rcx_v16*4]");
				object obj30 = num4 - 0;
				obj11++;
				obj10++;
				NativeArray<float> batchNodes = BatchNodes;
				obj9 += 4;
				float num5 = (float)obj28 / num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r14_v3+v496 @ rax_v26]");
				_ = 0;
				float num6 = (float)obj30 / num2;
				obj8 += 12;
				if ((nint)obj10 >= 7)
				{
					obj7++;
					obj += 84;
					obj5 = 0 + 28;
					obj2 -= 28;
					obj3 += 7;
					obj6 += 28;
					obj4++;
					if ((nint)obj7 < 10)
					{
						break;
					}
					return;
				}
			}
		}
	}
}
