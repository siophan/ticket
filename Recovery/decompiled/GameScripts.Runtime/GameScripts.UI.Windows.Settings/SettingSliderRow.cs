using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Services.SettingsService;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings;

public class SettingSliderRow : SettingRow
{
	private Slider slider;

	private TMP_Text valueLabel;

	private float padStep = 0.05f;

	private LocalizedString percentFormat;

	protected override void Start()
	{
		this.slider.minValue = 0f;
		this.slider.maxValue = 1f;
		base.Start();
		Slider slider = this.slider;
		UnityAction<float> call = Write;
		slider.m_OnValueChanged.AddListener(call);
	}

	protected override void OnDestroy()
	{
		Action<Locale> value = base.ShowValueInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		if (base.SettingsService__BackingField != null)
		{
			Action<SettingId> action = base.FollowSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		Slider slider = this.slider;
		UnityAction<float> unityAction = Write;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18117A240");
	}

	private void Write(float sliderPosition)
	{
		//IL_002a: Expected I, but got Obj
		while (true)
		{
			SettingsConfig.SettingConfig config = Config;
			float valueAtSliderPosition = config.GetValueAtSliderPosition(sliderPosition);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v114 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingSliderRow>)+200] (should have been resolved before IL gen)");
		}
	}

	public override void StepLeft()
	{
		//IL_000f: Expected I4, but got I8
		Nudge(-1);
	}

	public override void StepRight()
	{
		Nudge(1);
	}

	private void Nudge(int direction)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00c7: Expected I, but got Obj
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected F4, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected F4, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01eb: Invalid comparison between F4 and I
		//IL_020a: Invalid comparison between F4 and Obj
		//IL_013c: Expected F4, but got I
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			SettingsConfig.SettingConfig config = Config;
			SettingsConfig.SettingConfig config2 = Config;
			SettingsConfig.SettingConfig config3 = Config;
			float num = default;
			float sliderPosition = config3.GetSliderPosition(num);
			object obj2 = direction * padStep;
			float position = (float)obj2 + sliderPosition;
			float valueAtSliderPosition = config2.GetValueAtSliderPosition(position);
			float num2 = config.Constrain(valueAtSliderPosition);
			nint num3 = (nint)typeof(Mathf);
			float num4 = num - num2;
			float num5 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			float num6 = num5 & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			float num7 = num & 0;
			if (num6 < num7)
			{
				num6 = num7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rax_v11 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = num4 & 0;
			float num8 = num6 * 1E-06f;
			float num9 = num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rcx_v13+4]");
			if (num9 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rcx_v13+4]");
				num8 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				SettingsConfig.SettingConfig config4 = Config;
				SettingsConfig.SettingConfig config5 = Config;
				object obj5 = direction * config5.Step__BackingField;
				num7 = (float)obj5 + num;
				num2 = config4.Constrain(num7);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		}
	}

	protected override void ShowValueNow()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingSliderRow>)+200]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingSliderRow>)+208]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected override void ShowValue()
	{
		//IL_0046: Expected I, but got Obj
		//IL_0075: Expected I, but got Obj
		//IL_0085: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		Slider slider = this.slider;
		SettingsConfig.SettingConfig config = Config;
		float value = default;
		float sliderPosition = config.GetSliderPosition(value);
		nint num = (nint)slider;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v137 @ r8_v4 (Il2CppClass<UnityEngine.UI.Slider>)+430] (should have been resolved before IL gen)");
		TMP_Text tMP_Text = valueLabel;
		string text = FormatValue(value);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v121 @ r9_v3 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private string FormatValue(float value)
	{
		//IL_02e5: Expected Obj, but got I4
		//IL_002e: Expected Obj, but got I4
		//IL_0059: Expected Obj, but got I4
		//IL_011f: Expected I, but got Obj
		//IL_008f: Expected Obj, but got I4
		//IL_0184: Expected I4, but got Obj
		//IL_00ba: Expected Obj, but got I4
		//IL_01ca: Expected I, but got Obj
		//IL_01da: Expected Obj, but got I
		SettingsConfig.SettingConfig config = Config;
		bool flag = config == null;
		object obj = 0;
		SettingRow settingRow = this;
		if (!flag)
		{
			float num = config.MinValue__BackingField;
			bool flag2 = config.MinValue__BackingField < value;
			obj = 0;
			if (flag2)
			{
				goto IL_00ec;
			}
			bool flag3 = config.MinValueLabel__BackingField == null;
			obj = 0;
			settingRow = (SettingRow)(object)config.MinValueLabel__BackingField;
			if (!flag3)
			{
				bool isEmpty = config.MinValueLabel__BackingField.IsEmpty;
				obj = 0;
				if (isEmpty)
				{
					goto IL_00ec;
				}
				bool flag4 = config.MinValueLabel__BackingField == null;
				obj = 0;
				settingRow = (SettingRow)(object)config.MinValueLabel__BackingField;
				if (!flag4)
				{
					return config.MinValueLabel__BackingField.GetLocalizedString();
				}
			}
		}
		goto IL_02b7;
		IL_02b7:
		throw new NullReferenceException();
		IL_00ec:
		Locale selectedLocale = LocalizationSettings.SelectedLocale;
		bool flag5 = (object)selectedLocale == null;
		settingRow = null;
		if (!flag5)
		{
			nint num2 = (nint)selectedLocale;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v183 @ rdx_v8 (Il2CppClass<UnityEngine.Localization.Locale>)+1D0] (should have been resolved before IL gen)");
			if (config.Format__BackingField == SettingsConfig.SettingConfig.ValueFormats.Percent)
			{
				object[] array = new object[1];
				float num = value * 100f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
				object obj2 = default;
				SettingRow settingRow2 = (SettingRow)(object)(int)obj2;
				if (array != null)
				{
					if ((object)settingRow2 != null)
					{
						nint num3 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v366 @ rdx_v19 (Il2CppClass<System.Object[]>)+40]");
						obj = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj3 = default;
						bool flag6 = obj3 == null;
						settingRow = settingRow2;
						if (flag6)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							object obj4 = default;
							throw obj4;
						}
					}
					array[0] = settingRow2;
					if (percentFormat != null)
					{
						return percentFormat.GetLocalizedString(array);
					}
				}
				return (string)(object)new NullReferenceException();
			}
			float num4 = default;
			IFormatProvider formatProvider = default;
			if (config.Format__BackingField == SettingsConfig.SettingConfig.ValueFormats.TwoDecimals)
			{
				return num4.ToString("0.00", formatProvider);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
			int num5 = default;
			return num5.ToString(formatProvider);
		}
		goto IL_02b7;
	}

	public SettingSliderRow()
	{
		LocalizedString localizedString = new LocalizedString();
		percentFormat = localizedString;
		base.unavailableAlpha = 0.35f;
		base.availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
