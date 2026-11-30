using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Effects;

public class ParticlesFaceMovementDirection : MonoBehaviour
{
	private Vector3 rotationOffset;

	private ParticleSystem particleSystem;

	private Vector3 lastPosition;

	private void Awake()
	{
		//IL_0021: Expected VT, but got F4
		ParticleSystem component = GetComponent<ParticleSystem>();
		particleSystem = component;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		lastPosition = (Vector3)position.x;
		_ = position.z;
	}

	private unsafe void LateUpdate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_00b2: Expected Obj, but got VT
		//IL_010a: Expected VT, but got F4
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected VT, but got Unknown
		//IL_0144: Expected Ref, but got VT
		//IL_0157: Expected I, but got Obj
		//IL_0167: Expected Obj, but got I
		//IL_0221: Expected I, but got Obj
		//IL_0277: Expected Obj, but got I
		//IL_027f: Expected VT, but got Obj
		//IL_028f: Expected F4, but got I
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Expected Ref, but got Unknown
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected Ref, but got Unknown
		//IL_04d6: Expected Obj, but got VT
		//IL_04e3: Expected Obj, but got VT
		//IL_04f0: Expected Obj, but got VT
		//IL_050c: Expected Obj, but got VT
		//IL_0528: Expected Obj, but got VT
		//IL_05ba: Expected Obj, but got VT
		//IL_05c7: Expected Obj, but got VT
		//IL_062c: Expected Obj, but got VT
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Expected Ref, but got Unknown
		//IL_0647: Expected Obj, but got VT
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected VT, but got Unknown
		//IL_02e1: Expected Obj, but got F4
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected VT, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected VT, but got Unknown
		//IL_0340: Expected Ref, but got VT
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected Obj, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected VT, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected VT, but got Unknown
		//IL_03ad: Expected Ref, but got VT
		//IL_03c0: Expected Obj, but got F4
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected VT, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected VT, but got Unknown
		//IL_041f: Expected Ref, but got VT
		object obj2 = default;
		object obj = obj2 - 95;
		_ = 0;
		_ = 0;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		float deltaTime = Time.deltaTime;
		_ = position.x;
		_ = lastPosition;
		float num = position.x - (float)lastPosition;
		float num2 = position.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Effects.ParticlesFaceMovementDirection)+40]");
		float num3 = num2 - 0f;
		Vector3 vector = default;
		object obj3 = vector - vector;
		float num4 = num / deltaTime;
		float num5 = (float)obj3 / deltaTime;
		float num6 = num3 / deltaTime;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		lastPosition = (Vector3)position2.x;
		_ = position2.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ParticleSystem.MainModule mainModule = (ParticleSystem.MainModule)(obj + 119);
		((ParticleSystem.MainModule*)mainModule)->startRotation3D = true;
		nint num7 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ rax_v10 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj4 = 0;
		float num8 = num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ rcx_v9+8]");
		float num9 = num8 - 0f;
		float num10 = num4 - (float)obj4;
		float num11 = num5 - (float)vector;
		float num12 = num9 * num9;
		float num13 = num10 * num10;
		float num14 = num11 * num11;
		float num15 = num13 + num14;
		float num16 = num15 + num12;
		if (!(9.9999994E-11f > num16))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			nint num17 = (nint)typeof(Vector3);
			if (9.9999994E-11f > 1E-05f)
			{
				float num18 = num6 / 9.9999994E-11f;
				Vector3 vector2 = vector;
				float num19 = num18;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rcx_v12 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj5 = 0;
				Vector3 vector2 = (Vector3)obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v26+8]");
				float num19 = 0f;
			}
			Vector3 upwards = default;
			Quaternion quaternion = Quaternion.Internal_LookRotation(ref *(Vector3*)(obj - 121), ref upwards);
			ref Vector3 euler = ref *(Vector3*)(obj - 121);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Effects.ParticlesFaceMovementDirection)+28]");
			float num20 = 0f * ((float)Math.PI / 180f);
			_ = rotationOffset;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(ref euler);
			float num21 = (float)vector * quaternion2.x;
			float num22 = quaternion.x * (float)vector;
			float num23 = num22 + num21;
			object obj6 = vector * vector;
			object obj7 = vector * vector;
			object obj8 = vector * vector;
			float num24 = num23 + (float)obj7;
			object obj9 = vector * vector;
			float num25 = num24 - (float)obj9;
			object obj10 = vector * vector;
			object obj11 = obj6 + obj10;
			float num26 = quaternion.x * (float)vector;
			float num27 = (float)vector * quaternion2.x;
			float num28 = (float)obj11 + num27;
			float num29 = quaternion.x * (float)vector;
			float num30 = quaternion.x * quaternion2.x;
			float num31 = num28 - num26;
			object obj12 = vector * vector;
			object obj13 = vector * vector;
			object obj14 = obj8 + obj12;
			float num32 = (float)vector * quaternion2.x;
			float num33 = (float)obj14 + num29;
			float num34 = num33 - num32;
			float num35 = (float)obj13 - num30;
			object obj15 = vector * vector;
			ref Quaternion rotation = ref *(Quaternion*)(obj - 105);
			object obj16 = vector * vector;
			float num36 = num35 - (float)obj15;
			float num37 = num36 - (float)obj16;
			Vector3 vector3 = Quaternion.Internal_ToEulerRad(ref rotation);
			Vector3 euler2 = (Vector3)(obj - 121);
			float num38 = vector3.z * 57.29578f;
			Vector3 vector4 = Quaternion.Internal_MakePositive(euler2);
			object obj17 = vector4.x ^ -0f;
			float num39 = (float)obj17 * ((float)Math.PI / 180f);
			ParticleSystem.MinMaxCurve minMaxCurve = num39;
			ParticleSystem.MinMaxCurve startRotationX = (ParticleSystem.MinMaxCurve)(obj - 89);
			ParticleSystem.MainModule mainModule2 = (ParticleSystem.MainModule)(obj + 119);
			_ = minMaxCurve.m_Mode;
			_ = minMaxCurve.m_CurveMax;
			((ParticleSystem.MainModule*)mainModule2)->startRotationX = startRotationX;
			object obj18 = vector ^ -0f;
			float num40 = (float)obj18 * ((float)Math.PI / 180f);
			ParticleSystem.MinMaxCurve minMaxCurve2 = num40;
			ParticleSystem.MinMaxCurve startRotationY = (ParticleSystem.MinMaxCurve)(obj - 89);
			ParticleSystem.MainModule mainModule3 = (ParticleSystem.MainModule)(obj + 119);
			_ = minMaxCurve2.m_Mode;
			_ = minMaxCurve2.m_CurveMax;
			((ParticleSystem.MainModule*)mainModule3)->startRotationY = startRotationY;
			object obj19 = vector4.z ^ -0f;
			float num41 = (float)obj19 * ((float)Math.PI / 180f);
			ParticleSystem.MinMaxCurve minMaxCurve3 = num41;
			ParticleSystem.MinMaxCurve startRotationZ = (ParticleSystem.MinMaxCurve)(obj - 89);
			ParticleSystem.MainModule mainModule4 = (ParticleSystem.MainModule)(obj + 119);
			_ = minMaxCurve3.m_Mode;
			_ = minMaxCurve3.m_CurveMax;
			((ParticleSystem.MainModule*)mainModule4)->startRotationZ = startRotationZ;
		}
	}

	public ParticlesFaceMovementDirection()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_0028: Expected VT, but got Obj
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
		rotationOffset = (Vector3)(object)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rdx_v1+8]");
		_ = 0;
		base._002Ector();
	}
}
