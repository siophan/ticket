using Cpp2ILInjected;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings;

public class SettingRowFocus : Selectable, ISubmitHandler, IEventSystemHandler
{
	private SettingRow row;

	private SettingRow Row
	{
		get
		{
			if ((bool)row)
			{
				return row;
			}
			return row = GetComponent<SettingRow>();
		}
	}

	public override void OnMove(AxisEventData eventData)
	{
		//IL_003c: Expected I, but got Obj
		//IL_004c: Expected Obj, but got I
		//IL_005c: Expected Obj, but got I
		//IL_00a2: Expected I, but got Obj
		//IL_00b2: Expected Obj, but got I
		//IL_00c2: Expected Obj, but got I
		if (eventData.moveDir__BackingField == MoveDirection.Left)
		{
			SettingRow settingRow = Row;
			nint num = (nint)settingRow;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rdx_v6 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1B0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rdx_v6 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1B8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v83 @ r8_v3 (should have been resolved before IL gen)");
		}
		if (eventData.moveDir__BackingField == MoveDirection.Right)
		{
			SettingRow settingRow2 = Row;
			nint num2 = (nint)settingRow2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1C0]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1C8]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v84 @ r8_v2 (should have been resolved before IL gen)");
		}
		base.OnMove(eventData);
	}

	public void OnSubmit(BaseEventData eventData)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		SettingRow settingRow = Row;
		nint num = (nint)settingRow;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1D0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingRow>)+1D8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v15 @ r8_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
	}

	protected override void DoStateTransition(SelectionState state, bool instant)
	{
	}
}
