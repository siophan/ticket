using System;
using Cpp2ILInjected;
using GameScripts.Currency.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory;

public abstract class FlyingItem : MonoBehaviour
{
	protected TMP_Text textField;

	protected float moveUpDistance = 2f;

	protected float duration = 0.5f;

	protected float finalScale = 0.5f;

	protected float fadingStartOffset = 0.5f;

	private Action m_OnDestroyed;

	private static Action<FlyingItem> m_OnDestroyedGlobal;

	public event Action OnDestroyed
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDestroyed;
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
				bool flag3 = (object)obj == this.m_OnDestroyed;
				Delegate obj4;
				if ((object)obj == this.m_OnDestroyed)
				{
					this.m_OnDestroyed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnDestroyed;
				}
				object obj5 = this + 56;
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
			Delegate obj = this.m_OnDestroyed;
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
				bool flag3 = (object)obj == this.m_OnDestroyed;
				Delegate obj4;
				if ((object)obj == this.m_OnDestroyed)
				{
					this.m_OnDestroyed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnDestroyed;
				}
				object obj5 = this + 56;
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

	public static event Action<FlyingItem> OnDestroyedGlobal
	{
		add
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_000e: Expected Obj, but got I4
			//IL_0050: Expected I, but got Obj
			//IL_0060: Expected Obj, but got I
			nint num = (nint)typeof(FlyingItem);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+98]");
			object obj = 0;
			Delegate obj2 = (Delegate)obj;
			object obj5 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Combine(obj2, value);
				object obj4;
				if ((object)obj3 == null)
				{
					obj4 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				nint num2 = (nint)typeof(FlyingItem);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v5 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+98]");
				object obj6 = 0;
				bool flag2 = obj2 == obj6;
				Delegate obj7;
				if (obj2 == obj6)
				{
					obj6 = obj4;
					obj7 = obj2;
				}
				else
				{
					obj7 = (Delegate)obj6;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj7;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_000e: Expected Obj, but got I4
			//IL_0050: Expected I, but got Obj
			//IL_0060: Expected Obj, but got I
			nint num = (nint)typeof(FlyingItem);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+98]");
			object obj = 0;
			Delegate obj2 = (Delegate)obj;
			object obj5 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				object obj4;
				if ((object)obj3 == null)
				{
					obj4 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				nint num2 = (nint)typeof(FlyingItem);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v5 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+98]");
				object obj6 = 0;
				bool flag2 = obj2 == obj6;
				Delegate obj7;
				if (obj2 == obj6)
				{
					obj6 = obj4;
					obj7 = obj2;
				}
				else
				{
					obj7 = (Delegate)obj6;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj7;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public abstract void Play(Vector3 position);

	public abstract void Play(Vector3 fromPosition, Vector3 toPosition);

	public virtual void Play(Vector3 position, Price price)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v8 @ r8_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1E0] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r8_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+170] (should have been resolved before IL gen)");
	}

	public virtual void Play(Vector3 fromPosition, Vector3 toPosition, Price price)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v10 @ r8_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1E0] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v22 @ r9_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+180] (should have been resolved before IL gen)");
	}

	public void Play(Vector3 position, string text)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v8 @ r8_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1B0] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r8_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+170] (should have been resolved before IL gen)");
	}

	public void Play(Vector3 position, string text, Color color)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0023: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v10 @ r8_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1B0] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v23 @ r8_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1C0] (should have been resolved before IL gen)");
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v32 @ r8_v5 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+170] (should have been resolved before IL gen)");
	}

	public void Play(Vector3 position, string text, Color color, float duration)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0023: Expected I, but got Obj
		//IL_0032: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v10 @ r8_v1 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1B0] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v23 @ r8_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1C0] (should have been resolved before IL gen)");
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v32 @ r8_v5 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+1D0] (should have been resolved before IL gen)");
		nint num4 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v39 @ r8_v7 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+170] (should have been resolved before IL gen)");
	}

	protected virtual void SetText(string text)
	{
		//IL_0044: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I
		if ((bool)textField)
		{
			TMP_Text tMP_Text = textField;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v75 @ rax_v16 (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
		throw new NullReferenceException();
	}

	protected virtual void SetTextColor(Color color)
	{
		//IL_0044: Expected I, but got Obj
		if ((bool)textField)
		{
			TMP_Text tMP_Text = textField;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v96 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		}
	}

	protected virtual void SetDuration(float duration)
	{
		this.duration = duration;
	}

	protected virtual void SetPrice(Price price)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
		throw new NullReferenceException();
	}

	private void OnDestroy()
	{
		//IL_0086: Expected I, but got Obj
		//IL_0096: Expected Obj, but got I
		//IL_0024: Expected Obj, but got I
		//IL_0034: Expected Obj, but got I
		//IL_0044: Expected Obj, but got I
		Action onDestroyed = this.m_OnDestroyed;
		if (this.m_OnDestroyed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v27.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		nint num = (nint)typeof(FlyingItem);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+98]");
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v5+18]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v5+28]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v5+40]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v58 @ rax_v4 (should have been resolved before IL gen)");
		}
	}

	public void SetTextSize(float size)
	{
		if ((bool)textField)
		{
			textField.fontSize = size;
		}
	}

	public abstract void SetIcon(Sprite icon);
}
