using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Common;

public class MathParabola
{
	[StructLayout((LayoutKind)3)]
	private struct _003C_003Ec__DisplayClass0_0
	{
		public float heightLength;
	}

	[StructLayout((LayoutKind)3)]
	private struct _003C_003Ec__DisplayClass1_0
	{
		public float height;
	}

	[StructLayout((LayoutKind)3)]
	private struct _003C_003Ec__DisplayClass2_0
	{
		public float height;
	}

	public unsafe static Vector3 Parabola(Vector3 start, Vector3 end, Vector3 height, float t)
	{
		//IL_0022: Invalid comparison between Obj and F4
		//IL_0068: Expected I, but got Obj
		//IL_0078: Expected Obj, but got I
		//IL_0088: Expected F4, but got I
		//IL_00cc: Invalid comparison between I4 and F4
		//IL_00db: Expected F4, but got I4
		//IL_01a7: Expected native int or pointer, but got VT
		//IL_01b4: Expected native int or pointer, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		object obj = default;
		float num2;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
		{
			float num = height.z / (float)obj;
			num2 = num;
		}
		else
		{
			nint num3 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4+8]");
			num2 = 0f;
		}
		float num4 = default;
		bool flag = 0f > num4;
		float num5 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num4);
			num5 = 1f;
			if (!flag2)
			{
				num5 = num4;
			}
		}
		float num6 = (float)obj * -4f;
		float num7 = (float)obj * 4f;
		float num8 = end.z - start.z;
		float num9 = num6 * num4;
		float num10 = num7 * num4;
		float num11 = num9 * num4;
		float num12 = num11 + num10;
		float num13 = num8 * num5;
		float num14 = num13 + start.z;
		float num15 = num12 * num2;
		float z = num14 + num15;
		Vector3 vector = default;
		float x = default;
		((Vector3*)(nint)vector)->x = x;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	public unsafe static Vector3 Parabola(Vector3 start, Vector3 end, float height, float t)
	{
		//IL_0009: Invalid comparison between I4 and F4
		//IL_0018: Expected F4, but got I4
		//IL_00fc: Expected native int or pointer, but got VT
		//IL_0143: Expected native int or pointer, but got VT
		//IL_018c: Expected native int or pointer, but got VT
		float num = default;
		bool flag = 0f > num;
		float num2 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num);
			num2 = 1f;
			if (!flag2)
			{
				num2 = num;
			}
		}
		float num3 = height * -4f;
		float num4 = end.x - start.x;
		float num5 = height * 4f;
		float num6 = num3 * num;
		float num7 = num4 * num2;
		float num8 = num6 * num;
		float x = num7 + start.x;
		float num9 = num5 * num;
		float num10 = num8 + num9;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = x;
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		float num11 = (float)obj * num2;
		float num12 = num11 + (float)obj3;
		float y = num10 + num12;
		((Vector3*)(nint)vector)->y = y;
		float num13 = end.z - start.z;
		float num14 = num13 * num2;
		float z = num14 + start.z;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	public static Vector2 Parabola(Vector2 start, Vector2 end, float height, float t)
	{
		//IL_0009: Invalid comparison between I4 and F4
		if (0f > t || 1f > t)
		{
		}
		Vector2 result = default;
		return result;
	}

	public static float ParabolaLength(Vector2 start, Vector2 end, float height, float t)
	{
		//IL_001d: Expected Obj, but got VT
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0066: Invalid comparison between I4 and F4
		//IL_008d: Expected F4, but got I4
		float num = height * 16f;
		object obj = end - start;
		float num2 = num * height;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj2 = obj & 0;
		object obj3 = obj2 * obj2;
		float num3 = num2 + (float)obj3;
		float num4;
		if (!(0f > num3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm7,xmm1\"");
			num4 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			num4 = num3;
		}
		float num5 = height * 4f;
		float num6 = num5 + num4;
		float num7 = num6 / (float)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3820");
		float num8 = height * 8f;
		float num9 = num4 * 0.5f;
		object obj4 = obj2 * obj2;
		float num10 = (float)obj4 / num8;
		float num11 = num7 * num10;
		float num12 = num11 + num9;
		return num12 * t;
	}

	public static float ParabolaLength(float distance, float height, float t)
	{
		//IL_0046: Invalid comparison between I4 and F4
		//IL_006d: Expected F4, but got I4
		float num = height * 16f;
		float num2 = distance * distance;
		float num3 = num * height;
		float num4 = num3 + num2;
		float num5;
		if (!(0f > num4))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm7,xmm0\"");
			num5 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			num5 = num4;
		}
		float num6 = height * 4f;
		float num7 = num6 + num5;
		float num8 = num7 / distance;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3820");
		float num9 = height * 8f;
		float num10 = num5 * 0.5f;
		float num11 = distance * distance;
		float num12 = num11 / num9;
		float num13 = num8 * num12;
		float num14 = num13 + num10;
		return num14 * t;
	}

	internal static float _003CParabola_003Eg__f_007C0_0(float x, ref _003C_003Ec__DisplayClass0_0 P_1)
	{
		float num = (float)P_1 * -4f;
		float num2 = (float)P_1 * 4f;
		float num3 = num * x;
		float num4 = num2 * x;
		float num5 = num3 * x;
		return num5 + num4;
	}

	internal static float _003CParabola_003Eg__f_007C1_0(float x, ref _003C_003Ec__DisplayClass1_0 P_1)
	{
		float num = (float)P_1 * -4f;
		float num2 = (float)P_1 * 4f;
		float num3 = num * x;
		float num4 = num2 * x;
		float num5 = num3 * x;
		return num5 + num4;
	}

	internal static float _003CParabola_003Eg__f_007C2_0(float x, ref _003C_003Ec__DisplayClass2_0 P_1)
	{
		float num = (float)P_1 * -4f;
		float num2 = (float)P_1 * 4f;
		float num3 = num * x;
		float num4 = num2 * x;
		float num5 = num3 * x;
		return num5 + num4;
	}
}
