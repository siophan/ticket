using System.Globalization;
using GameScripts.BugReports;
using GameScripts.UI.Windows.DebugMenu.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class LogDetailsView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text title;

		[SerializeField]
		private TMP_Text body;

		[SerializeField]
		private ScrollRect scrollRect;

		[SerializeField]
		private string titleFormat = "{0}   {1}";

		[SerializeField]
		private string repeatsFormat = "   \u00d7{0}";

		[SerializeField]
		private Color errorColor = new Color(0.91f, 0.33f, 0.31f, 1f);

		[SerializeField]
		private Color warningColor = new Color(0.94f, 0.71f, 0.16f, 1f);

		[SerializeField]
		private Color messageColor = new Color(0.54f, 0.58f, 0.64f, 1f);

		[SerializeField]
		private string nothingPickedText = "Pick a line of the log to read it in full, with its stack trace.";

		[SerializeField]
		private int maxCharacters = 8000;

		// [recovered] ShowNothingPicked inlined
		private void Awake()
		{
			ShowNothingPicked();
		}

		// [recovered]
		public void Show(LogEntry entry)
		{
			title.text = string.Format(titleFormat, entry.Type, entry.Time.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture));
			if (entry.RepeatCount > 1)
			{
				title.text = title.text + string.Format(repeatsFormat, entry.RepeatCount);
			}
			title.color = (entry.IsError ? errorColor : (entry.IsWarning ? warningColor : messageColor));
			string text = ((entry.StackTrace.Length > 0) ? (entry.Message.TrimEnd() + "\n\n" + entry.StackTrace.TrimEnd()) : entry.Message.TrimEnd());
			if (text.Length > maxCharacters)
			{
				text = text.Substring(0, maxCharacters) + "\u2026";
			}
			body.text = FontSafeText.Make(text, body.font);
			ScrollToTop();
		}

		// [recovered]
		private void ShowNothingPicked()
		{
			title.text = string.Empty;
			body.text = nothingPickedText;
			ScrollToTop();
		}

		// [recovered] vtable +0x3E0 = ScrollRect.StopMovement
		private void ScrollToTop()
		{
			scrollRect.StopMovement();
			scrollRect.content.anchoredPosition = Vector2.zero;
		}
	}
}
