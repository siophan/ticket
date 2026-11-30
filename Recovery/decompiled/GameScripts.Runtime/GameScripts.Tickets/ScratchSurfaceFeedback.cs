using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Effects;
using UnityEngine;

namespace GameScripts.Tickets;

public class ScratchSurfaceFeedback : MonoBehaviour
{
	private ParticleSystem flakes;

	private ParticlesBoxCollision flakesCollision;

	private ParticleSystem dust;

	private ParticlesBoxCollision dustCollision;

	private float flakesPerFoil = 700f;

	private float dustPerFoil = 1050f;

	private float flakeSpawnSpread = 0.003f;

	private float flakePushSpeed = 0.35f;

	private float flakeLiftSpeed = 0.2f;

	private float flakeScatterSpeed = 0.12f;

	private float dustSpeedShare = 0.7f;

	private int revealBurstFlakes = 90;

	private int revealBurstDust = 90;

	private float revealBurstLiftSpeed = 0.45f;

	private ScratchSurface surface;

	private float pendingFlakes;

	private float pendingDust;

	private void Awake()
	{
		ScratchSurface component = GetComponent<ScratchSurface>();
		surface = component;
		ParticlesBoxCollision particlesBoxCollision = flakesCollision;
		BoxCollider ticketCollider = surface.TicketCollider;
		particlesBoxCollision.box = ticketCollider;
		ParticlesBoxCollision particlesBoxCollision2 = dustCollision;
		BoxCollider ticketCollider2 = surface.TicketCollider;
		particlesBoxCollision2.box = ticketCollider2;
	}

	private void OnEnable()
	{
		ScratchSurface.ScratchedHandler value = ShedFoil;
		surface.OnScratched += value;
		Action value2 = BurstLeftoverFoil;
		surface.OnRevealed += value2;
	}

	private void OnDisable()
	{
		ScratchSurface.ScratchedHandler value = ShedFoil;
		surface.OnScratched -= value;
		Action value2 = BurstLeftoverFoil;
		surface.OnRevealed -= value2;
	}

	private unsafe void ShedFoil(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_007b: Invalid comparison between Obj and F4
		//IL_00e1: Expected VT, but got Ref
		//IL_0131: Expected VT, but got Ref
		object obj2 = default;
		object obj = obj2 - 120;
		_ = strokeEnd.x;
		float num = strokeEnd.z - strokeStart.z;
		_ = strokeStart.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		object obj3 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
		{
		}
		float num2 = removedFoil * flakesPerFoil;
		float owed = num2 + pendingFlakes;
		object obj4 = default;
		Vector3 strokeEnd2 = default;
		Vector3 strokeDirection = default;
		float speedShare = default;
		float num3 = ShedAlongStroke(flakes, owed, (Vector3)(&obj4), strokeEnd2, strokeDirection, speedShare);
		float num4 = removedFoil * dustPerFoil;
		pendingFlakes = num3;
		float owed2 = num4 + pendingDust;
		object obj5 = default;
		float num5 = ShedAlongStroke(dust, owed2, (Vector3)(&obj5), strokeEnd2, strokeDirection, speedShare);
		pendingDust = num5;
	}

	private unsafe float ShedAlongStroke(ParticleSystem system, float owed, Vector3 strokeStart, Vector3 strokeEnd, Vector3 strokeDirection, float speedShare)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_008f: Expected Obj, but got I4
		//IL_02fd: Invalid comparison between I4 and F4
		//IL_0107: Expected Obj, but got I4
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected VT, but got Unknown
		//IL_0194: Expected Obj, but got I4
		//IL_01a7: Expected VT, but got Ref
		//IL_01a7: Expected Ref, but got VT
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected VT, but got Unknown
		//IL_01c2: Expected VT, but got Ref
		//IL_01c2: Expected Ref, but got VT
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected VT, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_029e: Expected F4, but got I
		object obj2 = default;
		object obj = obj2 - 408;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r15d,xmm2\"");
		object obj3 = default;
		bool flag = (nint)obj3 <= 0;
		float result = owed;
		if (!flag)
		{
			object obj4 = 0;
			ScratchSurface scratchSurface = default;
			object obj5 = default;
			object obj6 = default;
			bool flag2;
			object obj7 = default;
			do
			{
				float value = UnityEngine.Random.value;
				if (0f > value || !(value > 1f))
				{
					Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
					scratchSurface = surface;
					float num = insideUnitSphere.z * flakeSpawnSpread;
				}
				Vector3 forward = scratchSurface.foilArea.forward;
				Vector3 insideUnitSphere2 = UnityEngine.Random.insideUnitSphere;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				obj = 0;
				_ = 0;
				if ((object)system != null)
				{
					if (!system.isPlaying)
					{
						system.Play();
					}
					_ = 0;
					_ = 0;
					ParticleSystem.EmitParams emitParams = (ParticleSystem.EmitParams)(obj - 112);
					_ = 0;
					_ = 0;
					_ = 0;
					_ = 0;
					_ = 0;
					obj = 0;
					_ = 0;
					((ParticleSystem.EmitParams*)emitParams)->position = (Vector3)(&obj5);
					ParticleSystem.EmitParams emitParams2 = (ParticleSystem.EmitParams)(obj - 112);
					((ParticleSystem.EmitParams*)emitParams2)->velocity = (Vector3)(&obj6);
					ParticleSystem.EmitParams emitParams3 = (ParticleSystem.EmitParams)(obj + 80);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-70]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-60]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+10]");
					_ = 0;
					system.Emit(emitParams3, 1);
					obj4++;
					flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					obj6 = obj7;
					obj5 = obj7;
					continue;
				}
				throw new NullReferenceException();
			}
			while (flag2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+1B0]");
			result = 0f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,r15d\"");
		return result;
	}

	private void BurstLeftoverFoil()
	{
		BurstOffLeftoverFoil(flakes, revealBurstFlakes, 1f);
		BurstOffLeftoverFoil(dust, revealBurstDust, dustSpeedShare);
	}

	private unsafe void BurstOffLeftoverFoil(ParticleSystem system, int count, float speedShare)
	{
		//IL_006a: Expected Obj, but got I4
		//IL_0248: Expected Obj, but got I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0141: Expected Obj, but got F4
		//IL_01f5: Expected VT, but got Ref
		//IL_01f5: Expected VT, but got Ref
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		if (count <= 0)
		{
			return;
		}
		object obj = 0;
		Vector2 vector = default;
		float z = default;
		float num9 = default;
		Vector2 vector3 = default;
		do
		{
			object obj2 = 0;
			do
			{
				float value = UnityEngine.Random.value;
				float value2 = UnityEngine.Random.value;
				if (!surface.IsCovered(vector))
				{
					obj2++;
					continue;
				}
				ScratchSurface scratchSurface = surface;
				Vector3 forward = scratchSurface.foilArea.forward;
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				ScratchSurface scratchSurface2 = surface;
				object obj3 = vector ^ -0f;
				float num = flakeScatterSpeed * insideUnitSphere.z;
				float num2 = (float)obj3 * revealBurstLiftSpeed;
				object obj4 = forward.z ^ -0f;
				float num3 = (float)obj4 * revealBurstLiftSpeed;
				float num4 = flakeScatterSpeed * (float)vector;
				float num5 = num3 + num;
				float num6 = num2 + num4;
				float y = value2 - 0.5f;
				float x = value - 0.5f;
				Vector3 vector2 = scratchSurface2.foilArea.TransformPoint(x, y, z);
				float num7 = num6 * speedShare;
				float num8 = num5 * speedShare;
				Emit(system, (Vector3)(&num9), (Vector3)(&vector3));
				break;
			}
			while ((nint)obj2 < 8);
			obj++;
		}
		while ((nint)obj < count);
	}

	private unsafe bool TryFindCoveredFoilPoint(out Vector2 foilPoint)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_00a7: Expected Ref, but got VT
		//IL_008d: Expected I4, but got Obj
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		object obj = 0;
		Vector2 vector = default;
		while (true)
		{
			float value = UnityEngine.Random.value;
			float value2 = UnityEngine.Random.value;
			ref Vector2 reference = ref *(Vector2*)vector;
			if ((object)surface == null)
			{
				break;
			}
			if (!surface.IsCovered(vector))
			{
				obj++;
				if ((nint)obj >= 8)
				{
					reference = ref *(Vector2*)null;
					return false;
				}
				continue;
			}
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe static void Emit(ParticleSystem system, Vector3 position, Vector3 velocity)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0074: Expected VT, but got Ref
		//IL_0081: Expected VT, but got Ref
		//IL_0094: Expected VT, but got Ref
		//IL_00ae: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		if (!system.isPlaying)
		{
			system.Play();
		}
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		ParticleSystem.EmitParams emitParams = default;
		float num = default;
		emitParams.position = (Vector3)(&num);
		emitParams.velocity = (Vector3)(&num);
		ParticleSystem.EmitParams emitParams2 = (ParticleSystem.EmitParams)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 64));
		_ = 0;
		_ = 0;
		obj = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-70]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-80]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-60]");
		_ = 0;
		system.Emit(emitParams2, 1);
	}
}
