using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class VectorExtensions
{
	public unsafe static Vector3 SetX(Vector3 thisVector, float newX)
	{
		//IL_0008: Expected native int or pointer, but got VT
		//IL_0015: Expected native int or pointer, but got VT
		//IL_0027: Expected native int or pointer, but got VT
		((Vector3*)(nint)thisVector)->x = newX;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = newX;
		((Vector3*)(nint)vector)->z = thisVector.z;
		return vector;
	}

	public unsafe static Vector3 SetY(Vector3 thisVector, float newY)
	{
		//IL_0008: Expected native int or pointer, but got VT
		//IL_0015: Expected native int or pointer, but got VT
		//IL_0027: Expected native int or pointer, but got VT
		float x = default;
		((Vector3*)(nint)thisVector)->x = x;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = x;
		((Vector3*)(nint)vector)->z = thisVector.z;
		return vector;
	}

	public unsafe static Vector3 SetZ(Vector3 thisVector, float newZ)
	{
		//IL_0008: Expected native int or pointer, but got VT
		//IL_001a: Expected native int or pointer, but got VT
		//IL_002c: Expected native int or pointer, but got VT
		((Vector3*)(nint)thisVector)->z = newZ;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = thisVector.x;
		((Vector3*)(nint)vector)->z = thisVector.z;
		return vector;
	}

	public unsafe static Vector3 AddX(Vector3 thisVector, float x)
	{
		//IL_001c: Expected native int or pointer, but got VT
		//IL_0029: Expected native int or pointer, but got VT
		//IL_003b: Expected native int or pointer, but got VT
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = (((Vector3*)(nint)thisVector)->x = x + thisVector.x);
		((Vector3*)(nint)vector)->z = thisVector.z;
		return vector;
	}

	public static Vector2 AddX(Vector2 thisVector, float x)
	{
		//IL_0014: Expected VT, but got F4
		float num = (float)thisVector + x;
		return (Vector2)num;
	}

	public unsafe static Vector3 AddY(Vector3 thisVector, float y)
	{
		//IL_0008: Expected native int or pointer, but got VT
		//IL_0015: Expected native int or pointer, but got VT
		//IL_0027: Expected native int or pointer, but got VT
		float x = default;
		((Vector3*)(nint)thisVector)->x = x;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = x;
		((Vector3*)(nint)vector)->z = thisVector.z;
		return vector;
	}

	public static Vector2 AddY(Vector2 thisVector, float y)
	{
		return thisVector;
	}

	public unsafe static Vector3 AddZ(Vector3 thisVector, float z)
	{
		//IL_001c: Expected native int or pointer, but got VT
		//IL_002e: Expected native int or pointer, but got VT
		//IL_0040: Expected native int or pointer, but got VT
		float z2 = z + thisVector.z;
		((Vector3*)(nint)thisVector)->z = z2;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = thisVector.x;
		((Vector3*)(nint)vector)->z = thisVector.z;
		return vector;
	}

	public static Vector2 ToVector2XY(Vector3 vector)
	{
		Vector2 result = default;
		return result;
	}

	public static Vector2 ToVector2XZ(Vector3 vector)
	{
		Vector2 result = default;
		return result;
	}

	public static Vector2 ToVector2YZ(Vector3 vector)
	{
		Vector2 result = default;
		return result;
	}

	public unsafe static Vector3 ToVector3XZ(Vector2 vector)
	{
		//IL_000d: Expected F4, but got VT
		//IL_0008: Expected native int or pointer, but got VT
		//IL_0015: Expected native int or pointer, but got VT
		//IL_0023: Expected native int or pointer, but got VT
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = (float)vector;
		float z = default;
		((Vector3*)(nint)vector2)->z = z;
		((Vector3*)(nint)vector2)->y = 0f;
		return vector2;
	}

	public unsafe static Vector3 ToVector3(Vector2 vector, float z = 0f)
	{
		//IL_000d: Expected F4, but got VT
		//IL_0008: Expected native int or pointer, but got VT
		//IL_0015: Expected native int or pointer, but got VT
		//IL_0022: Expected native int or pointer, but got VT
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = (float)vector;
		float y = default;
		((Vector3*)(nint)vector2)->y = y;
		((Vector3*)(nint)vector2)->z = z;
		return vector2;
	}

	public unsafe static Vector3 To0YZ(Vector3 v)
	{
		//IL_0009: Expected native int or pointer, but got VT
		//IL_001b: Expected native int or pointer, but got VT
		//IL_002d: Expected native int or pointer, but got VT
		((Vector3*)(nint)v)->x = 0f;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = v.x;
		((Vector3*)(nint)vector)->z = v.z;
		return vector;
	}

	public unsafe static Vector3 SnapDirectionOnXZ(Vector3 v3, float snapAngle)
	{
		//IL_016d: Expected I, but got Obj
		//IL_017d: Expected Obj, but got I
		//IL_018d: Expected Obj, but got I
		//IL_01b9: Expected native int or pointer, but got VT
		//IL_01c6: Expected native int or pointer, but got VT
		//IL_013a: Expected I, but got Obj
		//IL_014a: Expected Obj, but got I
		//IL_015a: Expected Obj, but got I
		//IL_00ff: Expected VT, but got Ref
		//IL_00ff: Expected VT, but got Ref
		//IL_0110: Expected native int or pointer, but got VT
		//IL_0122: Expected native int or pointer, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3B60");
		float num2 = default;
		float num = num2 * 0.5f;
		Vector3 vector2 = default;
		object obj4;
		if (!(num > v3.x))
		{
			float num3 = num2 * 0.5f;
			num = 180f - num3;
			if (!(v3.x > num))
			{
				float num4 = v3.x / num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
				float num5 = num4 * num2;
				float angle = num5 - v3.x;
				Vector3 axis = default;
				Quaternion quaternion2 = Quaternion.Internal_AngleAxis(angle, ref axis);
				object obj = default;
				object obj2 = default;
				Vector3 vector = (Quaternion)(&obj) * (Vector3)(&obj2);
				((Vector3*)(nint)vector2)->x = vector.x;
				((Vector3*)(nint)vector2)->z = vector.z;
				goto IL_0192;
			}
			nint num6 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v12 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v6+5C]");
			obj4 = 0;
		}
		else
		{
			nint num7 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v11 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rcx_v5+50]");
			obj4 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		float z = (float)obj4 * 0.5f;
		float x = default;
		((Vector3*)(nint)vector2)->x = x;
		((Vector3*)(nint)vector2)->z = z;
		goto IL_0192;
		IL_0192:
		return vector2;
	}

	public unsafe static Vector3 Divide(Vector3 vector, Vector3 by)
	{
		//IL_003a: Expected native int or pointer, but got VT
		//IL_0060: Expected native int or pointer, but got VT
		//IL_006d: Expected native int or pointer, but got VT
		float x = vector.x / by.x;
		float y = vector.y / by.y;
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = x;
		float z = vector.z / by.z;
		((Vector3*)(nint)vector2)->y = y;
		((Vector3*)(nint)vector2)->z = z;
		return vector2;
	}

	public unsafe static Vector3 Invert(Vector3 vector)
	{
		//IL_0047: Expected native int or pointer, but got VT
		//IL_0054: Expected native int or pointer, but got VT
		//IL_0061: Expected native int or pointer, but got VT
		float x = 1f / vector.x;
		float y = 1f / vector.y;
		float z = 1f / vector.z;
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = x;
		((Vector3*)(nint)vector2)->y = y;
		((Vector3*)(nint)vector2)->z = z;
		return vector2;
	}

	public static float FindInWhichSideVectorIs(Vector3 baseVector, Vector3 targetVector)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		float x = baseVector.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = x ^ 0;
		object obj2 = obj * targetVector.z;
		float num = baseVector.z * targetVector.x;
		return (float)obj2 + num;
	}

	public unsafe static Vector3 GetCentroid(IReadOnlyList<Vector3> points)
	{
		//IL_0257: Expected I, but got Obj
		//IL_0267: Expected Obj, but got I
		//IL_026f: Expected F4, but got Obj
		//IL_027f: Expected Obj, but got I
		//IL_0297: Expected Obj, but got I4
		//IL_02a0: Expected Obj, but got I4
		//IL_0249: Expected VT, but got Obj
		//IL_0324: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_001e: Expected Obj, but got I4
		//IL_0224: Expected native int or pointer, but got VT
		//IL_0231: Expected native int or pointer, but got VT
		//IL_0095: Expected I, but got Obj
		//IL_01a0: Expected Obj, but got I
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0151: Expected Obj, but got I
		//IL_00cd: Expected Obj, but got I
		//IL_00d6: Expected Obj, but got I4
		//IL_01e3: Expected Obj, but got I
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v2 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		float num2 = (float)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v1+8]");
		object obj2 = 0;
		bool flag = points == null;
		object obj3 = 0;
		object obj4 = 0;
		if (flag)
		{
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
		object obj13 = default;
		object obj23 = default;
		float num7 = default;
		while (true)
		{
			nint num3 = (nint)points;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0055;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+90]");
			object obj5 = 0;
			object obj6 = 0;
			while (true)
			{
				object obj7 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ r8_v13+v143 @ rax_v23*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<Vector3>))
				{
					break;
				}
				obj6++;
				object obj8 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
				if ((nint)obj8 < 0)
				{
					continue;
				}
				goto IL_0055;
			}
			object obj9 = obj6 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ r8_v13+8+v263 @ rcx_v20*8]");
			object obj10 = (nint)0 + (nint)19;
			object obj11 = obj10 << 4;
			object obj12 = obj11 + num3;
			goto IL_0064;
			IL_0064:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v260 @ rax_v4] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
			{
				break;
			}
			nint num4 = (nint)points;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+90]");
				object obj14 = 0;
				object obj15 = 0;
				while (true)
				{
					object obj16 = obj15 + obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ r8_v10+v303 @ rax_v14*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector3>))
					{
						break;
					}
					obj15++;
					object obj17 = obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)obj17 < 0)
					{
						continue;
					}
					goto IL_010d;
				}
				object obj18 = obj15 + obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ r8_v10+8+v372 @ rcx_v14*8]");
				object obj19 = (nint)0 + (nint)19;
				object obj20 = obj19 << 4;
				object obj21 = obj20 + num4;
				goto IL_011c;
			}
			goto IL_010d;
			IL_010d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_011c;
			IL_011c:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v369 @ rax_v8] (should have been resolved before IL gen)");
			obj4++;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v1+8]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v9+8]");
			object obj22 = num5 + 0;
			float num6 = (float)obj23 + num7;
			obj2 = obj22;
			num2 = num7;
			obj3 = obj4;
			continue;
			IL_0055:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0064;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj24 = default;
		float z = (float)obj2 / (float)obj24;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = num7;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	public static Vector2 GetCentroid(IReadOnlyList<Vector2> points)
	{
		//IL_0202: Expected Obj, but got I4
		//IL_020b: Expected Obj, but got I4
		//IL_01e6: Expected VT, but got Obj
		//IL_028f: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_001e: Expected Obj, but got I4
		//IL_0095: Expected I, but got Obj
		//IL_0166: Expected Obj, but got I
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_00cd: Expected Obj, but got I
		//IL_00d6: Expected Obj, but got I4
		//IL_01a9: Expected Obj, but got I
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		bool flag = points == null;
		object obj = 0;
		object obj2 = 0;
		if (flag)
		{
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
		object obj11 = default;
		while (true)
		{
			nint num = (nint)points;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0055;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ r8_v12+v121 @ rax_v23*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<Vector2>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0055;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ r8_v12+8+v238 @ rcx_v20*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0064;
			IL_0064:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v235 @ rax_v4] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			nint num2 = (nint)points;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v9+v277 @ rax_v14*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector2>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_010d;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v9+8+v344 @ rcx_v14*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_011c;
			}
			goto IL_010d;
			IL_010d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_011c;
			IL_011c:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v341 @ rax_v8] (should have been resolved before IL gen)");
			obj2++;
			obj = obj2;
			continue;
			IL_0055:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0064;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Vector2 result = default;
		return result;
	}

	public static bool ApproximatelyContains(IReadOnlyList<Vector2> list, Vector2 point, float tolerance = 0.0001f)
	{
		//IL_00c3: Expected I4, but got Obj
		//IL_000a: Expected I, but got Obj
		//IL_000f: Expected I, but got Obj
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0067: Invalid comparison between F4 and Obj
		float num = tolerance * tolerance;
		if (list != null)
		{
			nint num2 = unchecked((nint)null);
			nint num3 = unchecked((nint)null);
			object obj = default;
			object obj3 = default;
			object obj5 = default;
			object obj6 = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (num2 >= (nint)obj)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = obj3 - point;
				object obj4 = obj5 - obj6;
				object obj7 = obj2 * obj2;
				object obj8 = obj4 * obj4;
				object obj9 = obj8 + obj7;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
				{
					num3++;
					num2 = num3;
					continue;
				}
				return true;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool ApproximatelyContains(IReadOnlyList<Vector3> list, Vector3 point, float tolerance = 0.0001f)
	{
		//IL_0114: Expected I4, but got Obj
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		float num2 = default;
		float num = num2 * num2;
		if (list != null)
		{
			object obj = 0;
			object obj2 = 0;
			object obj3 = default;
			object obj4 = default;
			object obj6 = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014EE0");
				float num3 = (float)obj4 - point.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v7+4]");
				object obj5 = 0 - obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v7+8]");
				object obj7 = 0 - point.z;
				num2 = num3 * num3;
				object obj8 = obj5 * obj5;
				object obj9 = obj7 * obj7;
				float num4 = (float)obj8 + num2;
				float num5 = num4 + (float)obj9;
				if (num < num5)
				{
					obj2++;
					obj = obj2;
					continue;
				}
				return true;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool ContainsApproximateDuplicate(IReadOnlyList<Vector2> list, float tolerance = 0.0001f)
	{
		//IL_0145: Expected Obj, but got I4
		//IL_014e: Expected Obj, but got I4
		//IL_011e: Expected I4, but got Obj
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		float num2 = default;
		float num = num2 * num2;
		bool flag = list == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			object obj7 = default;
			object obj8 = default;
			object obj10 = default;
			object obj11 = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					break;
				}
				object obj4 = obj + 1;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					object obj6 = obj7 - obj8;
					object obj9 = obj10 - obj11;
					object obj12 = obj6 * obj6;
					num2 = (float)obj9 * (float)obj9;
					float num3 = (float)obj12 + num2;
					if (num < num3)
					{
						object obj13 = obj4 + 1;
						obj4 = obj13;
						continue;
					}
					return true;
				}
				obj++;
				obj2 = obj;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool ContainsApproximateDuplicate(IReadOnlyList<Vector3> list, float tolerance = 0.0001f)
	{
		//IL_0143: Expected I4, but got Obj
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_007f: Expected Obj, but got I
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		float num2 = default;
		float num = num2 * num2;
		if (list != null)
		{
			object obj = 0;
			object obj2 = 0;
			object obj3 = default;
			object obj5 = default;
			object obj7 = default;
			object obj8 = default;
			object obj10 = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					break;
				}
				object obj4 = obj + 1;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014EE0");
					object obj6 = obj7 - obj8;
					object obj9 = obj10 - obj10;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ rax_v9+8]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rax_v10+8]");
					object obj11 = num3 - 0;
					object obj12 = obj6 * obj6;
					object obj13 = obj9 * obj9;
					num2 = (float)obj11 * (float)obj11;
					object obj14 = obj13 + obj12;
					float num4 = (float)obj14 + num2;
					if (num < num4)
					{
						object obj15 = obj4 + 1;
						obj4 = obj15;
						continue;
					}
					return true;
				}
				obj++;
				obj2 = obj;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static void RemoveApproximateDuplicates(List<Vector3> list, float tolerance = 0.0001f)
	{
	}

	public static void RemoveApproximateDuplicates(List<Vector2> list, float tolerance = 0.0001f)
	{
	}

	public static bool TryAddPoint(List<Vector2> list, Vector2 point)
	{
		//IL_018e: Expected Obj, but got I
		//IL_003a: Expected Obj, but got VT
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_034e: Expected I, but got Obj
		//IL_036e: Expected Obj, but got I
		//IL_037e: Invalid comparison between F4 and I
		//IL_0211: Expected Obj, but got I
		//IL_0426: Invalid comparison between F4 and Obj
		//IL_00b2: Expected F4, but got I
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_03b2: Invalid comparison between F4 and I
		//IL_0445: Invalid comparison between F4 and Obj
		//IL_013c: Expected F4, but got I
		List<Vector2> list2 = default;
		bool flag = list2 == null;
		List<Vector2> list3 = list2;
		if (!flag)
		{
			int num = 0;
			int num2 = 0;
			object obj7 = default;
			object obj8 = default;
			while (true)
			{
				int num3 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if ((nint)num3 >= (nint)0)
				{
					break;
				}
				Vector2 vector = list2.get_Item(num);
				object obj = point - vector;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj2 = point & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = vector & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj4 = obj & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					obj3 = obj2;
				}
				nint num4 = (nint)typeof(Mathf);
				float num5 = (float)obj3 * 1E-06f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v20 (Il2CppClass<UnityEngine.Mathf>)+98]");
				object obj5 = 0;
				float num6 = num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v25+4]");
				if (!(num6 > 0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v25+4]");
					num5 = 0f;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
				{
					object obj6 = obj7 - obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj9 = obj8 & 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj10 = obj7 & 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj11 = obj6 & 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
					{
						obj9 = obj10;
					}
					float num7 = (float)obj9 * 1E-06f;
					float num8 = num7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v25+4]");
					if (!(num8 > 0f))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v25+4]");
						num7 = 0f;
					}
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
					{
						return false;
					}
				}
				num++;
				num2 = num;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]");
			list3 = (List<Vector2>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				nint num9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if (num9 >= 0)
				{
					list2.AddWithResize(point);
					return true;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				object obj12 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				nint num10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if (num10 < 0)
				{
					return true;
				}
				throw new IndexOutOfRangeException();
			}
		}
		throw new NullReferenceException();
	}

	public static int GetPointSide(Vector2 rayOrigin, Vector2 rayDirection, Vector2 point)
	{
		//IL_001a: Expected Obj, but got VT
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_005f: Invalid comparison between F4 and Obj
		//IL_0092: Expected I4, but got I8
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj4 = point - rayOrigin;
		object obj5 = obj * rayDirection;
		object obj7 = default;
		object obj6 = obj4 * obj7;
		object obj8 = obj5 - obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj9 = obj8 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-06f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
		{
			bool flag = (nint)obj8 <= 0;
			int result = -1;
			if (!flag)
			{
				result = 1;
			}
			return result;
		}
		return 0;
	}

	public static bool ApproximatelyEquals(Vector2 a, Vector2 b)
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0033: Expected Obj, but got I
		//IL_0040: Expected Obj, but got VT
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0149: Invalid comparison between F4 and I
		//IL_01b4: Invalid comparison between F4 and Obj
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_0091: Expected F4, but got I
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0195: Invalid comparison between F4 and I
		//IL_01d0: Invalid comparison between F4 and Obj
		//IL_01ee: Invalid comparison between F4 and I4
		//IL_010f: Expected F4, but got I
		nint num = (nint)typeof(Mathf);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = b & 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rcx_v1 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj2 = 0;
		object obj3 = b - a;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj4 = a & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			obj4 = obj;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj5 = obj3 & 0;
		float num2 = (float)obj4 * 1E-06f;
		float num3 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rax_v1+4]");
		if (num3 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rax_v1+4]");
			num2 = 0f;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
		{
			return false;
		}
		object obj7 = default;
		object obj8 = default;
		object obj6 = obj7 - obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj9 = obj7 & 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj10 = obj8 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
		{
			obj10 = obj9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj11 = obj6 & 0;
		float num4 = (float)obj10 * 1E-06f;
		float num5 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rax_v1+4]");
		if (num5 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rax_v1+4]");
			num4 = 0f;
		}
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
		float num6 = num4 - (float)obj11;
		bool flag2 = num6 == 0f;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		return flag4 & flag3;
	}

	public unsafe static Vector3 MirrorPoint(Vector3 point, Vector3 planePoint, Vector3 planeNormal)
	{
		//IL_0013: Invalid comparison between Obj and F4
		//IL_0090: Expected native int or pointer, but got VT
		//IL_009d: Expected native int or pointer, but got VT
		//IL_00aa: Expected native int or pointer, but got VT
		//IL_0184: Expected native int or pointer, but got VT
		//IL_0191: Expected native int or pointer, but got VT
		//IL_0030: Expected F4, but got I4
		//IL_0039: Expected F4, but got I4
		//IL_0042: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		object obj = default;
		float x;
		float y;
		float z;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
		{
			x = 0f;
			y = 0f;
			z = 0f;
		}
		else
		{
			z = planeNormal.z / (float)obj;
			y = planeNormal.y / (float)obj;
			x = planeNormal.x / (float)obj;
		}
		((Vector3*)(nint)planeNormal)->x = x;
		((Vector3*)(nint)planeNormal)->y = y;
		((Vector3*)(nint)planeNormal)->z = z;
		float num = point.x - planePoint.x;
		float num3 = default;
		float num2 = num3 - num3;
		float num4 = num * planeNormal.x;
		float num5 = point.z - planePoint.z;
		float num6 = num2 * num3;
		float num7 = num5 * planeNormal.z;
		float num8 = num6 + num4;
		float num9 = num8 + num7;
		float num10 = num9 + num9;
		float num11 = num10 * planeNormal.z;
		float z2 = point.z - num11;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = num3;
		((Vector3*)(nint)vector)->z = z2;
		return vector;
	}
}
