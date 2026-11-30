using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Utilities.Extensions;

public static class CameraExtensions
{
	public unsafe static bool PointerRayAndPlaneIntersection(Camera camera, Vector3 planeNormal, Vector3 planePoint, out Vector3 result)
	{
		//IL_024a: Expected I, but got Obj
		//IL_025a: Expected Obj, but got I
		//IL_023c: Expected I4, but got Obj
		//IL_0013: Expected I, but got Obj
		//IL_006c: Expected VT, but got Ref
		//IL_0287: Expected Obj, but got I
		//IL_0090: Invalid comparison between I and F4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_02d7: Expected I, but got Obj
		//IL_030f: Expected Obj, but got I
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected Obj, but got Unknown
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected Obj, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected Obj, but got Unknown
		//IL_00ad: Expected Obj, but got I4
		//IL_00b6: Expected F4, but got I4
		//IL_00bf: Expected F4, but got I4
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Expected Obj, but got Unknown
		//IL_043b: Invalid comparison between F4 and I
		//IL_004e: Expected Obj, but got I
		//IL_03ed: Invalid comparison between F4 and Obj
		//IL_011f: Expected Obj, but got I4
		//IL_0134: Expected F4, but got I
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01c1: Invalid comparison between F4 and I4
		nint num = (nint)typeof(Pointer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v1 (Il2CppClass<UnityEngine.InputSystem.Pointer>)+98]");
		object obj = 0;
		Vector2 vector2 = default;
		if (obj != null)
		{
			nint num2 = (nint)typeof(Pointer);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.Pointer>)+98]");
			object obj2 = 0;
			object obj3 = obj2;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v9+190]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v9+190]");
					Vector2 vector = ((InputControl<Vector2>)0).ReadValue();
					vector2 = vector;
					goto IL_02ac;
				}
			}
			goto IL_022e;
		}
		goto IL_02ac;
		IL_022e:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_02ac:
		if ((object)camera != null)
		{
			Ray ray = camera.ScreenPointToRay((Vector3)(&vector2));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v4 (UnityEngine.Ray)+10]");
			object obj4;
			float num3;
			float num4;
			if (!(0f > 1E-05f))
			{
				obj4 = 0;
				num3 = 0f;
				num4 = 0f;
			}
			else
			{
				float num5 = planeNormal.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v4 (UnityEngine.Ray)+10]");
				num4 = num5 / 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v4 (UnityEngine.Ray)+10]");
				object obj5 = default;
				obj4 = obj5 / 0;
				float num6 = planeNormal.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v4 (UnityEngine.Ray)+10]");
				num3 = num6 / 0f;
			}
			nint num7 = (nint)typeof(Mathf);
			float num8 = planePoint.x * num4;
			float num9 = planePoint.z * num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v356 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj6 = 0;
			object obj8 = default;
			object obj7 = obj8 * obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v4 (UnityEngine.Ray)+10]");
			object obj9 = 0 * obj4;
			float num10 = (float)obj7 + num8;
			object obj10 = default;
			float num11 = (float)obj10 * num4;
			float num12 = num10 + num9;
			float num13 = (float)obj9 + num11;
			object obj11 = default;
			float num14 = (float)obj11 * num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj12 = num12 ^ 0;
			float num15 = num13 + num14;
			float num16 = 0f - num15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj13 = num15 & 0;
			if ((nint)obj13 < 0)
			{
				obj13 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj14 = num16 & 0;
			float num17 = (float)obj13 * 1E-06f;
			float num18 = num17;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ rcx_v5+4]");
			if (num18 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ rcx_v5+4]");
				num17 = 0f;
			}
			ref Vector3 reference;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num17) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14))
			{
				float num19 = (float)ray.m_Origin * num4;
				object obj15 = obj10 * obj4;
				float num20 = (float)obj15 + num19;
				float num21 = (float)obj10 * num3;
				float num22 = num20 + num21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				object obj16 = num22 ^ 0;
				object obj17 = obj16 - obj12;
				float num23 = (float)obj17 / num15;
				if (num23 > 0f)
				{
					float num24 = (float)obj11 * num23;
					float num25 = num24 + (float)obj10;
					reference = ref *(Vector3*)obj10;
					return true;
				}
			}
			reference = ref *(Vector3*)null;
			_ = 0;
			return false;
		}
		goto IL_022e;
	}

	public unsafe static float CameraWidthInWorldSpace(Camera camera, float cameraPositionZ)
	{
		//IL_000d: Expected VT, but got Ref
		//IL_001e: Expected VT, but got Ref
		object obj = default;
		Vector3 vector = camera.ViewportToWorldPoint((Vector3)(&obj));
		return camera.ViewportToWorldPoint((Vector3)(&obj)).x - vector.x;
	}

	public static Vector2 GetCameraPlane(Camera camera, float depth)
	{
		//IL_00b5: Expected VT, but got Obj
		if ((object)camera != null)
		{
			UnityEngine.Transform transform = camera.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				float fieldOfView = camera.fieldOfView;
				float num = fieldOfView * 0.5f;
				float num2 = num * ((float)Math.PI / 180f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
				float aspect = camera.aspect;
				Vector2 result = default;
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public unsafe static bool IsVisibleIn(Camera camera, Vector3 point)
	{
		//IL_00e4: Expected I4, but got Obj
		//IL_002a: Expected VT, but got Ref
		//IL_003c: Invalid comparison between F4 and I4
		//IL_0098: Invalid comparison between F4 and Obj
		//IL_00ba: Invalid comparison between F4 and I4
		if ((object)camera != null)
		{
			object obj = default;
			Vector3 vector = camera.WorldToViewportPoint((Vector3)(&obj));
			object obj2 = default;
			if (!(vector.x < 0f) && !(1f < vector.x) && (nint)obj2 >= 0)
			{
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					bool flag = vector.z < 0f;
					return !flag;
				}
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static Vector3 GetGroundPlanePoint(Camera camera, Vector3 pointerPosition)
	{
		//IL_02bb: Expected VT, but got Obj
		//IL_0052: Expected VT, but got Ref
		//IL_0064: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_008c: Invalid comparison between Obj and F4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_02c9: Expected I, but got Obj
		//IL_02f3: Expected Obj, but got I
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected Obj, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected Obj, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected Obj, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Expected Obj, but got Unknown
		//IL_00a9: Expected Obj, but got I4
		//IL_00b2: Expected Obj, but got I4
		//IL_00bb: Expected Obj, but got I4
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Expected Obj, but got Unknown
		//IL_0421: Invalid comparison between F4 and I
		//IL_03d3: Invalid comparison between F4 and Obj
		//IL_0105: Expected Obj, but got I4
		//IL_0276: Expected I, but got Obj
		//IL_0286: Expected Obj, but got I
		//IL_0293: Expected F4, but got Obj
		//IL_028e: Expected native int or pointer, but got VT
		//IL_02a8: Expected F4, but got I
		//IL_02a3: Expected native int or pointer, but got VT
		//IL_011a: Expected F4, but got I
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_01a7: Invalid comparison between F4 and I4
		//IL_0251: Expected native int or pointer, but got VT
		//IL_025e: Expected native int or pointer, but got VT
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_0214: Expected native int or pointer, but got VT
		//IL_0221: Expected native int or pointer, but got VT
		Vector3 vector = default;
		if ((object)camera != null)
		{
			object obj = default;
			Ray ray = camera.ScreenPointToRay((Vector3)(&obj));
			nint num = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v2 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			object obj3;
			object obj4;
			object obj5;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
			{
				obj3 = 0;
				obj4 = 0;
				obj5 = 0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v5+18]");
				obj5 = 0 / obj2;
				object obj6 = default;
				obj3 = obj6 / obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v5+20]");
				obj4 = 0 / obj2;
			}
			nint num2 = (nint)typeof(Mathf);
			object obj7 = obj2 * obj5;
			object obj9 = default;
			object obj8 = obj9 * obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v7 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj10 = 0;
			object obj11 = obj8 + obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v5+8]");
			object obj12 = 0 * obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v4 (UnityEngine.Ray)+10]");
			object obj13 = 0 * obj3;
			object obj14 = obj11 + obj12;
			float num4 = default;
			float num3 = num4 * (float)obj5;
			object obj16 = default;
			object obj15 = obj16 * obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj17 = obj14 ^ 0;
			float num5 = num3 + (float)obj13;
			float num6 = num5 + (float)obj15;
			float num7 = 0f - num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj18 = num6 & 0;
			if ((nint)obj18 < 0)
			{
				obj18 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj19 = num7 & 0;
			float num8 = (float)obj18 * 1E-06f;
			float num9 = num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rcx_v4+4]");
			if (num9 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rcx_v4+4]");
				num8 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
			{
				goto IL_0268;
			}
			object obj20 = ray.m_Origin * obj5;
			float num10 = num4 * (float)obj3;
			float num11 = (float)obj20 + num10;
			float num12 = num4 * (float)obj4;
			float num13 = num11 + num12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj21 = num13 ^ 0;
			object obj22 = obj21 - obj17;
			float num14 = (float)obj22 / num6;
			if (!(num14 > 0f))
			{
				if (!(-1f > num14))
				{
					goto IL_0268;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				object obj23 = num14 ^ 0;
				object obj24 = obj23 * obj16;
				float z = (float)obj24 + num4;
				((Vector3*)(nint)vector)->x = num4;
				((Vector3*)(nint)vector)->z = z;
			}
			else
			{
				float num15 = (float)obj16 * num14;
				float z2 = num15 + num4;
				((Vector3*)(nint)vector)->x = num4;
				((Vector3*)(nint)vector)->z = z2;
			}
			goto IL_03e7;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_0268:
		nint num16 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v328 @ rax_v10 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj25 = 0;
		((Vector3*)(nint)vector)->x = (float)obj25;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rax_v11+8]");
		((Vector3*)(nint)vector)->z = 0f;
		goto IL_03e7;
		IL_03e7:
		return vector;
	}

	public unsafe static Vector3 GetPlanePoint(Camera camera, Plane plane, Vector3 pointerPosition)
	{
		//IL_02e0: Expected VT, but got Obj
		//IL_0048: Expected VT, but got Ref
		//IL_005a: Expected I, but got Obj
		//IL_0077: Expected Obj, but got I
		//IL_0087: Expected Obj, but got I
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Expected Obj, but got Unknown
		//IL_0315: Invalid comparison between F4 and I
		//IL_0339: Invalid comparison between F4 and Obj
		//IL_011e: Expected Obj, but got I4
		//IL_029b: Expected I, but got Obj
		//IL_02ab: Expected Obj, but got I
		//IL_02b8: Expected F4, but got Obj
		//IL_02b3: Expected native int or pointer, but got VT
		//IL_02cd: Expected F4, but got I
		//IL_02c8: Expected native int or pointer, but got VT
		//IL_0133: Expected F4, but got I
		//IL_0166: Expected Obj, but got VT
		//IL_01a9: Expected Obj, but got F4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		//IL_01d3: Invalid comparison between F4 and I4
		//IL_0276: Expected native int or pointer, but got VT
		//IL_0283: Expected native int or pointer, but got VT
		//IL_0215: Expected Obj, but got F4
		//IL_0239: Expected native int or pointer, but got VT
		//IL_0246: Expected native int or pointer, but got VT
		Vector3 vector = default;
		if ((object)camera != null)
		{
			_ = pointerPosition.x;
			object obj = default;
			Ray ray = camera.ScreenPointToRay((Vector3)(&obj));
			nint num = (nint)typeof(Mathf);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rax_v4 (UnityEngine.Ray)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [plane @ r8 (UnityEngine.Plane)+4]");
			object obj2 = num2 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj3 = 0;
			float num4 = default;
			float num3 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [plane @ r8 (UnityEngine.Plane)+8]");
			float num5 = num3 * 0f;
			float num6 = num4 * (float)plane.m_Normal;
			float num7 = (float)obj2 + num6;
			float num8 = num7 + num5;
			float num9 = 0f - num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = num8 & 0;
			if ((nint)obj4 < 0)
			{
				obj4 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj5 = num9 & 0;
			float num10 = (float)obj4 * 1E-06f;
			float num11 = num10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v2+4]");
			if (num11 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v2+4]");
				num10 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
				goto IL_028d;
			}
			float num12 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [plane @ r8 (UnityEngine.Plane)+4]");
			float num13 = num12 * 0f;
			object obj6 = ray.m_Origin * plane.m_Normal;
			float num14 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [plane @ r8 (UnityEngine.Plane)+8]");
			float num15 = num14 * 0f;
			float num16 = num13 + (float)obj6;
			float num17 = num16 + num15;
			object obj7 = num17 ^ -0f;
			object obj8 = obj7 - plane.m_Distance;
			float num18 = (float)obj8 / num8;
			object obj11 = default;
			if (!(num18 > 0f))
			{
				if (!(-1f > num18))
				{
					goto IL_028d;
				}
				object obj9 = num18 ^ -0f;
				object obj10 = obj9 * obj11;
				float z = (float)obj10 + num4;
				((Vector3*)(nint)vector)->x = num4;
				((Vector3*)(nint)vector)->z = z;
			}
			else
			{
				float num19 = (float)obj11 * num18;
				float z2 = num19 + num4;
				((Vector3*)(nint)vector)->x = num4;
				((Vector3*)(nint)vector)->z = z2;
			}
			goto IL_032c;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_032c:
		return vector;
		IL_028d:
		nint num20 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ rax_v8 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj12 = 0;
		((Vector3*)(nint)vector)->x = (float)obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ rax_v9+8]");
		((Vector3*)(nint)vector)->z = 0f;
		goto IL_032c;
	}

	public unsafe static Vector3 GetScreenToWorldPoint(Camera camera, Vector3 position)
	{
		//IL_0065: Expected VT, but got Obj
		//IL_002a: Expected VT, but got Ref
		//IL_003b: Expected native int or pointer, but got VT
		//IL_004d: Expected native int or pointer, but got VT
		if ((object)camera != null)
		{
			object obj = default;
			Vector3 vector = camera.ScreenToWorldPoint((Vector3)(&obj));
			Vector3 vector2 = default;
			((Vector3*)(nint)vector2)->x = vector.x;
			((Vector3*)(nint)vector2)->z = vector.z;
			return vector2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public unsafe static Vector3 GetWorldToScreenPoint(Camera camera, Vector3 position)
	{
		//IL_0065: Expected VT, but got Obj
		//IL_002a: Expected VT, but got Ref
		//IL_003b: Expected native int or pointer, but got VT
		//IL_004d: Expected native int or pointer, but got VT
		if ((object)camera != null)
		{
			object obj = default;
			Vector3 vector = camera.WorldToScreenPoint((Vector3)(&obj));
			Vector3 vector2 = default;
			((Vector3*)(nint)vector2)->x = vector.x;
			((Vector3*)(nint)vector2)->z = vector.z;
			return vector2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public unsafe static Ray GetScreenPointerRay(Camera camera, Vector3 pointerPosition)
	{
		//IL_0060: Expected VT, but got Obj
		//IL_002a: Expected VT, but got Ref
		//IL_003b: Expected native int or pointer, but got VT
		if ((object)camera != null)
		{
			Ray ray = default;
			object obj = default;
			((Ray*)(nint)ray)->m_Origin = camera.ScreenPointToRay((Vector3)(&obj)).m_Origin;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ rax_v3 (UnityEngine.Ray)+10]");
			_ = 0;
			return ray;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Ray)ex;
	}

	public unsafe static Ray GetScreenCenterRay(Camera camera)
	{
		//IL_0060: Expected VT, but got Obj
		//IL_002a: Expected VT, but got Ref
		//IL_003b: Expected native int or pointer, but got VT
		if ((object)camera != null)
		{
			Ray ray = default;
			object obj = default;
			((Ray*)(nint)ray)->m_Origin = camera.ViewportPointToRay((Vector3)(&obj)).m_Origin;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2 (UnityEngine.Ray)+10]");
			_ = 0;
			return ray;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Ray)ex;
	}

	public unsafe static Vector3 ScreenToCameraLocalPoint(Camera camera, Vector3 screenPoint, float zDistance)
	{
		//IL_0008: Expected native int or pointer, but got VT
		//IL_00b3: Expected VT, but got Obj
		//IL_0037: Expected VT, but got Ref
		//IL_0078: Expected VT, but got Ref
		//IL_0089: Expected native int or pointer, but got VT
		//IL_009b: Expected native int or pointer, but got VT
		((Vector3*)(nint)screenPoint)->z = zDistance;
		if ((object)camera != null)
		{
			float num = default;
			Vector3 vector = camera.ScreenToWorldPoint((Vector3)(&num));
			UnityEngine.Transform transform = camera.transform;
			if ((object)transform != null)
			{
				Vector3 vector2 = transform.InverseTransformPoint((Vector3)(&num));
				Vector3 vector3 = default;
				((Vector3*)(nint)vector3)->x = vector2.x;
				((Vector3*)(nint)vector3)->z = vector2.z;
				return vector3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}
}
