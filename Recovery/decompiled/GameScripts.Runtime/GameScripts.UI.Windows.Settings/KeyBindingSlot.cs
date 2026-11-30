using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings;

public class KeyBindingSlot : MonoBehaviour, IInjectable, IResettableSetting
{
	private BaseButton button;

	private TMP_Text label;

	private Image icon;

	private InputActionReference action;

	private ControlScheme scheme = ControlScheme.KeyboardMouse;

	private string compositePart;

	private int slot;

	private LocalizedString unboundText;

	private LocalizedString waitingText;

	private Color boundColor;

	private Color unboundColor;

	private Color waitingColor;

	private IInputService inputService;

	private InputGlyphsConfig glyphs;

	private bool isWaiting;

	private bool IsPadSlot
	{
		get
		{
			//IL_0010: Expected Obj, but got I4
			object obj = scheme - 2;
			return obj == null;
		}
	}

	private void Construct(IInputService inputService, IConfigsProvider configsProvider)
	{
		this.inputService = inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		InputGlyphsConfig inputGlyphsConfig = default;
		glyphs = inputGlyphsConfig;
	}

	private void Start()
	{
		ShowBinding();
		Action action = ShowBinding;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action2 = ShowBindingInPadStyle;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<Locale> value = ShowBindingInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value;
	}

	private void OnDestroy()
	{
		Action<Locale> value = ShowBindingInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		if (inputService != null)
		{
			Action action = ShowBinding;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<ControlScheme> action2 = ShowBindingInPadStyle;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void OnEnable()
	{
		Action value = WaitForKey;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = WaitForKey;
		button.OnClickUp -= value;
		if (isWaiting)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	public void ResetToDefault()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void WaitForKey()
	{
		//IL_0041: Expected I, but got Obj
		//IL_0062: Expected I, but got Obj
		//IL_00bf: Expected I, but got Obj
		//IL_00f7: Expected Obj, but got I
		//IL_0100: Expected Obj, but got I4
		//IL_0174: Expected Obj, but got I
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		isWaiting = true;
		string localizedString = waitingText.GetLocalizedString();
		icon.enabled = false;
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v229 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v231 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		IInputService inputService = this.inputService;
		InputAction inputAction = this.action.action;
		Guid id = inputAction.id;
		Action action = StopWaiting;
		nint num3 = (nint)inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v1 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0137;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v1 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r8_v13+v257 @ rax_v21*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v1 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0137;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r8_v13+8+v315 @ rcx_v18*8]");
		object obj6 = (nint)0 + (nint)40;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num3;
		goto IL_0146;
		IL_0137:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0146;
		IL_0146:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v312 @ rax_v14] (should have been resolved before IL gen)");
	}

	private void StopWaiting()
	{
		isWaiting = false;
		ShowBinding();
	}

	private void ShowBindingInPadStyle(ControlScheme currentScheme)
	{
		if (scheme == ControlScheme.Gamepad)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 13 Invalid \"Jump target not found in method: 0x180619B60\"");
		}
	}

	private void ShowBindingInLanguage(Locale language)
	{
		ShowBinding();
	}

	private void ShowBinding()
	{
		//IL_0042: Expected I, but got Obj
		//IL_007b: Expected Obj, but got I
		//IL_0084: Expected Obj, but got I4
		//IL_019d: Expected Obj, but got I
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_02c3: Expected I, but got Obj
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_02e4: Expected I, but got Obj
		if (isWaiting)
		{
			return;
		}
		IInputService inputService = this.inputService;
		InputAction inputAction = action.action;
		Guid id = inputAction.id;
		nint num = (nint)inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00bb;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ r9_v11+v369 @ rax_v33*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00bb;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ r9_v11+8+v426 @ rcx_v30*8]");
		object obj6 = (nint)0 + (nint)36;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00ca;
		IL_00ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v423 @ rax_v7] (should have been resolved before IL gen)");
		string text = default;
		Sprite sprite;
		if (!string.IsNullOrEmpty(text))
		{
			bool flag = scheme != ControlScheme.Gamepad;
			int num2 = slot;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				GamepadStyle style = default;
				InputGlyphsConfig.GamepadGlyph gamepadGlyph = glyphs.FindGamepad(text, style);
				bool flag2 = gamepadGlyph == null;
				num2 = 0;
				if (!flag2)
				{
					sprite = gamepadGlyph.Icon__BackingField;
					goto IL_034c;
				}
			}
			InputGlyphsConfig.InputGlyph inputGlyph = glyphs.Find(text);
			if (inputGlyph != null)
			{
				if (text.StartsWith("<Mouse>"))
				{
					sprite = inputGlyph.Icon__BackingField;
					goto IL_034c;
				}
				string shownLabel = inputGlyph.ShownLabel;
			}
			else
			{
				string text2 = InputControlPath.ToHumanReadableString(text, InputControlPath.HumanReadableStringOptions.OmitDevice);
				string shownLabel = text2.ToUpperInvariant();
				num2 = 0;
			}
		}
		else
		{
			string shownLabel = unboundText.GetLocalizedString();
			int num2 = slot;
		}
		icon.enabled = false;
		TMP_Text tMP_Text = label;
		nint num3 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v543 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num4 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v564 @ r8_v11 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		return;
		IL_034c:
		ShowIcon(sprite);
		return;
		IL_00bb:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00ca;
	}

	private void ShowLabel(string text, Color color)
	{
		//IL_0027: Expected I, but got Obj
		//IL_0048: Expected I, but got Obj
		icon.enabled = false;
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	private void ShowIcon(Sprite sprite)
	{
		//IL_001d: Expected I, but got Obj
		//IL_0025: Expected I, but got Obj
		//IL_0035: Expected Obj, but got I
		TMP_Text tMP_Text = label;
		nint num = (nint)typeof(string);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rax_v3 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v20 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		icon.sprite = sprite;
		icon.enabled = true;
	}

	public KeyBindingSlot()
	{
		//IL_0030: Expected VT, but got I
		//IL_0042: Expected VT, but got I
		//IL_0054: Expected VT, but got I
		LocalizedString localizedString = new LocalizedString();
		unboundText = localizedString;
		waitingText = new LocalizedString();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53860]");
		boundColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53760]");
		waitingColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537E0]");
		unboundColor = (Color)0;
		base._002Ector();
	}
}
