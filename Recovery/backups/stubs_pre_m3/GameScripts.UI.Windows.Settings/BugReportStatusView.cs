using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings
{
	public class BugReportStatusView : UIPanel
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
		private LocalizedString savedText;

		[SerializeField]
		private LocalizedString saveFailedText;

		[SerializeField]
		private LocalizedString sendingText;

		[SerializeField]
		private LocalizedString sentText;

		[SerializeField]
		private LocalizedString sendFailedText;

		[SerializeField]
		private LocalizedString cannotSendText;

		private bool isShowing;

		private void OnEnable()
		{
		}

		public void ShowSaving()
		{
		}

		public void ShowSaved()
		{
		}

		public void ShowSaveFailed()
		{
		}

		public void ShowSending()
		{
		}

		public void ShowSent()
		{
		}

		public void ShowSendFailed()
		{
		}

		public void ShowCannotSend()
		{
		}

		private void Show(LocalizedString text, Color color)
		{
		}
	}
}
