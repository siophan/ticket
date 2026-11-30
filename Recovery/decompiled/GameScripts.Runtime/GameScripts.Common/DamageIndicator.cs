using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.FlyingItemsFactory;
using UnityEngine;

namespace GameScripts.Common;

public class DamageIndicator : MonoBehaviour, IInjectable
{
	private float heightAboveHealthBar = 0.3f;

	private IFlyingItemsFactory flyingItemsFactory;

	private Health health;

	private unsafe Vector3 SpawnPosition
	{
		get
		{
			//IL_00ff: Expected VT, but got Obj
			//IL_0095: Expected I, but got Obj
			//IL_00a5: Expected Obj, but got I
			//IL_00da: Expected native int or pointer, but got VT
			//IL_00e7: Expected native int or pointer, but got VT
			Health health = this.health;
			if ((object)this.health != null && (object)health.healthBar != null)
			{
				Transform transform = health.healthBar.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					nint num = (nint)typeof(Vector3);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
					object obj = 0;
					float num2 = heightAboveHealthBar;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rdx_v4+20]");
					float num3 = num2 * 0f;
					float z = num3 + position.z;
					Vector3 vector = default;
					float x = default;
					((Vector3*)(nint)vector)->x = x;
					((Vector3*)(nint)vector)->z = z;
					return vector;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	private void Construct(IFlyingItemsFactory flyingItemsFactory)
	{
		this.flyingItemsFactory = flyingItemsFactory;
	}

	private void Awake()
	{
		Health component = GetComponent<Health>();
		health = component;
	}

	private void OnEnable()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		Health health = this.health;
		Action<float> b = Play;
		Delegate obj = health.OnDamaged;
		float damageAmount = default;
		Action<float> action = default;
		while (true)
		{
			Delegate obj2 = Delegate.Combine(obj, b);
			Action<float> onDamaged;
			if ((object)obj2 == null)
			{
				onDamaged = null;
			}
			else
			{
				((DamageIndicator)(object)obj2).Play(damageAmount);
				bool flag = action == null;
				onDamaged = action;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == health.OnDamaged;
			Delegate obj3;
			if ((object)obj == health.OnDamaged)
			{
				health.OnDamaged = onDamaged;
				obj3 = obj;
			}
			else
			{
				obj3 = health.OnDamaged;
			}
			DamageIndicator damageIndicator = (DamageIndicator)(health + 64);
			if (!flag2)
			{
				damageIndicator.Play(damageAmount);
				obj = obj3;
				continue;
			}
			damageIndicator.Play(damageAmount);
			return;
		}
		Play(damageAmount);
	}

	private void OnDisable()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		Health health = this.health;
		Action<float> value = Play;
		Delegate obj = health.OnDamaged;
		float damageAmount = default;
		Action<float> action = default;
		while (true)
		{
			Delegate obj2 = Delegate.Remove(obj, value);
			Action<float> onDamaged;
			if ((object)obj2 == null)
			{
				onDamaged = null;
			}
			else
			{
				((DamageIndicator)(object)obj2).Play(damageAmount);
				bool flag = action == null;
				onDamaged = action;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == health.OnDamaged;
			Delegate obj3;
			if ((object)obj == health.OnDamaged)
			{
				health.OnDamaged = onDamaged;
				obj3 = obj;
			}
			else
			{
				obj3 = health.OnDamaged;
			}
			DamageIndicator damageIndicator = (DamageIndicator)(health + 64);
			if (!flag2)
			{
				damageIndicator.Play(damageAmount);
				obj = obj3;
				continue;
			}
			damageIndicator.Play(damageAmount);
			return;
		}
		Play(damageAmount);
	}

	public void Play(float damageAmount)
	{
		//IL_032a: Expected I, but got Obj
		//IL_01fd: Expected I4, but got Obj
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_0220: Expected I, but got Obj
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_0258: Expected Obj, but got I
		//IL_0261: Expected Obj, but got I4
		//IL_02d5: Expected Obj, but got I
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Expected Obj, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected Obj, but got Unknown
		Health health = this.health;
		IFlyingItemsFactory flyingItemsFactory = this.flyingItemsFactory;
		Transform transform = health.healthBar.transform;
		Vector3 position = transform.position;
		nint num = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
		double num2 = default;
		if ((nint)0 >= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm1\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805F8C9Ch\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 == 0)
			{
				object obj = num2 & 1;
				bool flag = obj == null;
				double num3 = num2;
				double num4 = 0.5;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,qword ptr [182F533D0h]\"");
					num3 = num2;
					num4 = 0.5;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm6,xmm1\"");
				double num3 = Math.Floor(damageAmount);
				double num4 = 0.5;
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,qword ptr [182F47BF8h]\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805F8CD7h\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
			double num5 = default;
			if ((nint)0 == 0)
			{
				object obj2 = num2 & 1;
				bool flag2 = obj2 == null;
				double num3 = num2;
				double num4 = num5;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,qword ptr [182F533D0h]\"");
					num3 = num2;
					num4 = num5;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm6,qword ptr [182F47BC8h]\"");
				double num3 = Math.Ceiling(damageAmount);
				double num4 = num5;
			}
		}
		object obj3 = default;
		object arg = (int)obj3;
		string text = $"-{arg}";
		nint num6 = (nint)flyingItemsFactory;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ r10_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0298;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ r10_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+90]");
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			object obj6 = obj5 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r9_v3+v325 @ rax_v20*8]");
			if (0 == (nint)typeof(IFlyingItemsFactory))
			{
				break;
			}
			obj5++;
			object obj7 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ r10_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+126]");
			if ((nint)obj7 < 0)
			{
				continue;
			}
			goto IL_0298;
		}
		object obj8 = obj5 + obj5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r9_v3+8+v382 @ rcx_v17*8]");
		object obj9 = (nint)0 + (nint)3;
		object obj10 = obj9 + 19;
		object obj11 = obj10 << 4;
		object obj12 = obj11 + num6;
		goto IL_02a7;
		IL_02a7:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v379 @ rax_v13] (should have been resolved before IL gen)");
		return;
		IL_0298:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02a7;
	}
}
