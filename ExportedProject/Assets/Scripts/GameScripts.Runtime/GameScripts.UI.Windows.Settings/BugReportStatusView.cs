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

		// [recovered] ctor initializers (colours and LocalizedStrings below)
		[SerializeField]
		private Color workingColor = new Color(0.74f, 0.61f, 0.57f, 1f);

		[SerializeField]
		private Color doneColor = new Color(0.91f, 0.77f, 0.55f, 1f);

		[SerializeField]
		private Color failedColor = new Color(0.89f, 0.52f, 0.49f, 1f);

		[SerializeField]
		private LocalizedString savingText = new LocalizedString();

		[SerializeField]
		private LocalizedString savedText = new LocalizedString();

		[SerializeField]
		private LocalizedString saveFailedText = new LocalizedString();

		[SerializeField]
		private LocalizedString sendingText = new LocalizedString();

		[SerializeField]
		private LocalizedString sentText = new LocalizedString();

		[SerializeField]
		private LocalizedString sendFailedText = new LocalizedString();

		[SerializeField]
		private LocalizedString cannotSendText = new LocalizedString();

		private bool isShowing;

		// [recovered]
		private void OnEnable()
		{
			if (IsVisible && !isShowing)
			{
				HideRootNow();
			}
		}

		// [recovered]
		public void ShowSaving()
		{
			Show(savingText, workingColor);
		}

		// [recovered]
		public void ShowSaved()
		{
			Show(savedText, doneColor);
		}

		// [recovered]
		public void ShowSaveFailed()
		{
			Show(saveFailedText, failedColor);
		}

		// [recovered]
		public void ShowSending()
		{
			Show(sendingText, workingColor);
		}

		// [recovered]
		public void ShowSent()
		{
			Show(sentText, doneColor);
		}

		// [recovered]
		public void ShowSendFailed()
		{
			Show(sendFailedText, failedColor);
		}

		// [recovered]
		public void ShowCannotSend()
		{
			Show(cannotSendText, failedColor);
		}

		// [recovered]
		private void Show(LocalizedString text, Color color)
		{
			label.text = text.GetLocalizedString();
			label.color = color;
			isShowing = true;
			ShowRoot();
			isShowing = false;
		}
	}
}
