using Cpp2ILInjected;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeBoardProgressView : MonoBehaviour
{
	private TMP_Text count;

	private ProgressBar bar;

	private string countFormat;

	private bool isShown;

	public void Show(int bought, int total)
	{
		//IL_0020: Expected I4, but got Obj
		//IL_004d: Expected I, but got Obj
		//IL_009a: Expected F4, but got I4
		//IL_008c: Expected F4, but got I4
		TMP_Text tMP_Text = count;
		int num = default;
		object arg = num;
		object obj = default;
		object arg2 = (int)obj;
		string text = string.Format(countFormat, arg, arg2);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v50 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		float normalizedValue;
		if (total > 0)
		{
			int num3 = bought / total;
			normalizedValue = num3;
		}
		else
		{
			normalizedValue = 0f;
		}
		if (!isShown)
		{
			bar.UpdateFillNow(normalizedValue);
		}
		else
		{
			bar.UpdateFillAnimated(normalizedValue);
		}
		isShown = true;
	}
}
