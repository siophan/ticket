using System;
using Cpp2ILInjected;
using GameScripts.UI.ProgressBars;
using UnityEngine;

namespace GameScripts.Common;

public abstract class Health : MonoBehaviour
{
	private HealthBar healthBar;

	private float CurrentHealth__BackingField;

	private readonly ReactiveBool IsAlive__BackingField;

	private Action<float> m_OnHealthChanged;

	private Action<float> m_OnDamaged;

	private Action m_OnDied;

	public abstract float MaxHealth { get; }

	public float CurrentHealth
	{
		get
		{
			return CurrentHealth__BackingField;
		}
		private set
		{
			CurrentHealth__BackingField = value;
		}
	}

	public ReactiveBool IsAlive => IsAlive__BackingField;

	public float NormalizedHealth
	{
		get
		{
			//IL_0005: Expected I, but got Obj
			//IL_005a: Expected F4, but got I4
			//IL_0034: Expected I, but got Obj
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
			object obj = default;
			if ((nint)obj > 0)
			{
				nint num2 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v30 @ rdx_v3 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
				return CurrentHealth__BackingField / (float)obj;
			}
			return 0f;
		}
	}

	public HealthBar HealthBar => healthBar;

	public event Action<float> OnHealthChanged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHealthChanged;
			Action<float> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<float> onHealthChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHealthChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<float>);
					onHealthChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnHealthChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnHealthChanged)
				{
					this.m_OnHealthChanged = onHealthChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnHealthChanged;
				}
				object obj4 = this + 56;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHealthChanged;
			Action<float> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<float> onHealthChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHealthChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<float>);
					onHealthChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnHealthChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnHealthChanged)
				{
					this.m_OnHealthChanged = onHealthChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnHealthChanged;
				}
				object obj4 = this + 56;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action<float> OnDamaged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDamaged;
			Action<float> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<float> onDamaged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onDamaged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<float>);
					onDamaged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnDamaged;
				Delegate obj3;
				if ((object)obj == this.m_OnDamaged)
				{
					this.m_OnDamaged = onDamaged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnDamaged;
				}
				object obj4 = this + 64;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDamaged;
			Action<float> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<float> onDamaged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onDamaged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<float>);
					onDamaged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnDamaged;
				Delegate obj3;
				if ((object)obj == this.m_OnDamaged)
				{
					this.m_OnDamaged = onDamaged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnDamaged;
				}
				object obj4 = this + 64;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnDied
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDied;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnDied;
				Delegate obj4;
				if ((object)obj == this.m_OnDied)
				{
					this.m_OnDied = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnDied;
				}
				object obj5 = this + 72;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDied;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnDied;
				Delegate obj4;
				if ((object)obj == this.m_OnDied)
				{
					this.m_OnDied = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnDied;
				}
				object obj5 = this + 72;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Start()
	{
		//IL_000b: Invalid comparison between I4 and F4
		//IL_0058: Expected I, but got Obj
		//IL_00c1: Expected Obj, but got I
		//IL_00d1: Expected Obj, but got I
		//IL_00e1: Expected Obj, but got I
		if (0f < CurrentHealth__BackingField)
		{
			return;
		}
		ReactiveBool reactiveBool = IsAlive__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rax_v2 (GameScripts.Common.ReactiveBool)+10]");
		if ((nint)0 != 0)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v122 @ rdx_v3 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
			CurrentHealth__BackingField = 0f;
			UpdateHealthBar();
			IsAlive__BackingField.Value = true;
			Action<float> onHealthChanged = this.m_OnHealthChanged;
			if (this.m_OnHealthChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v5 (System.Action`1<System.Single>)+18]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v5 (System.Action`1<System.Single>)+28]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v5 (System.Action`1<System.Single>)+40]");
				object obj3 = 0;
				float num2 = CurrentHealth__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v109 @ rax_v9 (should have been resolved before IL gen)");
			}
		}
	}

	public void ResetHealth()
	{
		//IL_0005: Expected I, but got Obj
		//IL_006d: Expected Obj, but got I
		//IL_007d: Expected Obj, but got I
		//IL_008d: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
		float num2 = default;
		CurrentHealth__BackingField = num2;
		UpdateHealthBar();
		IsAlive__BackingField.Value = true;
		Action<float> onHealthChanged = this.m_OnHealthChanged;
		if (this.m_OnHealthChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v3 (System.Action`1<System.Single>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v3 (System.Action`1<System.Single>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v3 (System.Action`1<System.Single>)+40]");
			object obj3 = 0;
			float num3 = CurrentHealth__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v41 @ rax_v6 (should have been resolved before IL gen)");
		}
	}

	public void TakeDamage(float amount)
	{
		//IL_003d: Invalid comparison between I4 and F4
		//IL_0201: Invalid comparison between I4 and F4
		//IL_00f9: Expected Obj, but got I4
		//IL_011e: Expected I, but got Obj
		//IL_013b: Expected Obj, but got I
		ReactiveBool reactiveBool = IsAlive__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (GameScripts.Common.ReactiveBool)+10]");
		float num = default;
		if ((nint)0 == 0 || !(0f < num))
		{
			return;
		}
		float num2 = CurrentHealth__BackingField;
		if (CurrentHealth__BackingField > num)
		{
			num2 = num;
		}
		float num3 = CurrentHealth__BackingField - num2;
		CurrentHealth__BackingField = num3;
		UpdateHealthBar();
		Action<float> onHealthChanged = this.m_OnHealthChanged;
		if (this.m_OnHealthChanged != null)
		{
			num = CurrentHealth__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v204 @ rcx_v3 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
		}
		Action<float> onDamaged = this.m_OnDamaged;
		if (this.m_OnDamaged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v225 @ rcx_v5 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
			num = num2;
		}
		if (!(0f < CurrentHealth__BackingField))
		{
			IsAlive__BackingField.Value = false;
			bool flag = this.healthBar;
			bool flag2 = !flag;
			object obj = 0;
			if (!flag2)
			{
				HealthBar healthBar = this.healthBar;
				nint num4 = (nint)healthBar;
				num = ((ShowerHider)healthBar).defaultDuration;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ r8_v7 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+1B8]");
				obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v296 @ r8_v7 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+1B0] (should have been resolved before IL gen)");
			}
			Action onDied = this.m_OnDied;
			if (this.m_OnDied != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v119.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	public void Heal(float amount)
	{
		//IL_003d: Invalid comparison between I4 and F4
		//IL_0059: Expected I, but got Obj
		//IL_007d: Invalid comparison between I4 and F4
		//IL_008f: Expected F4, but got I4
		ReactiveBool reactiveBool = IsAlive__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (GameScripts.Common.ReactiveBool)+10]");
		if ((nint)0 != 0 && 0f < amount)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v89 @ rdx_v2 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
			float num2 = amount + CurrentHealth__BackingField;
			bool flag = !(0f > num2);
			float num3 = 0f;
			if (!flag)
			{
				num3 = num2;
			}
			CurrentHealth__BackingField = num3;
			UpdateHealthBar();
			Action<float> onHealthChanged = this.m_OnHealthChanged;
			if (this.m_OnHealthChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v54 @ rcx_v3 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	private void Die()
	{
		//IL_003d: Expected Obj, but got I4
		//IL_0062: Expected I, but got Obj
		//IL_0072: Expected Obj, but got I
		IsAlive__BackingField.Value = false;
		bool flag = this.healthBar;
		bool flag2 = !flag;
		object obj = 0;
		if (!flag2)
		{
			HealthBar healthBar = this.healthBar;
			nint num = (nint)healthBar;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ r8_v4 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+1B8]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v154 @ r8_v4 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+1B0] (should have been resolved before IL gen)");
		}
		Action onDied = this.m_OnDied;
		if (this.m_OnDied != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v105.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void UpdateHealthBar()
	{
		//IL_0044: Expected I, but got Obj
		//IL_0053: Expected I, but got Obj
		//IL_0078: Expected F4, but got I4
		//IL_008b: Expected I, but got Obj
		if ((bool)this.healthBar)
		{
			HealthBar healthBar = this.healthBar;
			nint num = (nint)healthBar;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v110 @ r8_v3 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+1A0] (should have been resolved before IL gen)");
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v115 @ rdx_v4 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
			object obj = default;
			bool flag = (nint)obj <= 0;
			float toNormalizedValue = 0f;
			if (!flag)
			{
				nint num3 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v188 @ rdx_v7 (Il2CppClass<GameScripts.Common.Health>)+170] (should have been resolved before IL gen)");
				toNormalizedValue = CurrentHealth__BackingField / (float)obj;
			}
			this.healthBar.UpdateFillAnimated(toNormalizedValue);
			this.healthBar.UpdateHealthText(CurrentHealth__BackingField);
		}
	}

	protected Health()
	{
		ReactiveBool reactiveBool = new ReactiveBool(value: true);
		IsAlive__BackingField = reactiveBool;
		base._002Ector();
	}
}
