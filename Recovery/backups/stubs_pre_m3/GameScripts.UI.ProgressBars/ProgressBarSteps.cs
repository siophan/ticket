using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars
{
	public class ProgressBarSteps : MonoBehaviour
	{
		[SerializeField]
		private HorizontalLayoutGroup content;

		[SerializeField]
		private ProgressBarStepsElement progressBarElementPrefab;

		private readonly List<ProgressBarStepsElement> progressBarElements;

		public void CreateBars(int count)
		{
		}

		public void RemoveBars()
		{
		}

		public void UpdateBarElements(int lastCompletedElementBarIndex)
		{
		}

		private void PlayPopup()
		{
		}
	}
}
