using Cpp2ILInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars;

public class ProgressBarStepsNumber : MonoBehaviour
{
	private RectTransform baseRect;

	private TextMeshProUGUI text;

	private GameObject checkmark;

	private Image highlight;

	public float Width
	{
		get
		{
			Rect rect = baseRect.rect;
			float result = default;
			return result;
		}
	}

	public void SetCompleted()
	{
		GameObject gameObject = text.gameObject;
		gameObject.SetActive(value: false);
		checkmark.SetActive(value: true);
	}

	public void SetNotCompleted()
	{
		GameObject gameObject = text.gameObject;
		gameObject.SetActive(value: true);
		checkmark.SetActive(value: false);
	}

	public void SetNumber(int value)
	{
		//IL_0024: Expected I, but got Obj
		TextMeshProUGUI textMeshProUGUI = this.text;
		int num = default;
		string text = num.ToString();
		nint num2 = (nint)textMeshProUGUI;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+530] (should have been resolved before IL gen)");
	}

	public void Highlight()
	{
		GameObject gameObject = highlight.gameObject;
		gameObject.SetActive(value: true);
	}

	public void Dehighlight()
	{
		GameObject gameObject = highlight.gameObject;
		gameObject.SetActive(value: false);
	}
}
