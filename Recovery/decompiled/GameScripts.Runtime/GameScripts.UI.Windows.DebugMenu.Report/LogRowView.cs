using System;
using System.Globalization;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.BugReports;
using GameScripts.UI.Buttons;
using GameScripts.UI.Windows.DebugMenu.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class LogRowView : MonoBehaviour
{
	private BaseButton button;

	private Graphic kindMarker;

	private Graphic selectedLook;

	private TMP_Text time;

	private TMP_Text message;

	private TMP_Text repeats;

	private Color errorColor;

	private Color warningColor;

	private Color messageColor;

	private string timeFormat;

	private string repeatsFormat;

	private float selectionFadeDuration;

	private LogEntry Entry__BackingField;

	private Action<LogRowView> m_OnClicked;

	public LogEntry Entry
	{
		get
		{
			return Entry__BackingField;
		}
		private set
		{
			Entry__BackingField = value;
		}
	}

	public bool IsShowing
	{
		get
		{
			//IL_0047: Expected I4, but got Obj
			GameObject gameObject = base.gameObject;
			if ((object)gameObject != null)
			{
				return gameObject.activeSelf;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action<LogRowView> OnClicked
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClicked;
			Action<LogRowView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<LogRowView> onClicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onClicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<LogRowView>);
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
				object obj4 = this + 160;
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
			Action<LogRowView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<LogRowView> onClicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onClicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<LogRowView>);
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
				object obj4 = this + 160;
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

	public void Show(LogEntry entry, bool isSelected)
	{
		//IL_0086: Expected I, but got Obj
		//IL_00d2: Expected I, but got Obj
		//IL_017c: Expected I, but got Obj
		//IL_01f5: Expected I, but got Obj
		//IL_0205: Expected Obj, but got I
		//IL_021a: Expected I, but got Obj
		//IL_01be: Expected I4, but got Obj
		//IL_024f: Expected I, but got Obj
		//IL_02a1: Expected F4, but got I4
		//IL_02ed: Expected I, but got Obj
		Entry__BackingField = entry;
		Graphic graphic = kindMarker;
		if (entry.IsError)
		{
			Color color = errorColor;
		}
		else if (entry.IsWarning)
		{
			Color color = warningColor;
		}
		else
		{
			Color color = messageColor;
		}
		nint num = (nint)graphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v316 @ r8_v2 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		TMP_Text tMP_Text = time;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTime dateTime = default;
		string text = dateTime.ToString(timeFormat, invariantCulture);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v352 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		string source = entry.Message__BackingField;
		TMP_Text tMP_Text2 = message;
		int num3 = entry.Message__BackingField.IndexOf('\n');
		if (num3 >= 0)
		{
			string text2 = entry.Message__BackingField.Substring(0, num3);
			source = text2;
		}
		TMP_Text tMP_Text3 = message;
		string text3 = FontSafeText.Make(source, tMP_Text3.m_fontAsset);
		nint num4 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v387 @ r8_v10 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text4 = repeats;
		if (entry.RepeatCount__BackingField > 1)
		{
			object obj = default;
			object arg = (int)obj;
			string text4 = string.Format(repeatsFormat, arg);
			string text5 = text4;
		}
		else
		{
			nint num5 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rax_v31 (Il2CppClass<System.String>)+98]");
			object obj2 = 0;
			string text5 = (string)obj2;
		}
		nint num6 = (nint)tMP_Text4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v418 @ r8_v13 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		int num7 = ShortcutExtensions.DOKill(selectedLook);
		Graphic graphic2 = selectedLook;
		nint num8 = (nint)graphic2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v424 @ r8_v16 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
		object obj4 = default;
		if (isSelected)
		{
			object obj3 = obj4;
			float num9 = 1f;
			object obj5 = obj4;
		}
		else
		{
			object obj3 = obj4;
			float num9 = 0f;
			object obj5 = obj4;
		}
		nint num10 = (nint)graphic2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v478 @ r8_v18 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
	}

	public void ScrollWith(ScrollRect scrollRect)
	{
		BaseButton baseButton = button;
		baseButton.parentScrollRect = scrollRect;
	}

	public void ShowSelected()
	{
		int num = ShortcutExtensions.DOKill(selectedLook);
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOFade(selectedLook, 1f, selectionFadeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	public void HideSelected()
	{
		int num = ShortcutExtensions.DOKill(selectedLook);
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOFade(selectedLook, 0f, selectionFadeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	public void Hide()
	{
		Entry__BackingField = null;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	private void FadeSelectedLook(float alpha)
	{
		int num = ShortcutExtensions.DOKill(selectedLook);
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOFade(selectedLook, alpha, selectionFadeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	private void RaiseClicked()
	{
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		Action<LogRowView> onClicked = this.m_OnClicked;
		if (this.m_OnClicked != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.UI.Windows.DebugMenu.Report.LogRowView>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.UI.Windows.DebugMenu.Report.LogRowView>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.UI.Windows.DebugMenu.Report.LogRowView>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private static string GetFirstLine(string text)
	{
		if (text != null)
		{
			int num = text.IndexOf('\n');
			if (num < 0)
			{
				return text;
			}
			return text.Substring(0, num);
		}
		return (string)(object)new NullReferenceException();
	}

	private unsafe static Color GetWithAlpha(Color color, float alpha)
	{
		//IL_0008: Expected native int or pointer, but got VT
		Color color2 = default;
		float r = default;
		((Color*)(nint)color2)->r = r;
		return color2;
	}

	public LogRowView()
	{
		//IL_0046: Expected VT, but got I
		//IL_0058: Expected VT, but got I
		//IL_006a: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839293CB]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537D0]");
		errorColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53810]");
		messageColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537C0]");
		warningColor = (Color)0;
		timeFormat = "HH:mm:ss";
		repeatsFormat = "×{0}";
		selectionFadeDuration = 0.1f;
		base._002Ector();
	}
}
