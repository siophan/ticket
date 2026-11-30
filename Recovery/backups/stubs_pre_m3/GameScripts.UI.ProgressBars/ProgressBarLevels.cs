using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars
{
	public class ProgressBarLevels : MonoBehaviour
	{
		[SerializeField]
		private HorizontalLayoutGroup content;

		[SerializeField]
		private RectTransform bg;

		[SerializeField]
		private ProgressBarStepsNumber itemPrefab;

		private readonly List<ProgressBarStepsNumber> items;

		private Vector3 initialScale;

		public void CreateBars(int count, int firstsNumber)
		{
		}

		public void ClearBars()
		{
		}

		public void UpdateBarElements(int lastCompletedElementBarIndex)
		{
		}

		private void UpdateBg()
		{
		}
	}
}
