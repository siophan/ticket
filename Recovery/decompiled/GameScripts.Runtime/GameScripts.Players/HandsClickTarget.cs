using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Players;

public class HandsClickTarget : MonoBehaviour
{
	private HandsClick click = HandsClick.PutOn;

	private bool IsClickable__BackingField;

	private Action m_OnPressed;

	public HandsClick Click => click;

	public bool IsClickable
	{
		get
		{
			return IsClickable__BackingField;
		}
		private set
		{
			IsClickable__BackingField = value;
		}
	}

	public event Action OnPressed
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPressed;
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
				bool flag3 = (object)obj == this.m_OnPressed;
				Delegate obj4;
				if ((object)obj == this.m_OnPressed)
				{
					this.m_OnPressed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPressed;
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
			Delegate obj = this.m_OnPressed;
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
				bool flag3 = (object)obj == this.m_OnPressed;
				Delegate obj4;
				if ((object)obj == this.m_OnPressed)
				{
					this.m_OnPressed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPressed;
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

	public void EnableClicking()
	{
		IsClickable__BackingField = true;
	}

	public void DisableClicking()
	{
		IsClickable__BackingField = false;
	}

	public void Press()
	{
		if (IsClickable__BackingField)
		{
			Action onPressed = this.m_OnPressed;
			if (this.m_OnPressed != null)
			{
				IntPtr invoke_impl = ((Delegate)onPressed).invoke_impl;
				IntPtr method = ((Delegate)onPressed).method;
				IntPtr method_code = ((Delegate)onPressed).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v33 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}
}
