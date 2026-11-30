using Cpp2ILInjected;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.Stats;

public class StatRowView : UIPanel
{
	private TMP_Text value;

	private TMP_Text detail;

	protected TMP_Text Value => value;

	public void Show(string valueText)
	{
		//IL_0017: Expected I, but got Obj
		TMP_Text tMP_Text = value;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		GameObject gameObject = detail.gameObject;
		gameObject.SetActive(value: false);
		ShowRoot();
	}

	public void Show(string valueText, string detailText, Color detailColor)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		//IL_0059: Expected I, but got Obj
		TMP_Text tMP_Text = value;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v23 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = detail;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v104 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text3 = detail;
		nint num3 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v106 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		GameObject gameObject = detail.gameObject;
		gameObject.SetActive(value: true);
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}
}
