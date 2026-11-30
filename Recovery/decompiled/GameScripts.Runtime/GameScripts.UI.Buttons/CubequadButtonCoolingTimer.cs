using Cpp2ILInjected;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class CubequadButtonCoolingTimer : CubequadButton
{
	private TMP_Text activeText;

	private TMP_Text timerText;

	private Image timerBg;

	private Sprite timerActiveBg;

	private Sprite timerInactiveBg;

	public void ActivateTimer()
	{
		//IL_0064: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_0084: Expected Obj, but got I
		GameObject gameObject = activeText.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = timerBg.gameObject;
		gameObject2.SetActive(value: true);
		timerBg.sprite = timerActiveBg;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCoolingTimer>)+480]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCoolingTimer>)+488]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v94 @ rax_v8 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void DeactivateTimer()
	{
		//IL_0064: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_0084: Expected Obj, but got I
		GameObject gameObject = activeText.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = timerBg.gameObject;
		gameObject2.SetActive(value: true);
		timerBg.sprite = timerInactiveBg;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCoolingTimer>)+480]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCoolingTimer>)+488]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v94 @ rax_v8 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void MakeAvailable()
	{
		//IL_004e: Expected I, but got Obj
		//IL_005e: Expected Obj, but got I
		//IL_006e: Expected Obj, but got I
		GameObject gameObject = activeText.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = timerBg.gameObject;
		gameObject2.SetActive(value: false);
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCoolingTimer>)+470]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCoolingTimer>)+478]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v80 @ rax_v7 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void UpdateTimerText(float seconds)
	{
		//IL_0024: Expected I, but got Obj
		//IL_0034: Expected Obj, but got I
		//IL_0044: Expected Obj, but got I
		TMP_Text tMP_Text = timerText;
		string text = DateTimeExtensions.SecondsToTimeString(seconds);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v21 @ r9_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
