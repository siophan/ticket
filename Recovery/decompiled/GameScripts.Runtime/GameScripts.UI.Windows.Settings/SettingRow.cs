using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.UI.Windows.Settings;

public abstract class SettingRow : MonoBehaviour, IInjectable, IResettableSetting
{
	private SettingId Id__BackingField;

	private CanvasGroup[] controls;

	private float unavailableAlpha = 0.35f;

	private float availabilityFadeDuration = 0.15f;

	private bool trackAvailability;

	private bool wasAvailable;

	private ISettingsService SettingsService__BackingField;

	public SettingId Id
	{
		get
		{
			return Id__BackingField;
		}
		private set
		{
			Id__BackingField = value;
		}
	}

	protected ISettingsService SettingsService
	{
		get
		{
			return SettingsService__BackingField;
		}
		private set
		{
			SettingsService__BackingField = value;
		}
	}

	protected SettingsConfig.SettingConfig Config
	{
		get
		{
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_00c1: Expected Obj, but got I
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected Obj, but got Unknown
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			ISettingsService settingsService = SettingsService__BackingField;
			nint num;
			object obj2 = default;
			if (SettingsService__BackingField != null)
			{
				num = (nint)settingsService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0085;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
				object obj = 0;
				obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+v60 @ rax_v8*8]");
					if (0 == (nint)typeof(ISettingsService))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_0085;
				}
				goto IL_009e;
			}
			return (SettingsConfig.SettingConfig)(object)new NullReferenceException();
			IL_009e:
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+8+v118 @ rcx_v9*8]");
			object obj6 = (nint)0 + (nint)12;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0094;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v115 @ rax_v3] (should have been resolved before IL gen)");
			goto IL_009e;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
		}
	}

	protected bool TracksAvailability => trackAvailability;

	protected bool IsAvailable
	{
		get
		{
			//IL_0022: Expected I4, but got Obj
			if (SettingsService__BackingField != null)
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
		SettingsService__BackingField = settingsService;
	}

	protected virtual void Start()
	{
		//IL_015c: Expected I, but got Obj
		//IL_0052: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I4
		//IL_0064: Expected Obj, but got I4
		//IL_008e: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v29 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1F0] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		float alpha = ((obj == null) ? unavailableAlpha : 1f);
		CanvasGroup[] array = controls;
		object obj2 = 0;
		object obj3 = 32;
		object obj4 = 0;
		while ((nint)obj4 < array.Length)
		{
			CanvasGroup[] array2 = controls;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rsi_v4+v109 @ rcx_v19 (UnityEngine.CanvasGroup[])]");
			int num2 = ShortcutExtensions.DOKill((Component)0);
			CanvasGroup[] array3 = controls;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rsi_v4+v103 @ rax_v23 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).alpha = alpha;
			array = controls;
			obj2++;
			obj3 += 8;
			obj4 = obj2;
		}
		TakeClicksOnlyWhileAvailable();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		bool flag = default;
		wasAvailable = flag;
		Action<SettingId> action = FollowSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<Locale> value = ShowValueInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value;
	}

	private void Update()
	{
		//IL_0061: Expected I, but got Obj
		if (trackAvailability)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			bool flag = default;
			if (wasAvailable != flag)
			{
				wasAvailable = flag;
				ShowAvailability();
				nint num = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v104 @ rdx_v4 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1F0] (should have been resolved before IL gen)");
			}
		}
	}

	private void RefreshAvailability()
	{
		//IL_0061: Expected I, but got Obj
		if (trackAvailability)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			bool flag = default;
			if (wasAvailable != flag)
			{
				wasAvailable = flag;
				ShowAvailability();
				nint num = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v104 @ rdx_v4 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1F0] (should have been resolved before IL gen)");
			}
		}
	}

	protected virtual void OnDestroy()
	{
		Action<Locale> value = ShowValueInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		if (SettingsService__BackingField != null)
		{
			Action<SettingId> action = FollowSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void ShowValueInLanguage(Locale language)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1F0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1F8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public virtual void ResetToDefault()
	{
		SettingsConfig.SettingConfig config = Config;
		if (!config.KeepOnReset__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		}
	}

	public virtual void StepLeft()
	{
	}

	public virtual void StepRight()
	{
	}

	public virtual void Press()
	{
	}

	private void FollowSetting(SettingId id)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0031: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v4 @ r8_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1E0] (should have been resolved before IL gen)");
		object obj = default;
		if (obj != null)
		{
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v27 @ rdx_v6 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+200] (should have been resolved before IL gen)");
		}
		SettingsConfig.SettingConfig config = Config;
		SettingValue settingValue = config.UnavailableWhile__BackingField;
		if (id == settingValue.Id__BackingField)
		{
			ShowAvailability();
		}
	}

	public virtual bool Follows(SettingId id)
	{
		//IL_000f: Expected Obj, but got I4
		object obj = id - Id__BackingField;
		return obj == null;
	}

	protected abstract void ShowValueNow();

	protected abstract void ShowValue();

	private void ShowAvailabilityNow()
	{
		//IL_0052: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I4
		//IL_0064: Expected Obj, but got I4
		//IL_0089: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		float alpha = ((obj == null) ? unavailableAlpha : 1f);
		CanvasGroup[] array = controls;
		object obj2 = 0;
		object obj3 = 32;
		object obj4 = 0;
		CanvasGroup[] array2 = controls;
		while ((nint)obj4 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rsi_v4+v71 @ rax_v8 (UnityEngine.CanvasGroup[])]");
			int num = ShortcutExtensions.DOKill((Component)0);
			CanvasGroup[] array3 = controls;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rsi_v4+v72 @ rax_v11 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).alpha = alpha;
			array2 = controls;
			obj2++;
			obj3 += 8;
			obj4 = obj2;
			array = controls;
		}
		TakeClicksOnlyWhileAvailable();
	}

	protected void ShowAvailability()
	{
		//IL_0058: Expected Obj, but got I4
		//IL_0061: Expected Obj, but got I4
		//IL_0074: Expected Obj, but got I4
		//IL_008f: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		TakeClicksOnlyWhileAvailable();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		float endValue = ((obj == null) ? unavailableAlpha : 1f);
		CanvasGroup[] array = controls;
		object obj2 = 0;
		object obj3 = 32;
		CanvasGroup[] array2 = controls;
		object obj4 = 0;
		while ((nint)obj4 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v135 @ rax_v9 (UnityEngine.CanvasGroup[])]");
			int num = ShortcutExtensions.DOKill((Component)0);
			CanvasGroup[] array3 = controls;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v77 @ rcx_v8 (UnityEngine.CanvasGroup[])]");
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade((CanvasGroup)0, endValue, availabilityFadeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			array2 = controls;
			obj2++;
			obj3 += 8;
			array = controls;
			obj4 = obj2;
		}
	}

	private void TakeClicksOnlyWhileAvailable()
	{
		//IL_0027: Expected Obj, but got I4
		//IL_0030: Expected Obj, but got I4
		//IL_0039: Expected Obj, but got I4
		//IL_005d: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		CanvasGroup[] array = controls;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		CanvasGroup[] array2 = controls;
		bool flag = default;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rdi_v4+v73 @ rcx_v6 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).interactable = flag;
			CanvasGroup[] array3 = controls;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rdi_v4+v70 @ rax_v9 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).blocksRaycasts = flag;
			array2 = controls;
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = controls;
		}
	}
}
