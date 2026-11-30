using System;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveProperty<T>
{
	protected T value;

	private Action<T> m_OnValueChanged;

	private Action m_OnChanged;

	public T Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			Action<T> onValueChanged = this.OnValueChanged;
			if (this.OnValueChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v5 @ rcx_v1 (System.Action`1<T>)+18] (should have been resolved before IL gen)");
			}
			Action onChanged = this.OnChanged;
			if (this.OnChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v30.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	public event Action<T> OnValueChanged
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected Obj, but got Unknown
			//IL_005f: Expected Obj, but got I
			//IL_002b: Expected Obj, but got I4
			Action<T> action = this.OnValueChanged;
			object obj = this + 24;
			object obj5 = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(action, value);
				object obj4;
				if ((object)obj2 == null)
				{
					Delegate obj3 = value;
					obj4 = 0;
				}
				else
				{
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveProperty`1::add_OnValueChanged>)+10]");
					Delegate obj3 = (Delegate)0;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = action == obj;
				Action<T> action2;
				if (action == obj)
				{
					obj = obj4;
					action2 = action;
				}
				else
				{
					action2 = (Action<T>)obj;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					action = action2;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected Obj, but got Unknown
			//IL_005f: Expected Obj, but got I
			//IL_002b: Expected Obj, but got I4
			Action<T> action = this.OnValueChanged;
			object obj = this + 24;
			object obj5 = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(action, value);
				object obj4;
				if ((object)obj2 == null)
				{
					Delegate obj3 = value;
					obj4 = 0;
				}
				else
				{
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rax_v9 (Il2CppMethodRgctx<GameScripts.Common.ReactiveProperty`1::remove_OnValueChanged>)+10]");
					Delegate obj3 = (Delegate)0;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = action == obj;
				Action<T> action2;
				if (action == obj)
				{
					obj = obj4;
					action2 = action;
				}
				else
				{
					action2 = (Action<T>)obj;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					action = action2;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnChanged
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.OnChanged;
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
				bool flag3 = (object)obj == this.OnChanged;
				Delegate obj4;
				if ((object)obj == this.OnChanged)
				{
					this.OnChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.OnChanged;
				}
				object obj5 = this + 32;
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
			Delegate obj = this.OnChanged;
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
				bool flag3 = (object)obj == this.OnChanged;
				Delegate obj4;
				if ((object)obj == this.OnChanged)
				{
					this.OnChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.OnChanged;
				}
				object obj5 = this + 32;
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

	public ReactiveProperty()
	{
		//IL_000d: Expected VT, but got Obj
		value = (T)null;
	}

	public ReactiveProperty(T value)
	{
		this.value = value;
	}

	public void SetSilent(T value)
	{
		this.value = value;
	}
}
