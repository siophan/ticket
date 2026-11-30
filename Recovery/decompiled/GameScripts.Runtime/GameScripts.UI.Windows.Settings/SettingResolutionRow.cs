using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class SettingResolutionRow : SettingStepperRow
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<Vector2Int> _003C_003E9__15_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingResolutionRow+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal int _003CFillResolutions_003Eb__15_0(Vector2Int a, Vector2Int b)
		{
			//IL_0029: Expected I4, but got VT
			int num = default;
			if (a != b)
			{
				return num.CompareTo((int)b);
			}
			int value = default;
			return num.CompareTo(value);
		}
	}

	private string labelFormat = "{0} × {1}";

	private readonly List<Vector2Int> resolutions;

	protected override int ChoiceCount
	{
		get
		{
			//IL_0044: Expected I4, but got Obj
			List<Vector2Int> list = resolutions;
			if (resolutions != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
				return 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	protected override int CurrentChoice
	{
		get
		{
			//IL_008a: Expected I4, but got Obj
			Vector2Int currentResolution = CurrentResolution;
			if (resolutions != null)
			{
				int num = resolutions.IndexOf(currentResolution);
				if (num < 0)
				{
					List<Vector2Int> list = resolutions;
					if (resolutions == null)
					{
						goto IL_007c;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rax_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
					num = (int)(-1);
				}
				return num;
			}
			goto IL_007c;
			IL_007c:
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	protected override string CurrentLabel
	{
		get
		{
			//IL_0013: Expected I4, but got Obj
			//IL_0025: Expected I4, but got Obj
			Vector2Int currentResolution = CurrentResolution;
			object obj = default;
			object arg = (int)obj;
			object obj2 = default;
			object arg2 = (int)obj2;
			return string.Format(labelFormat, arg, arg2);
		}
	}

	private Vector2Int CurrentResolution
	{
		get
		{
			//IL_00ca: Expected VT, but got Obj
			//IL_0055: Invalid comparison between VT and I4
			//IL_00bc: Expected VT, but got I8
			if (((SettingRow)this).SettingsService__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si edi,xmm0\"");
				if (((SettingRow)this).SettingsService__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
					Vector2Int vector2Int = default;
					object obj = default;
					if (vector2Int > (object)0 && (nint)obj > 0)
					{
						return vector2Int;
					}
					DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
					DisplayInfo mainWindowDisplayInfo2 = Screen.mainWindowDisplayInfo;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,8\"");
					return (Vector2Int)mainWindowDisplayInfo.handle;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2Int)ex;
		}
	}

	protected override void Start()
	{
		//IL_000b: Expected I, but got Obj
		//IL_0049: Expected I, but got Obj
		//IL_006a: Expected I, but got Obj
		FillResolutions();
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingResolutionRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj <= 1)
		{
			CubequadButton cubequadButton = base.previousButton;
			nint num2 = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v69 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
			CubequadButton cubequadButton2 = base.nextButton;
			nint num3 = (nint)cubequadButton2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v87 @ rdx_v9 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
		}
		((SettingRow)this).Start();
	}

	public override void ResetToDefault()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	protected override string GetChoiceLabel(int choice)
	{
		//IL_003b: Expected I4, but got Obj
		//IL_004d: Expected I4, but got Obj
		if (resolutions != null)
		{
			Vector2Int vector2Int = resolutions.get_Item(choice);
			object obj = default;
			object arg = (int)obj;
			object obj2 = default;
			object arg2 = (int)obj2;
			return string.Format(labelFormat, arg, arg2);
		}
		return (string)(object)new NullReferenceException();
	}

	protected override void Select(int choice)
	{
		//IL_0052: Expected Obj, but got VT
		Vector2Int vector2Int = resolutions.get_Item(choice);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		Vector2Int vector2Int2 = resolutions.get_Item(choice);
		object obj = vector2Int2 >> 32;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
	}

	public override bool Follows(SettingId id)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		object obj = id - 17;
		bool flag = (nint)obj < 1;
		object obj2 = obj - 1;
		bool flag2 = obj2 == null;
		return flag | flag2;
	}

	private void FillResolutions()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0043: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I4
		//IL_00cd: Expected I, but got Obj
		//IL_016b: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I
		//IL_0068: Expected VT, but got I
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_0091: Expected VT, but got I
		//IL_00f9: Expected I, but got Obj
		//IL_0109: Expected Obj, but got I
		List<Vector2Int> list = resolutions;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		Resolution[] array = Screen.resolutions;
		object obj = array + 36;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			List<Vector2Int> list2 = resolutions;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rsi_v4-4]");
			if (!list2.Contains((Vector2Int)0))
			{
				List<Vector2Int> list3 = resolutions;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rsi_v4-4]");
				list3.Add((Vector2Int)0);
			}
			obj2++;
			obj += 16;
			obj3 = obj2;
		}
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ rcx_v8 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingResolutionRow+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v10+8]");
		Comparison<Vector2Int> comparison = (Comparison<Vector2Int>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v10+8]");
		if ((nint)0 == 0)
		{
			Comparison<Vector2Int> comparison2 = (Vector2Int a, Vector2Int b) =>
			{
				//IL_0029: Expected I4, but got VT
				int num3 = default;
				int value = default;
				return (a != b) ? num3.CompareTo((int)b) : num3.CompareTo(value);
			};
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rax_v15 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingResolutionRow+<>c>)+98]");
			object obj4 = 0;
			comparison = comparison2;
		}
		resolutions.Sort(comparison);
	}

	private string FormatResolution(Vector2Int size)
	{
		//IL_0009: Expected I4, but got VT
		//IL_0016: Expected I4, but got Obj
		Vector2Int vector2Int = default;
		object arg = (int)vector2Int;
		object obj = default;
		object arg2 = (int)obj;
		return string.Format(labelFormat, arg, arg2);
	}

	public SettingResolutionRow()
	{
		List<Vector2Int> list = new List<Vector2Int>();
		resolutions = list;
		base.markerMoveDuration = 0.15f;
		((SettingRow)this).unavailableAlpha = 0.35f;
		((SettingRow)this).availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
