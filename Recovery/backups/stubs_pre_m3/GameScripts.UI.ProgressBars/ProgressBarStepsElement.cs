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

		public float Width => 0f;

		public void SetCompleted()
		{
		}

		public void SetNotCompleted()
		{
		}
	}
}
