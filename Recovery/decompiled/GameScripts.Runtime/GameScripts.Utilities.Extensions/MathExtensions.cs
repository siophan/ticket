using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class MathExtensions
{
	public static bool Approximately(float a, float b, float precision = 0.001f)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Invalid comparison between F4 and Obj
		float num = a - b;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = num & 0;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)precision) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
		return !flag;
	}

	public static float Normalize(float currentValue, float min, float max)
	{
		float num = currentValue - min;
		float num2 = max - min;
		return num / num2;
	}

	public static float Normalize(float currentValue, float min, float max, bool inverse = false, bool clamp = false)
	{
		object obj = default;
		bool flag = obj == null;
		float num = currentValue;
		if (!flag)
		{
			if (!(currentValue > max))
			{
				bool flag2 = !(min > currentValue);
				num = currentValue;
				if (!flag2)
				{
					num = min;
				}
			}
			else
			{
				num = max;
			}
		}
		float num2 = num - min;
		float num3 = max - min;
		float num4 = num2 / num3;
		if (!inverse)
		{
			return num4;
		}
		return 1f - num4;
	}

	public static float Denormalize(float currentValue, float max, float min)
	{
		float num = max - min;
		float num2 = num * currentValue;
		return num2 + min;
	}

	public static float InverseLerp01(float input, float from, float to)
	{
		//IL_0065: Invalid comparison between I4 and F4
		//IL_0074: Expected F4, but got I4
		//IL_002f: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180595F9Eh\"");
		if (from == to)
		{
			return 0f;
		}
		float num = input - from;
		float num2 = to - from;
		float num3 = num / num2;
		bool flag = 0f > num3;
		float result = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num3);
			result = 1f;
			if (!flag2)
			{
				result = num3;
			}
		}
		return result;
	}

	public static float InverseLerp01(ulong input, float from, float to)
	{
		//IL_002f: Expected F4, but got I4
		//IL_00e1: Invalid comparison between I4 and F4
		//IL_00f0: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180595FCEh\"");
		if (from == to)
		{
			return 0f;
		}
		if ((long)input >= 0L)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
		}
		float num = to - from;
		float num2 = 0f - from;
		float num3 = num2 / num;
		bool flag = 0f > num3;
		float result = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num3);
			result = 1f;
			if (!flag2)
			{
				result = num3;
			}
		}
		return result;
	}

	public static float Remap(float inputValue, float rangeInputMin, float rangeInputMax, float rangeOutputMin, float rangeOutputMax)
	{
		float num = inputValue - rangeInputMin;
		float num2 = rangeInputMax - rangeInputMin;
		object obj = default;
		float num3 = (float)obj - rangeOutputMin;
		float num4 = num / num2;
		float num5 = num4 * num3;
		return num5 + rangeOutputMin;
	}

	public static float Remap(int inputValue, int rangeInputMin, int rangeInputMax, float rangeOutputMin, float rangeOutputMax)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0044: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,ecx\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,edx\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm4,r8d\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm2,edx\"");
		object obj2 = default;
		object obj = obj2 - rangeOutputMin;
		object obj3 = 0 / 0;
		object obj4 = obj3 * obj;
		return (float)obj4 + rangeOutputMin;
	}

	public static float Clamp(float input, float min, float max)
	{
		if (min > input)
		{
			return min;
		}
		float num = default;
		if (num > input)
		{
		}
		return input;
	}

	public static int Summation(int baseValue)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0044: Expected I4, but got Obj
		object obj = baseValue + 1;
		object obj2 = obj * baseValue;
		object obj3 = obj2 >> 31;
		object obj4 = obj2 - obj3;
		return obj4 >> 1;
	}

	public static Vector2 GetBezierPoint(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
	{
		Vector2 result = default;
		return result;
	}

	public static Vector2 GetPerpendicular(Vector2 from, Vector2 to, float side = 1f)
	{
		Vector2 result = default;
		return result;
	}

	public static float GetPseudoAngle(Vector2 position)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_004f: Invalid comparison between I4 and VT
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj2 = default;
		object obj = obj2 & 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj3 = position & 0;
		object obj4 = obj3 + obj;
		float num = (float)obj2 / (float)obj4;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref position))
		{
			return 2f - num;
		}
		return num;
	}

	public static float RoundToOne(float data)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_0026: Invalid comparison between I4 and F4
		//IL_0038: Expected F4, but got I4
		float result;
		if (!(data > 0f))
		{
			bool flag = !(0f > data);
			result = 0f;
			if (!flag)
			{
				return -1f;
			}
		}
		else
		{
			result = 1f;
		}
		return result;
	}

	public static float RoundToDecimalPlaces(float value, int digits)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,edx\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num = 10f * value;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		return num / 10f;
	}

	public static float Snap(float value, float cellSize, float originOffset)
	{
		float num = value + originOffset;
		float num2 = num / cellSize;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		float num3 = num2 * cellSize;
		return num3 - originOffset;
	}

	public unsafe static Vector3 Snap(Vector3 point, float cellSize, float originOffset = 0f)
	{
		//IL_00df: Expected native int or pointer, but got VT
		//IL_00fb: Expected native int or pointer, but got VT
		//IL_0108: Expected native int or pointer, but got VT
		float num = originOffset + point.x;
		float num2 = num / cellSize;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		float num3 = originOffset + point.y;
		float num4 = num2 * cellSize;
		float num5 = num3 / cellSize;
		float x = num4 - originOffset;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		float num6 = originOffset + point.z;
		float num7 = num5 * cellSize;
		float num8 = num6 / cellSize;
		float y = num7 - originOffset;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		float num9 = num8 * cellSize;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = x;
		float z = num9 - originOffset;
		((Vector3*)(nint)vector)->y = y;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	public static float GetAngleCorrect(Vector3 direction, float correction)
	{
		//IL_0088: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BED90");
		float num = direction.y * 57.29578f;
		float num2 = num + 180f;
		float num3 = num2 + correction;
		float num4 = num3 / 360f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm8,xmm8\"");
		double num5 = Math.Ceiling(num4);
		double num6 = num5 * 360.0;
		float num7 = num3 - (float)num6;
		if (0f > num7)
		{
			num7 += 360f;
		}
		return num7;
	}

	public static float GetAngle(Vector3 direction, float correction)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BED90");
		float num = direction.y * 57.29578f;
		return num + correction;
	}

	public static float GetAngleYPlane(Vector3 direction, float correction)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BED90");
		float num = direction.z * 57.29578f;
		return num + correction;
	}

	public static float GetAngleXPlane(Vector3 direction, float correction)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BED90");
		float num = direction.y * 57.29578f;
		return num + correction;
	}

	public unsafe static Vector3 ClampToWorldBounds(Vector3 worldPoint, Bounds worldBounds, UnityEngine.Transform transform)
	{
		//IL_00b0: Expected VT, but got Obj
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected VT, but got Unknown
		//IL_005f: Expected VT, but got Ref
		//IL_0086: Expected native int or pointer, but got VT
		//IL_0098: Expected native int or pointer, but got VT
		_ = 0;
		if ((object)transform != null)
		{
			object obj = default;
			Vector3 position = (Vector3)(obj - 88);
			Vector3 vector = transform.InverseTransformPoint(position);
			float num = default;
			Vector3 vector2 = transform.InverseTransformVector((Vector3)(&num));
			Bounds bounds = default;
			Vector3 point = default;
			Vector3 vector3 = bounds.Internal_ClosestPoint(ref point);
			Vector3 vector4 = default;
			((Vector3*)(nint)vector4)->x = vector3.x;
			((Vector3*)(nint)vector4)->z = vector3.z;
			return vector4;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public static float InverseWeightedAverageNormalized(float[] normalizedValues)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_001f: Expected Obj, but got I4
		//IL_0028: Expected F4, but got I4
		//IL_0031: Expected F4, but got I4
		//IL_003a: Expected Obj, but got I4
		//IL_00cd: Invalid comparison between F4 and I4
		//IL_00fe: Expected F4, but got I4
		//IL_0068: Expected F4, but got Obj
		//IL_009f: Invalid comparison between Obj and F4
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0091: Expected F4, but got I4
		object obj = normalizedValues + 32;
		float num2 = default;
		float num = num2;
		object obj2 = 0;
		float num3 = 0f;
		float num4 = 0f;
		object obj3 = 0;
		while (true)
		{
			if ((nint)obj2 < normalizedValues.Length)
			{
				if ((nint)obj3 >= normalizedValues.Length)
				{
					break;
				}
				float num5 = (float)obj;
				if (0 > (nint)obj)
				{
					num5 = 0f;
				}
				else if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f))
				{
					num5 = 1f;
				}
				obj3++;
				float num6 = 1f - num5;
				obj += 4;
				num4 += num6;
				num = num6 * num5;
				num3 += num;
				obj2 = obj3;
				continue;
			}
			if (num4 > 0f)
			{
				return num3 / num4;
			}
			return 0f;
		}
		throw new IndexOutOfRangeException();
	}

	public static float InverseWeightedAverage(float[] values)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_001f: Expected Obj, but got I4
		//IL_0028: Expected Obj, but got I4
		//IL_0031: Expected F4, but got I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_029f: Expected I, but got Obj
		//IL_02bf: Expected Obj, but got I
		//IL_02cf: Expected F4, but got I
		//IL_02df: Invalid comparison between F4 and I
		//IL_0345: Invalid comparison between F4 and Obj
		//IL_0120: Expected F4, but got I
		//IL_0068: Invalid comparison between F4 and Obj
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_014b: Expected F4, but got I4
		//IL_0154: Expected F4, but got I4
		//IL_015d: Expected Obj, but got I4
		//IL_0251: Expected F4, but got Obj
		//IL_0259: Invalid comparison between Obj and F4
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Expected Obj, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected Obj, but got Unknown
		//IL_0087: Expected F4, but got Obj
		//IL_0208: Invalid comparison between F4 and I4
		//IL_0094: Expected F4, but got Obj
		//IL_0239: Expected F4, but got I4
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		object obj = values + 32;
		float num2 = default;
		float num = num2;
		object obj2 = 0;
		object obj3 = 0;
		float num3 = 0f;
		float num4 = 1f;
		while (true)
		{
			if ((nint)obj2 < values.Length)
			{
				if ((nint)obj3 >= values.Length)
				{
					break;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
				{
					num3 = (float)obj;
				}
				num = (float)obj;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4))
				{
					num4 = (float)obj;
				}
				obj3++;
				obj += 4;
				obj2 = obj3;
				continue;
			}
			float num5 = num4 - num3;
			float num6 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = num6 & 0;
			float num7 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj5 = num7 & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj6 = num5 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
				obj4 = obj5;
			}
			nint num8 = (nint)typeof(Mathf);
			float num9 = (float)obj4 * 1E-06f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rcx_v3+4]");
			float num10 = 0f;
			float num11 = num9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rcx_v3+4]");
			if (!(num11 > 0f))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rcx_v3+4]");
				num9 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
			{
				float num12 = num4 - num3;
				object obj8 = values + 32;
				float num13 = 0f;
				float num14 = 0f;
				object obj9 = 0;
				while (true)
				{
					if ((nint)obj9 < values.Length)
					{
						if ((nint)obj9 >= values.Length)
						{
							break;
						}
						float num15 = (float)obj8 - num3;
						obj9++;
						obj8 += 4;
						float num16 = num15 / num12;
						num10 = 1f - num16;
						float num17 = num16 * num10;
						num14 += num10;
						num13 += num17;
						continue;
					}
					if (num14 > 0f)
					{
						return num13 / num14;
					}
					return 0f;
				}
				break;
			}
			return num3;
		}
		throw new IndexOutOfRangeException();
	}

	internal static float _003CGetAngleCorrect_003Eg__ClampAngle0360_007C17_0(float angleInDegrees)
	{
		//IL_004a: Invalid comparison between I4 and F4
		float num = angleInDegrees / 360f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm7,xmm7\"");
		double num2 = Math.Ceiling(num);
		double num3 = num2 * 360.0;
		float num4 = angleInDegrees - (float)num3;
		if (0f > num4)
		{
			num4 += 360f;
		}
		return num4;
	}
}
