using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class InteractionPromptView : UIPanel, IInjectable
{
	private TMP_Text label;

	private GameObject plate;

	private GameObject icon;

	private GameObject refusalPlate;

	private GameObject refusalIcon;

	private Color refusalLabelColor;

	private Image iconImage;

	private LayoutElement iconLayout;

	private InputActionReference action;

	private InputActionReference gamepadAction;

	private Color? savedLabelColor;

	private IInputService inputService;

	private InputGlyphsConfig glyphs;

	private InputActionReference shownAction;

	private Sprite authoredIcon;

	private float iconHeight;

	private InputActionReference ShownGamepadAction
	{
		get
		{
			if (shownAction == action && (bool)gamepadAction)
			{
				return gamepadAction;
			}
			return shownAction;
		}
	}

	private void Construct(IInputService inputService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.inputService = inputService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		InputGlyphsConfig config = ((IConfigsProvider)0).GetConfig<InputGlyphsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.Services.InputService.InputGlyphsConfig)+8] (should have been resolved before IL gen)");
		InputGlyphsConfig inputGlyphsConfig = default;
		glyphs = inputGlyphsConfig;
	}

	private void OnDestroy()
	{
		StopFollowingBindings();
	}

	public void Show(string text)
	{
		Show(text, action);
	}

	public void Show(string text, InputActionReference control)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_0118: Expected I, but got Obj
		//IL_0139: Expected I, but got Obj
		RememberLabelColor();
		refusalPlate.SetActive(value: false);
		refusalIcon.SetActive(value: false);
		plate.SetActive(value: true);
		icon.SetActive(value: true);
		shownAction = control;
		ShowBoundIcon();
		Action action = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action3 = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action4 = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		object obj = this + 160;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v297 @ r8_v15 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v299 @ r8_v17 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void ShowCaption(string text)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00a6: Expected I, but got Obj
		//IL_00c7: Expected I, but got Obj
		RememberLabelColor();
		StopFollowingBindings();
		refusalPlate.SetActive(value: false);
		refusalIcon.SetActive(value: false);
		plate.SetActive(value: true);
		icon.SetActive(value: true);
		icon.SetActive(value: false);
		object obj = this + 160;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v177 @ r8_v8 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v179 @ r8_v10 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void ShowRefusal(string text)
	{
		//IL_0077: Expected I, but got Obj
		//IL_0098: Expected I, but got Obj
		RememberLabelColor();
		StopFollowingBindings();
		plate.SetActive(value: false);
		icon.SetActive(value: false);
		refusalPlate.SetActive(value: true);
		refusalIcon.SetActive(value: true);
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v160 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v162 @ r8_v8 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void Hide()
	{
		StopFollowingBindings();
		HideRoot();
	}

	public void HideNow()
	{
		StopFollowingBindings();
		HideRootNow();
	}

	private void FollowBindings()
	{
		ShowBoundIcon();
		Action action = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action3 = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action4 = ShowBoundIcon;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void StopFollowingBindings()
	{
		if (inputService != null)
		{
			Action action = ShowBoundIcon;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<ControlScheme> action2 = ShowBoundIcon;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void ShowBoundIcon(ControlScheme scheme)
	{
		ShowBoundIcon();
	}

	private void ShowBoundIcon()
	{
		//IL_0057: Expected I, but got Obj
		//IL_03d8: Expected I, but got Obj
		//IL_0511: Expected I, but got Obj
		//IL_0410: Expected Obj, but got I
		//IL_0549: Expected Obj, but got I
		//IL_04cc: Expected Obj, but got I
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Expected Obj, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Expected Obj, but got Unknown
		//IL_016c: Expected I, but got Obj
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Expected Obj, but got Unknown
		//IL_06d0: Expected Obj, but got I
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Expected Obj, but got Unknown
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Expected Obj, but got Unknown
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Expected Obj, but got Unknown
		//IL_01a4: Expected Obj, but got I
		//IL_0210: Expected I, but got Obj
		//IL_031a: Expected Obj, but got I
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected Obj, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_0248: Expected Obj, but got I
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		//IL_077f: Expected Obj, but got I4
		//IL_036b: Expected Obj, but got I
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected Obj, but got Unknown
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected Obj, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected Obj, but got Unknown
		//IL_0679: Expected I, but got Obj
		if (!authoredIcon)
		{
			Image image = iconImage;
			authoredIcon = image.m_Sprite;
			LayoutElement layoutElement = iconLayout;
			nint num = (nint)layoutElement;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v407 @ rdx_v42 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3E0] (should have been resolved before IL gen)");
			float num2 = default;
			iconHeight = num2;
		}
		InputAction inputAction = shownAction.action;
		Guid id = inputAction.id;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			IInputService inputService = this.inputService;
			InputActionReference inputActionReference = ((!(shownAction == action) || !gamepadAction) ? shownAction : gamepadAction);
			InputAction inputAction2 = inputActionReference.action;
			Guid id2 = inputAction2.id;
			nint num3 = (nint)inputService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_01e0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
			object obj2 = 0;
			Sprite sprite = null;
			while (true)
			{
				object obj3 = (object)sprite + (object)sprite;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v883 @ r9_v12+v885 @ rax_v80*8]");
				if (0 == (nint)typeof(IInputService))
				{
					break;
				}
				sprite = (Sprite)(sprite + 1);
				Sprite sprite2 = sprite;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
				if ((nint)sprite2 < 0)
				{
					continue;
				}
				goto IL_01e0;
			}
			object obj4 = (object)sprite + (object)sprite;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v883 @ r9_v12+8+v943 @ rcx_v65*8]");
			object obj5 = (nint)0 + (nint)38;
			object obj6 = obj5 + 19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num3;
			goto IL_01ef;
		}
		if (!(shownAction == action))
		{
			goto IL_04fa;
		}
		IInputService inputService2 = this.inputService;
		nint num4 = (nint)inputService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v547 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_044c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v547 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj9 = 0;
		Sprite sprite3 = null;
		while (true)
		{
			object obj10 = (object)sprite3 + (object)sprite3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v639 @ r8_v24+v642 @ rax_v45*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			sprite3 = (Sprite)(sprite3 + 1);
			Sprite sprite4 = sprite3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v547 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)sprite4 < 0)
			{
				continue;
			}
			goto IL_044c;
		}
		object obj11 = (object)sprite3 + (object)sprite3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v639 @ r8_v24+8+v732 @ rcx_v40*8]");
		object obj12 = (nint)0 + (nint)39;
		object obj13 = obj12 + 19;
		object obj14 = obj13 << 4;
		object obj15 = obj14 + num4;
		goto IL_045b;
		IL_0284:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0293;
		IL_04fa:
		IInputService inputService3 = this.inputService;
		nint num5 = (nint)inputService3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0585;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj16 = 0;
		Sprite sprite5 = null;
		while (true)
		{
			object obj17 = (object)sprite5 + (object)sprite5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v671 @ r8_v19+v674 @ rax_v32*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			sprite5 = (Sprite)(sprite5 + 1);
			Sprite sprite6 = sprite5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)sprite6 < 0)
			{
				continue;
			}
			goto IL_0585;
		}
		object obj18 = (object)sprite5 + (object)sprite5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v671 @ r8_v19+8+v773 @ rcx_v31*8]");
		object obj19 = (nint)0 + (nint)37;
		object obj20 = obj19 + 19;
		object obj21 = obj20 << 4;
		object obj22 = obj21 + num5;
		goto IL_0594;
		IL_07d5:
		Behaviour behaviour = iconImage;
		Sprite sprite7;
		UnityEngine.Object obj23 = sprite7;
		goto IL_078c;
		IL_0594:
		object obj24 = obj22;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v770 @ rax_v25] (should have been resolved before IL gen)");
		string controlPath = default;
		InputGlyphsConfig.InputGlyph inputGlyph = glyphs.Find(controlPath);
		bool flag = inputGlyph == null;
		sprite7 = null;
		if (!flag)
		{
			sprite7 = inputGlyph.Icon__BackingField;
		}
		goto IL_07d5;
		IL_0293:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1033 @ rax_v61] (should have been resolved before IL gen)");
		string controlPath2 = default;
		GamepadStyle style = default;
		InputGlyphsConfig.GamepadGlyph gamepadGlyph = glyphs.FindGamepad(controlPath2, style);
		behaviour = iconImage;
		bool flag2 = gamepadGlyph == null;
		Sprite sprite8 = null;
		if (!flag2)
		{
			sprite8 = gamepadGlyph.Icon__BackingField;
		}
		obj24 = 0;
		obj23 = sprite8;
		goto IL_078c;
		IL_01e0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01ef;
		IL_01ef:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v940 @ rax_v59] (should have been resolved before IL gen)");
		IInputService inputService4 = this.inputService;
		nint num6 = (nint)inputService4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0284;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj25 = 0;
		Sprite sprite9 = null;
		while (true)
		{
			object obj26 = (object)sprite9 + (object)sprite9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v975 @ r8_v35+v978 @ rax_v69*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			sprite9 = (Sprite)(sprite9 + 1);
			Sprite sprite10 = sprite9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)sprite10 < 0)
			{
				continue;
			}
			goto IL_0284;
		}
		object obj27 = (object)sprite9 + (object)sprite9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v975 @ r8_v35+8+v1036 @ rcx_v59*8]");
		object obj28 = (nint)0 + (nint)2;
		object obj29 = obj28 + 19;
		object obj30 = obj29 << 4;
		object obj31 = obj30 + num6;
		goto IL_0293;
		IL_078c:
		bool flag3 = obj23;
		behaviour.enabled = flag3;
		iconImage.sprite = (Sprite)obj23;
		if ((bool)obj23)
		{
			LayoutElement layoutElement2 = iconLayout;
			Rect rect = ((Sprite)obj23).rect;
			Rect rect2 = ((Sprite)obj23).rect;
			nint num7 = (nint)layoutElement2;
			object obj32 = default;
			float num8 = (float)obj32 * iconHeight;
			float num9 = num8 / rect2.m_Height;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1102 @ r8_v9 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3D0] (should have been resolved before IL gen)");
		}
		return;
		IL_044c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_045b;
		IL_045b:
		obj24 = obj15;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v729 @ rax_v39] (should have been resolved before IL gen)");
		object obj33 = default;
		bool flag4 = obj33 != null;
		int a = id._a;
		if (flag4)
		{
			goto IL_04fa;
		}
		sprite7 = authoredIcon;
		goto IL_07d5;
		IL_0585:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0594;
	}

	private void RememberAuthoredIcon()
	{
		//IL_0057: Expected I, but got Obj
		if (!authoredIcon)
		{
			Image image = iconImage;
			authoredIcon = image.m_Sprite;
			LayoutElement layoutElement = iconLayout;
			nint num = (nint)layoutElement;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v129 @ rdx_v6 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3E0] (should have been resolved before IL gen)");
			float num2 = default;
			iconHeight = num2;
		}
	}

	private void RememberLabelColor()
	{
		//IL_000b: Invalid comparison between VT and I4
		//IL_0039: Expected I, but got Obj
		//IL_0058: Expected VT, but got I4
		if ((Color)savedLabelColor == (Color)(object)0)
		{
			TMP_Text tMP_Text = label;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v63 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+290] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			savedLabelColor = (Color?)(object)0;
			_ = 0;
		}
	}

	private static void SwitchLook(GameObject shownPlate, GameObject shownIcon, GameObject hiddenPlate, GameObject hiddenIcon)
	{
		hiddenPlate.SetActive(value: false);
		hiddenIcon.SetActive(value: false);
		shownPlate.SetActive(value: true);
		shownIcon.SetActive(value: true);
	}

	private void ShowLine(string text, Color color)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v55 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public InteractionPromptView()
	{
		//IL_0012: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53930]");
		refusalLabelColor = (Color)0;
		base.fadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
