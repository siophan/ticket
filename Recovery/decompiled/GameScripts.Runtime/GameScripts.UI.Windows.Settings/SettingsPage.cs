using System;
using Cpp2ILInjected;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings;

public class SettingsPage : UIPanel
{
	private ScrollRect scrollRect;

	private Action m_OnShown;

	private Action m_OnHidden;

	public event Action OnShown
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnShown;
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
				bool flag3 = (object)obj == this.m_OnShown;
				Delegate obj4;
				if ((object)obj == this.m_OnShown)
				{
					this.m_OnShown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnShown;
				}
				object obj5 = this + 80;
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
			Delegate obj = this.m_OnShown;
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
				bool flag3 = (object)obj == this.m_OnShown;
				Delegate obj4;
				if ((object)obj == this.m_OnShown)
				{
					this.m_OnShown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnShown;
				}
				object obj5 = this + 80;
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

	public event Action OnHidden
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHidden;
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
				bool flag3 = (object)obj == this.m_OnHidden;
				Delegate obj4;
				if ((object)obj == this.m_OnHidden)
				{
					this.m_OnHidden = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnHidden;
				}
				object obj5 = this + 88;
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
			Delegate obj = this.m_OnHidden;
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
				bool flag3 = (object)obj == this.m_OnHidden;
				Delegate obj4;
				if ((object)obj == this.m_OnHidden)
				{
					this.m_OnHidden = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnHidden;
				}
				object obj5 = this + 88;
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

	public void Show()
	{
		//IL_0017: Expected I, but got Obj
		//IL_003e: Expected I, but got Obj
		//IL_004e: Expected Obj, but got I
		ScrollRect scrollRect = this.scrollRect;
		nint num = (nint)scrollRect;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v18 @ rdx_v2 (Il2CppClass<UnityEngine.UI.ScrollRect>)+3E0] (should have been resolved before IL gen)");
		ScrollRect scrollRect2 = this.scrollRect;
		nint num2 = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v6 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj = 0;
		Vector2 anchoredPosition = default;
		scrollRect2.m_Content.anchoredPosition = anchoredPosition;
		ShowRoot();
		if (!base.IsVisible__BackingField)
		{
			Action onShown = this.m_OnShown;
			if (this.m_OnShown != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v139.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	public void Hide()
	{
		HideRoot();
		if (~(base.IsVisible__BackingField ? 1u : 0u) == 0)
		{
			Action onHidden = this.m_OnHidden;
			if (this.m_OnHidden != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v18.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	public void ResetToDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_0077: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I4
		//IL_011c: Expected Obj, but got I
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		IResettableSetting[] componentsInChildren = GetComponentsInChildren<IResettableSetting>(includeInactive: true);
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		for (object obj3 = 0; (nint)obj3 < componentsInChildren.Length; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v249 @ rax_v8] (should have been resolved before IL gen)"), obj2++, obj += 8, obj3 = obj2)
		{
			object obj4 = obj;
			object obj5 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v3+90]");
				object obj6 = 0;
				object obj7 = 0;
				while (true)
				{
					object obj8 = obj7 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ r8_v8+v196 @ rcx_v13*8]");
					if (0 == (nint)typeof(IResettableSetting))
					{
						break;
					}
					obj7++;
					object obj9 = obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v3+126]");
					if ((nint)obj9 < 0)
					{
						continue;
					}
					goto IL_00b7;
				}
				object obj10 = obj7 + obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ r8_v8+8+v252 @ rcx_v15*8]");
				object obj11 = (nint)0 + (nint)19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj5;
				continue;
			}
			goto IL_00b7;
			IL_00b7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}
}
