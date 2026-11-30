using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.Windows;

public class HUDScale : MonoBehaviour, IInjectable
{
	private RectTransform[] pieces;

	private ISettingsService settingsService;

	private void Construct(ISettingsService settingsService)
	{
		this.settingsService = settingsService;
	}

	private void Start()
	{
		ApplyScale();
		Action<SettingId> action = FollowHudScaleSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (settingsService != null)
		{
			Action<SettingId> action = FollowHudScaleSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void FollowHudScaleSetting(SettingId id)
	{
		if (id == SettingId.HudScale)
		{
			ApplyScale();
		}
	}

	private unsafe void ApplyScale()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00b6: Expected Obj, but got I4
		//IL_00bf: Expected Obj, but got I4
		//IL_00c8: Expected Obj, but got I4
		//IL_014f: Expected Obj, but got I
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_00ec: Expected VT, but got Ref
		//IL_00ec: Expected Obj, but got I
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		ISettingsService settingsService = this.settingsService;
		nint num = (nint)settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r8_v9+v178 @ rax_v16*8]");
			if (0 == (nint)typeof(ISettingsService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r8_v9+8+v236 @ rcx_v15*8]");
		object obj6 = (nint)0 + (nint)5;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v233 @ rax_v6] (should have been resolved before IL gen)");
		RectTransform[] array = pieces;
		object obj10 = 32;
		object obj11 = 0;
		object obj12 = 0;
		RectTransform[] array2 = pieces;
		object obj13 = default;
		object obj14 = default;
		while ((nint)obj11 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rdi_v5+v113 @ rax_v9 (UnityEngine.RectTransform[])]");
			((Transform)0).localScale = (Vector3)(&obj13);
			obj12++;
			obj10 += 8;
			obj13 = obj14;
			obj11 = obj12;
			array = pieces;
		}
	}
}
