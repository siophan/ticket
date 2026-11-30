using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape;

public struct PaperDrapeOverlapsJob : IJobParallelFor
{
	private const int EdgeSamples = 24;

	private const float AboveTolerance = 0.001f;

	public NativeArray<ColliderHit> Overlaps;

	public int MaxOverlaps;

	public NativeArray<PaperSheet> Sheets;

	public NativeArray<int> SettledSheets;

	public NativeArray<int> SheetBatchIndices;

	public NativeHashMap<ulong, int> ColliderSheets;

	public NativeArray<float> SlotNodes;

	public NativeArray<float> BatchNodes;

	public float Reach;

	public float Clearance;

	public NativeArray<float> NodeCaps;

	public unsafe void Execute(int settledIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_002e: Expected Obj, but got I
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0053: Expected Obj, but got I
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected VT, but got Unknown
		//IL_007d: Expected Obj, but got VT
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected VT, but got Unknown
		//IL_00f5: Expected F4, but got VT
		//IL_00f0: Expected native int or pointer, but got VT
		//IL_0136: Expected Obj, but got VT
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_01a9: Expected Obj, but got VT
		//IL_01f3: Expected Obj, but got I
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected Obj, but got Unknown
		//IL_0264: Expected Obj, but got I
		//IL_027d: Expected Obj, but got I
		//IL_02f0: Expected VT, but got Ref
		//IL_02f9: Expected Obj, but got I4
		//IL_10de: Expected Obj, but got I
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Expected Obj, but got Unknown
		//IL_030b: Expected VT, but got Ref
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected VT, but got Unknown
		//IL_033b: Expected VT, but got I4
		//IL_0359: Expected VT, but got I
		//IL_0378: Expected VT, but got I4
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected Obj, but got Unknown
		//IL_03b4: Expected Obj, but got I
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Expected Obj, but got Unknown
		//IL_0434: Expected Obj, but got I
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected Obj, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Expected Obj, but got Unknown
		//IL_0523: Expected Obj, but got I
		//IL_0829: Expected Obj, but got I4
		//IL_0a96: Expected Obj, but got I4
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Expected Obj, but got Unknown
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Expected VT, but got Unknown
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Expected VT, but got Unknown
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Expected VT, but got Unknown
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Expected Obj, but got Unknown
		//IL_08ec: Expected Obj, but got I
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Expected Obj, but got Unknown
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Expected Obj, but got Unknown
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Expected Obj, but got Unknown
		//IL_09cd: Expected Obj, but got I
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Expected Obj, but got Unknown
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Expected Obj, but got Unknown
		//IL_05b1: Expected Obj, but got I4
		//IL_0aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa9: Expected Obj, but got Unknown
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Expected VT, but got Unknown
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Expected VT, but got Unknown
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Expected VT, but got Unknown
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3c: Expected Obj, but got Unknown
		//IL_0b59: Expected Obj, but got I
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Expected Obj, but got Unknown
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Expected Obj, but got Unknown
		//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1d: Expected Obj, but got Unknown
		//IL_0c5e: Expected Obj, but got I
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Expected Obj, but got Unknown
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce5: Expected VT, but got Unknown
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d00: Expected VT, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Expected VT, but got Unknown
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Expected Obj, but got Unknown
		//IL_0d97: Expected Obj, but got I
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Expected Obj, but got Unknown
		//IL_0de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dec: Expected Obj, but got Unknown
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Expected Obj, but got Unknown
		//IL_0e6d: Expected Obj, but got I
		//IL_0ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Expected Obj, but got Unknown
		//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee5: Expected VT, but got Unknown
		//IL_0efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f00: Expected VT, but got Unknown
		//IL_0f09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0e: Expected VT, but got Unknown
		//IL_0f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Expected Obj, but got Unknown
		//IL_0f8c: Expected Obj, but got I
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Expected Obj, but got Unknown
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdc: Expected Obj, but got Unknown
		//IL_103b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1040: Expected Obj, but got Unknown
		//IL_105d: Expected Obj, but got I
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Expected Obj, but got Unknown
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Expected VT, but got Unknown
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Expected VT, but got Unknown
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Expected VT, but got Unknown
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Expected Obj, but got Unknown
		//IL_067a: Expected Obj, but got I
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Expected Obj, but got Unknown
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Expected Obj, but got Unknown
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Expected Obj, but got Unknown
		//IL_074b: Expected Obj, but got I
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Expected Obj, but got Unknown
		//IL_07e4: Expected Obj, but got I
		//IL_07ec: Expected VT, but got Ref
		object obj2 = default;
		object obj = obj2 - 2296;
		NativeArray<int> settledSheets = SettledSheets;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rax_v1 (Unity.Collections.NativeArray`1<System.Int32>)+v281 @ rdx_v2 (System.Int32)*4]");
		object obj3 = 0;
		object obj4 = obj + 208;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rax_v1 (Unity.Collections.NativeArray`1<System.Int32>)+v281 @ rdx_v2 (System.Int32)*4]");
		object obj5 = (nint)0 * (nint)208;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rax_v1 (Unity.Collections.NativeArray`1<System.Int32>)+v281 @ rdx_v2 (System.Int32)*4]");
		_ = 0;
		PaperSheet paperSheet = (PaperSheet)(obj5 + Sheets);
		obj4 = paperSheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = paperSheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		float3 float5 = (float3)(obj4 - -128);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		((float3*)(nint)float5)->x = (float)paperSheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		obj = paperSheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = paperSheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj6 = obj - -128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj6 = paperSheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r9_v5 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+10]");
		object obj7 = (nint)0 * (nint)0;
		object obj8 = obj * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
		float num = 0f * 0.0006f;
		object obj9 = obj7 + obj8;
		float num2 = (float)obj9 + num;
		float num3 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+30]");
		float num4 = num3 + 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+18]");
		object obj10 = (nint)0 * (nint)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+8]");
		object obj11 = (nint)0 * (nint)0;
		object obj12 = obj10 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+28]");
		float num5 = 0f * 0.0006f;
		float num6 = (float)obj12 + num5;
		float num7 = num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+38]");
		float num8 = num7 + 0f;
		if (MaxOverlaps <= 0)
		{
			return;
		}
		PaperDrapeOverlapsJob paperDrapeOverlapsJob = (PaperDrapeOverlapsJob)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		object obj13 = 0;
		object obj16 = default;
		NativeArray<float> nodes = default;
		int nodesStart = default;
		float2 underPoint = default;
		int capsStart = default;
		do
		{
			NativeArray<ColliderHit> overlaps = Overlaps;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+908]");
			object obj14 = (nint)0 * (nint)MaxOverlaps;
			object obj15 = obj14 + obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ rdx_v3 (Unity.Collections.NativeArray`1<UnityEngine.ColliderHit>)+v306 @ rax_v9*8]");
			if ((nint)0 != 0)
			{
				paperDrapeOverlapsJob = (PaperDrapeOverlapsJob)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
				float5 = (float3)(obj + 2304);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E1BD30");
				bool flag = obj16 == null;
				paperSheet = (PaperSheet)0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+900]");
					float5 = (float3)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+900]");
					bool flag2 = 0 == (nint)obj3;
					paperSheet = (PaperSheet)0;
					if (!flag2)
					{
						NativeArray<int> sheetBatchIndices = SheetBatchIndices;
						object obj17 = obj + 128;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+900]");
						object obj18 = (nint)0 * (nint)208;
						object obj19 = obj18 + Sheets;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+10]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+20]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+30]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+40]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+50]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+60]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+70]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+80]");
						obj17 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+90]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+A0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+B0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+C0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ rax_v13 (Unity.Collections.NativeArray`1<System.Int32>)+v244 @ r8_v6 (Unity.Mathematics.float3)*4]");
						if ((nint)0 < (nint)0)
						{
							object obj20 = obj + 416;
							obj20 = obj19;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+60]");
							_ = 0;
							object obj21 = obj20 + 128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+80]");
							obj21 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdx_v8+C0]");
							_ = 0;
						}
						object obj22 = 0;
						do
						{
							float num9 = (float)obj22 * 0.015195555f;
							float num10 = num9 - 0.06838f;
							object obj23 = 0;
							do
							{
								object obj24 = obj + 416;
								PaperSheet under = (PaperSheet)(obj + 416);
								obj24 = obj;
								float3 backCenter = (float3)(obj - 80);
								PaperSheet sheet = (PaperSheet)(obj + 624);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+10]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+30]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+40]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+50]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+60]");
								_ = 0;
								object obj25 = obj24 - -128;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+70]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+80]");
								obj25 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+90]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+A0]");
								_ = 0;
								object obj26 = obj + 208;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+B0]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+C0]");
								_ = 0;
								object obj27 = obj + 624;
								obj27 = obj26;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+10]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+20]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+30]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+40]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+50]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+60]");
								_ = 0;
								object obj28 = obj27 - -128;
								float num11 = (float)obj23 * 0.01453f;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+70]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+80]");
								obj28 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+90]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+A0]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+B0]");
								_ = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v18+C0]");
								_ = 0;
								float num12 = num11 - 0.04359f;
								Hold(sheet, backCenter, under, nodes, nodesStart, underPoint, capsStart);
								obj23++;
							}
							while ((nint)obj23 < 7);
							obj22++;
						}
						while ((nint)obj22 < 10);
						_ = 3180110555L;
						_ = 1032626907;
						_ = 3174286848L;
						_ = 1026803200;
						object obj29 = 0;
						do
						{
							object obj30 = obj + 624;
							PaperSheet under2 = (PaperSheet)(obj + 624);
							obj30 = obj;
							float3 backCenter2 = (float3)(obj - 64);
							PaperSheet sheet2 = (PaperSheet)(obj + 416);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+60]");
							_ = 0;
							object obj31 = obj30 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+80]");
							obj31 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+A0]");
							_ = 0;
							object obj32 = obj + 208;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+C0]");
							_ = 0;
							object obj33 = obj + 416;
							obj33 = obj32;
							float num13 = (float)obj29 / 24f;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+60]");
							_ = 0;
							object obj34 = obj33 - -128;
							float num14 = num13 + num13;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+70]");
							_ = 0;
							float num15 = num14 - 1f;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+80]");
							obj34 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v23+C0]");
							_ = 0;
							float num16 = num15 * 0.04389f;
							Hold(sheet2, backCenter2, under2, nodes, nodesStart, underPoint, capsStart);
							object obj35 = obj + 832;
							PaperSheet under3 = (PaperSheet)(obj + 832);
							obj35 = obj;
							float3 backCenter3 = (float3)(obj - 48);
							PaperSheet sheet3 = (PaperSheet)(obj + 1040);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+60]");
							_ = 0;
							object obj36 = obj35 - -128;
							float num17 = num15 * 0.04389f;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+80]");
							obj36 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+A0]");
							_ = 0;
							object obj37 = obj + 208;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+C0]");
							_ = 0;
							object obj38 = obj + 1040;
							obj38 = obj37;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+60]");
							_ = 0;
							object obj39 = obj38 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+80]");
							obj39 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rax_v27+C0]");
							_ = 0;
							Hold(sheet3, backCenter3, under3, nodes, nodesStart, underPoint, capsStart);
							object obj40 = obj + 1248;
							PaperSheet under4 = (PaperSheet)(obj + 1248);
							obj40 = obj;
							float3 backCenter4 = (float3)(obj - 32);
							PaperSheet sheet4 = (PaperSheet)(obj + 1456);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+60]");
							_ = 0;
							object obj41 = obj40 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+80]");
							obj41 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+A0]");
							_ = 0;
							object obj42 = obj + 208;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+C0]");
							_ = 0;
							object obj43 = obj + 1456;
							obj43 = obj42;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+60]");
							_ = 0;
							object obj44 = obj43 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+80]");
							obj44 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rax_v31+C0]");
							_ = 0;
							Hold(sheet4, backCenter4, under4, nodes, nodesStart, underPoint, capsStart);
							object obj45 = obj + 1664;
							paperSheet = (PaperSheet)(obj + 1664);
							obj45 = obj;
							float5 = (float3)(obj - 16);
							PaperSheet sheet5 = (PaperSheet)(obj + 1872);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+60]");
							_ = 0;
							object obj46 = obj45 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+80]");
							obj46 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+A0]");
							_ = 0;
							object obj47 = obj + 208;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+C0]");
							_ = 0;
							object obj48 = obj + 1872;
							obj48 = obj47;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+60]");
							_ = 0;
							object obj49 = obj48 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+80]");
							obj49 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v35+C0]");
							_ = 0;
							Hold(sheet5, float5, paperSheet, nodes, nodesStart, underPoint, capsStart);
							obj29++;
						}
						while ((nint)obj29 <= 24);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1+918]");
						obj3 = 0;
						paperDrapeOverlapsJob = (PaperDrapeOverlapsJob)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					}
				}
			}
			obj13++;
		}
		while ((nint)obj13 < MaxOverlaps);
	}

	private unsafe void Hold(PaperSheet sheet, float3 backCenter, PaperSheet under, NativeArray<float> nodes, int nodesStart, float2 underPoint, int capsStart)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002a: Expected Obj, but got Ref
		//IL_0037: Expected Obj, but got VT
		//IL_00a4: Expected Obj, but got Ref
		//IL_00be: Expected Obj, but got VT
		//IL_00ff: Expected Obj, but got VT
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_0172: Expected Obj, but got VT
		//IL_01c7: Expected VT, but got I
		//IL_01c7: Expected VT, but got Ref
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_020a: Expected Obj, but got Ref
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected Obj, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected Obj, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected Obj, but got Unknown
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected Obj, but got Unknown
		//IL_0381: Expected Obj, but got VT
		//IL_03da: Expected Obj, but got Ref
		//IL_03f4: Expected Obj, but got VT
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Expected Obj, but got Unknown
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Expected Obj, but got Unknown
		//IL_0539: Invalid comparison between Obj and F4
		//IL_0558: Invalid comparison between F4 and I4
		//IL_0587: Expected Obj, but got I4
		//IL_0590: Invalid comparison between Obj and F4
		//IL_05af: Invalid comparison between F4 and I4
		//IL_0615: Expected Obj, but got I
		//IL_0656: Expected Obj, but got VT
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Expected Obj, but got Unknown
		//IL_06dd: Expected Obj, but got VT
		//IL_0964: Expected Obj, but got I
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Expected Obj, but got Unknown
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Expected Obj, but got Unknown
		//IL_0997: Expected F4, but got I
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Expected Obj, but got Unknown
		//IL_0847: Invalid comparison between F4 and I4
		//IL_0859: Expected F4, but got I4
		//IL_09e1: Expected Obj, but got I
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Expected Obj, but got Unknown
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Expected Obj, but got Unknown
		//IL_0a14: Expected F4, but got I
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Expected Obj, but got Unknown
		//IL_0a5e: Expected Obj, but got I
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Expected Obj, but got Unknown
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Expected Obj, but got Unknown
		//IL_0a91: Expected F4, but got I
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Expected Obj, but got Unknown
		//IL_0884: Invalid comparison between F4 and I
		//IL_0adb: Expected Obj, but got I
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Expected Obj, but got Unknown
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Expected Obj, but got Unknown
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b10: Expected Obj, but got Unknown
		//IL_08b5: Invalid comparison between F4 and I
		//IL_093e: Expected F4, but got I
		//IL_08e6: Invalid comparison between F4 and I
		//IL_0917: Invalid comparison between F4 and I
		object obj2 = default;
		object obj = obj2 - 280;
		object obj4 = default;
		object obj3 = (object)(&obj4);
		obj3 = under.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = under.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj4, -128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj5 = under.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		obj = under.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = under.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj6 = obj - -128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj6 = under.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [under @ r9 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+148]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj7 = default;
		float num2 = PaperDrapeMath.SampleSink((NativeArray<float>)(&obj7), (int)num, (float2)0);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+154]");
		object obj9 = default;
		object obj8 = obj9 * 0;
		object obj10 = obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj11 = obj10 * 0;
		object obj12 = obj8 + obj11;
		object obj13 = (object)(&obj4);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+80]");
		float num3 = 0f * num2;
		object obj14 = default;
		float num4 = (float)obj14 * -0.00332f;
		object obj15 = default;
		float num5 = (float)obj15 * -0.00332f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+154]");
		object obj17 = default;
		object obj16 = obj17 * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+154]");
		object obj19 = default;
		object obj18 = obj19 * 0;
		float num6 = (float)obj12 + num5;
		object obj20 = default;
		float num7 = num6 + (float)obj20;
		float num8 = num7 + num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj22 = default;
		object obj21 = obj22 * 0;
		object obj23 = obj16 + obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+84]");
		float num9 = 0f * num2;
		float num10 = (float)obj23 + num4;
		object obj24 = default;
		float num11 = (float)obj24 * -0.00332f;
		object obj25 = default;
		float num12 = num10 + (float)obj25;
		float num13 = num12 + num9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj27 = default;
		object obj26 = obj27 * 0;
		object obj28 = obj18 + obj26;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+88]");
		float num14 = 0f * num2;
		float num15 = (float)obj28 + num11;
		object obj29 = default;
		float num16 = num15 + (float)obj29;
		float num17 = num16 + num14;
		obj13 = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj4, -128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj30 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-80]");
		float num18 = 0f * num13;
		object obj31 = default;
		float num19 = (float)obj31 * num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-70]");
		float num20 = 0f * num17;
		float num21 = num18 + num19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-7C]");
		float num22 = 0f * num13;
		object obj32 = default;
		float num23 = (float)obj32 * num8;
		float num24 = num21 + num20;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-6C]");
		float num25 = 0f * num17;
		float num26 = num22 + num23;
		float num27 = num24;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-60]");
		float num28 = num27 + 0f;
		float num29 = num26 + num25;
		float num30 = num29;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-5C]");
		float num31 = num30 + 0f;
		object obj33 = num28 & -2147483649L;
		object obj34 = num31 & -2147483649L;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.04389f);
		float num32 = (float)obj33 - 0.04389f;
		bool flag2 = num32 == 0f;
		_ = 0;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		object obj35 = flag4 & flag3;
		bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.06867f);
		float num33 = (float)obj34 - 0.06867f;
		bool flag6 = num33 == 0f;
		bool flag7 = !flag5;
		_ = !flag6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+149]");
		_ = (nuint)0u & (nuint)(flag7 ? 1 : 0);
		if (obj35 != null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+148]");
		object obj36 = (nint)0 >> 8;
		if (obj36 != null)
		{
			return;
		}
		float num34 = num17 - backCenter.z;
		obj = sheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = sheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		object obj37 = obj - -128;
		float num35 = num8 - backCenter.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj37 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		float num36 = num35;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+80]");
		float num37 = num36 * 0f;
		float num38 = num34;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+88]");
		float num39 = num38 * 0f;
		float2 float5 = default;
		float num40 = num13 - (float)float5;
		float num41 = num40;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+84]");
		float num42 = num41 * 0f;
		float num43 = num42 + num37;
		float num44 = num43 + num39;
		if (-0.001f > num44 || num44 > Reach)
		{
			return;
		}
		float2 valueToClamp = math.floor(float5);
		float2 float6 = math.clamp(valueToClamp, float5, float5);
		float num45 = num44 - Clearance;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,dword ptr [rbp+144h]\"");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r9d,dword ptr [rbp+140h]\"");
		_ = 0;
		float num46;
		if (0 <= 2139095040)
		{
			bool flag8 = !(num45 > 0f);
			num46 = 0f;
			if (flag8)
			{
				goto IL_0944;
			}
		}
		num46 = num45;
		goto IL_0944;
		IL_0944:
		NativeArray<float> nodeCaps = NodeCaps;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj38 = (nint)0 >> 32;
		object obj39 = obj38 * 7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+158]");
		object obj40 = obj39 + 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+v438 @ rdx_v7*4]");
		float num47 = 0f;
		object obj41 = num46 & -2147483649L;
		if ((nint)obj41 <= 2139095040)
		{
			float num48 = num46;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+v438 @ rdx_v7*4]");
			if (!(num48 > 0f))
			{
				num47 = num46;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj42 = (nint)0 >> 32;
		object obj43 = obj42 * 7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+158]");
		object obj44 = obj43 + 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+4+v491 @ rdx_v11*4]");
		float num49 = 0f;
		object obj45 = num46 & -2147483649L;
		if ((nint)obj45 <= 2139095040)
		{
			float num50 = num46;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+4+v491 @ rdx_v11*4]");
			if (!(num50 > 0f))
			{
				num49 = num46;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj46 = (nint)0 >> 32;
		object obj47 = obj46 * 7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+158]");
		object obj48 = obj47 + 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+1C+v544 @ rdx_v15*4]");
		float num51 = 0f;
		object obj49 = num46 & -2147483649L;
		if ((nint)obj49 <= 2139095040)
		{
			float num52 = num46;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+1C+v544 @ rdx_v15*4]");
			if (!(num52 > 0f))
			{
				num51 = num46;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+150]");
		object obj50 = (nint)0 >> 32;
		object obj51 = num46 & -2147483649L;
		object obj52 = obj50 * 7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+158]");
		object obj53 = obj52 + 0;
		if ((nint)obj51 <= 2139095040)
		{
			float num53 = num46;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+20+v292 @ rdx_v19*4]");
			if (!(num53 > 0f))
			{
				return;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r11_v3 (Unity.Collections.NativeArray`1<System.Single>)+20+v292 @ rdx_v19*4]");
		num46 = 0f;
	}
}
