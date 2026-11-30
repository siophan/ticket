using Cpp2ILInjected;
using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Stats;

public class StatTierRowView : StatRowView
{
	private TicketTierId tier;

	private TMP_Text label;

	private RawImage symbol;

	public TicketTierId Tier => tier;

	public void Show(TicketTiersConfig.TicketTierConfig config, string valueText)
	{
		//IL_002e: Expected I, but got Obj
		//IL_004f: Expected I, but got Obj
		//IL_0089: Expected I, but got Obj
		//IL_00aa: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = config.DisplayName__BackingField.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v189 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v191 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		symbol.texture = config.Symbol__BackingField;
		TMP_Text tMP_Text3 = base.value;
		nint num3 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v193 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		TMP_Text tMP_Text4 = base.value;
		nint num4 = (nint)tMP_Text4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v195 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		GameObject gameObject = base.detail.gameObject;
		gameObject.SetActive(value: false);
		ShowRoot();
	}
}
