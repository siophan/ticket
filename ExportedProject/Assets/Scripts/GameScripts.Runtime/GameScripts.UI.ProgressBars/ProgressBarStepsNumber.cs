using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars
{
	public class ProgressBarStepsNumber : MonoBehaviour
	{
		[SerializeField]
		private RectTransform baseRect;

		[SerializeField]
		private TextMeshProUGUI text;

		[SerializeField]
		private GameObject checkmark;

		[SerializeField]
		private Image highlight;

		public float Width => baseRect.rect.width; // [recovered]

		public void SetCompleted() // [recovered]
		{
			text.gameObject.SetActive(false);
			checkmark.SetActive(true);
		}

		public void SetNotCompleted() // [recovered]
		{
			text.gameObject.SetActive(true);
			checkmark.SetActive(false);
		}

		public void SetNumber(int value) // [recovered]
		{
			text.text = value.ToString();
		}

		public void Highlight() // [recovered]
		{
			highlight.gameObject.SetActive(true);
		}

		public void Dehighlight() // [recovered]
		{
			highlight.gameObject.SetActive(false);
		}
	}
}
