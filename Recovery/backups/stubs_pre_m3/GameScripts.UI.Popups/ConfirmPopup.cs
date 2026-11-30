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

		public void Ask(string title, string message, Action onConfirmed)
		{
		}

		public void Confirm()
		{
		}

		protected override void OnHide()
		{
		}
	}
}
