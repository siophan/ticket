using System;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Popups
{
	public class ConfirmPopup : UIPopup
	{
		[SerializeField]
		private TMP_Text title;

		[SerializeField]
		private TMP_Text message;

		private Action onConfirmed;

		public void Ask(string title, string message, Action onConfirmed) // [recovered] (TMP_Text vtable +0x530 = set_text)
		{
			this.title.text = title;
			this.message.text = message;
			this.onConfirmed = onConfirmed;
			Show();
		}

		public void Confirm() // [recovered]
		{
			Action action = onConfirmed;
			Hide();
			action?.Invoke();
		}

		protected override void OnHide() // [recovered]
		{
			onConfirmed = null;
		}
	}
}
