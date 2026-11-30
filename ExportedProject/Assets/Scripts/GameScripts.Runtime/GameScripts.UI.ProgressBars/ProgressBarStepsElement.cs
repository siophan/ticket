using UnityEngine;

namespace GameScripts.UI.ProgressBars
{
	public class ProgressBarStepsElement : MonoBehaviour
	{
		[SerializeField]
		private RectTransform baseRect;

		[SerializeField]
		private GameObject empty;

		[SerializeField]
		private GameObject fill;

		public float Width => baseRect.rect.width; // [recovered]

		public void SetCompleted() // [recovered]
		{
			empty.SetActive(false);
			fill.SetActive(true);
		}

		public void SetNotCompleted() // [recovered]
		{
			empty.SetActive(true);
			fill.SetActive(false);
		}
	}
}
