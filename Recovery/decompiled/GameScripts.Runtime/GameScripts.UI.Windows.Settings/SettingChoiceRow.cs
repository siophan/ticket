using System;
using Cpp2ILInjected;
using GameScripts.Services.SettingsService;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings;

public class SettingChoiceRow : SettingStepperRow
{
	protected override int ChoiceCount
	{
		get
		{
			//IL_006b: Expected I4, but got Obj
			SettingsConfig.SettingConfig config = Config;
			if (config != null)
			{
				LocalizedString[] array = config.ChoiceLabels__BackingField;
				if (config.ChoiceLabels__BackingField != null)
				{
					return array.Length;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	protected override int CurrentChoice
	{
		get
		{
			//IL_00fd: Expected I4, but got Obj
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
			ISettingsService settingsService = ((SettingRow)this).SettingsService__BackingField;
			nint num;
			object obj2 = default;
			if (((SettingRow)this).SettingsService__BackingField != null)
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
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
			IL_009e:
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+8+v118 @ rcx_v9*8]");
			object obj6 = (nint)0 + (nint)8;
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

	protected override string CurrentLabel
	{
		get
		{
			//IL_00f2: Expected I, but got Obj
			//IL_0101: Expected I, but got Obj
			//IL_0111: Expected Obj, but got I
			//IL_0121: Expected Obj, but got I
			SettingsConfig.SettingConfig config = Config;
			if (config != null && config.CustomChoiceLabel__BackingField != null)
			{
				if (config.CustomChoiceLabel__BackingField.IsEmpty)
				{
					goto IL_00ed;
				}
				if (((SettingRow)this).SettingsService__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					object obj = default;
					if (obj == null)
					{
						goto IL_00ed;
					}
					SettingsConfig.SettingConfig config2 = Config;
					if (config2 != null && config2.CustomChoiceLabel__BackingField != null)
					{
						return config2.CustomChoiceLabel__BackingField.GetLocalizedString();
					}
				}
			}
			goto IL_012b;
			IL_00ed:
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v171 @ rdx_v5 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingChoiceRow>)+220] (should have been resolved before IL gen)");
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r8_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingChoiceRow>)+240]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r8_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingChoiceRow>)+248]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v118 @ r9_v3 (should have been resolved before IL gen)");
			goto IL_012b;
			IL_012b:
			return (string)(object)new NullReferenceException();
		}
	}

	private bool IsCustomChoice
	{
		get
		{
			//IL_0094: Expected I4, but got Obj
			SettingsConfig.SettingConfig config = Config;
			if (config != null && config.CustomChoiceLabel__BackingField != null)
			{
				if (config.CustomChoiceLabel__BackingField.IsEmpty)
				{
					return false;
				}
				if (((SettingRow)this).SettingsService__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					bool result = default;
					return result;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	protected override string GetChoiceLabel(int choice)
	{
		SettingsConfig.SettingConfig config = Config;
		LocalizedString[] array = config.ChoiceLabels__BackingField;
		if (choice < array.Length)
		{
			return array[choice].GetLocalizedString();
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	protected override void Select(int choice)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
	}

	public override bool Follows(SettingId id)
	{
		//IL_0072: Expected I4, but got Obj
		if (id == ((SettingRow)this).Id__BackingField)
		{
			return true;
		}
		SettingsConfig.SettingConfig config = Config;
		if (config != null)
		{
			return config.SetsOtherSettings(id);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public SettingChoiceRow()
	{
		base.markerMoveDuration = 0.15f;
		((SettingRow)this).unavailableAlpha = 0.35f;
		((SettingRow)this).availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
