using System;
using Cpp2ILInjected;
using GameScripts.Services.PlayerProgressService;
using TMPro;

namespace GameScripts.UI.Windows;

public abstract class RunFinishedWindow : UIWindow
{
	private TMP_Text levelText;

	private IPlayerProgressService playerProgressService;

	private Action m_OnContinueClicked;

	public event Action OnContinueClicked
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnContinueClicked;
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
				bool flag3 = (object)obj == this.m_OnContinueClicked;
				Delegate obj4;
				if ((object)obj == this.m_OnContinueClicked)
				{
					this.m_OnContinueClicked = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnContinueClicked;
				}
				object obj5 = this + 104;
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
			Delegate obj = this.m_OnContinueClicked;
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
				bool flag3 = (object)obj == this.m_OnContinueClicked;
				Delegate obj4;
				if ((object)obj == this.m_OnContinueClicked)
				{
					this.m_OnContinueClicked = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnContinueClicked;
				}
				object obj5 = this + 104;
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

	private void Construct(IPlayerProgressService playerProgressService)
	{
		this.playerProgressService = playerProgressService;
	}

	protected override void OnOpen()
	{
		//IL_0054: Expected I4, but got Obj
		//IL_0077: Expected I, but got Obj
		if ((bool)levelText)
		{
			TMP_Text tMP_Text = levelText;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			object arg = (int)obj;
			string text = $"LEVEL {arg}";
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v164 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		}
	}

	public void Continue()
	{
		Action onContinueClicked = this.m_OnContinueClicked;
		if (this.m_OnContinueClicked != null)
		{
			IntPtr invoke_impl = ((Delegate)onContinueClicked).invoke_impl;
			IntPtr method = ((Delegate)onContinueClicked).method;
			IntPtr method_code = ((Delegate)onContinueClicked).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
