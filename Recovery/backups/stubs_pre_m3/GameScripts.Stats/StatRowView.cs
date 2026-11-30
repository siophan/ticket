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

		protected TMP_Text Value => null;

		public void Show(string valueText)
		{
		}

		public void Show(string valueText, string detailText, Color detailColor)
		{
		}

		public void Hide()
		{
		}
	}
}
