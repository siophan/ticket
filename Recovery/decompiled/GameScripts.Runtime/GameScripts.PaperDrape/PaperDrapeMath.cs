using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using Unity.Mathematics;

namespace GameScripts.PaperDrape;

public static class PaperDrapeMath
{
	public static float2 MeshHalfSize
	{
		get
		{
			float2 result = default;
			return result;
		}
	}

	public unsafe static float3 NodeOnBackFace(PaperSheet sheet, int column, int row)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0015: Expected Obj, but got VT
		//IL_006e: Expected Obj, but got Ref
		//IL_0088: Expected Obj, but got VT
		//IL_015f: Expected native int or pointer, but got VT
		//IL_016c: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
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
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, -128));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj3 = sheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheet @ rdx (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		float num = (float)column * 0.01453f;
		float num2 = num - 0.04359f;
		float num3 = (float)row * 0.015195555f;
		float num4 = num3 - 0.06838f;
		object obj4 = default;
		float num5 = num2 * (float)obj4;
		object obj5 = default;
		float num6 = (float)obj5 * num4;
		float num7 = num5 + num6;
		object obj6 = default;
		float num8 = (float)obj6 * 0.0006f;
		float num9 = num7 + num8;
		object obj7 = default;
		float z = num9 + (float)obj7;
		float3 float5 = default;
		float x = default;
		((float3*)(nint)float5)->x = x;
		((float3*)(nint)float5)->z = z;
		return float5;
	}

	public static float SampleSink(NativeArray<float> nodes, int start, float2 meshPoint)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00df: Expected Obj, but got VT
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		//IL_0116: Expected Obj, but got VT
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_0130: Expected Obj, but got VT
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_0153: Expected Obj, but got VT
		//IL_0168: Expected Obj, but got VT
		//IL_0192: Expected Obj, but got I
		//IL_019a: Expected Obj, but got VT
		//IL_01af: Expected Obj, but got VT
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_01ee: Expected Obj, but got I
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_0060: Invalid comparison between F4 and VT
		//IL_007b: Invalid comparison between F4 and Obj
		float2 float6 = default;
		float2 float5 = math.clamp(float6, float6, float6);
		float2 float7 = math.floor(float6);
		object obj = 5f & -2147483649L;
		if ((nint)obj <= 2139095040 && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)5f) > System.Runtime.CompilerServices.Unsafe.As<float2, UIntPtr>(ref float7))
		{
			goto IL_0072;
		}
		goto IL_008d;
		IL_00bd:
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r8d,xmm2\"");
		object obj2 = float6 >> 32;
		object obj3 = obj2 * 21;
		object obj4 = float6 * 2;
		object obj5 = float6 + obj4;
		object obj6 = float6 >> 32;
		object obj7 = obj3 + start;
		object obj8 = float5 - float6;
		object obj9 = obj5 + obj7;
		object obj10 = obj7 + 21;
		object obj11 = nodes;
		object obj12 = obj5 + obj7;
		object obj13 = nodes;
		object obj14 = obj5 + obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ rax_v12+C+v206 @ rax_v11*4]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ rax_v10+v201 @ rax_v9*4]");
		object obj15 = num - 0;
		object obj16 = nodes;
		object obj17 = obj5 + obj10;
		object obj18 = nodes;
		object obj19 = obj15 * obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ rax_v10+v201 @ rax_v9*4]");
		object obj20 = obj19 + 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rax_v16+C+v215 @ rax_v15*4]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ rax_v14+v210 @ rax_v13*4]");
		object obj21 = num2 - 0;
		object obj22 = obj21 * obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ rax_v14+v210 @ rax_v13*4]");
		object obj23 = obj22 + 0;
		object obj24 = obj23 - obj20;
		object obj26 = default;
		object obj25 = obj26 - obj6;
		object obj27 = obj24 * obj25;
		return (float)obj27 + (float)obj20;
		IL_0072:
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)8f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26))
		{
			goto IL_008d;
		}
		goto IL_00bd;
		IL_008d:
		object obj28 = 8f & -2147483649L;
		if ((nint)obj28 <= 2139095040)
		{
			goto IL_0072;
		}
		goto IL_00bd;
	}
}
