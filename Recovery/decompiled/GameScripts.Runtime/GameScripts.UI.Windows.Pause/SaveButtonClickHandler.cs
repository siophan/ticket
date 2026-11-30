using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.SaveGameService;
using GameScripts.UI.Buttons;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace GameScripts.UI.Windows.Pause;

public class SaveButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private LocalizeStringEvent label;

	private CanvasGroup labelFade;

	private LocalizedString savedLabel;

	private float labelFadeDuration;

	private SaveGameService saveGameService;

	private LocalizedString saveLabel;

	private Sequence labelChange;

	private void Construct(SaveGameService saveGameService)
	{
		this.saveGameService = saveGameService;
	}

	private void OnEnable()
	{
		Action value = Save;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Save;
		button.OnClickUp -= value;
		if (labelChange != null)
		{
			TweenExtensions.Kill(labelChange);
		}
		labelChange = null;
		labelFade.alpha = 1f;
		if (saveLabel != null)
		{
			label.StringReference = saveLabel;
		}
	}

	private void Save()
	{
		saveGameService.SaveAll();
		if (saveLabel == null)
		{
			LocalizeStringEvent localizeStringEvent = label;
			saveLabel = localizeStringEvent.m_StringReference;
		}
		if (labelChange != null)
		{
			TweenExtensions.Kill(labelChange);
		}
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenerCore<float, float, FloatOptions> t = DOTweenModuleUI.DOFade(labelFade, 0f, labelFadeDuration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		TweenCallback callback = () =>
		{
			label.StringReference = savedLabel;
		};
		Sequence s3 = TweenSettingsExtensions.AppendCallback(s, callback);
		TweenerCore<float, float, FloatOptions> t2 = DOTweenModuleUI.DOFade(labelFade, 1f, labelFadeDuration);
		Sequence sequence2 = TweenSettingsExtensions.Append(s3, t2);
		labelChange = sequence2;
	}

	private void ShowSavedLabel()
	{
		if (saveLabel == null)
		{
			LocalizeStringEvent localizeStringEvent = label;
			saveLabel = localizeStringEvent.m_StringReference;
		}
		if (labelChange != null)
		{
			TweenExtensions.Kill(labelChange);
		}
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenerCore<float, float, FloatOptions> t = DOTweenModuleUI.DOFade(labelFade, 0f, labelFadeDuration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		TweenCallback callback = () =>
		{
			label.StringReference = savedLabel;
		};
		Sequence s3 = TweenSettingsExtensions.AppendCallback(s, callback);
		TweenerCore<float, float, FloatOptions> t2 = DOTweenModuleUI.DOFade(labelFade, 1f, labelFadeDuration);
		Sequence sequence2 = TweenSettingsExtensions.Append(s3, t2);
		labelChange = sequence2;
	}

	private void ShowSaveLabelNow()
	{
		if (labelChange != null)
		{
			TweenExtensions.Kill(labelChange);
		}
		labelChange = null;
		labelFade.alpha = 1f;
		if (saveLabel != null)
		{
			label.StringReference = saveLabel;
		}
	}

	public SaveButtonClickHandler()
	{
		LocalizedString localizedString = new LocalizedString();
		savedLabel = localizedString;
		labelFadeDuration = 0.12f;
		base._002Ector();
	}

	private void _003CShowSavedLabel_003Eb__12_0()
	{
		label.StringReference = savedLabel;
	}
}
