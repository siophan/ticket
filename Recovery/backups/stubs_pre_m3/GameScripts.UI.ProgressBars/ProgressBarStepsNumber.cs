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

		public float Width => 0f;

		public void SetCompleted()
		{
		}

		public void SetNotCompleted()
		{
		}

		public void SetNumber(int value)
		{
		}

		public void Highlight()
		{
		}

		public void Dehighlight()
		{
		}
	}
}
