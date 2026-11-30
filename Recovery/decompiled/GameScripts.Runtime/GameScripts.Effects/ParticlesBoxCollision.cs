using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Effects;

public class ParticlesBoxCollision : MonoBehaviour
{
	private float bounce = 0.15f;

	private float friction = 0.5f;

	private float radiusScale = 0.5f;

	private ParticleSystem particleSystem;

	private ParticleSystem.Particle[] particles;

	private BoxCollider box;

	private Vector3 boxCentre;

	private Quaternion boxRotation;

	private Quaternion toBoxSpace;

	private Vector3 boxHalfSize;

	private bool IsColliding
	{
		get
		{
			//IL_0092: Expected I4, but got Obj
			bool flag = box;
			if (!flag)
			{
				return flag;
			}
			if ((object)box != null)
			{
				GameObject gameObject = box.gameObject;
				if ((object)gameObject != null)
				{
					return gameObject.activeInHierarchy;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Awake()
	{
		ParticleSystem component = GetComponent<ParticleSystem>();
		particleSystem = component;
	}

	private void LateUpdate()
	{
		if ((bool)box)
		{
			GameObject gameObject = box.gameObject;
			if (gameObject.activeInHierarchy && particleSystem.particleCount != 0)
			{
				KeepParticlesOutOfBox();
			}
		}
	}

	public void CollideWith(BoxCollider box)
	{
		this.box = box;
	}

	private unsafe void KeepParticlesOutOfBox()
	{
		//IL_00bc: Expected VT, but got Ref
		//IL_00cf: Expected VT, but got F4
		//IL_00fa: Expected VT, but got F4
		//IL_0116: Expected VT, but got F4
		//IL_01a9: Expected Obj, but got I4
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ParticleSystem.MainModule mainModule = default;
		int maxParticles = mainModule.maxParticles;
		if (particles != null)
		{
			ParticleSystem.Particle[] array = particles;
			if (array.Length >= maxParticles)
			{
				goto IL_0087;
			}
		}
		ParticleSystem.Particle[] array2 = new ParticleSystem.Particle[maxParticles];
		particles = array2;
		goto IL_0087;
		IL_0087:
		Transform transform = box.transform;
		Vector3 center = box.center;
		object obj = default;
		Vector3 vector = transform.TransformPoint((Vector3)(&obj));
		boxCentre = (Vector3)vector.x;
		_ = vector.z;
		boxRotation = (Quaternion)transform.rotation.x;
		Quaternion rotation = default;
		toBoxSpace = (Quaternion)Quaternion.Internal_Inverse(ref rotation).x;
		Vector3 size = box.size;
		Vector3 lossyScale = transform.lossyScale;
		float num = size.z * lossyScale.z;
		float num2 = num * 0.5f;
		Vector3 vector2 = default;
		boxHalfSize = vector2;
		int num3 = particleSystem.GetParticles(particles);
		bool flag = num3 <= 0;
		object obj2 = 0;
		if (!flag)
		{
			do
			{
				object obj3 = particles + 32;
				object obj4 = obj2 * 132;
				CollideWithBox(ref *(ParticleSystem.Particle*)(obj3 + obj4));
				obj2++;
			}
			while ((nint)obj2 < num3);
		}
		particleSystem.SetParticles(particles, num3);
	}

	private void FitParticlesBuffer()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ParticleSystem.MainModule mainModule = default;
		int maxParticles = mainModule.maxParticles;
		if (particles != null)
		{
			ParticleSystem.Particle[] array = particles;
			if (array.Length >= maxParticles)
			{
				return;
			}
		}
		ParticleSystem.Particle[] array2 = new ParticleSystem.Particle[maxParticles];
		particles = array2;
	}

	private unsafe void CacheBoxPose()
	{
		//IL_0035: Expected VT, but got Ref
		//IL_0048: Expected VT, but got F4
		//IL_0073: Expected VT, but got F4
		//IL_008f: Expected VT, but got F4
		Transform transform = box.transform;
		Vector3 center = box.center;
		object obj = default;
		Vector3 vector = transform.TransformPoint((Vector3)(&obj));
		boxCentre = (Vector3)vector.x;
		_ = vector.z;
		boxRotation = (Quaternion)transform.rotation.x;
		Quaternion rotation = default;
		toBoxSpace = (Quaternion)Quaternion.Internal_Inverse(ref rotation).x;
		Vector3 size = box.size;
		Vector3 lossyScale = transform.lossyScale;
		float num = size.z * lossyScale.z;
		float num2 = num * 0.5f;
		Vector3 vector2 = default;
		boxHalfSize = vector2;
	}

	private unsafe void CollideWithBox(ref ParticleSystem.Particle particle)
	{
		//IL_0058: Expected I, but got Obj
		//IL_0078: Expected Obj, but got I
		//IL_010a: Expected VT, but got Ref
		//IL_010a: Expected VT, but got Ref
		//IL_013c: Expected VT, but got Ref
		//IL_013c: Expected VT, but got Ref
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0162: Invalid comparison between F4 and Obj
		//IL_0426: Expected VT, but got Ref
		//IL_0426: Expected VT, but got Ref
		//IL_0426: Expected VT, but got Ref
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_0196: Invalid comparison between F4 and Obj
		//IL_0458: Expected VT, but got Ref
		//IL_0458: Expected VT, but got Ref
		//IL_046b: Expected VT, but got Ref
		//IL_046b: Expected VT, but got Ref
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		//IL_01cf: Invalid comparison between F4 and Obj
		//IL_048b: Expected VT, but got Ref
		//IL_048b: Expected VT, but got Ref
		//IL_04b8: Expected Ref, but got VT
		//IL_04ca: Expected VT, but got Ref
		//IL_04ca: Expected VT, but got Ref
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected Obj, but got Unknown
		//IL_0314: Invalid comparison between VT and I4
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected Obj, but got Unknown
		//IL_0509: Invalid comparison between F4 and Obj
		//IL_02ed: Invalid comparison between F4 and I4
		//IL_02a2: Invalid comparison between F4 and I4
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected Obj, but got Unknown
		//IL_034a: Invalid comparison between F4 and Obj
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected Obj, but got Unknown
		//IL_0383: Invalid comparison between F4 and Obj
		//IL_03a1: Invalid comparison between F4 and I4
		float currentSize = particle.GetCurrentSize(particleSystem);
		nint num = (nint)typeof(Vector3);
		float num2 = currentSize * 0.5f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v3 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		float num3 = num2 * radiusScale;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v2+14]");
		float num4 = 0f * num3;
		Vector3 vector = default;
		float num5 = (float)vector * num3;
		float num6 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Effects.ParticlesBoxCollision)+7C]");
		float num7 = num6 + 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v2+C]");
		float num8 = 0f * num3;
		float num9 = num5 + (float)vector;
		float num10 = num8 + (float)boxHalfSize;
		object obj2 = default;
		Vector3 vector3 = default;
		Vector3 vector2 = (Quaternion)(&obj2) * (Vector3)(&vector3);
		Vector3 totalVelocity = particle.totalVelocity;
		float deltaTime = Time.deltaTime;
		float x = default;
		Vector3 vector4 = (Quaternion)(&x) * (Vector3)(&vector3);
		float x2 = vector4.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj3 = x2 & 0;
		bool flag5;
		float x5 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj5 = default;
			object obj4 = obj5 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				float z = vector4.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj6 = z & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
				{
					float x3 = vector2.x;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj7 = x3 & 0;
					float num11 = num10 - (float)obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj8 = vector & 0;
					float num12 = num9 - (float)obj8;
					float z2 = vector2.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj9 = z2 & 0;
					float num13 = num7 - (float)obj9;
					if (!(num12 < num11) && !(num13 < num11))
					{
						if (vector2.x < 0f)
						{
						}
					}
					else if (num13 < num12)
					{
						if (vector2.z < 0f)
						{
						}
					}
					else if (vector < (object)0)
					{
					}
					float x4 = vector2.x;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj10 = x4 & 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
						object obj11 = vector & 0;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
						{
							float z3 = vector2.z;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
							object obj12 = z3 & 0;
							bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
							float num14 = num7 - (float)obj12;
							bool flag2 = num14 == 0f;
							bool flag3 = !flag;
							bool flag4 = !flag2;
							flag5 = flag4 & flag3;
							x5 = vector4.x;
							x = vector2.x;
							goto IL_0520;
						}
					}
					x5 = vector4.x;
					x = vector2.x;
					flag5 = false;
					goto IL_0520;
				}
			}
		}
		flag5 = TryFindEntryNormal((Vector3)(&x), (Vector3)(&x5), (Vector3)(&vector3), out var _);
		x5 = vector2.x;
		x = vector4.x;
		goto IL_0520;
		IL_0520:
		if (flag5)
		{
			Vector3 vector5 = (Quaternion)(&x5) * (Vector3)(&x);
			Quaternion quaternion = default;
			Vector3 velocityAfterContact = GetVelocityAfterContact((Vector3)(&quaternion), (Vector3)(&x));
			float deltaTime2 = Time.deltaTime;
			Vector3 vector6 = default;
			float num15 = ((Quaternion)(&x5) * (Vector3)(&vector6)).z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Effects.ParticlesBoxCollision)+50]");
			float num16 = num15 + 0f;
			ref ParticleSystem.Particle reference = ref *(ParticleSystem.Particle*)vector;
			Quaternion quaternion2 = default;
			Vector3 vector8 = default;
			Vector3 vector7 = (Quaternion)(&quaternion2) * (Vector3)(&vector8);
			_ = vector7.x;
			_ = vector7.z;
		}
	}

	private unsafe static bool TryFindContactNormal(Vector3 from, Vector3 to, Vector3 blockedHalfSize, out Vector3 normal)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_003b: Invalid comparison between F4 and Obj
		//IL_031d: Expected VT, but got Ref
		//IL_031d: Expected VT, but got Ref
		//IL_031d: Expected VT, but got Ref
		//IL_006f: Expected Obj, but got I
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00bd: Invalid comparison between F4 and Obj
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_0178: Invalid comparison between Obj and F4
		//IL_01df: Invalid comparison between F4 and Obj
		//IL_032f: Expected F4, but got I4
		//IL_0204: Invalid comparison between F4 and I4
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected Obj, but got Unknown
		//IL_0368: Invalid comparison between F4 and Obj
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected Obj, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected Obj, but got Unknown
		//IL_02b1: Invalid comparison between F4 and Obj
		//IL_02d4: Invalid comparison between F4 and I4
		_ = from.x;
		float x = from.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = x & 0;
		_ = blockedHalfSize.x;
		float x2 = blockedHalfSize.x;
		object obj6 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)x2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-14]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = num & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-24]");
			if (0 > (nint)obj2)
			{
				float z = from.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = z & 0;
				float z2 = blockedHalfSize.z;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)z2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					_ = to.x;
					_ = to.x;
					float x3 = to.x;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj4 = x3 & 0;
					_ = blockedHalfSize.x;
					float num2 = blockedHalfSize.x - (float)obj4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj5 = obj6 & 0;
					object obj7 = obj6 - obj5;
					float z3 = to.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj8 = z3 & 0;
					float num3 = blockedHalfSize.z - (float)obj8;
					float num4;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) && !(num3 < num2))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rsp-38]");
						if ((nint)0 < (nint)0)
						{
						}
					}
					else
					{
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
						{
							if (!(to.z < 0f))
							{
								num4 = 1f;
							}
							else
							{
								num4 = -1f;
							}
							goto IL_0334;
						}
						object obj9 = default;
						if ((nint)obj9 < 0)
						{
						}
					}
					num4 = 0f;
					goto IL_0334;
				}
			}
		}
		object obj10 = default;
		object obj11 = default;
		object obj12 = default;
		return TryFindEntryNormal((Vector3)(&obj10), (Vector3)(&obj11), (Vector3)(&obj12), out normal);
		IL_0334:
		ref Vector3 reference = ref *(Vector3*)obj6;
		float x4 = to.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj13 = x4 & 0;
		float x5 = blockedHalfSize.x;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)x5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj15 = default;
			object obj14 = obj15 & 0;
			object obj16 = default;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14))
			{
				float z4 = to.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj17 = z4 & 0;
				float z5 = blockedHalfSize.z;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)z5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17);
				float num5 = blockedHalfSize.z - (float)obj17;
				bool flag2 = num5 == 0f;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
		}
		return false;
	}

	private unsafe static bool TryFindEntryNormal(Vector3 from, Vector3 to, Vector3 blockedHalfSize, out Vector3 normal)
	{
		//IL_045c: Invalid comparison between F4 and I4
		//IL_00d1: Expected Obj, but got I4
		//IL_01ba: Invalid comparison between F4 and I4
		//IL_04ae: Expected Ref, but got VT
		//IL_04bf: Expected Ref, but got VT
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Expected Obj, but got Unknown
		//IL_0133: Expected Ref, but got VT
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		//IL_0159: Expected Ref, but got VT
		//IL_01f8: Expected Ref, but got VT
		//IL_0209: Expected Ref, but got VT
		//IL_016a: Invalid comparison between Obj and F4
		//IL_017b: Expected VT, but got I4
		//IL_0184: Expected VT, but got I4
		//IL_02ac: Invalid comparison between I4 and F4
		//IL_0538: Expected VT, but got I4
		//IL_0541: Expected VT, but got I4
		//IL_0313: Invalid comparison between F4 and I4
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Expected Obj, but got Unknown
		Vector3 vector = default;
		float num = vector.x - from.x;
		float num2 = vector.z - from.z;
		float num4 = default;
		float num3 = num4 - num4;
		ref Vector3 reference = ref *(Vector3*)null;
		_ = 0;
		Vector3 vector2 = blockedHalfSize;
		float num5 = -1f / 0f;
		int num6 = 0;
		float num7 = 1f / 0f;
		float num8 = -1f;
		int num9 = 0;
		int num10 = 0;
		float num11 = num4;
		Vector3 vector3 = default;
		while (true)
		{
			bool flag = num6 == 0;
			float num12;
			if (!flag)
			{
				object obj = num6 - 1;
				if (!flag)
				{
					if ((nint)obj != 1)
					{
						break;
					}
					num12 = num2;
				}
				else
				{
					num12 = num3;
				}
			}
			else
			{
				num12 = num;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp near ptr 00000001805E08DBh\"");
			if (num12 == 0f)
			{
				float num13 = ((Vector3*)from)->get_Item(num6);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj2 = num13 & 0;
				num11 = ((Vector3*)blockedHalfSize)->get_Item(num6);
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num11);
				vector = (Vector3)num6;
				vector2 = (Vector3)0;
				if (!flag2)
				{
					goto IL_0192;
				}
			}
			else
			{
				float num14 = vector3.get_Item(num6);
				if (!(num14 < 0f))
				{
					num8 = 1f;
				}
				float num15 = ((Vector3*)blockedHalfSize)->get_Item(num6);
				float num16 = ((Vector3*)from)->get_Item(num6);
				float num17 = num8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				object obj3 = num17 ^ 0;
				float num18 = (float)obj3 * num15;
				float num19 = num18 - num16;
				float num20 = vector3.get_Item(num6);
				float num21 = num19 / num20;
				float num22 = ((Vector3*)blockedHalfSize)->get_Item(num6);
				float num23 = ((Vector3*)from)->get_Item(num6);
				float num24 = num8 * num22;
				float num25 = num24 - num23;
				num11 = vector3.get_Item(num6);
				float num26 = num25 / num11;
				bool flag3 = !(num21 > num5);
				float num27 = num5;
				if (!flag3)
				{
					num27 = num21;
				}
				bool flag4 = num21 > num5;
				num10 = num6;
				if (!flag4)
				{
					num10 = num9;
				}
				if (!(num26 > num7))
				{
					num7 = num26;
				}
				vector = (Vector3)num6;
				vector2 = (Vector3)0;
				num5 = num27;
				num8 = -1f;
				num9 = num10;
			}
			num6++;
			if (num6 < 3)
			{
				continue;
			}
			if (!(0f > num5) && !(num5 > num7) && !(num5 > 1f))
			{
				num11 = vector3.get_Item(num9);
				bool flag5 = !(num11 < 0f);
				float num28 = 1f;
				if (!flag5)
				{
					num28 = num8;
				}
				float num29 = num28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				object obj4 = num29 ^ 0;
				bool flag6 = num9 == 0;
				if (!flag6)
				{
					bool flag7 = (byte)(num9 - 1) != 0;
					if (!flag6)
					{
						if (flag7)
						{
							return flag7;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
						IndexOutOfRangeException ex = new IndexOutOfRangeException("Invalid Vector3 index!");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
						throw ex;
					}
					return true;
				}
				reference = ref *(Vector3*)obj4;
				return true;
			}
			goto IL_0192;
			IL_0192:
			return false;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException("Invalid Vector3 index!");
		ex2._002Ector("Invalid Vector3 index!");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex2;
	}

	private unsafe static Vector3 GetNearestFaceNormal(Vector3 position, Vector3 blockedHalfSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_01b2: Invalid comparison between F4 and I4
		//IL_01fe: Expected native int or pointer, but got VT
		//IL_020c: Expected native int or pointer, but got VT
		//IL_021a: Expected native int or pointer, but got VT
		//IL_014e: Invalid comparison between F4 and I4
		//IL_01cf: Expected native int or pointer, but got VT
		//IL_01dd: Expected native int or pointer, but got VT
		//IL_01eb: Expected native int or pointer, but got VT
		//IL_018c: Expected native int or pointer, but got VT
		//IL_019a: Expected native int or pointer, but got VT
		//IL_00cb: Invalid comparison between F4 and I4
		//IL_016b: Expected native int or pointer, but got VT
		//IL_0179: Expected native int or pointer, but got VT
		//IL_0109: Expected native int or pointer, but got VT
		//IL_0117: Expected native int or pointer, but got VT
		//IL_00e8: Expected native int or pointer, but got VT
		//IL_00f6: Expected native int or pointer, but got VT
		float x = position.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = x & 0;
		float num = blockedHalfSize.x - (float)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj3 = default;
		object obj2 = obj3 & 0;
		float num2 = blockedHalfSize.y - (float)obj2;
		float z = position.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj4 = z & 0;
		float num3 = blockedHalfSize.z - (float)obj4;
		Vector3 vector = default;
		if (!(num2 < num) && !(num3 < num))
		{
			if (!(position.x < 0f))
			{
				((Vector3*)(nint)vector)->y = 0f;
				((Vector3*)(nint)vector)->x = 1f;
				return vector;
			}
			((Vector3*)(nint)vector)->y = 0f;
			((Vector3*)(nint)vector)->x = -1f;
			return vector;
		}
		if (num3 < num2)
		{
			if (!(position.z < 0f))
			{
				((Vector3*)(nint)vector)->x = 0f;
				((Vector3*)(nint)vector)->z = 1f;
				return vector;
			}
			((Vector3*)(nint)vector)->x = 0f;
			((Vector3*)(nint)vector)->z = -1f;
			return vector;
		}
		if (!(position.y < 0f))
		{
			((Vector3*)(nint)vector)->x = 0f;
			((Vector3*)(nint)vector)->z = 0f;
			((Vector3*)(nint)vector)->y = 1f;
			return vector;
		}
		((Vector3*)(nint)vector)->x = 0f;
		((Vector3*)(nint)vector)->z = 0f;
		((Vector3*)(nint)vector)->y = -1f;
		return vector;
	}

	private unsafe Vector3 GetVelocityAfterContact(Vector3 velocity, Vector3 normal)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_01e3: Expected native int or pointer, but got VT
		//IL_01f5: Expected native int or pointer, but got VT
		//IL_020d: Expected I, but got Obj
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0254: Expected native int or pointer, but got VT
		//IL_0261: Expected native int or pointer, but got VT
		//IL_01a9: Invalid comparison between I4 and F4
		//IL_01bb: Expected F4, but got I4
		float num2 = default;
		float num = num2 * num2;
		float num3 = normal.x * velocity.x;
		float num4 = normal.z * velocity.z;
		float num5 = num + num3;
		float num6 = num5 + num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num6 ^ 0;
		Vector3 vector = default;
		if (0 < (nint)obj)
		{
			float num7 = bounce + 1f;
			float num8 = normal.z * (float)obj;
			float num9 = num7 * (float)obj;
			float num10 = num8 + velocity.z;
			nint num11 = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm11,xmm2\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm11\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v3 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm11\"");
			}
			else
			{
				double num12 = Math.Sqrt(0.0);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
			if (0 > 0)
			{
				float num13 = num9 * friction;
				bool flag = !(0f > num13);
				float num14 = 0f;
				if (!flag)
				{
					num14 = num13;
				}
				float num15 = num14 / 0f;
				float num16 = 1f - num15;
				float num17 = num16 * num10;
				num10 = num17;
			}
			object obj2 = obj * bounce;
			object obj3 = obj2 * normal.z;
			float z = (float)obj3 + num10;
			((Vector3*)(nint)vector)->x = num2;
			((Vector3*)(nint)vector)->z = z;
		}
		else
		{
			((Vector3*)(nint)vector)->x = velocity.x;
			((Vector3*)(nint)vector)->z = velocity.z;
		}
		return vector;
	}

	private unsafe Vector3 ToBoxSpace(Vector3 worldPoint)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected VT, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected VT, but got Unknown
		//IL_0078: Expected native int or pointer, but got VT
		//IL_008a: Expected native int or pointer, but got VT
		float num = worldPoint.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Effects.ParticlesBoxCollision)+50]");
		float num2 = num - 0f;
		_ = worldPoint.x;
		_ = boxCentre;
		object obj = default;
		Vector3 vector = (Vector3)(obj - 56);
		Quaternion quaternion = (Quaternion)(obj - 24);
		_ = toBoxSpace;
		Vector3 vector2 = quaternion * vector;
		Vector3 vector3 = default;
		((Vector3*)(nint)vector3)->x = vector2.x;
		((Vector3*)(nint)vector3)->z = vector2.z;
		return vector3;
	}

	private static bool IsInside(Vector3 position, Vector3 halfSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0027: Invalid comparison between F4 and Obj
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0065: Invalid comparison between F4 and Obj
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00a3: Invalid comparison between F4 and Obj
		//IL_00c6: Invalid comparison between F4 and I4
		float x = position.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = x & 0;
		float x2 = halfSize.x;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)x2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			float y = position.y;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = y & 0;
			float y2 = halfSize.y;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)y2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
			{
				float z = position.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = z & 0;
				float z2 = halfSize.z;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)z2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
				float num = halfSize.z - (float)obj3;
				bool flag2 = num == 0f;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
		}
		return false;
	}

	private unsafe static Vector3 Abs(Vector3 vector)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected F4, but got Unknown
		//IL_0022: Expected native int or pointer, but got VT
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected F4, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected F4, but got Unknown
		//IL_0063: Expected native int or pointer, but got VT
		//IL_0070: Expected native int or pointer, but got VT
		float x = vector.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float x2 = x & 0;
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = x2;
		float z = vector.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float z2 = z & 0;
		float y = vector.y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float y2 = y & 0;
		((Vector3*)(nint)vector2)->z = z2;
		((Vector3*)(nint)vector2)->y = y2;
		return vector2;
	}
}
