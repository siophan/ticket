using System;
using Cpp2ILInjected;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class SettingsPageResetButtonClickHandler : MonoBehaviour
{
	private BaseButton button;

	private void OnEnable()
	{
		Action value = ResetPage;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = ResetPage;
		button.OnClickUp -= value;
	}

	private void ResetPage()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_007c: Expected Obj, but got I
		//IL_0085: Expected Obj, but got I4
		//IL_0121: Expected Obj, but got I
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		SettingsPage componentInParent = GetComponentInParent<SettingsPage>();
		IResettableSetting[] componentsInChildren = componentInParent.GetComponentsInChildren<IResettableSetting>(includeInactive: true);
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		for (object obj3 = 0; (nint)obj3 < componentsInChildren.Length; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rax_v10] (should have been resolved before IL gen)"), obj2++, obj += 8, obj3 = obj2)
		{
			object obj4 = obj;
			object obj5 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ r10_v3+90]");
				object obj6 = 0;
				object obj7 = 0;
				while (true)
				{
					object obj8 = obj7 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r8_v8+v227 @ rcx_v15*8]");
					if (0 == (nint)typeof(IResettableSetting))
					{
						break;
					}
					obj7++;
					object obj9 = obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ r10_v3+126]");
					if ((nint)obj9 < 0)
					{
						continue;
					}
					goto IL_00bc;
				}
				object obj10 = obj7 + obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r8_v8+8+v283 @ rcx_v17*8]");
				object obj11 = (nint)0 + (nint)19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj5;
				continue;
			}
			goto IL_00bc;
			IL_00bc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}
}
