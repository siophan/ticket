using GameScripts.BugReports;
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
		private string titleFormat;

		[SerializeField]
		private string repeatsFormat;

		[SerializeField]
		private Color errorColor;

		[SerializeField]
		private Color warningColor;

		[SerializeField]
		private Color messageColor;

		[SerializeField]
		private string nothingPickedText;

		[SerializeField]
		private int maxCharacters;

		private void Awake()
		{
		}

		public void Show(LogEntry entry)
		{
		}

		private void ShowNothingPicked()
		{
		}

		private void ScrollToTop()
		{
		}
	}
}
