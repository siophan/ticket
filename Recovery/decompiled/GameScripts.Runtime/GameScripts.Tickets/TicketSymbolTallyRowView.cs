using System.Globalization;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.Tickets;

public class TicketSymbolTallyRowView : MonoBehaviour, IInjectable
{
	private TicketTierId Symbol__BackingField;

	private RawImage icon;

	private TMP_Text nameText;

	private TMP_Text prizeText;

	private TMP_Text countText;

	private AttractAnimation pulse;

	private Graphic leadGlow;

	private CanvasGroup leadGlowGroup;

	private float leadGlowOpacity = 0.85f;

	private float leadGlowFadeDuration = 0.2f;

	private TicketTiersConfig.TicketTierConfig tier;

	private Tween leadGlowFade;

	private int Count__BackingField;

	private bool IsLeading__BackingField;

	public TicketTierId Symbol
	{
		get
		{
			return Symbol__BackingField;
		}
		private set
		{
			Symbol__BackingField = value;
		}
	}

	public int Count
	{
		get
		{
			return Count__BackingField;
		}
		private set
		{
			Count__BackingField = value;
		}
	}

	public bool IsLeading
	{
		get
		{
			return IsLeading__BackingField;
		}
		private set
		{
			IsLeading__BackingField = value;
		}
	}

	private void Construct(IConfigsProvider configsProvider)
	{
		//IL_007f: Expected I, but got Obj
		//IL_00af: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary = default;
		TicketTiersConfig.TicketTierConfig config = configsContainerDictionary.GetConfig(Symbol__BackingField);
		tier = config;
		TicketTiersConfig.TicketTierConfig ticketTierConfig = tier;
		icon.texture = ticketTierConfig.Symbol__BackingField;
		TicketTiersConfig.TicketTierConfig ticketTierConfig2 = tier;
		Graphic graphic = leadGlow;
		nint num = (nint)graphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v177 @ r8_v4 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		TicketTiersConfig.TicketTierConfig ticketTierConfig3 = tier;
		TMP_Text tMP_Text = nameText;
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v180 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	private void OnDestroy()
	{
		if (leadGlowFade != null)
		{
			TweenExtensions.Kill(leadGlowFade);
		}
	}

	public void ShowTier(Locale language)
	{
		//IL_007d: Expected I, but got Obj
		//IL_00bf: Expected I, but got Obj
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		TicketTiersConfig.TicketTierConfig ticketTierConfig = tier;
		TMP_Text tMP_Text = nameText;
		string localizedString = ticketTierConfig.DisplayName__BackingField.GetLocalizedString();
		LocaleIdentifier localeIdentifier = default;
		CultureInfo cultureInfo = localeIdentifier.CultureInfo;
		string text = localizedString.ToUpper(cultureInfo);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v189 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TicketTiersConfig.TicketTierConfig ticketTierConfig2 = tier;
		TMP_Text tMP_Text2 = prizeText;
		string text2 = ticketTierConfig2.Payout__BackingField.ToSingleLineString();
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v191 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
	}

	public void ShowCount(int count)
	{
		//IL_002e: Expected I, but got Obj
		TMP_Text tMP_Text = countText;
		Count__BackingField = count;
		int num = default;
		string text = num.ToString();
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
	}

	public void Pulse()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		AttractAnimation attractAnimation = pulse;
		nint num = (nint)attractAnimation;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+188]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void ShowLeadGlow()
	{
		if (!IsLeading__BackingField)
		{
			IsLeading__BackingField = true;
			FadeLeadGlow(leadGlowOpacity);
		}
	}

	public void HideLeadGlow()
	{
		if (IsLeading__BackingField)
		{
			IsLeading__BackingField = false;
			FadeLeadGlow(0f);
		}
	}

	public void HideLeadGlowNow()
	{
		if (leadGlowFade != null)
		{
			TweenExtensions.Kill(leadGlowFade);
		}
		IsLeading__BackingField = false;
		leadGlowGroup.alpha = 0f;
	}

	private void FadeLeadGlow(float alpha)
	{
		if (leadGlowFade != null)
		{
			TweenExtensions.Kill(leadGlowFade);
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(leadGlowGroup, alpha, leadGlowFadeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		leadGlowFade = tween;
	}
}
