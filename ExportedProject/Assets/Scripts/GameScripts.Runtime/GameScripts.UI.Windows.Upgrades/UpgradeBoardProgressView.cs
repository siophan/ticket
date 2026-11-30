using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeBoardProgressView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text count;

		[SerializeField]
		private ProgressBar bar;

		[SerializeField]
		private string countFormat;

		private bool isShown;

		public void Show(int bought, int total)
		{
			// [recovered]
			count.text = string.Format(countFormat, bought, total);
			float normalizedValue = total > 0 ? (float)bought / total : 0f;
			if (!isShown)
			{
				bar.UpdateFillNow(normalizedValue);
			}
			else
			{
				bar.UpdateFillAnimated(normalizedValue);
			}
			isShown = true;
		}
	}
}
