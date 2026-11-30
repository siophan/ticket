using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.Common;

public class SettingVisibility : MonoBehaviour, IInjectable
{
	private SettingId setting;

	private float fadeDuration = 0.15f;

	private ISettingsService settingsService;

	private CanvasGroup canvasGroup;

	private CanvasGroup CanvasGroup
	{
		get
		{
			if ((bool)canvasGroup)
			{
				return canvasGroup;
			}
			return canvasGroup = GetComponent<CanvasGroup>();
		}
	}

	private bool IsShownBySetting
	{
		get
		{
			//IL_0022: Expected I4, but got Obj
			if (settingsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				bool result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(ISettingsService settingsService)
	{
		this.settingsService = settingsService;
	}

	private void Start()
	{
		//IL_0043: Expected F4, but got I4
		CanvasGroup canvasGroup = CanvasGroup;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		float alpha = ((obj == null) ? 0f : 1f);
		canvasGroup.alpha = alpha;
		CanvasGroup canvasGroup2 = CanvasGroup;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		bool blocksRaycasts = default;
		canvasGroup2.blocksRaycasts = blocksRaycasts;
		Action<SettingId> action = FollowSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (settingsService != null)
		{
			Action<SettingId> action = FollowSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void FollowSetting(SettingId id)
	{
		//IL_00bf: Expected F4, but got I4
		if (id == setting)
		{
			CanvasGroup canvasGroup = CanvasGroup;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			bool blocksRaycasts = default;
			canvasGroup.blocksRaycasts = blocksRaycasts;
			CanvasGroup target = CanvasGroup;
			int num = ShortcutExtensions.DOKill(target);
			CanvasGroup target2 = CanvasGroup;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			float endValue = ((obj == null) ? 0f : 1f);
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(target2, endValue, fadeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		}
	}
}
