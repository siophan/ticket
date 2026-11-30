using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.UpdateProvider;

public class UpdateProvider : MonoBehaviour, IUpdateProvider, IService, IInjectable
{
	private Action m_OnUpdate;

	private Action m_OnAppFocusLost;

	private Action m_OnAppFocusEnter;

	public event Action OnUpdate
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnUpdate;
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
				bool flag3 = (object)obj == this.m_OnUpdate;
				Delegate obj4;
				if ((object)obj == this.m_OnUpdate)
				{
					this.m_OnUpdate = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnUpdate;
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
			Delegate obj = this.m_OnUpdate;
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
				bool flag3 = (object)obj == this.m_OnUpdate;
				Delegate obj4;
				if ((object)obj == this.m_OnUpdate)
				{
					this.m_OnUpdate = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnUpdate;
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

	public event Action OnAppFocusLost
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnAppFocusLost;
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
				bool flag3 = (object)obj == this.m_OnAppFocusLost;
				Delegate obj4;
				if ((object)obj == this.m_OnAppFocusLost)
				{
					this.m_OnAppFocusLost = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAppFocusLost;
				}
				object obj5 = this + 40;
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
			Delegate obj = this.m_OnAppFocusLost;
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
				bool flag3 = (object)obj == this.m_OnAppFocusLost;
				Delegate obj4;
				if ((object)obj == this.m_OnAppFocusLost)
				{
					this.m_OnAppFocusLost = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAppFocusLost;
				}
				object obj5 = this + 40;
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

	public event Action OnAppFocusEnter
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnAppFocusEnter;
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
				bool flag3 = (object)obj == this.m_OnAppFocusEnter;
				Delegate obj4;
				if ((object)obj == this.m_OnAppFocusEnter)
				{
					this.m_OnAppFocusEnter = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAppFocusEnter;
				}
				object obj5 = this + 48;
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
			Delegate obj = this.m_OnAppFocusEnter;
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
				bool flag3 = (object)obj == this.m_OnAppFocusEnter;
				Delegate obj4;
				if ((object)obj == this.m_OnAppFocusEnter)
				{
					this.m_OnAppFocusEnter = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAppFocusEnter;
				}
				object obj5 = this + 48;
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

	private void Update()
	{
		Action onUpdate = this.m_OnUpdate;
		if (this.m_OnUpdate != null)
		{
			IntPtr invoke_impl = ((Delegate)onUpdate).invoke_impl;
			IntPtr method = ((Delegate)onUpdate).method;
			IntPtr method_code = ((Delegate)onUpdate).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void OnApplicationQuit()
	{
		Action onAppFocusLost = this.m_OnAppFocusLost;
		if (this.m_OnAppFocusLost != null)
		{
			IntPtr invoke_impl = ((Delegate)onAppFocusLost).invoke_impl;
			IntPtr method = ((Delegate)onAppFocusLost).method;
			IntPtr method_code = ((Delegate)onAppFocusLost).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		Action action = (hasFocus ? this.m_OnAppFocusEnter : this.m_OnAppFocusLost);
		if (action != null)
		{
			IntPtr invoke_impl = ((Delegate)action).invoke_impl;
			IntPtr method = ((Delegate)action).method;
			IntPtr method_code = ((Delegate)action).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v26 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
