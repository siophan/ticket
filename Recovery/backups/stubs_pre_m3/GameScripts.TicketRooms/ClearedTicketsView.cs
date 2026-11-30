using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.TicketRooms
{
	public class ClearedTicketsView : UIPanel
	{
		[SerializeField]
		private TMP_Text countText;

		[SerializeField]
		private ProgressBar bar;

		[SerializeField]
		private string format;

		private int shownCleared;

		private int shownTotal;

		private void OnDestroy()
		{
		}

		public void Show(int clearedCount, int totalCount)
		{
		}

		public void HideNow()
		{
		}

		private void ShowCount()
		{
		}

		private void ShowCountInLanguage(Locale language)
		{
		}
	}
}
