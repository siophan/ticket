using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class SettingsTab : MonoBehaviour
{
	private BaseButton button;

	private CanvasGroup selectedLook;

	private TMP_Text label;

	private Color labelColor;

	private Color selectedLabelColor;

	private float transitionDuration;

	private Action<SettingsTab> m_OnClicked;

	private bool IsSelected__BackingField;

	public bool IsSelected
	{
		get
		{
			return IsSelected__BackingField;
		}
		private set
		{
			IsSelected__BackingField = value;
		}
	}

	public GameObject Button
	{
		get
		{
			if ((object)button != null)
			{
				return button.gameObject;
			}
			return (GameObject)(object)new NullReferenceException();
		}
	}

	public event Action<SettingsTab> OnClicked
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClicked;
			Action<SettingsTab> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<SettingsTab> onClicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onClicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<SettingsTab>);
					onClicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnClicked;
				Delegate obj3;
				if ((object)obj == this.m_OnClicked)
				{
					this.m_OnClicked = onClicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnClicked;
				}
				object obj4 = this + 96;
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
			Delegate obj = this.m_OnClicked;
			Action<SettingsTab> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<SettingsTab> onClicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onClicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<SettingsTab>);
					onClicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnClicked;
				Delegate obj3;
				if ((object)obj == this.m_OnClicked)
				{
					this.m_OnClicked = onClicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnClicked;
				}
				object obj4 = this + 96;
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

	private void OnEnable()
	{
		Action value = RaiseClicked;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = RaiseClicked;
		button.OnClickUp -= value;
	}

	public void Press()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18062F3E0");
	}

	public unsafe void ShowSelected()
	{
		//IL_001a: Expected VT, but got Ref
		IsSelected__BackingField = true;
		object obj = default;
		TweenLook(1f, (Color)(&obj));
	}

	public unsafe void HideSelected()
	{
		//IL_001a: Expected VT, but got Ref
		IsSelected__BackingField = false;
		object obj = default;
		TweenLook(0f, (Color)(&obj));
	}

	private void RaiseClicked()
	{
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		Action<SettingsTab> onClicked = this.m_OnClicked;
		if (this.m_OnClicked != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.UI.Windows.Settings.SettingsTab>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.UI.Windows.Settings.SettingsTab>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.UI.Windows.Settings.SettingsTab>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private unsafe void TweenLook(float selectedLookAlpha, Color color)
	{
		//IL_00a0: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		int num = ShortcutExtensions.DOKill(selectedLook);
		int num2 = ShortcutExtensions.DOKill(label);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(selectedLook, selectedLookAlpha, transitionDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject2 = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		object obj = default;
		TweenerCore<Color, Color, ColorOptions> tweenerCore2 = ShortcutExtensionsTMPText.DOColor(label, (Color)(&obj), transitionDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject3 = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	public SettingsTab()
	{
		//IL_0012: Expected VT, but got I
		//IL_002f: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53850]");
		labelColor = (Color)0;
		transitionDuration = 0.12f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53870]");
		selectedLabelColor = (Color)0;
		base._002Ector();
	}
}
