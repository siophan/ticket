using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.TicketRooms
{
	public class ClearedTicketsView : UIPanel
	{
		[SerializeField]
		private TMP_Text countText;

		[SerializeField]
		private ProgressBar bar;

		[SerializeField]
		private string format = "{0:N0} / {1:N0}"; // [recovered]

		private int shownCleared;

		private int shownTotal;

		// [recovered]
		private void OnDestroy()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowCountInLanguage;
		}

		// [recovered]
		public void Show(int clearedCount, int totalCount)
		{
			shownCleared = clearedCount;
			shownTotal = totalCount;
			ShowCount();
			LocalizationSettings.SelectedLocaleChanged -= ShowCountInLanguage;
			LocalizationSettings.SelectedLocaleChanged += ShowCountInLanguage;
			float normalizedValue = totalCount > 0 ? (float)clearedCount / totalCount : 0f;
			if (!IsVisible)
			{
				bar.UpdateFillNow(normalizedValue);
			}
			else
			{
				bar.UpdateFillAnimated(normalizedValue);
			}
			ShowRoot();
		}

		// [recovered]
		public void HideNow()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowCountInLanguage;
			HideRootNow();
		}

		// [recovered] (Locale vtable +1D0 = Locale.Formatter)
		private void ShowCount()
		{
			countText.text = string.Format(LocalizationSettings.SelectedLocale.Formatter, format, shownCleared, shownTotal);
		}

		// [recovered]
		private void ShowCountInLanguage(Locale language)
		{
			ShowCount();
		}
	}
}
