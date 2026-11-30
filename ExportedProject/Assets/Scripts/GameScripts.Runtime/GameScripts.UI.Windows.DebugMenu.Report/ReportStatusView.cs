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
		private Color workingColor = new Color(0.55f, 0.58f, 0.65f, 1f);

		[SerializeField]
		private Color doneColor = new Color(0.45f, 0.82f, 0.52f, 1f);

		[SerializeField]
		private Color failedColor = new Color(0.91f, 0.33f, 0.31f, 1f);

		[SerializeField]
		private LocalizedString savingText = new LocalizedString();

		[SerializeField]
		private LocalizedString savedFormat = new LocalizedString();

		[SerializeField]
		private LocalizedString sendingText = new LocalizedString();

		[SerializeField]
		private LocalizedString sentText = new LocalizedString();

		[SerializeField]
		private string copiedText = "The summary is on the clipboard.";

		[SerializeField]
		private LocalizedString saveFailedFormat = new LocalizedString();

		[SerializeField]
		private LocalizedString sendFailedFormat = new LocalizedString();

		[SerializeField]
		private LocalizedString cannotSendText = new LocalizedString();

		// [recovered] Show(text, color) inlined in every ShowX
		public void ShowSaving()
		{
			Show(savingText.GetLocalizedString(), workingColor);
		}

		// [recovered]
		public void ShowSaved(string fileName)
		{
			Show(savedFormat.GetLocalizedString(fileName), doneColor);
		}

		// [recovered]
		public void ShowSaveFailed(string reason)
		{
			Show(saveFailedFormat.GetLocalizedString(reason), failedColor);
		}

		// [recovered]
		public void ShowSending()
		{
			Show(sendingText.GetLocalizedString(), workingColor);
		}

		// [recovered]
		public void ShowSent()
		{
			Show(sentText.GetLocalizedString(), doneColor);
		}

		// [recovered]
		public void ShowSendFailed(string reason)
		{
			Show(sendFailedFormat.GetLocalizedString(reason), failedColor);
		}

		// [recovered]
		public void ShowCannotSend()
		{
			Show(cannotSendText.GetLocalizedString(), failedColor);
		}

		// [recovered]
		public void ShowCopied()
		{
			Show(copiedText, doneColor);
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}

		// [recovered]
		private void Show(string text, Color color)
		{
			label.text = text;
			label.color = color;
			ShowRoot();
		}
	}
}
