using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape;

public struct PaperDrapeSupportsJob : IJobParallelFor
{
	public NativeArray<RaycastHit> Hits;

	public int MaxHits;

	public NativeArray<PaperSheet> Sheets;

	public NativeArray<int> BatchSheets;

	public NativeHashMap<ulong, int> ColliderSheets;

	public float Reach;

	public float TouchDistance;

	public NativeArray<float> ColliderGaps;

	public NativeArray<float> PaperDistances;

	public NativeArray<int> PaperSheets;

	public NativeArray<float2> PaperPoints;

	public NativeArray<int> TouchedSheets;

	public unsafe void Execute(int batchIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0063: Expected Obj, but got I4
		//IL_0071: Expected Obj, but got Ref
		//IL_0087: Expected Obj, but got I
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		//IL_010b: Expected Obj, but got I
		//IL_0128: Expected F4, but got I
		//IL_015d: Expected Obj, but got I4
		//IL_016b: Expected Obj, but got I4
		//IL_0184: Expected F4, but got I4
		//IL_018d: Expected F4, but got I4
		//IL_0ff9: Expected I, but got Obj
		//IL_1036: Expected Obj, but got I
		//IL_103e: Expected F4, but got Obj
		//IL_104e: Expected F4, but got I
		//IL_1085: Expected Obj, but got I4
		//IL_1092: Expected I4, but got I8
		//IL_10bc: Expected F4, but got I
		//IL_10c4: Expected F4, but got Obj
		//IL_10f9: Expected I4, but got I8
		//IL_1140: Expected I4, but got I8
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Expected Obj, but got Unknown
		//IL_0c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Expected Obj, but got Unknown
		//IL_0c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c72: Expected Obj, but got Unknown
		//IL_0c8d: Expected Obj, but got I4
		//IL_04c2: Expected I4, but got I8
		//IL_01cb: Expected Obj, but got I4
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_0247: Expected I4, but got I8
		//IL_04f8: Expected I4, but got I8
		//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcf: Expected Obj, but got Unknown
		//IL_0dd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddc: Expected Obj, but got Unknown
		//IL_0de5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dea: Expected Obj, but got Unknown
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e12: Expected Obj, but got Unknown
		//IL_118b: Expected F4, but got I
		//IL_025c: Expected F4, but got I
		//IL_026c: Invalid comparison between F4 and I
		//IL_0e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Expected Obj, but got Unknown
		//IL_0d5d: Expected F4, but got I
		//IL_02d7: Expected F4, but got I
		//IL_02e7: Invalid comparison between F4 and I
		//IL_050d: Expected F4, but got I
		//IL_051d: Invalid comparison between F4 and I
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da4: Expected Obj, but got Unknown
		//IL_0358: Expected F4, but got I
		//IL_0368: Invalid comparison between F4 and I
		//IL_0293: Invalid comparison between I and F4
		//IL_03d3: Expected F4, but got I
		//IL_03e3: Invalid comparison between F4 and I
		//IL_030e: Invalid comparison between I and F4
		//IL_0544: Invalid comparison between I and F4
		//IL_038f: Invalid comparison between I and F4
		//IL_02ba: Expected F4, but got I
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Expected Obj, but got Unknown
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Expected Obj, but got Unknown
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Expected I4, but got Unknown
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Expected Obj, but got Unknown
		//IL_0618: Expected F4, but got I
		//IL_0628: Expected Obj, but got I
		//IL_0633: Expected Obj, but got Ref
		//IL_040a: Invalid comparison between I and F4
		//IL_0343: Expected F4, but got I
		//IL_056b: Expected F4, but got I
		//IL_03b6: Expected F4, but got I
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Expected Obj, but got Unknown
		//IL_043f: Expected F4, but got I
		//IL_0f00: Expected Obj, but got I4
		//IL_06e9: Expected F4, but got I4
		//IL_0ba8: Expected Obj, but got I4
		//IL_06c9: Invalid comparison between I4 and F4
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Expected Obj, but got Unknown
		//IL_0759: Expected Obj, but got Ref
		//IL_0767: Expected Obj, but got I4
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Expected I4, but got Unknown
		//IL_0783: Expected Obj, but got I4
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Expected Obj, but got Unknown
		//IL_07fc: Expected Obj, but got I
		//IL_083d: Expected Obj, but got I4
		//IL_0899: Expected Obj, but got Ref
		//IL_08b6: Expected Obj, but got I
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Expected Obj, but got Unknown
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0968: Expected Obj, but got Unknown
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ec: Expected Obj, but got Unknown
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Expected F4, but got Unknown
		//IL_0a15: Invalid comparison between VT and Obj
		//IL_0ab0: Expected Obj, but got I
		//IL_0b52: Expected Obj, but got I4
		//IL_0b62: Expected VT, but got F4
		object obj2 = default;
		object obj = obj2 - 536;
		_ = 0;
		NativeArray<int> batchSheets = BatchSheets;
		int num = default;
		object obj3 = num * 70;
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v3 (Unity.Collections.NativeArray`1<System.Int32>)+v149 @ rdx_v2 (System.Int32)*4]");
		object obj6 = (nint)0 * (nint)208;
		int num2 = (int)(obj6 + Sheets);
		_ = ((int*)num2)->m_value;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+70]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+80]");
		obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+B0]");
		float num3 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r8_v6 (System.Int32)+C0]");
		_ = 0;
		object obj7 = num * 280;
		object obj8 = num * 560;
		object obj9 = obj8;
		object obj10 = obj7;
		float num4 = 70f;
		float num5 = 70f;
		float num16 = default;
		float2 float6 = default;
		float num21 = default;
		float num23 = default;
		float num25 = default;
		object obj14 = default;
		object obj16 = default;
		object obj18 = default;
		object obj20 = default;
		object obj22 = default;
		float num28 = default;
		object obj30 = default;
		float num42 = default;
		object obj45 = default;
		object obj46 = default;
		float num54 = default;
		object obj55 = default;
		object obj56 = default;
		object obj58 = default;
		object obj59;
		do
		{
			nint num6 = (nint)typeof(float2);
			float num7 = Reach;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+24]");
			float num8 = 0f + Reach;
			_ = 4294967295L;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rax_v9 (Il2CppClass<Unity.Mathematics.float2>)+98]");
			object obj11 = 0;
			float num9 = (float)obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rcx_v2+4]");
			float num10 = 0f;
			bool flag = MaxHits == 0;
			bool flag2 = MaxHits <= 0;
			int num11 = 0;
			object obj12 = 0;
			int num12 = -1;
			float num13 = -1f;
			int num14 = 0;
			float num15 = num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rcx_v2+4]");
			float num17 = 0f;
			float num18 = (float)obj11;
			float num19 = num8;
			float2 float5 = float6;
			float num20 = num21;
			float num22 = num23;
			float num24 = num25;
			int num26 = -1;
			float reach = Reach;
			object obj13 = obj14;
			object obj15 = obj16;
			object obj17 = obj18;
			object obj19 = obj20;
			object obj21 = obj22;
			float num27 = num28;
			int num29 = -1;
			float num30 = num3;
			float num31 = num5;
			if (!flag2)
			{
				while (true)
				{
					NativeArray<RaycastHit> hits;
					int num32;
					float num34;
					int num35;
					float num40;
					if (MaxHits >= 4)
					{
						hits = Hits;
						object obj23 = MaxHits - 3;
						object obj24 = obj3 * MaxHits;
						object obj25 = obj24 + 2;
						object obj26 = obj25 * 2;
						object obj27 = obj25 + obj26;
						object obj28 = obj27 << 4;
						object obj29 = obj28 + Hits;
						num32 = num14;
						int num33 = 2;
						num34 = 3.4028235E+38f;
						num35 = -1;
						do
						{
							if (obj30 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-44]");
								num28 = 0f;
								float num36 = num13;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-44]");
								if (num36 < 0f)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-44]");
									if (0f < num34)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-44]");
										num34 = 0f;
										num35 = num32;
									}
								}
							}
							if (obj30 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-14]");
								num28 = 0f;
								float num37 = num13;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-14]");
								if (num37 < 0f)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-14]");
									if (0f < num34)
									{
										num35 = num33 - 1;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47-14]");
										num34 = 0f;
									}
								}
							}
							if (obj30 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+1C]");
								num28 = 0f;
								float num38 = num13;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+1C]");
								if (num38 < 0f)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+1C]");
									if (0f < num34)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+1C]");
										num34 = 0f;
										num35 = num33;
									}
								}
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+50]");
							num3 = 0f;
							if (obj30 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+4C]");
								num28 = 0f;
								float num39 = num13;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+4C]");
								if (num39 < 0f)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+4C]");
									if (0f < num34)
									{
										num35 = num33 + 1;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ rax_v47+4C]");
										num34 = 0f;
									}
								}
							}
							num32 += 4;
							num33 += 4;
							obj29 += 192;
						}
						while (num32 < (nint)obj23);
						if (num32 >= MaxHits)
						{
							num16 = num3;
							num40 = num28;
							num = num32;
							num2 = num35;
							goto IL_0578;
						}
					}
					else
					{
						flag = MaxHits == 0;
						bool flag3 = MaxHits <= 0;
						num = num14;
						num2 = -1;
						if (flag3)
						{
							goto IL_0be2;
						}
						hits = Hits;
						num32 = num14;
						num34 = 3.4028235E+38f;
						num35 = -1;
					}
					object obj31 = obj3 * MaxHits;
					object obj32 = obj31 + num32;
					object obj33 = obj32 * 2;
					object obj34 = obj32 + obj33;
					object obj35 = obj34 << 4;
					object obj36 = obj35 + hits;
					bool flag4;
					do
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rcx_v10+20]");
						num3 = 0f;
						if (obj30 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rcx_v10+1C]");
							num28 = 0f;
							float num41 = num13;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rcx_v10+1C]");
							if (num41 < 0f)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rcx_v10+1C]");
								if (0f < num34)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rcx_v10+1C]");
									num34 = 0f;
									num35 = num32;
								}
							}
						}
						num = num32 + 1;
						obj36 += 48;
						flag4 = num < MaxHits;
						num16 = num3;
						num40 = num28;
						num2 = num35;
						num32 = num;
					}
					while (flag4);
					goto IL_0578;
					IL_0ee3:
					num11++;
					object obj37 = num11 - MaxHits;
					flag = obj37 == null;
					bool flag5 = num11 < MaxHits;
					num13 = num42;
					num28 = num40;
					num14 = 0;
					if (!flag5)
					{
						num28 = num40;
						break;
					}
					continue;
					IL_0578:
					bool flag6 = num2 < 0;
					flag = num2 == 0;
					num28 = num40;
					if (flag6)
					{
						goto IL_0be2;
					}
					object obj38 = obj3 * MaxHits;
					object obj39 = obj38 + num2;
					num2 = obj + 568;
					object obj40 = obj39 * 2;
					object obj41 = obj39 + obj40;
					NativeArray<RaycastHit> hits2 = Hits;
					object obj42 = obj41 + obj41;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v823 @ rax_v30 (Unity.Collections.NativeArray`1<UnityEngine.RaycastHit>)+20+v824 @ rcx_v15*8]");
					num3 = 0f;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v823 @ rax_v30 (Unity.Collections.NativeArray`1<UnityEngine.RaycastHit>)+v824 @ rcx_v15*8]");
					obj22 = 0;
					object obj43 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v823 @ rax_v30 (Unity.Collections.NativeArray`1<UnityEngine.RaycastHit>)+20+v824 @ rcx_v15*8]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E1BD30");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+238]");
					num = 0;
					if (num11 == 0)
					{
						float num43 = num42;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+24]");
						num7 = num43 - 0f;
						object obj44 = num7 & -2147483649L;
						if ((nint)obj44 > 2139095040 || 0f > num7)
						{
							num7 = 0f;
						}
						if (obj45 != null)
						{
							num3 = TouchDistance;
							if (TouchDistance > num7)
							{
								num12 = num;
							}
						}
					}
					bool flag7 = obj12 != null;
					obj14 = obj46;
					obj16 = obj46;
					obj18 = obj46;
					obj20 = obj46;
					if (!flag7)
					{
						if (obj45 != null)
						{
							object obj47 = obj + 112;
							object obj48 = (object)(&obj5);
							object obj49 = num * 208;
							num = (int)(obj49 + Sheets);
							obj47 = ((int*)num)->m_value;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+60]");
							_ = 0;
							object obj50 = obj47 - -128;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+80]");
							obj50 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+C0]");
							_ = 0;
							obj48 = ((int*)num)->m_value;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+10]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+20]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+30]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+50]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+60]");
							_ = 0;
							object obj51 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj5, -128));
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+70]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+80]");
							obj51 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+90]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+A0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+B0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2 (System.Int32)+C0]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-40]");
							float num44 = 0f * num42;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-50]");
							object obj52 = 0 * obj22;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-30]");
							float num45 = 0f * num42;
							float num46 = num44 + (float)obj52;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-3C]");
							float num47 = 0f * num42;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-4C]");
							object obj53 = 0 * obj22;
							float num48 = num46 + num45;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-2C]");
							float num49 = 0f * num42;
							float num50 = num47 + (float)obj53;
							float num51 = num48;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-20]");
							num23 = num51 + 0f;
							float num52 = num50 + num49;
							float num53 = num52;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1-1C]");
							num21 = num53 + 0f;
							object obj54 = num23 & -2147483649L;
							num5 = num21 & -2147483649L;
							float2 meshHalfSize = PaperDrapeMath.MeshHalfSize;
							_ = 0;
							bool flag8 = meshHalfSize < obj54;
							bool flag9 = !flag8;
							bool flag10 = num54 < num5;
							_ = !flag10;
							bool flag11 = !flag9;
							float6 = meshHalfSize;
							num25 = num42;
							obj14 = obj55;
							obj16 = obj55;
							obj18 = obj56;
							obj20 = obj56;
							num40 = num42;
							num3 = num54;
							if (!flag11)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+228]");
								object obj57 = (nint)0 >> 8;
								bool flag12 = obj57 == null;
								float6 = meshHalfSize;
								num25 = num42;
								obj14 = obj55;
								obj16 = obj55;
								obj18 = obj56;
								obj20 = obj56;
								num40 = num42;
								num3 = num54;
								if (!flag12)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+238]");
									num29 = 0;
									float num55 = num42;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+128]");
									num8 = num55 + 0f;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+238]");
									_ = 0;
									num10 = num42;
									obj12 = 1;
									num9 = num42;
									float6 = (float2)num42;
									num25 = num42;
									obj14 = obj58;
									obj16 = obj58;
									obj18 = obj58;
									obj20 = obj58;
									num40 = num42;
									num3 = num42;
									goto IL_0ee3;
								}
							}
						}
						else
						{
							obj12 = 1;
							num8 = num42;
							obj14 = obj46;
							obj16 = obj46;
							obj18 = obj46;
							obj20 = obj46;
						}
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+220]");
					num29 = 0;
					goto IL_0ee3;
					IL_0be2:
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+220]");
					num29 = 0;
					break;
				}
				num15 = num16;
				num17 = num10;
				num18 = num9;
				num19 = num8;
				float5 = float6;
				num20 = num21;
				num22 = num23;
				num24 = num25;
				num26 = num12;
				reach = num7;
				obj13 = obj14;
				obj15 = obj16;
				obj17 = obj18;
				obj19 = obj20;
				obj21 = obj22;
				num27 = num28;
				obj8 = obj9;
				obj7 = obj10;
				num30 = num3;
				num31 = num4;
			}
			NativeArray<float> colliderGaps = ColliderGaps;
			obj3++;
			NativeArray<float> paperDistances = PaperDistances;
			NativeArray<int> paperSheets = PaperSheets;
			NativeArray<float2> paperPoints = PaperPoints;
			obj8 += 8;
			NativeArray<int> touchedSheets = TouchedSheets;
			obj7 += 4;
			num5 = num31 - 1f;
			obj59 = !flag;
			num16 = num15;
			float6 = float5;
			num21 = num20;
			num23 = num22;
			num25 = num24;
			obj14 = obj13;
			obj16 = obj15;
			obj18 = obj17;
			obj20 = obj19;
			obj22 = obj21;
			num28 = num27;
			obj9 = obj8;
			obj10 = obj7;
			num3 = num30;
			num4 = num5;
		}
		while (obj59 != null);
	}
}
