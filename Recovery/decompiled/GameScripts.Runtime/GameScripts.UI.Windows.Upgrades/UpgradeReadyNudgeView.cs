using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AudioService;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeReadyNudgeView : UIPanel, IInjectable
{
	private TMP_Text count;

	private AttractAnimation countPunch;

	private CanvasGroup glow;

	private float glowDimOpacity = 0.35f;

	private float glowBrightOpacity = 0.8f;

	private float glowPulseDuration = 1.1f;

	private IUpgradesService upgradesService;

	private IAudioService audioService;

	private Tween glowPulse;

	private int shownCount;

	private void Construct(IUpgradesService upgradesService, IAudioService audioService)
	{
		this.upgradesService = upgradesService;
		this.audioService = audioService;
	}

	private void Start()
	{
		Action<GameScripts.Currency.Common.Currency> value = RefreshOnBalanceChange;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged += value;
		Action<UpgradeRank> action = RefreshOnPurchase;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Refresh();
	}

	private void OnDestroy()
	{
		Action<GameScripts.Currency.Common.Currency> value = RefreshOnBalanceChange;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged -= value;
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = RefreshOnPurchase;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		if (glowPulse != null)
		{
			TweenExtensions.Kill(glowPulse);
		}
	}

	private void RefreshOnBalanceChange(GameScripts.Currency.Common.Currency currency)
	{
		//IL_001c: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_00d5: Expected Obj, but got I
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		Refresh();
		if (shownCount <= shownCount)
		{
			return;
		}
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0094;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ r8_v6+v139 @ rax_v12*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0094;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ r8_v6+8+v197 @ rcx_v11*8]");
		object obj6 = (nint)0 + (nint)8;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a3;
		IL_00a3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v194 @ rax_v5] (should have been resolved before IL gen)");
		return;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a3;
	}

	private void RefreshOnPurchase(UpgradeRank rank)
	{
		Refresh();
	}

	private void Refresh()
	{
		//IL_001e: Expected Obj, but got I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		//IL_00a9: Expected Obj, but got I4
		//IL_00f4: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I
		//IL_023c: Expected I, but got Obj
		//IL_01fa: Expected Obj, but got I4
		//IL_0203: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		int num = default;
		object obj = num - shownCount;
		int num2 = num ^ shownCount;
		int num3 = num ^ obj;
		int num4 = num2 & num3;
		bool flag = num4 < 0;
		bool flag2 = (nint)obj < 0;
		bool flag3 = num == shownCount;
		if (flag3)
		{
			return;
		}
		bool flag4 = flag2 == flag;
		bool flag5 = !flag3;
		object obj2 = flag5 & flag4;
		shownCount = num;
		if (num != 0)
		{
			TMP_Text tMP_Text = count;
			int num5 = default;
			string text = num5.ToString();
			nint num6 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v218 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			if (!base.IsVisible__BackingField)
			{
				ShowRoot();
				if (glowPulse != null)
				{
					TweenExtensions.Kill(glowPulse);
				}
				glow.alpha = glowDimOpacity;
				TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(glow, glowBrightOpacity, glowPulseDuration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				GameObject gameObject = base.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Tween tween = default;
				glowPulse = tween;
				obj3 = 0;
				obj4 = 0;
			}
			if (obj2 != null)
			{
				AttractAnimation attractAnimation = countPunch;
				nint num7 = (nint)attractAnimation;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v274 @ rdx_v10 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180] (should have been resolved before IL gen)");
			}
		}
		else
		{
			HideRoot();
			if (glowPulse != null)
			{
				TweenExtensions.Kill(glowPulse);
			}
			glowPulse = null;
		}
	}

	private void ShowNudge()
	{
		if (!base.IsVisible__BackingField)
		{
			ShowRoot();
			if (glowPulse != null)
			{
				TweenExtensions.Kill(glowPulse);
			}
			glow.alpha = glowDimOpacity;
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(glow, glowBrightOpacity, glowPulseDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Tween tween = default;
			glowPulse = tween;
		}
	}

	private void HideNudge()
	{
		HideRoot();
		if (glowPulse != null)
		{
			TweenExtensions.Kill(glowPulse);
		}
		glowPulse = null;
	}
}
