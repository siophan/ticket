using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.UI.Buttons;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings;

public class SettingMonitorRow : SettingStepperRow
{
	private LocalizedString labelFormat;

	private readonly List<DisplayInfo> displays;

	protected override int ChoiceCount
	{
		get
		{
			//IL_0044: Expected I4, but got Obj
			List<DisplayInfo> list = displays;
			if (displays != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.List`1<UnityEngine.DisplayInfo>)+18]");
				return 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	protected unsafe override int CurrentChoice
	{
		get
		{
			//IL_0102: Expected I4, but got Obj
			//IL_00ba: Expected VT, but got Ref
			if (((SettingRow)this).SettingsService__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				int num = default;
				if (num >= 0)
				{
					List<DisplayInfo> list = displays;
					if (displays == null)
					{
						goto IL_00f4;
					}
					int num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rcx_v11 (System.Collections.Generic.List`1<UnityEngine.DisplayInfo>)+18]");
					if ((nint)num2 < (nint)0)
					{
						return num;
					}
				}
				DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
				if (displays != null)
				{
					object obj = default;
					int num3 = displays.IndexOf((DisplayInfo)(&obj));
					bool flag = num3 <= 0;
					int result = 0;
					if (!flag)
					{
						result = num3;
					}
					return result;
				}
			}
			goto IL_00f4;
			IL_00f4:
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	protected override void Start()
	{
		//IL_0010: Expected I, but got Obj
		//IL_004e: Expected I, but got Obj
		//IL_006f: Expected I, but got Obj
		Screen.GetDisplayLayout(displays);
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v6 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingMonitorRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj <= 1)
		{
			CubequadButton cubequadButton = base.previousButton;
			nint num2 = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v70 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
			CubequadButton cubequadButton2 = base.nextButton;
			nint num3 = (nint)cubequadButton2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v88 @ rdx_v9 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
		}
		((SettingRow)this).Start();
	}

	protected unsafe override string GetChoiceLabel(int choice)
	{
		//IL_010e: Expected I4, but got Obj
		//IL_0112: Expected I, but got Obj
		//IL_0137: Expected I, but got Obj
		//IL_002a: Expected I, but got Obj
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected I, but got Unknown
		//IL_00ab: Expected Obj, but got I
		object[] array = new object[1];
		object obj = default;
		nint num = (nint)(object)(int)obj;
		bool flag = array == null;
		nint num2 = (nint)(&obj);
		nint num3 = (nint)typeof(int);
		if (!flag)
		{
			if (num != 0)
			{
				nint num4 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rdx_v10 (Il2CppClass<System.Object[]>)+40]");
				num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj2 = default;
				bool flag2 = obj2 == null;
				num3 = num;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj3 = default;
					throw obj3;
				}
			}
			if (array.Length <= 0)
			{
				return (string)(object)new IndexOutOfRangeException();
			}
			num3 = (nint)(array + 32);
			array[0] = num;
			bool flag3 = labelFormat == null;
			num2 = num;
			if (!flag3)
			{
				return labelFormat.GetLocalizedString(array);
			}
		}
		throw new NullReferenceException();
	}

	protected override void Select(int choice)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
	}

	public SettingMonitorRow()
	{
		LocalizedString localizedString = new LocalizedString();
		labelFormat = localizedString;
		displays = new List<DisplayInfo>();
		base.markerMoveDuration = 0.15f;
		((SettingRow)this).unavailableAlpha = 0.35f;
		((SettingRow)this).availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
