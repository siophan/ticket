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

		private readonly List<ProgressBarStepsNumber> items = new List<ProgressBarStepsNumber>(); // [recovered]

		private Vector3 initialScale;

		public void CreateBars(int count, int firstsNumber) // [recovered]
		{
			ClearBars();
			for (int i = 0; i < count; i++)
			{
				ProgressBarStepsNumber item = Object.Instantiate(itemPrefab, content.transform);
				item.SetNumber(i + firstsNumber); // SetNumber inlined in original
				items.Add(item);
			}
			UpdateBg();
		}

		public void ClearBars() // [recovered]
		{
			for (int i = 0; i < content.transform.childCount; i++)
			{
				Object.Destroy(content.transform.GetChild(i).gameObject);
			}
			items.Clear();
		}

		public void UpdateBarElements(int lastCompletedElementBarIndex) // [recovered]
		{
			for (int i = 0; i < items.Count; i++)
			{
				if (i > lastCompletedElementBarIndex)
				{
					items[i].SetNotCompleted();
				}
				else
				{
					items[i].SetCompleted();
				}
			}
			items[lastCompletedElementBarIndex + 1].Highlight();
		}

		private void UpdateBg() // [recovered]
		{
			Vector2 sizeDelta = bg.sizeDelta;
			float width = (float)items.Count * content.spacing + 2f + (float)items.Count * itemPrefab.Width - itemPrefab.Width;
			bg.sizeDelta = new Vector2(width, sizeDelta.y);
		}
	}
}
