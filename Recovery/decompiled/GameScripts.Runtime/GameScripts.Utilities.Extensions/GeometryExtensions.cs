using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class GeometryExtensions
{
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Vector2 center;

		internal int _003CSortPolygonClockwise_003Eb__0(Vector2 A, Vector2 B)
		{
			//IL_00f5: Expected I, but got Obj
			//IL_00bf: Expected I4, but got I8
			object obj = default;
			double num = (double)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Extensions.GeometryExtensions+<>c__DisplayClass5_0)+14]");
			double y = num - 0.0;
			double x = (double)A - (double)center;
			nint num2 = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			bool flag = (nint)0 < (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			bool flag2 = (nint)0 == 0;
			double num3 = Math.Atan2(y, x);
			object obj2 = default;
			double num4 = (double)obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Extensions.GeometryExtensions+<>c__DisplayClass5_0)+14]");
			double y2 = num4 - 0.0;
			double x2 = (double)B - (double)center;
			double num5 = Math.Atan2(y2, x2);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm0\"");
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return (flag4 & flag3) ? 1 : 0;
			}
			return -1;
		}
	}

	public static Vector2 ClosestPointOnCircle(Vector2 circleCenter, Vector2 point, float circleRadius)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
		Vector2 result = default;
		return result;
	}

	public unsafe static Vector3 ClosestPointOnSphere(Vector3 sphereCenter, Vector3 point, float sphereRadius)
	{
		//IL_014f: Expected native int or pointer, but got VT
		//IL_015c: Expected native int or pointer, but got VT
		//IL_010e: Expected I, but got Obj
		//IL_011e: Expected Obj, but got I
		//IL_012e: Expected F4, but got I
		float num = point.x - sphereCenter.x;
		float num2 = point.z - sphereCenter.z;
		float num4 = default;
		float num3 = num4 - num4;
		float num5 = num * num;
		float num6 = num2 * num2;
		float num7 = num3 * num3;
		float num8 = num7 + num5;
		float num9 = sphereRadius * sphereRadius;
		float num10 = num8 + num6;
		if (num10 > num9)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			float num12;
			if (num9 > 1E-05f)
			{
				float num11 = num2 / num9;
				num12 = num11;
			}
			else
			{
				nint num13 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ rax_v6 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rcx_v4+8]");
				num12 = 0f;
			}
			num2 = num12 * sphereRadius;
		}
		float z = sphereCenter.z + num2;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = num4;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	public static Vector2 Centroid(List<Vector2> points)
	{
		//IL_017c: Expected VT, but got Obj
		//IL_016e: Expected VT, but got I4
		//IL_014c: Expected VT, but got I4
		if (points != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if ((nint)0 != 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
					Vector2 result = default;
					if ((nint)0 != 2)
					{
						Vector2 item = points.get_Item(0);
						points.Add(item);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
						bool flag = (nint)0 <= (nint)0;
						int num = 0;
						if (!flag)
						{
							int num2;
							do
							{
								Vector2 vector = points.get_Item(num);
								int index = num + 1;
								Vector2 vector2 = points.get_Item(index);
								num++;
								num2 = num;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
							}
							while ((nint)num2 < (nint)0);
						}
						return result;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
					if ((nint)0 != 0)
					{
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
							if ((nint)num4 >= (nint)0)
							{
								break;
							}
							Vector2 vector3 = points.get_Item(num3);
							num3++;
						}
						return result;
					}
					return (Vector2)0;
				}
				return points.get_Item(0);
			}
			return (Vector2)0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public static Vector2 GetCenterPoint(List<Vector2> points)
	{
		//IL_0093: Expected VT, but got Obj
		//IL_0085: Expected VT, but got I4
		if (points != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			if ((nint)0 != 0)
			{
				int num = 0;
				while (true)
				{
					int num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [points @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
					if ((nint)num2 >= (nint)0)
					{
						break;
					}
					Vector2 vector = points.get_Item(num);
					num++;
				}
				Vector2 result = default;
				return result;
			}
			return (Vector2)0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public unsafe static Vector3 GetCenterPoint<T>(IList<T> items) where T : MonoBehaviour
	{
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_002b: Expected F4, but got Obj
		//IL_0038: Expected F4, but got Obj
		//IL_0033: Expected native int or pointer, but got VT
		//IL_004d: Expected F4, but got I
		//IL_0048: Expected native int or pointer, but got VT
		//IL_0065: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_03d0: Expected VT, but got Obj
		//IL_04ae: Expected Obj, but got I
		//IL_04c8: Expected Obj, but got I4
		//IL_03d8: Expected I, but got Obj
		//IL_00a3: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I4
		//IL_0348: Expected Obj, but got I
		//IL_0362: Expected Obj, but got I4
		//IL_03ab: Expected native int or pointer, but got VT
		//IL_03b8: Expected native int or pointer, but got VT
		//IL_0137: Expected Obj, but got I
		//IL_0151: Expected Obj, but got I4
		//IL_02c9: Expected Obj, but got I
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_0439: Expected I, but got Obj
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_018c: Expected Obj, but got I
		//IL_0195: Expected Obj, but got I4
		//IL_030c: Expected Obj, but got I
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		//IL_027f: Expected native int or pointer, but got VT
		//IL_028c: Expected native int or pointer, but got VT
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		float num2 = (float)obj;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = (float)obj;
		Vector3 vector2 = vector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v3+8]");
		((Vector3*)(nint)vector2)->z = 0f;
		bool flag = items == null;
		object obj2 = 0;
		object obj3 = 0;
		if (!flag)
		{
			IntPtr intPtr = default;
			object obj14 = default;
			IntPtr intPtr2 = default;
			object obj23 = default;
			object obj26 = default;
			float num11 = default;
			Component component = default;
			object obj27 = default;
			while (true)
			{
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rdx_v2 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
				object obj4 = (nint)0 & (nint)1;
				bool flag2 = obj4 == null;
				object obj5 = !flag2;
				nint num4 = 0;
				if (obj5 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					num4 = intPtr;
				}
				nint num5 = (nint)items;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_00e3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
				object obj6 = 0;
				object obj7 = 0;
				while (true)
				{
					object obj8 = obj7 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ r9_v5+v267 @ rax_v35*8]");
					if (0 == num4)
					{
						break;
					}
					obj7++;
					object obj9 = obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)obj9 < 0)
					{
						continue;
					}
					goto IL_00e3;
				}
				object obj10 = obj7 + obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ r9_v5+8+v323 @ rcx_v27*8]");
				object obj11 = (nint)0 + (nint)19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + num5;
				goto IL_00f2;
				IL_00e3:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_00f2;
				IL_01cc:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_01db;
				IL_00f2:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v320 @ rax_v8] (should have been resolved before IL gen)");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14))
				{
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ rdx_v6 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+12D]");
					object obj15 = (nint)0 & (nint)1;
					bool flag3 = obj15 == null;
					object obj16 = !flag3;
					nint num7 = 0;
					if (obj16 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						num7 = intPtr2;
					}
					nint num8 = (nint)items;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_01cc;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]");
					obj6 = 0;
					object obj17 = 0;
					while (true)
					{
						object obj18 = obj17 + obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ r9_v5+v392 @ rax_v25*8]");
						if (0 == num7)
						{
							break;
						}
						obj17++;
						object obj19 = obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]");
						if ((nint)obj19 < 0)
						{
							continue;
						}
						goto IL_01cc;
					}
					object obj20 = obj17 + obj17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ r9_v5+8+v460 @ rcx_v20*8]");
					object obj21 = (nint)0 + (nint)19;
					object obj22 = obj21 << 4;
					obj23 = obj22 + num8;
					goto IL_01db;
				}
				nint num9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rax_v11 (Il2CppClass<System.Collections.Generic.ICollection`1<T>>)+12D]");
				object obj24 = (nint)0 & (nint)1;
				bool flag4 = obj24 == null;
				object obj25 = !flag4;
				nint num10 = 0;
				if (obj25 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				float z = vector.z / (float)obj26;
				((Vector3*)(nint)vector)->x = num11;
				((Vector3*)(nint)vector)->z = z;
				return vector;
				IL_01db:
				obj6 = obj23;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v457 @ rax_v17] (should have been resolved before IL gen)");
				if ((object)component == null)
				{
					break;
				}
				UnityEngine.Transform transform = component.transform;
				if ((object)transform == null)
				{
					break;
				}
				Vector3 position = transform.position;
				obj3++;
				float z2 = vector.z + position.z;
				float num12 = (float)obj27 + num11;
				((Vector3*)(nint)vector)->x = num11;
				((Vector3*)(nint)vector)->z = z2;
				num2 = num11;
				obj2 = obj3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public static void SortPolygonClockwise(ref List<Vector2> points)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass5_0();
		Vector2 centerPoint = GetCenterPoint(points);
		CS_0024_003C_003E8__locals3.center = centerPoint;
		Comparison<Vector2> comparison = (Vector2 A, Vector2 B) =>
		{
			//IL_00f5: Expected I, but got Obj
			//IL_00bf: Expected I4, but got I8
			object obj = default;
			double num = (double)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Extensions.GeometryExtensions+<>c__DisplayClass5_0)+14]");
			double y = num - 0.0;
			double x = (double)A - (double)CS_0024_003C_003E8__locals3.center;
			nint num2 = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			bool flag = (nint)0 < (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			bool flag2 = (nint)0 == 0;
			double num3 = Math.Atan2(y, x);
			object obj2 = default;
			double num4 = (double)obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Extensions.GeometryExtensions+<>c__DisplayClass5_0)+14]");
			double y2 = num4 - 0.0;
			double x2 = (double)B - (double)CS_0024_003C_003E8__locals3.center;
			double num5 = Math.Atan2(y2, x2);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 > (nint)0)
			{
				return -1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm0\"");
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return (flag4 & flag3) ? 1 : 0;
		};
		points.Sort(comparison);
	}

	public static bool IsPointBetweenTwoCircles(Vector2 circleCenter, float circleARadius, float circleBRadius, Vector2 point)
	{
		float num = default;
		if (!(circleBRadius > num))
		{
			if (!IsPointOutsideCircle(circleCenter, circleBRadius, point))
			{
				goto IL_0072;
			}
		}
		else if (!IsPointOutsideCircle(circleCenter, num, point))
		{
			goto IL_0072;
		}
		return IsPointInsideCircle(circleCenter, circleBRadius, point);
		IL_0072:
		return false;
	}

	public static bool IsPointInsideCircle(Vector2 center, float radius, Vector2 point)
	{
		//IL_001a: Expected Obj, but got VT
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Invalid comparison between F4 and Obj
		//IL_00b3: Invalid comparison between F4 and Obj
		//IL_00d1: Invalid comparison between F4 and I4
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj4 = point - center;
		object obj5 = obj * obj;
		object obj6 = obj4 * obj4;
		object obj7 = obj6 + obj5;
		float num = radius * radius;
		float num2 = (float)obj7 - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj8 = num2 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
		{
			float num3 = radius * radius;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
			float num4 = num3 - (float)obj7;
			bool flag2 = num4 == 0f;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		return true;
	}

	public static bool IsPointOutsideCircle(Vector2 center, float radius, Vector2 point)
	{
		//IL_001a: Expected Obj, but got VT
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Invalid comparison between F4 and Obj
		//IL_00b3: Invalid comparison between Obj and F4
		//IL_00d1: Invalid comparison between F4 and I4
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj4 = point - center;
		object obj5 = obj * obj;
		object obj6 = obj4 * obj4;
		object obj7 = obj6 + obj5;
		float num = radius * radius;
		float num2 = (float)obj7 - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj8 = num2 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
		{
			float num3 = radius * radius;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3);
			float num4 = (float)obj7 - num3;
			bool flag2 = num4 == 0f;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		return true;
	}

	public static bool IsPointInPolygon(Vector2 point, IReadOnlyList<Vector2> polygon)
	{
		//IL_03a5: Expected I4, but got Obj
		//IL_0062: Expected Obj, but got I4
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Expected Obj, but got Unknown
		//IL_0079: Expected Obj, but got I4
		//IL_0082: Expected Obj, but got I4
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected Obj, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Expected Obj, but got Unknown
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected Obj, but got Unknown
		//IL_0501: Expected I, but got Obj
		//IL_00f8: Expected I, but got Obj
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0097: Expected Obj, but got I
		//IL_00a0: Expected Obj, but got I4
		//IL_01f1: Expected Obj, but got I4
		//IL_023e: Expected Obj, but got I4
		//IL_014b: Expected Obj, but got I
		//IL_0154: Expected Obj, but got I4
		//IL_0334: Expected Obj, but got I
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected Obj, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_02b8: Invalid comparison between Obj and VT
		//IL_0377: Expected Obj, but got I
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected Obj, but got Unknown
		if (polygon != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			object obj = obj2 ^ obj2;
			object obj3 = obj2 & obj;
			bool flag = (nint)obj3 < 0;
			bool flag2 = (nint)obj2 < 0;
			bool flag3 = (nint)obj2 <= 0;
			object obj4 = 0;
			if (!flag3)
			{
				obj4 = 0;
				object obj5 = 0;
				object obj24 = default;
				object obj25 = default;
				object obj28 = default;
				object obj35 = default;
				object obj36 = default;
				do
				{
					nint num = (nint)polygon;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00d7;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
					object obj6 = 0;
					object obj7 = 0;
					while (true)
					{
						object obj8 = obj7 + obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r8_v13+v255 @ rax_v29*8]");
						if (0 == (nint)typeof(IReadOnlyList<Vector2>))
						{
							break;
						}
						obj7++;
						object obj9 = obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj9 < 0)
						{
							continue;
						}
						goto IL_00d7;
					}
					object obj10 = obj7 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r8_v13+8+v313 @ rcx_v24*8]");
					object obj11 = (nint)0 + (nint)19;
					object obj12 = obj11 << 4;
					object obj13 = obj12 + num;
					goto IL_00e6;
					IL_00e6:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ rax_v7] (should have been resolved before IL gen)");
					nint num2 = (nint)polygon;
					object obj14 = obj5 + 1;
					object obj15 = obj14 % obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_018b;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
					object obj16 = 0;
					object obj17 = 0;
					while (true)
					{
						object obj18 = obj17 + obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r8_v10+v356 @ rax_v20*8]");
						if (0 == (nint)typeof(IReadOnlyList<Vector2>))
						{
							break;
						}
						obj17++;
						object obj19 = obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj19 < 0)
						{
							continue;
						}
						goto IL_018b;
					}
					object obj20 = obj17 + obj17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r8_v10+8+v412 @ rcx_v18*8]");
					object obj21 = (nint)0 + (nint)19;
					object obj22 = obj21 << 4;
					object obj23 = obj22 + num2;
					goto IL_019a;
					IL_019a:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v409 @ rax_v11] (should have been resolved before IL gen)");
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
					object obj26 = obj24 - obj25;
					bool flag5 = obj26 == null;
					bool flag6 = !flag4;
					bool flag7 = !flag5;
					object obj27 = flag7 & flag6;
					bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
					object obj29 = obj28 - obj25;
					bool flag9 = obj29 == null;
					bool flag10 = !flag8;
					bool flag11 = !flag9;
					object obj30 = flag11 & flag10;
					bool flag12 = obj30 == obj27;
					object obj31 = obj24;
					if (!flag12)
					{
						object obj32 = obj24 - obj28;
						object obj33 = obj25 - obj28;
						object obj34 = obj33 / obj32;
						obj31 = obj35 - obj36;
						object obj37 = obj34 * obj31;
						object obj38 = obj37 + obj36;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj38) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref point))
						{
							obj4++;
						}
					}
					obj5++;
					object obj39 = obj5 - obj2;
					object obj40 = obj5 ^ obj2;
					object obj41 = obj5 ^ obj39;
					object obj42 = obj40 & obj41;
					flag = (nint)obj42 < 0;
					flag2 = (nint)obj39 < 0;
					continue;
					IL_018b:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_019a;
					IL_00d7:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_00e6;
				}
				while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2));
			}
			object obj43 = obj4 & 0x80000001L;
			if (flag2 != flag)
			{
				object obj44 = obj43 - 1;
				object obj45 = obj44 | -2;
				obj43 = obj45 + 1;
			}
			bool flag13 = obj43 == null;
			return !flag13;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool IsPointInPolygon(Vector2 point, IReadOnlyList<Vector2Int> polygon)
	{
		//IL_03cd: Expected I4, but got Obj
		//IL_0062: Expected Obj, but got I4
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected Obj, but got Unknown
		//IL_0079: Expected Obj, but got I4
		//IL_0082: Expected Obj, but got I4
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected Obj, but got Unknown
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected Obj, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_0529: Expected I, but got Obj
		//IL_00f8: Expected I, but got Obj
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0097: Expected Obj, but got I
		//IL_00a0: Expected Obj, but got I4
		//IL_01ff: Expected Obj, but got I4
		//IL_024c: Expected Obj, but got I4
		//IL_014b: Expected Obj, but got I
		//IL_0154: Expected Obj, but got I4
		//IL_035c: Expected Obj, but got I
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected Obj, but got Unknown
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected Obj, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected Obj, but got Unknown
		//IL_02bc: Invalid comparison between Obj and VT
		//IL_02ce: Expected Obj, but got I4
		//IL_02d7: Expected Obj, but got I4
		//IL_039f: Expected Obj, but got I
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected Obj, but got Unknown
		//IL_02fc: Expected Obj, but got I4
		//IL_0305: Expected Obj, but got I4
		if (polygon != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			object obj = obj2 ^ obj2;
			object obj3 = obj2 & obj;
			bool flag = (nint)obj3 < 0;
			bool flag2 = (nint)obj2 < 0;
			bool flag3 = (nint)obj2 <= 0;
			object obj4 = 0;
			if (!flag3)
			{
				obj4 = 0;
				object obj5 = 0;
				object obj25 = default;
				object obj26 = default;
				object obj29 = default;
				do
				{
					nint num = (nint)polygon;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2Int>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00d7;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2Int>>)+90]");
					object obj6 = 0;
					object obj7 = 0;
					while (true)
					{
						object obj8 = obj7 + obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r8_v14+v260 @ rax_v28*8]");
						if (0 == (nint)typeof(IReadOnlyList<Vector2Int>))
						{
							break;
						}
						obj7++;
						object obj9 = obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2Int>>)+126]");
						if ((nint)obj9 < 0)
						{
							continue;
						}
						goto IL_00d7;
					}
					object obj10 = obj7 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r8_v14+8+v318 @ rcx_v30*8]");
					object obj11 = (nint)0 + (nint)19;
					object obj12 = obj11 << 4;
					object obj13 = obj12 + num;
					goto IL_00e6;
					IL_00e6:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v315 @ rax_v7] (should have been resolved before IL gen)");
					nint num2 = (nint)polygon;
					object obj14 = obj5 + 1;
					object obj15 = obj14 % obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2Int>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_018b;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2Int>>)+90]");
					object obj16 = 0;
					object obj17 = 0;
					while (true)
					{
						object obj18 = obj17 + obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ r8_v11+v361 @ rax_v19*8]");
						if (0 == (nint)typeof(IReadOnlyList<Vector2Int>))
						{
							break;
						}
						obj17++;
						object obj19 = obj17;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2Int>>)+126]");
						if ((nint)obj19 < 0)
						{
							continue;
						}
						goto IL_018b;
					}
					object obj20 = obj17 + obj17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ r8_v11+8+v417 @ rcx_v24*8]");
					object obj21 = (nint)0 + (nint)19;
					object obj22 = obj21 << 4;
					object obj23 = obj22 + num2;
					goto IL_019a;
					IL_019a:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v414 @ rax_v11] (should have been resolved before IL gen)");
					object obj24 = obj25 >> 32;
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
					object obj27 = obj24 - obj26;
					bool flag5 = obj27 == null;
					bool flag6 = !flag4;
					bool flag7 = !flag5;
					object obj28 = flag7 & flag6;
					bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
					object obj30 = obj29 - obj26;
					bool flag9 = obj30 == null;
					bool flag10 = !flag8;
					bool flag11 = !flag9;
					object obj31 = flag11 & flag10;
					bool flag12 = obj31 == obj28;
					object obj32 = obj29;
					if (!flag12)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,r8d\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,ecx\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,ebx\"");
						object obj33 = obj26 / 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
						object obj34 = obj33 * 0;
						bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref point);
						object obj35 = 0;
						obj32 = 0;
						if (!flag13)
						{
							obj4++;
							obj35 = 0;
							obj32 = 0;
						}
					}
					obj5++;
					object obj36 = obj5 - obj2;
					object obj37 = obj5 ^ obj2;
					object obj38 = obj5 ^ obj36;
					object obj39 = obj37 & obj38;
					flag = (nint)obj39 < 0;
					flag2 = (nint)obj36 < 0;
					continue;
					IL_018b:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_019a;
					IL_00d7:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_00e6;
				}
				while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2));
			}
			object obj40 = obj4 & 0x80000001L;
			if (flag2 != flag)
			{
				object obj41 = obj40 - 1;
				object obj42 = obj41 | -2;
				obj40 = obj42 + 1;
			}
			bool flag14 = obj40 == null;
			return !flag14;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool IsPathInPolygon(IReadOnlyList<Vector2> path, IReadOnlyList<Vector2> polygon)
	{
		//IL_0090: Expected Obj, but got I4
		//IL_0099: Expected Obj, but got I4
		//IL_0078: Expected I4, but got Obj
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		bool flag = path == null;
		object obj = 0;
		object obj2 = 0;
		if (flag)
		{
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		object obj3 = default;
		Vector2 point = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			if (!IsPointInPolygon(point, polygon))
			{
				obj2++;
				obj = obj2;
				continue;
			}
			return true;
		}
		return false;
	}

	public static bool IsPointBetweenTwoParallelLines(Vector2 lineA1, Vector2 lineA2, Vector2 lineB1, Vector2 lineB2, Vector2 M)
	{
		//IL_001a: Expected Obj, but got VT
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0068: Expected Obj, but got VT
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c7: Invalid comparison between F4 and Obj
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		//IL_0111: Invalid comparison between F4 and Obj
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj4 = lineA2 - lineA1;
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		object obj8 = obj / obj4;
		object obj10 = default;
		object obj9 = obj10 - lineA1;
		object obj11 = obj10 - lineB1;
		object obj12 = obj8 * obj9;
		object obj13 = lineB2 - lineB1;
		object obj14 = obj12 + obj3;
		object obj15 = obj5 / obj13;
		object obj16 = obj15 * obj11;
		object obj18 = default;
		object obj17 = obj14 - obj18;
		object obj19 = obj16 + obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj20 = obj17 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
		{
			object obj21 = obj19 - obj18;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj22 = obj21 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22))
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19);
				object obj23 = obj14;
				if (!flag)
				{
					obj23 = obj19;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23))
				{
					return false;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
				{
					obj14 = obj19;
				}
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
				return !flag2;
			}
		}
		return true;
	}

	public static bool IsLeftPointToLine(Vector2 lineA, Vector2 lineB, Vector2 c, bool isLeft)
	{
		//IL_000d: Expected Obj, but got VT
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002b: Invalid comparison between F4 and Obj
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00b4: Invalid comparison between F4 and Obj
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_016d: Expected Obj, but got VT
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_01b2: Invalid comparison between F4 and Obj
		//IL_004c: Expected Obj, but got VT
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_006a: Invalid comparison between F4 and Obj
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00f3: Invalid comparison between F4 and Obj
		//IL_01e3: Expected Obj, but got VT
		//IL_01fd: Expected Obj, but got VT
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		object obj = c - lineA;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj2 = obj & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			object obj3 = c - lineB;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = obj3 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				goto IL_02cc;
			}
		}
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj8 = obj5 & 0;
		object obj10 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
		{
			object obj9 = obj6 - obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj11 = obj9 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				goto IL_02cc;
			}
		}
		object obj12 = c * obj7;
		object obj13 = c * obj10;
		object obj14 = obj10 * lineA;
		object obj15 = obj12 - obj13;
		object obj16 = obj7 * lineB;
		object obj17 = obj15 + obj14;
		object obj18 = lineA - lineB;
		object obj19 = obj17 - obj16;
		object obj20 = obj19 / obj18;
		object obj21 = obj20 - obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj22 = obj21 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22))
		{
			object obj23 = obj6 - obj7;
			object obj24 = lineB - lineA;
			object obj25 = obj10 - obj7;
			object obj26 = c - lineA;
			object obj27 = obj23 * obj24;
			object obj28 = obj25 * obj26;
			object obj29 = obj27 - obj28;
			if (!isLeft)
			{
				bool flag = 0 < (nint)obj29;
				object obj30 = 0 - obj29;
				bool flag2 = obj30 == null;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
			bool flag5 = (nint)obj29 < 0;
			bool flag6 = obj29 == null;
			bool flag7 = !flag5;
			bool flag8 = !flag6;
			return flag8 & flag7;
		}
		goto IL_02cc;
		IL_02cc:
		return true;
	}

	public static bool IsLeftPointToLineCheap(Vector2 lineA, Vector2 lineB, Vector2 c, bool isLeft)
	{
		//IL_000d: Expected Obj, but got VT
		//IL_0041: Expected Obj, but got VT
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		object obj = lineB - lineA;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj6 = default;
		object obj5 = obj6 - obj4;
		object obj7 = obj2 * obj;
		object obj8 = c - lineA;
		object obj9 = obj5 * obj8;
		object obj10 = obj7 - obj9;
		if (!isLeft)
		{
			bool flag = 0 < (nint)obj10;
			object obj11 = 0 - obj10;
			bool flag2 = obj11 == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		bool flag5 = (nint)obj10 < 0;
		bool flag6 = obj10 == null;
		bool flag7 = !flag5;
		bool flag8 = !flag6;
		return flag8 & flag7;
	}

	public static bool IsPointOnInfiniteLine(Vector2 lineA, Vector2 lineB, Vector2 c)
	{
		//IL_000d: Expected Obj, but got VT
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002b: Invalid comparison between F4 and Obj
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00b4: Invalid comparison between F4 and Obj
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_0149: Expected Obj, but got VT
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01b5: Invalid comparison between F4 and Obj
		//IL_004c: Expected Obj, but got VT
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_006a: Invalid comparison between F4 and Obj
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00f3: Invalid comparison between F4 and Obj
		object obj = c - lineA;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj2 = obj & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			object obj3 = c - lineB;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = obj3 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				goto IL_0107;
			}
		}
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj8 = obj5 & 0;
		object obj10 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
		{
			object obj9 = obj6 - obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj11 = obj9 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				goto IL_0107;
			}
		}
		object obj12 = obj7 * lineB;
		object obj13 = obj7 * c;
		object obj14 = obj10 * lineA;
		object obj15 = lineA - lineB;
		object obj16 = obj10 * c;
		object obj17 = obj13 - obj16;
		object obj18 = obj17 + obj14;
		object obj19 = obj18 - obj12;
		object obj20 = obj19 / obj15;
		object obj21 = obj20 - obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj22 = obj21 & 0;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22);
		return !flag;
		IL_0107:
		return true;
	}

	public static Vector2 GetPerpendicular(Vector2 from, Vector2 to, float side = 1f)
	{
		Vector2 result = default;
		return result;
	}

	public static Vector2 GetThirdTrianglePoint(Vector2 A, Vector2 B, float AC, float BC)
	{
		//IL_00a6: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B7A0");
		float num = BC * BC;
		float num2 = AC * AC;
		object obj2 = default;
		object obj = obj2 * obj2;
		float num3 = (float)obj + num2;
		object obj3 = obj2 + obj2;
		float num4 = num3 - num;
		float num5 = (float)obj3 * AC;
		float num6 = num4 / num5;
		float num7 = num6 * num6;
		float num8 = 1f - num7;
		if (!(0f > num8))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
		}
		Vector2 result = default;
		return result;
	}

	public static int FindLineCircleIntersections(Vector2 circleCenter, float radius, Vector2 point1, Vector2 point2, out Vector2 intersection1, out Vector2 intersection2)
	{
		//IL_01cf: Expected Obj, but got VT
		//IL_01e9: Expected Obj, but got VT
		//IL_0253: Expected Obj, but got VT
		//IL_0031: Invalid comparison between I4 and F4
		//IL_0058: Invalid comparison between F4 and I4
		//IL_009b: Expected I, but got Obj
		object obj = point1 - circleCenter;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = point2 - point1;
		object obj7 = default;
		object obj6 = obj7 - obj3;
		float num = radius * radius;
		object obj8 = obj * obj;
		object obj9 = obj5 * obj5;
		object obj10 = obj6 * obj6;
		object obj11 = obj2 * obj6;
		object obj12 = obj10 + obj9;
		object obj13 = point1 - circleCenter;
		object obj14 = obj13 * obj5;
		object obj15 = obj11 + obj14;
		object obj16 = obj3 - obj4;
		object obj17 = obj15 + obj15;
		object obj18 = obj16 * obj16;
		object obj19 = obj8 + obj18;
		object obj20 = obj17 * obj17;
		float num2 = (float)obj12 * 4f;
		float num3 = (float)obj19 - num;
		float num4 = num3 * num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
		float num5 = (float)obj20 - num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183928F75]");
		object obj22 = default;
		object obj21;
		object obj23;
		if ((nint)0 < (nint)0 && !(0f > num5))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180590900h\"");
			if (num5 == 0f)
			{
				obj21 = obj22;
				obj23 = obj22;
				return 1;
			}
			nint num6 = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm15,xmm1\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v3 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
			}
			else
			{
				double num7 = Math.Sqrt(num5);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm15\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm7,xmm9\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm0,xmm2\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
			obj21 = obj22;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm1\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v3 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm1\"");
			}
			else
			{
				double num8 = Math.Sqrt(num5);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm7,xmm0\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm7,xmm0\"");
			obj23 = obj22;
			return 2;
		}
		obj21 = obj22;
		obj23 = obj22;
		return 0;
	}

	public static bool FindLinesIntersection(Vector2 startLineA, Vector2 endLineA, Vector2 startLineB, Vector2 endLineB, out Vector2 intersection, bool excludeSharedEndPoints = false)
	{
		//IL_002c: Expected Obj, but got I4
		//IL_01fa: Expected Obj, but got VT
		//IL_0208: Expected I, but got Obj
		//IL_0222: Expected Obj, but got VT
		//IL_023f: Expected Obj, but got I
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected Obj, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected Obj, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected Obj, but got Unknown
		//IL_041b: Invalid comparison between F4 and I
		//IL_0063: Expected Obj, but got VT
		//IL_0093: Invalid comparison between F4 and Obj
		//IL_043f: Invalid comparison between F4 and Obj
		//IL_02b2: Expected Obj, but got I4
		//IL_02c7: Expected F4, but got I
		//IL_00bf: Expected Obj, but got VT
		//IL_00fc: Invalid comparison between F4 and Obj
		//IL_02d9: Expected Obj, but got VT
		//IL_0128: Expected Obj, but got VT
		//IL_0165: Invalid comparison between F4 and Obj
		//IL_0374: Invalid comparison between Obj and F4
		//IL_019e: Expected Obj, but got VT
		//IL_01ce: Invalid comparison between F4 and Obj
		//IL_03ae: Invalid comparison between Obj and F4
		object obj = 0;
		object obj2 = default;
		if (obj2 == null)
		{
			goto IL_01ed;
		}
		object obj4 = default;
		object obj5 = default;
		object obj3 = obj4 - obj5;
		object obj6 = startLineA - startLineB;
		object obj7 = obj3 * obj3;
		object obj8 = obj6 * obj6;
		object obj9 = obj7 + obj8;
		object obj12 = default;
		object obj18 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0000001E-06f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
		{
			object obj10 = startLineA - endLineB;
			object obj11 = obj4 - obj12;
			object obj13 = obj10 * obj10;
			object obj14 = obj11 * obj11;
			object obj15 = obj14 + obj13;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0000001E-06f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
			{
				object obj16 = endLineA - startLineB;
				object obj17 = obj18 - obj5;
				object obj19 = obj16 * obj16;
				object obj20 = obj17 * obj17;
				object obj21 = obj20 + obj19;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0000001E-06f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21))
				{
					object obj22 = obj18 - obj12;
					object obj23 = endLineA - endLineB;
					object obj24 = obj22 * obj22;
					object obj25 = obj23 * obj23;
					object obj26 = obj24 + obj25;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0000001E-06f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26))
					{
						goto IL_01ed;
					}
				}
			}
		}
		goto IL_03d8;
		IL_01ed:
		object obj27 = endLineB - startLineB;
		nint num = (nint)typeof(Mathf);
		object obj28 = obj12 - obj5;
		object obj29 = endLineA - startLineA;
		object obj30 = obj18 - obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v7 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj31 = 0;
		object obj32 = obj28 * obj29;
		object obj33 = obj27 * obj30;
		object obj34 = obj32 - obj33;
		object obj35 = 0 - obj34;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj36 = obj34 & 0;
		if ((nint)obj36 < 0)
		{
			obj36 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj37 = obj35 & 0;
		float num2 = (float)obj36 * 1E-06f;
		float num3 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v4+4]");
		if (num3 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v4+4]");
			num2 = 0f;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj37))
		{
			object obj38 = startLineB - startLineA;
			object obj39 = obj5 - obj4;
			object obj40 = obj28 * obj38;
			object obj41 = obj27 * obj39;
			object obj42 = obj30 * obj38;
			object obj43 = obj40 - obj41;
			object obj44 = obj29 * obj39;
			object obj45 = obj42 - obj44;
			object obj46 = obj43 / obj34;
			object obj47 = obj45 / obj34;
			if (0 <= (nint)obj46 && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj46) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) && 0 <= (nint)obj47 && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj47) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f))
			{
				object obj48 = default;
				obj = obj48;
				return true;
			}
		}
		goto IL_03d8;
		IL_03d8:
		return false;
	}

	public unsafe static bool FindLinePolygonIntersections(List<Vector2> sortedPolygon, Vector2 lineStart, Vector2 lineEnd, out List<Vector2> intersections)
	{
		//IL_01ff: Expected I4, but got Obj
		//IL_0058: Expected Obj, but got I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected I4, but got Unknown
		//IL_0174: Expected Obj, but got I
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected I4, but got Unknown
		List<Vector2> list = new List<Vector2>();
		ref List<Vector2> reference = ref *(List<Vector2>*)list;
		if (sortedPolygon != null)
		{
			int num = 0;
			int num2 = 0;
			ref Vector2 intersection = default;
			bool excludeSharedEndPoints = default;
			Vector2 item = default;
			while (true)
			{
				int num3 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sortedPolygon @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if ((nint)num3 < (nint)0)
				{
					Vector2 startLineA = sortedPolygon.get_Item(num);
					object obj = num + 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sortedPolygon @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
					int index = obj % 0;
					Vector2 endLineA = sortedPolygon.get_Item(index);
					if (FindLinesIntersection(startLineA, endLineA, lineStart, lineEnd, out intersection, excludeSharedEndPoints) && !ListExtensions.ContainsApproximate(intersections, item))
					{
						if (intersections == null)
						{
							break;
						}
						intersections.Add(item);
					}
					num++;
					num2 = num;
					continue;
				}
				List<Vector2> list2 = intersections;
				if (intersections == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rax_v10 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rax_v10 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				object obj2 = num4 ^ 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rax_v10 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				int num5 = 0 & obj2;
				bool flag = num5 < 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rax_v10 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				bool flag2 = (nint)0 < (nint)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rax_v10 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				bool flag3 = (nint)0 == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static bool FindLinePolygonIntersection(List<Vector2> sortedPolygon, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, bool excludeSharedEndPoints = false)
	{
		//IL_0103: Expected I4, but got Obj
		//IL_0053: Expected Obj, but got I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		if (sortedPolygon != null)
		{
			int num = 0;
			int num2 = 0;
			ref Vector2 intersection2 = default;
			bool excludeSharedEndPoints2 = default;
			object obj2 = default;
			ref Vector2 reference;
			while (true)
			{
				int num3 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sortedPolygon @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if ((nint)num3 >= (nint)0)
				{
					break;
				}
				Vector2 startLineA = sortedPolygon.get_Item(num);
				object obj = num + 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sortedPolygon @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				int index = obj % 0;
				Vector2 endLineA = sortedPolygon.get_Item(index);
				if (!FindLinesIntersection(startLineA, endLineA, lineStart, lineEnd, out intersection2, excludeSharedEndPoints2))
				{
					num++;
					num2 = num;
					continue;
				}
				reference = ref *(Vector2*)obj2;
				return true;
			}
			reference = ref *(Vector2*)null;
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static bool FindLinePathIntersection(List<Vector2> path, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, bool excludeSharedEndPoints = false)
	{
		//IL_00ee: Expected I4, but got Obj
		//IL_0104: Expected Obj, but got I
		if (path != null)
		{
			int num = 0;
			int num2 = 0;
			ref Vector2 intersection2 = default;
			bool excludeSharedEndPoints2 = default;
			object obj2 = default;
			ref Vector2 reference;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				object obj = -1;
				if (num2 >= (nint)obj)
				{
					break;
				}
				Vector2 startLineA = path.get_Item(num);
				int index = num + 1;
				Vector2 endLineA = path.get_Item(index);
				if (!FindLinesIntersection(startLineA, endLineA, lineStart, lineEnd, out intersection2, excludeSharedEndPoints2))
				{
					num++;
					num2 = num;
					continue;
				}
				reference = ref *(Vector2*)obj2;
				return true;
			}
			reference = ref *(Vector2*)null;
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static bool FindLinePathIntersection(List<Vector2> path, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, out Vector2 segmentStart, out Vector2 segmentEnd, bool excludeSharedEndPoints = false)
	{
		//IL_0110: Expected I4, but got Obj
		//IL_0126: Expected Obj, but got I
		//IL_00e2: Expected Obj, but got I4
		//IL_00eb: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got VT
		//IL_0079: Expected Obj, but got VT
		//IL_0096: Expected VT, but got Obj
		if (path != null)
		{
			int num = 0;
			int num2 = 0;
			ref Vector2 intersection2 = default;
			bool excludeSharedEndPoints2 = default;
			object obj4 = default;
			object obj3;
			object obj2;
			ref Vector2 reference;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				object obj = -1;
				if (num2 >= (nint)obj)
				{
					break;
				}
				Vector2 vector = path.get_Item(num);
				int index = num + 1;
				obj2 = vector;
				Vector2 vector2 = path.get_Item(index);
				obj3 = vector2;
				if (!FindLinesIntersection((Vector2)obj2, vector2, lineStart, lineEnd, out intersection2, excludeSharedEndPoints2))
				{
					num++;
					num2 = num;
					continue;
				}
				reference = ref *(Vector2*)obj4;
				return true;
			}
			obj3 = 0;
			obj2 = 0;
			reference = ref *(Vector2*)null;
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static Vector3 ClosestPointOutsideBounds(Vector3 point, Bounds bounds)
	{
		//IL_044b: Expected VT, but got Obj
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_0265: Expected Obj, but got I8
		//IL_0277: Expected Obj, but got I4
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected Obj, but got Unknown
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected Obj, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Expected Obj, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected Obj, but got Unknown
		//IL_03a0: Expected F4, but got I
		//IL_039b: Expected native int or pointer, but got VT
		//IL_03b5: Expected F4, but got I
		//IL_03b0: Expected native int or pointer, but got VT
		float num = (float)bounds.m_Center - (float)bounds.m_Extents;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+8]");
		float num2 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+14]");
		float num3 = num2 - 0f;
		float num4 = (float)bounds.m_Extents + (float)bounds.m_Center;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+14]");
		float num5 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+8]");
		float num6 = num5 + 0f;
		Vector3[] array = new Vector3[4];
		if (array.Length > 0)
		{
			float z = point.z;
			_ = point.y;
			if (num3 > point.z)
			{
				z = num3;
			}
			else if (point.z > num6)
			{
				z = num6;
			}
			if (array.Length > 0 && array.Length > 1)
			{
				float z2 = point.z;
				_ = point.y;
				if (num3 > point.z)
				{
					z2 = num3;
				}
				else if (point.z > num6)
				{
					z2 = num6;
				}
				if (array.Length > 1)
				{
					float x = point.x;
					if (num > point.x)
					{
						x = num;
					}
					else if (point.x > num4)
					{
						x = num4;
					}
					if (array.Length > 2)
					{
						_ = point.y;
						if (!(num > point.x))
						{
							if (point.x > num4)
							{
								num = num4;
							}
							else
							{
								num = point.x;
							}
						}
						if (array.Length > 3)
						{
							_ = point.y;
							object obj = array + 32;
							object obj2 = 4294967295L;
							float num7 = -1f;
							object obj3 = 0;
							object obj5 = default;
							Vector3 vector = default;
							while ((nint)obj3 < array.Length)
							{
								float num8 = (float)obj - point.x;
								object obj4 = obj5 - obj5;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rcx_v6+8]");
								object obj6 = 0 - point.z;
								float num9 = num8 * num8;
								object obj7 = obj4 * obj4;
								object obj8 = obj6 * obj6;
								float num10 = (float)obj7 + num9;
								float num11 = num10 + (float)obj8;
								if (obj3 == null || num7 > num11)
								{
									obj2 = obj3;
									num7 = num11;
								}
								obj3++;
								obj += 12;
								if ((nint)obj3 >= 4)
								{
									if ((nint)obj2 >= array.Length)
									{
										break;
									}
									object obj9 = obj2 * 2;
									object obj10 = obj2 + obj9;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rax_v2 (UnityEngine.Vector3[])+20+v525 @ rax_v10*4]");
									((Vector3*)(nint)vector)->x = 0f;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rax_v2 (UnityEngine.Vector3[])+28+v525 @ rax_v10*4]");
									((Vector3*)(nint)vector)->z = 0f;
									return vector;
								}
							}
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (Vector3)ex;
	}

	public static bool RaySphereIntersection(Vector3 ray_pos, Vector3 ray_dir, Vector3 spos, float r, out float tResult)
	{
		//IL_0120: Invalid comparison between F4 and I4
		//IL_014f: Invalid comparison between I4 and F4
		//IL_0140: Expected Obj, but got I4
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		//IL_0176: Expected F4, but got I4
		//IL_024b: Invalid comparison between F4 and I4
		//IL_026b: Invalid comparison between F4 and I4
		//IL_027a: Invalid comparison between F4 and I4
		//IL_0288: Expected Obj, but got F4
		float num = ray_pos.x - spos.x;
		float num2 = ray_pos.z - spos.z;
		float num3 = num * ray_dir.x;
		object obj2 = default;
		object obj = obj2 - obj2;
		float num4 = r * r;
		float num5 = num * num;
		object obj3 = obj * obj;
		object obj4 = obj * obj2;
		float num6 = (float)obj3 + num5;
		float num7 = (float)obj4 + num3;
		float num8 = num2 * ray_dir.z;
		float num9 = num2 * num2;
		float num10 = num7 + num8;
		float num11 = num6 + num9;
		float num12 = num10 * num10;
		float num13 = num11 - num4;
		float num14 = num12 - num13;
		object obj5;
		if (num14 < 0f)
		{
			obj5 = 0;
			return false;
		}
		float num15;
		if (!(0f > num14))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
			num15 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			num15 = num14;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj6 = num10 ^ 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj7 = num10 ^ 0;
		float num16 = (float)obj6 - num15;
		float num17 = (float)obj7 + num15;
		bool flag = !(num17 > num16);
		float num18 = num17;
		if (!flag)
		{
			num18 = num16;
		}
		if (num18 < 0f)
		{
			bool flag2 = !(num17 < num16);
			num18 = num17;
			if (!flag2)
			{
				num18 = num16;
			}
		}
		bool flag3 = num18 < 0f;
		bool flag4 = num18 == 0f;
		obj5 = num18;
		bool flag5 = !flag3;
		bool flag6 = !flag4;
		return flag6 & flag5;
	}

	private static bool AreRaysIntersect(Vector2 point1, Vector2 direction1, Vector2 point2, Vector2 direction2, out Vector2 intersection)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0045: Invalid comparison between F4 and Obj
		object obj2 = default;
		object obj = direction2 * obj2;
		object obj4 = default;
		object obj3 = obj4 * direction1;
		object obj5 = obj3 - obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj6 = obj5 & 0;
		object obj8 = default;
		object obj7;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-06f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
		{
			obj7 = obj8;
			return true;
		}
		obj7 = obj8;
		return false;
	}

	private static Vector2 PerpendicularCounterClockWise(Vector2 vector)
	{
		Vector2 result = default;
		return result;
	}

	public static float CalculatePolygonArea(IReadOnlyList<Vector2> orderedPoints)
	{
		//IL_0283: Expected F4, but got I4
		//IL_0035: Expected Obj, but got I4
		//IL_003e: Expected Obj, but got I4
		//IL_02f9: Expected I, but got Obj
		//IL_00b4: Expected I, but got Obj
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_0053: Expected Obj, but got I
		//IL_005c: Expected Obj, but got I4
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_0107: Expected Obj, but got I
		//IL_0110: Expected Obj, but got I4
		//IL_020b: Expected Obj, but got I
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		//IL_024e: Expected Obj, but got I
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if ((nint)obj >= 3)
		{
			object obj2 = 0;
			object obj3 = 0;
			object obj23 = default;
			object obj24 = default;
			object obj26 = default;
			object obj27 = default;
			do
			{
				nint num = (nint)orderedPoints;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v196 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0093;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v196 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
				object obj4 = 0;
				object obj5 = 0;
				while (true)
				{
					object obj6 = obj5 + obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ r8_v12+v216 @ rax_v27*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector2>))
					{
						break;
					}
					obj5++;
					object obj7 = obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v196 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)obj7 < 0)
					{
						continue;
					}
					goto IL_0093;
				}
				object obj8 = obj5 + obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ r8_v12+8+v274 @ rcx_v22*8]");
				object obj9 = (nint)0 + (nint)19;
				object obj10 = obj9 << 4;
				object obj11 = obj10 + num;
				goto IL_00a2;
				IL_00a2:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v271 @ rax_v8] (should have been resolved before IL gen)");
				nint num2 = (nint)orderedPoints;
				object obj12 = obj2 + 1;
				object obj13 = obj12 % obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0147;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
				object obj14 = 0;
				object obj15 = 0;
				while (true)
				{
					object obj16 = obj15 + obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r8_v9+v317 @ rax_v18*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector2>))
					{
						break;
					}
					obj15++;
					object obj17 = obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)obj17 < 0)
					{
						continue;
					}
					goto IL_0147;
				}
				object obj18 = obj15 + obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r8_v9+8+v373 @ rcx_v16*8]");
				object obj19 = (nint)0 + (nint)19;
				object obj20 = obj19 << 4;
				object obj21 = obj20 + num2;
				goto IL_0156;
				IL_0156:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v370 @ rax_v12] (should have been resolved before IL gen)");
				obj2++;
				object obj22 = obj23 * obj24;
				object obj25 = obj26 * obj27;
				object obj28 = obj22 - obj25;
				obj3 += obj28;
				continue;
				IL_0147:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_0156;
				IL_0093:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_00a2;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj));
			object obj29 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj30 = obj29 & 0;
			return (float)obj30 * 0.5f;
		}
		Debug.LogWarning("A polygon must have at least 3 points.");
		return 0f;
	}

	public static float CalculatePolygonArea(IReadOnlyList<Vector3> orderedPoints)
	{
		//IL_0293: Expected F4, but got I4
		//IL_0035: Expected Obj, but got I4
		//IL_003e: Expected Obj, but got I4
		//IL_0309: Expected I, but got Obj
		//IL_00b4: Expected I, but got Obj
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_0053: Expected Obj, but got I
		//IL_005c: Expected Obj, but got I4
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		//IL_0107: Expected Obj, but got I
		//IL_0110: Expected Obj, but got I4
		//IL_021b: Expected Obj, but got I
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_025e: Expected Obj, but got I
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if ((nint)obj >= 3)
		{
			object obj2 = 0;
			object obj3 = 0;
			object obj23 = default;
			object obj25 = default;
			do
			{
				nint num = (nint)orderedPoints;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0093;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+90]");
				object obj4 = 0;
				object obj5 = 0;
				while (true)
				{
					object obj6 = obj5 + obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r8_v12+v222 @ rax_v27*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector3>))
					{
						break;
					}
					obj5++;
					object obj7 = obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)obj7 < 0)
					{
						continue;
					}
					goto IL_0093;
				}
				object obj8 = obj5 + obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r8_v12+8+v280 @ rcx_v22*8]");
				object obj9 = (nint)0 + (nint)19;
				object obj10 = obj9 << 4;
				object obj11 = obj10 + num;
				goto IL_00a2;
				IL_00a2:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v277 @ rax_v8] (should have been resolved before IL gen)");
				nint num2 = (nint)orderedPoints;
				object obj12 = obj2 + 1;
				object obj13 = obj12 % obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v299 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0147;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v299 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+90]");
				object obj14 = 0;
				object obj15 = 0;
				while (true)
				{
					object obj16 = obj15 + obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r8_v9+v327 @ rax_v18*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector3>))
					{
						break;
					}
					obj15++;
					object obj17 = obj15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v299 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)obj17 < 0)
					{
						continue;
					}
					goto IL_0147;
				}
				object obj18 = obj15 + obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r8_v9+8+v383 @ rcx_v16*8]");
				object obj19 = (nint)0 + (nint)19;
				object obj20 = obj19 << 4;
				object obj21 = obj20 + num2;
				goto IL_0156;
				IL_0156:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v380 @ rax_v12] (should have been resolved before IL gen)");
				obj2++;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v13+8]");
				object obj22 = 0 * obj23;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v298 @ rax_v9+8]");
				object obj24 = obj25 * 0;
				object obj26 = obj22 - obj24;
				obj3 += obj26;
				continue;
				IL_0147:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_0156;
				IL_0093:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_00a2;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj));
			object obj27 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj28 = obj27 & 0;
			return (float)obj28 * 0.5f;
		}
		Debug.LogWarning("A polygon must have at least 3 points.");
		return 0f;
	}

	public unsafe static void SplitPathAtPoint(List<Vector2> path, Vector2 intersectionPoint, out List<Vector2> firstHalf, out List<Vector2> secondHalf)
	{
		//IL_0189: Expected Obj, but got I
		List<Vector2> list = new List<Vector2>();
		ref List<Vector2> reference = ref *(List<Vector2>*)list;
		List<Vector2> list2 = new List<Vector2>();
		ref List<Vector2> reference2 = ref *(List<Vector2>*)list2;
		int num = 0;
		int num2 = 0;
		int num3;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			object obj = -1;
			if (num2 < (nint)obj)
			{
				Vector2 vector = path.get_Item(num);
				int index = num + 1;
				Vector2 b = path.get_Item(index);
				firstHalf.Add(vector);
				if (!IsPointOnLine(vector, b, intersectionPoint))
				{
					num++;
					num2 = num;
					continue;
				}
				firstHalf.Add(intersectionPoint);
				secondHalf.Add(intersectionPoint);
				num3 = num + 1;
				break;
			}
			List<Vector2> list3 = new List<Vector2>(path);
			reference = ref *(List<Vector2>*)list3;
			List<Vector2> list4 = new List<Vector2>();
			reference2 = ref *(List<Vector2>*)list4;
			return;
		}
		while (true)
		{
			int num4 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			if ((nint)num4 < (nint)0)
			{
				Vector2 item = path.get_Item(num3);
				secondHalf.Add(item);
				num3++;
				continue;
			}
			break;
		}
	}

	public unsafe static void SplitPathAtPoint(List<Vector2> path, Vector2 intersectionPoint, Vector2 origin, out List<Vector2> closerToOriginPathHalf, out List<Vector2> furtherFromOriginPathHalf)
	{
		//IL_034d: Expected Obj, but got I
		//IL_0091: Expected Obj, but got VT
		//IL_0118: Expected Obj, but got VT
		//IL_021d: Expected Obj, but got VT
		List<Vector2> list = new List<Vector2>();
		List<Vector2> list2 = new List<Vector2>();
		list2._002Ector();
		float num = 3.4028235E+38f;
		int num2 = 0;
		int num3 = 0;
		object obj4 = default;
		object obj5 = default;
		object obj10 = default;
		float num7;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			object obj = -1;
			if (num3 < (nint)obj)
			{
				Vector2 vector = path.get_Item(num2);
				int index = num2 + 1;
				Vector2 b = path.get_Item(index);
				list.Add(vector);
				object obj2 = vector - origin;
				object obj3 = obj4 - obj5;
				object obj6 = obj2 * obj2;
				object obj7 = obj3 * obj3;
				float num4 = (float)obj7 + (float)obj6;
				if (!(num4 > num))
				{
					num = num4;
				}
				if (!IsPointOnLine(vector, b, intersectionPoint))
				{
					num2++;
					num3 = num2;
					continue;
				}
				object obj8 = intersectionPoint - origin;
				object obj9 = obj10 - obj5;
				list.Add(intersectionPoint);
				object obj11 = obj9 * obj9;
				object obj12 = obj8 * obj8;
				float num5 = (float)obj11 + (float)obj12;
				if (!(num5 > num))
				{
					num = num5;
				}
				list2.Add(intersectionPoint);
				object obj13 = obj8 * obj8;
				object obj14 = obj9 * obj9;
				float num6 = (float)obj13 + (float)obj14;
				bool flag = num6 > 3.4028235E+38f;
				num7 = 3.4028235E+38f;
				if (!flag)
				{
					num7 = num6;
				}
				break;
			}
			List<Vector2> list3 = new List<Vector2>(path);
			ref List<Vector2> reference = ref *(List<Vector2>*)list3;
			List<Vector2> list4 = new List<Vector2>();
			object obj15 = list4;
			return;
		}
		int num8 = num2 + 1;
		while (true)
		{
			int num9 = num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			if ((nint)num9 >= (nint)0)
			{
				break;
			}
			Vector2 vector2 = path.get_Item(num8);
			list2.Add(vector2);
			object obj16 = vector2 - origin;
			object obj17 = obj4 - obj5;
			object obj18 = obj16 * obj16;
			object obj19 = obj17 * obj17;
			float num10 = (float)obj19 + (float)obj18;
			if (!(num10 > num7))
			{
				num7 = num10;
			}
			num8++;
		}
		if (num7 < num)
		{
			ref List<Vector2> reference = ref *(List<Vector2>*)list2;
			object obj15 = list;
		}
		else
		{
			ref List<Vector2> reference = ref *(List<Vector2>*)list;
			object obj15 = list2;
		}
	}

	public static bool IsPointOnLine(Vector2 a, Vector2 b, Vector2 p)
	{
		//IL_000d: Expected Obj, but got VT
		//IL_0027: Expected Obj, but got VT
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0079: Invalid comparison between Obj and F4
		object obj = p - a;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = b - a;
		object obj7 = default;
		object obj6 = obj7 - obj4;
		object obj8 = obj2 * obj5;
		object obj9 = obj * obj6;
		object obj10 = obj8 - obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj11 = obj10 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.0001f))
		{
			object obj12 = obj2 * obj6;
			object obj13 = obj * obj5;
			object obj14 = obj12 + obj13;
			if (0 <= (nint)obj14)
			{
				object obj15 = obj6 * obj6;
				object obj16 = obj5 * obj5;
				object obj17 = obj15 + obj16;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17);
				object obj18 = obj14 - obj17;
				bool flag2 = obj18 == null;
				return flag | flag2;
			}
		}
		return false;
	}

	public static float CalculateLength(IList<Vector2> points)
	{
		//IL_0486: Expected F4, but got I4
		//IL_0035: Expected F4, but got I4
		//IL_003e: Expected Obj, but got I4
		//IL_0047: Expected Obj, but got I4
		//IL_05dd: Expected I, but got Obj
		//IL_005c: Expected Obj, but got I
		//IL_0065: Expected Obj, but got I4
		//IL_00dc: Expected I, but got Obj
		//IL_0351: Expected Obj, but got I
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_017d: Expected I, but got Obj
		//IL_0114: Expected Obj, but got I
		//IL_011d: Expected Obj, but got I4
		//IL_0216: Expected I, but got Obj
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_01b5: Expected Obj, but got I
		//IL_01be: Expected Obj, but got I4
		//IL_0394: Expected Obj, but got I
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_0269: Expected Obj, but got I
		//IL_0272: Expected Obj, but got I4
		//IL_03d7: Expected Obj, but got I
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected Obj, but got Unknown
		//IL_05a7: Expected I, but got Obj
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_041a: Expected Obj, but got I
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected Obj, but got Unknown
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected Obj, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected Obj, but got Unknown
		//IL_0321: Expected F8, but got I4
		if (points != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if ((nint)obj >= 2)
			{
				float num = 0f;
				object obj2 = 0;
				object obj3 = 0;
				object obj13 = default;
				object obj21 = default;
				object obj31 = default;
				object obj41 = default;
				object obj42 = default;
				object obj44 = default;
				object obj45 = default;
				while (true)
				{
					nint num2 = (nint)points;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_009c;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+90]");
					object obj4 = 0;
					object obj5 = 0;
					while (true)
					{
						object obj6 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r8_v22+v228 @ rax_v50*8]");
						if (0 == (nint)typeof(ICollection<Vector2>))
						{
							break;
						}
						obj5++;
						object obj7 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v2 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj7 < 0)
						{
							continue;
						}
						goto IL_009c;
					}
					object obj8 = obj5 + obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r8_v22+8+v286 @ rcx_v43*8]");
					object obj9 = (nint)0 + (nint)19;
					object obj10 = obj9 << 4;
					object obj11 = obj10 + num2;
					goto IL_00ab;
					IL_01f5:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0204;
					IL_0154:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0163;
					IL_0163:
					object obj12 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v376 @ rax_v7] (should have been resolved before IL gen)");
					nint num3 = (nint)points;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_01f5;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+90]");
					obj12 = 0;
					object obj14 = 0;
					while (true)
					{
						object obj15 = obj14 + obj14;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v471 @ r9_v5+v419 @ rax_v32*8]");
						if (0 == (nint)typeof(ICollection<Vector2>))
						{
							break;
						}
						obj14++;
						object obj16 = obj14;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r10_v4 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj16 < 0)
						{
							continue;
						}
						goto IL_01f5;
					}
					object obj17 = obj14 + obj14;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v471 @ r9_v5+8+v476 @ rcx_v31*8]");
					object obj18 = (nint)0 + (nint)19;
					object obj19 = obj18 << 4;
					object obj20 = obj19 + num3;
					goto IL_0204;
					IL_009c:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_00ab;
					IL_00ab:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v283 @ rax_v5] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21))
					{
						break;
					}
					nint num4 = (nint)points;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0154;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+90]");
					object obj22 = 0;
					object obj23 = 0;
					while (true)
					{
						object obj24 = obj23 + obj23;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v318 @ r8_v19+v321 @ rax_v41*8]");
						if (0 == (nint)typeof(IList<Vector2>))
						{
							break;
						}
						obj23++;
						object obj25 = obj23;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ r10_v3 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj25 < 0)
						{
							continue;
						}
						goto IL_0154;
					}
					object obj26 = obj23 + obj23;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v318 @ r8_v19+8+v379 @ rcx_v37*8]");
					object obj27 = (nint)0 + (nint)19;
					object obj28 = obj27 << 4;
					obj13 = obj28 + num4;
					goto IL_0163;
					IL_0204:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v473 @ rax_v9] (should have been resolved before IL gen)");
					nint num5 = (nint)points;
					object obj29 = obj3 + 1;
					object obj30 = obj29 % obj31;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_02a9;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+90]");
					object obj32 = 0;
					object obj33 = 0;
					while (true)
					{
						object obj34 = obj33 + obj33;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ r8_v15+v520 @ rax_v23*8]");
						if (0 == (nint)typeof(IList<Vector2>))
						{
							break;
						}
						obj33++;
						object obj35 = obj33;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r10_v5 (Il2CppClass<System.Collections.Generic.IList`1<UnityEngine.Vector2>>)+126]");
						if ((nint)obj35 < 0)
						{
							continue;
						}
						goto IL_02a9;
					}
					object obj36 = obj33 + obj33;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ r8_v15+8+v576 @ rcx_v25*8]");
					object obj37 = (nint)0 + (nint)19;
					object obj38 = obj37 << 4;
					object obj39 = obj38 + num5;
					goto IL_02b8;
					IL_02b8:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v573 @ rax_v13] (should have been resolved before IL gen)");
					object obj40 = obj41 - obj42;
					object obj43 = obj44 - obj45;
					nint num6 = (nint)typeof(Math);
					object obj46 = obj40 * obj40;
					object obj47 = obj43 * obj43;
					double d = (double)obj46 + (double)obj47;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rcx_v19 (Il2CppClass<System.Math>)+DC]");
					if ((nint)0 <= (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
						obj3++;
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
						double num7 = 0.0;
						obj2 = obj3;
					}
					else
					{
						double num7 = Math.Sqrt(d);
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
						obj3++;
						num += (float)num7;
						obj2 = obj3;
					}
					continue;
					IL_02a9:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_02b8;
				}
				return num;
			}
		}
		return 0f;
	}

	public static bool ArePolygonsIntersect(List<Vector2> polygonA, List<Vector2> polygonB)
	{
		//IL_01f3: Expected I4, but got Obj
		//IL_0212: Expected Obj, but got I4
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected I4, but got Unknown
		//IL_00b2: Expected Obj, but got I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected I4, but got Unknown
		if (polygonA != null && polygonB != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygonA @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			bool flag = (nint)0 <= (nint)0;
			int num = 0;
			if (flag)
			{
				goto IL_0169;
			}
			while (true)
			{
				Vector2 lineAStart = polygonA.get_Item(num);
				object obj = num + 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygonA @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				int index = obj % 0;
				Vector2 lineAEnd = polygonA.get_Item(index);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygonB @ rdx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				bool flag2 = (nint)0 <= (nint)0;
				int num2 = 0;
				if (!flag2)
				{
					while (true)
					{
						Vector2 lineBStart = polygonB.get_Item(num2);
						object obj2 = num2 + 1;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygonB @ rdx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
						int index2 = obj2 % 0;
						Vector2 lineBEnd = polygonB.get_Item(index2);
						if (AreLinesIntersect(lineAStart, lineAEnd, lineBStart, lineBEnd))
						{
							break;
						}
						num2++;
						int num3 = num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygonB @ rdx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
						if ((nint)num3 < (nint)0)
						{
							continue;
						}
						goto IL_0137;
					}
					break;
				}
				goto IL_0137;
				IL_0137:
				num++;
				int num4 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygonA @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				if ((nint)num4 < (nint)0)
				{
					continue;
				}
				goto IL_0169;
			}
			goto IL_01aa;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01aa:
		return true;
		IL_0169:
		Vector2 point = polygonA.get_Item(0);
		if (IsPointInPolygon(point, polygonB))
		{
			goto IL_01aa;
		}
		Vector2 point2 = polygonB.get_Item(0);
		return IsPointInPolygon(point2, polygonA);
	}

	public static bool DoesPathIntersectPolygon(List<Vector2> path, List<Vector2> polygon)
	{
		//IL_01b4: Expected I4, but got Obj
		//IL_0078: Expected Obj, but got I
		//IL_00ae: Expected Obj, but got I
		//IL_01d3: Expected Obj, but got I4
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected I4, but got Unknown
		if (path != null && polygon != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			object obj = -1;
			if ((nint)obj <= 0)
			{
				goto IL_0127;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			object obj2 = -1;
			int num = 0;
			while (true)
			{
				Vector2 lineAStart = path.get_Item(num);
				int index = num + 1;
				Vector2 lineAEnd = path.get_Item(index);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygon @ rdx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
				bool flag = (nint)0 <= (nint)0;
				int num2 = 0;
				if (!flag)
				{
					while (true)
					{
						Vector2 lineBStart = polygon.get_Item(num2);
						object obj3 = num2 + 1;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygon @ rdx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
						int index2 = obj3 % 0;
						Vector2 lineBEnd = polygon.get_Item(index2);
						if (AreLinesIntersect(lineAStart, lineAEnd, lineBStart, lineBEnd))
						{
							break;
						}
						num2++;
						int num3 = num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [polygon @ rdx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
						if ((nint)num3 < (nint)0)
						{
							continue;
						}
						goto IL_00fd;
					}
					break;
				}
				goto IL_00fd;
				IL_00fd:
				num++;
				if (num < (nint)obj2)
				{
					continue;
				}
				goto IL_0127;
			}
			goto IL_0198;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0127:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
		bool flag2 = (nint)0 <= (nint)0;
		int num4 = 0;
		if (flag2)
		{
			goto IL_018a;
		}
		while (true)
		{
			Vector2 point = path.get_Item(num4);
			if (IsPointInPolygon(point, polygon))
			{
				break;
			}
			num4++;
			int num5 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [path @ rcx (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]");
			if ((nint)num5 < (nint)0)
			{
				continue;
			}
			goto IL_018a;
		}
		goto IL_0198;
		IL_018a:
		return false;
		IL_0198:
		return true;
	}

	public static bool AreLinesIntersectRaw(Vector2 lineAStart, Vector2 lineAEnd, Vector2 lineBStart, Vector2 lineBEnd)
	{
		//IL_001a: Expected Obj, but got VT
		//IL_0041: Expected Obj, but got VT
		//IL_005b: Expected Obj, but got VT
		//IL_00b5: Expected Obj, but got I4
		//IL_00dc: Expected Obj, but got VT
		//IL_0136: Expected Obj, but got I4
		//IL_017d: Expected Obj, but got VT
		//IL_0197: Expected Obj, but got VT
		//IL_01a4: Expected Obj, but got VT
		//IL_01e5: Expected Obj, but got VT
		//IL_024c: Expected Obj, but got I4
		//IL_0299: Expected Obj, but got I4
		//IL_02a6: Expected I4, but got Obj
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj4 = lineBStart - lineAEnd;
		object obj6 = default;
		object obj5 = obj6 - obj3;
		object obj7 = obj * obj4;
		object obj8 = lineBEnd - lineAEnd;
		object obj9 = obj5 * obj8;
		object obj10 = lineBStart - lineAStart;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
		object obj11 = obj7 - obj9;
		bool flag2 = obj11 == null;
		object obj13 = default;
		object obj12 = obj2 - obj13;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		object obj14 = flag4 & flag3;
		object obj15 = obj6 - obj13;
		object obj16 = obj12 * obj10;
		object obj17 = lineBEnd - lineAStart;
		object obj18 = obj15 * obj17;
		bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
		object obj19 = obj16 - obj18;
		bool flag6 = obj19 == null;
		bool flag7 = !flag5;
		bool flag8 = !flag6;
		object obj20 = flag8 & flag7;
		if (obj20 == obj14)
		{
			return false;
		}
		object obj21 = obj2 - obj13;
		object obj22 = lineAEnd - lineAStart;
		object obj23 = obj3 - obj13;
		object obj24 = lineBEnd - lineAStart;
		object obj25 = lineAEnd - lineAStart;
		object obj26 = obj6 - obj13;
		object obj27 = obj21 * obj22;
		object obj28 = obj3 - obj13;
		object obj29 = obj23 * obj24;
		object obj30 = lineBStart - lineAStart;
		object obj31 = obj25 * obj26;
		bool flag9 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29);
		object obj32 = obj27 - obj29;
		bool flag10 = obj32 == null;
		object obj33 = obj28 * obj30;
		bool flag11 = !flag9;
		bool flag12 = !flag10;
		object obj34 = flag12 & flag11;
		bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33);
		object obj35 = obj31 - obj33;
		bool flag14 = obj35 == null;
		bool flag15 = !flag13;
		bool flag16 = !flag14;
		object obj36 = flag16 & flag15;
		return (byte)(obj34 ^ obj36) != 0;
	}

	public static bool AreLinesIntersect(Vector2 lineAStart, Vector2 lineAEnd, Vector2 lineBStart, Vector2 lineBEnd)
	{
		//IL_0056: Expected I, but got Obj
		//IL_0066: Expected Obj, but got I
		//IL_0088: Expected Obj, but got I4
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_0205: Invalid comparison between F4 and I
		//IL_0319: Invalid comparison between F4 and Obj
		//IL_0106: Expected Obj, but got VT
		//IL_0113: Expected Obj, but got VT
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_00d9: Expected F4, but got I
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_0256: Invalid comparison between F4 and I
		//IL_0338: Invalid comparison between F4 and Obj
		//IL_0193: Expected Obj, but got I4
		//IL_02a6: Expected Obj, but got I
		//IL_02cc: Expected Obj, but got I4
		//IL_0350: Invalid comparison between F4 and I4
		//IL_035f: Invalid comparison between F4 and I4
		//IL_01a8: Expected F4, but got I
		//IL_02fa: Invalid comparison between F4 and I
		//IL_01b6: Expected Obj, but got I4
		//IL_01cb: Expected F4, but got I
		int num = Orientation(lineAStart, lineAEnd, lineBStart);
		int num2 = Orientation(lineAStart, lineAEnd, lineBEnd);
		nint num3 = (nint)typeof(Mathf);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rdi_v1 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		int num4 = (int)((nint)num2 & (nint)0);
		object obj2 = num2 - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		int num5 = (int)((nint)num & (nint)0);
		if (num5 < num4)
		{
			num5 = num4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj3 = obj2 & 0;
		float num6 = (float)num5 * 1E-06f;
		float num7 = num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v4+4]");
		if (num7 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v4+4]");
			num6 = 0f;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			return false;
		}
		object obj5 = default;
		object obj6 = default;
		object obj4 = obj5 - obj6;
		object obj7 = lineAStart - lineBEnd;
		object obj8 = lineBEnd - lineBStart;
		object obj10 = default;
		object obj9 = obj10 - obj5;
		object obj11 = obj7 * obj4;
		object obj12 = obj9 * obj8;
		object obj13 = obj11 - obj12;
		object obj14 = 0 - obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj15 = obj13 & 0;
		if ((nint)obj15 < 0)
		{
			obj15 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj16 = obj14 & 0;
		float num8 = (float)obj15 * 1E-06f;
		float num9 = num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v4+4]");
		if (num9 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v4+4]");
			num8 = 0f;
		}
		float num11 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16))
		{
			int num10 = Orientation(lineBStart, lineBEnd, lineAEnd);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,ebx\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rdi_v1 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj17 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,ebx\"");
			bool flag = 0 >= 0;
			object obj18 = 0;
			if (!flag)
			{
				obj18 = 0;
			}
			num11 = (float)obj18 * 1E-06f;
			float num12 = num11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rax_v7+4]");
			if (num12 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rax_v7+4]");
				num11 = 0f;
			}
		}
		bool flag2 = num11 < 0f;
		bool flag3 = num11 == 0f;
		return flag2 | flag3;
	}

	private static int Orientation(Vector2 a, Vector2 b, Vector2 c)
	{
		//IL_000e: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0038: Expected Obj, but got VT
		//IL_0045: Expected Obj, but got VT
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_0152: Invalid comparison between F4 and I
		//IL_0176: Invalid comparison between F4 and Obj
		//IL_00c5: Expected Obj, but got I4
		//IL_00da: Expected F4, but got I
		//IL_010a: Expected Obj, but got I4
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected I4, but got Unknown
		nint num = (nint)typeof(Mathf);
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj4 = 0;
		object obj5 = c - b;
		object obj6 = b - a;
		object obj7 = obj5 * obj;
		object obj9 = default;
		object obj8 = obj9 - obj2;
		object obj10 = obj6 * obj8;
		object obj11 = obj7 - obj10;
		object obj12 = 0 - obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj13 = obj11 & 0;
		if ((nint)obj13 < 0)
		{
			obj13 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj14 = obj12 & 0;
		float num2 = (float)obj13 * 1E-06f;
		float num3 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rcx_v1+4]");
		if (num3 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rcx_v1+4]");
			num2 = 0f;
		}
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
		int result = 0;
		if (!flag)
		{
			bool flag2 = (nint)obj11 < 0;
			bool flag3 = obj11 == null;
			object obj15 = flag2 | flag3;
			result = obj15 + 1;
		}
		return result;
	}

	internal static bool _003CFindLinesIntersection_003Eg__PointsEqual_007C19_0(Vector2 p1, Vector2 p2)
	{
		//IL_000d: Expected Obj, but got VT
		//IL_004a: Invalid comparison between F4 and Obj
		object obj = p1 - p2;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = obj * obj;
		object obj6 = obj2 * obj2;
		object obj7 = obj6 + obj5;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0000001E-06f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
		return !flag;
	}

	internal static bool _003CAreLinesIntersectRaw_003Eg__CCW_007C36_0(Vector2 a, Vector2 b, Vector2 c)
	{
		//IL_001a: Expected Obj, but got VT
		//IL_0027: Expected Obj, but got VT
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj4 = c - a;
		object obj5 = b - a;
		object obj6 = obj5 * obj;
		object obj8 = default;
		object obj7 = obj8 - obj3;
		object obj9 = obj4 * obj7;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
		object obj10 = obj6 - obj9;
		bool flag2 = obj10 == null;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		return flag4 & flag3;
	}
}
