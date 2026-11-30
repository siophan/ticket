using UnityEngine;

namespace GameScripts.UI.ProgressBars;

public class ProgressBarStepsElement : MonoBehaviour
{
	private RectTransform baseRect;

	private GameObject empty;

	private GameObject fill;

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
		empty.SetActive(value: false);
		fill.SetActive(value: true);
	}

	public void SetNotCompleted()
	{
		empty.SetActive(value: true);
		fill.SetActive(value: false);
	}
}
