using GameScripts.UI.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.Stats
{
	public class StatRowView : UIPanel
	{
		[SerializeField]
		private TMP_Text value;

		[SerializeField]
		private TMP_Text detail;

		// [recovered]
		protected TMP_Text Value => value;

		// [recovered:inferred] StatTierRowView reads detail directly in the binary; this accessor stands in for that
		private protected TMP_Text Detail => detail;

		// [recovered]
		public void Show(string valueText)
		{
			value.text = valueText;
			detail.gameObject.SetActive(false);
			ShowRoot();
		}

		// [recovered]
		public void Show(string valueText, string detailText, Color detailColor)
		{
			value.text = valueText;
			detail.text = detailText;
			detail.color = detailColor;
			detail.gameObject.SetActive(true);
			ShowRoot();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}
	}
}
