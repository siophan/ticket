using System;
using Cpp2ILInjected;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class HorizontalLayoutGroupHandler : HorizontalLayoutGroup
{
	private Action m_OnReady;

	public event Action OnReady
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnReady;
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
				bool flag3 = (object)obj == this.m_OnReady;
				Delegate obj4;
				if ((object)obj == this.m_OnReady)
				{
					this.m_OnReady = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnReady;
				}
				object obj5 = this + 120;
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
			Delegate obj = this.m_OnReady;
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
				bool flag3 = (object)obj == this.m_OnReady;
				Delegate obj4;
				if ((object)obj == this.m_OnReady)
				{
					this.m_OnReady = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnReady;
				}
				object obj5 = this + 120;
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

	public override void SetLayoutHorizontal()
	{
		base.SetLayoutHorizontal();
		Action onReady = this.m_OnReady;
		if (this.m_OnReady != null)
		{
			IntPtr invoke_impl = ((Delegate)onReady).invoke_impl;
			IntPtr method = ((Delegate)onReady).method;
			IntPtr method_code = ((Delegate)onReady).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v16 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
