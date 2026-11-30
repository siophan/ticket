using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Players;

public class PlayerHandsPrompt : MonoBehaviour, IInjectable
{
	private IInputService inputService;

	private IUIService uiService;

	private PlayerConfig config;

	private PlayerHands hands;

	private PlayerMovement movement;

	private HandsClick? shownClick;

	private bool isShownCrosshairAside;

	private void Construct(IInputService inputService, IUIService uiService, IConfigsProvider configsProvider)
	{
		this.inputService = inputService;
		this.uiService = uiService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
	}

	private void Awake()
	{
		PlayerHands component = GetComponent<PlayerHands>();
		hands = component;
		PlayerMovement component2 = GetComponent<PlayerMovement>();
		movement = component2;
	}

	private void OnEnable()
	{
		Action<Locale> value = ShowNextClickInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value;
	}

	private void LateUpdate()
	{
		FollowNextClick();
	}

	private void OnDisable()
	{
		//IL_0072: Expected VT, but got I4
		//IL_004c: Expected Obj, but got I
		//IL_0062: Expected Obj, but got I
		Action<Locale> value = ShowNextClickInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		UnityEngine.Object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v7 (UnityEngine.Object)+60]");
			((CrosshairView)0).HideNow();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v7 (UnityEngine.Object)+68]");
			((InteractionPromptView)0).HideNow();
		}
		shownClick = (HandsClick?)(object)0;
	}

	private void FollowNextClick()
	{
		//IL_036c: Expected Obj, but got VT
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected Obj, but got Unknown
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected Obj, but got Unknown
		//IL_020e: Expected Obj, but got I
		//IL_014d: Expected Obj, but got I4
		//IL_01f8: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I4
		//IL_0301: Expected Obj, but got I
		//IL_026e: Expected Obj, but got I4
		//IL_0238: Expected Obj, but got I
		//IL_01e2: Expected Obj, but got I
		//IL_02eb: Expected Obj, but got I
		//IL_01cc: Expected Obj, but got I
		//IL_029c: Expected Obj, but got I4
		//IL_02d1: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		HandsClick handsClick;
		if (obj != null)
		{
			HandsClick nextClick = hands.NextClick;
			handsClick = nextClick;
		}
		else
		{
			handsClick = HandsClick.None;
		}
		PlayerHands playerHands = hands;
		bool flag;
		if (playerHands.heldTicket == null)
		{
			PlayerHands playerHands2 = hands;
			if (!playerHands2.IsHoldingNote__BackingField && !playerHands2.scratchedFoilPanel)
			{
				PlayerMovement playerMovement = movement;
				flag = playerMovement.IsCarried__BackingField;
				goto IL_0342;
			}
		}
		flag = true;
		goto IL_0342;
		IL_03b5:
		LocalizedString promptText = GetPromptText(handsClick);
		string text;
		if (promptText != null)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v702 @ rcx_v27 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
			object arguments = 0;
			string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(promptText, (object[])arguments);
			text = localizedStringOrEmpty;
		}
		else
		{
			text = null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			object obj2 = handsClick - 5;
			if ((nint)obj2 > 2)
			{
				object obj3 = handsClick - 14;
				if ((nint)obj3 > 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+68]");
					((InteractionPromptView)0).Show(text);
					goto IL_0306;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+68]");
			((InteractionPromptView)0).ShowRefusal(text);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+68]");
			((InteractionPromptView)0).Hide();
		}
		goto IL_0306;
		IL_0306:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DB90");
		HandsClick? handsClick2 = default;
		shownClick = handsClick2;
		bool flag2;
		isShownCrosshairAside = flag2;
		return;
		IL_0342:
		bool flag3 = !flag;
		flag2 = !flag3;
		object obj4 = (Nullable)shownClick >> 32;
		object obj5 = handsClick - obj4;
		bool flag4 = obj5 == null;
		object obj6 = (Nullable)shownClick & flag4;
		if (obj6 != null && flag2 == isShownCrosshairAside)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		if (!flag)
		{
			object obj7 = handsClick - 5;
			if ((nint)obj7 > 2)
			{
				object obj8 = handsClick - 14;
				if ((nint)obj8 > 1)
				{
					if (handsClick == HandsClick.None)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+60]");
						((CrosshairView)0).ShowDot();
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+60]");
						((CrosshairView)0).ShowHand();
					}
					goto IL_03b5;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+60]");
			((CrosshairView)0).ShowRefusedHand();
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v14+60]");
			((CrosshairView)0).Hide();
		}
		goto IL_03b5;
	}

	private static void ShowOnCrosshair(CrosshairView crosshair, HandsClick click, bool isAside)
	{
		//IL_001c: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I4
		if (!isAside)
		{
			object obj = click - 5;
			if ((nint)obj > 2)
			{
				object obj2 = click - 14;
				if ((nint)obj2 > 1)
				{
					if (click == HandsClick.None)
					{
						crosshair.ShowDot();
					}
					else
					{
						crosshair.ShowHand();
					}
					return;
				}
			}
			crosshair.ShowRefusedHand();
		}
		else
		{
			crosshair.Hide();
		}
	}

	private void ShowOnPrompt(InteractionPromptView prompt, HandsClick click)
	{
		//IL_005b: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I
		//IL_0089: Expected Obj, but got I4
		LocalizedString promptText = GetPromptText(click);
		string text;
		if (promptText != null)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rcx_v13 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
			object arguments = 0;
			string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(promptText, (object[])arguments);
			text = localizedStringOrEmpty;
		}
		else
		{
			text = null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			object obj = click - 5;
			if ((nint)obj > 2)
			{
				object obj2 = click - 14;
				if ((nint)obj2 > 1)
				{
					prompt.Show(text);
					return;
				}
			}
			prompt.ShowRefusal(text);
		}
		else
		{
			prompt.Hide();
		}
	}

	private LocalizedString GetPromptText(HandsClick click)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0039: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I8
		//IL_0060: Expected Obj, but got I8
		object obj = click - 1;
		if ((nint)obj <= 19)
		{
			object obj2 = click - 1;
			object obj3 = 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ r8_v1+6DBD50+v15 @ rax_v3*4]");
			object obj4 = 0 + 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v19 @ rax_v5 (should have been resolved before IL gen)");
		}
		return null;
	}

	private void ShowNextClickInLanguage(Locale language)
	{
		//IL_000b: Expected VT, but got I4
		shownClick = (HandsClick?)(object)0;
	}

	private static void HideNow(HUD hud)
	{
		hud.Crosshair__BackingField.HideNow();
		hud.InteractionPrompt__BackingField.HideNow();
	}
}
