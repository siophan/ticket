using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.ControlHints;

public class ControlHintsView : MonoBehaviour, IInjectable
{
	private ControlHintView[] hints;

	private CanvasGroup canvasGroup;

	private float settingFadeDuration = 0.15f;

	private ISettingsService settingsService;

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
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		float alpha = ((obj == null) ? 0f : 1f);
		canvasGroup.alpha = alpha;
		Action<SettingId> action = FollowControlHintsSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (settingsService != null)
		{
			Action<SettingId> action = FollowControlHintsSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	public void ShowHint(ControlHintId id)
	{
		ControlHintView hint = GetHint(id);
		hint.Show();
	}

	public void HideHint(ControlHintId id)
	{
		ControlHintView hint = GetHint(id);
		hint.Hide();
	}

	public void HideAllNow()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		ControlHintView[] array = hints;
		object obj = 32;
		ControlHintView[] array2 = hints;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v4+v35 @ rax_v6 (GameScripts.UI.ControlHints.ControlHintView[])]");
			((ControlHintView)0).HideNow();
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = hints;
		}
	}

	private void FollowControlHintsSetting(SettingId id)
	{
		//IL_0077: Expected F4, but got I4
		if (id == SettingId.ControlHints)
		{
			int num = ShortcutExtensions.DOKill(canvasGroup);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			float endValue = ((obj == null) ? 0f : 1f);
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(canvasGroup, endValue, settingFadeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		}
	}

	private ControlHintView GetHint(ControlHintId id)
	{
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_007a: Expected Obj, but got I
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		ControlHintView[] array = hints;
		if (hints != null)
		{
			nint num = 32;
			object obj = 0;
			object obj2 = 0;
			object actualValue = default;
			while (true)
			{
				if ((nint)obj < array.Length)
				{
					if ((nint)obj2 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v2 (Il2CppMethodInfo)+v2 @ r11_v1 (GameScripts.UI.ControlHints.ControlHintView[])]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v2 (Il2CppMethodInfo)+v2 @ r11_v1 (GameScripts.UI.ControlHints.ControlHintView[])]");
						if ((nint)0 == 0)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rcx_v16+48]");
						if ((nint)0 != (nint)id)
						{
							obj2++;
							num += 8;
							obj = obj2;
							continue;
						}
						return array[obj2];
					}
					throw new IndexOutOfRangeException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
				string text = name;
				string message = text + " has no row for this control.";
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("id", actualValue, message);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
		}
		throw new NullReferenceException();
	}
}
