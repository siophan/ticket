using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class ReportStatusView : UIPanel
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private Color workingColor;

		[SerializeField]
		private Color doneColor;

		[SerializeField]
		private Color failedColor;

		[SerializeField]
		private LocalizedString savingText;

		[SerializeField]
		private LocalizedString savedFormat;

		[SerializeField]
		private LocalizedString sendingText;

		[SerializeField]
		private LocalizedString sentText;

		[SerializeField]
		private string copiedText;

		[SerializeField]
		private LocalizedString saveFailedFormat;

		[SerializeField]
		private LocalizedString sendFailedFormat;

		[SerializeField]
		private LocalizedString cannotSendText;

		public void ShowSaving()
		{
		}

		public void ShowSaved(string fileName)
		{
		}

		public void ShowSaveFailed(string reason)
		{
		}

		public void ShowSending()
		{
		}

		public void ShowSent()
		{
		}

		public void ShowSendFailed(string reason)
		{
		}

		public void ShowCannotSend()
		{
		}

		public void ShowCopied()
		{
		}

		public void Hide()
		{
		}

		private void Show(string text, Color color)
		{
		}
	}
}
