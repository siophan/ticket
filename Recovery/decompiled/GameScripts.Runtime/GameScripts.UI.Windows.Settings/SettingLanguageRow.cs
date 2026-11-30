using System;
using Cpp2ILInjected;
using GameScripts.Services.LocalizationService;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class SettingLanguageRow : SettingStepperRow
{
	private ILocalizationService localizationService;

	protected override int ChoiceCount
	{
		get
		{
			//IL_0022: Expected I4, but got Obj
			if (localizationService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				int result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	protected override int CurrentChoice
	{
		get
		{
			//IL_0022: Expected I4, but got Obj
			if (localizationService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				int result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void Construct(ILocalizationService localizationService)
	{
		this.localizationService = localizationService;
	}

	protected override string GetChoiceLabel(int choice)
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
		ILocalizationService localizationService = this.localizationService;
		nint num;
		object obj2 = default;
		if (this.localizationService != null)
		{
			num = (nint)localizationService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.LocalizationService.ILocalizationService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.LocalizationService.ILocalizationService>)+90]");
			object obj = 0;
			obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+v60 @ rax_v8*8]");
				if (0 == (nint)typeof(ILocalizationService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.LocalizationService.ILocalizationService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			goto IL_009e;
		}
		return (string)(object)new NullReferenceException();
		IL_009e:
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+8+v118 @ rcx_v9*8]");
		object obj6 = (nint)0 + (nint)3;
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

	protected override void Select(int choice)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
	}

	public SettingLanguageRow()
	{
		base.markerMoveDuration = 0.15f;
		((SettingRow)this).unavailableAlpha = 0.35f;
		((SettingRow)this).availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
