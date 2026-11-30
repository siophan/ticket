using DG.Tweening;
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

		private readonly List<ProgressBarStepsElement> progressBarElements = new List<ProgressBarStepsElement>(); // [recovered]

		public void CreateBars(int count) // [recovered]
		{
			if (count > 1)
			{
				gameObject.SetActive(true);
				for (int i = 0; i < content.transform.childCount; i++)
				{
					Object.Destroy(content.transform.GetChild(i).gameObject);
				}
				progressBarElements.Clear();
				int n = 0;
				do
				{
					ProgressBarStepsElement element = Object.Instantiate(progressBarElementPrefab, content.transform);
					progressBarElements.Add(element);
					n++;
				}
				while (n < count);
			}
			else
			{
				gameObject.SetActive(false);
			}
		}

		public void RemoveBars() // [recovered]
		{
			for (int i = 0; i < content.transform.childCount; i++)
			{
				Object.Destroy(content.transform.GetChild(i).gameObject);
			}
			progressBarElements.Clear();
		}

		public void UpdateBarElements(int lastCompletedElementBarIndex) // [recovered]
		{
			for (int i = 0; i < progressBarElements.Count; i++)
			{
				if (i > lastCompletedElementBarIndex)
				{
					progressBarElements[i].SetNotCompleted();
				}
				else
				{
					progressBarElements[i].SetCompleted();
				}
			}
			PlayPopup();
		}

		private void PlayPopup() // [recovered] (unresolved Sequence call @180A6A1E0 taken as SetId(this), matches DOTween.Kill(this))
		{
			DOTween.Kill(this);
			DOTween.Sequence().SetId(this)
				.Append(transform.DOScale(1.05f, 0.15f))
				.Append(transform.DOScale(1f, 0.15f));
		}
	}
}
