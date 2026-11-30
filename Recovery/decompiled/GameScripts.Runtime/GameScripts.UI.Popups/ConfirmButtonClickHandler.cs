using System;
using Cpp2ILInjected;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Popups;

public class ConfirmButtonClickHandler : MonoBehaviour
{
	private BaseButton button;

	private ConfirmPopup popup;

	private ConfirmPopup Popup
	{
		get
		{
			if ((bool)popup)
			{
				return popup;
			}
			return popup = GetComponentInParent<ConfirmPopup>(includeInactive: true);
		}
	}

	private void OnEnable()
	{
		Action value = Confirm;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Confirm;
		button.OnClickUp -= value;
	}

	private void Confirm()
	{
		ConfirmPopup confirmPopup = ((!popup) ? (popup = GetComponentInParent<ConfirmPopup>(includeInactive: true)) : popup);
		Action onConfirmed = confirmPopup.onConfirmed;
		confirmPopup.Hide();
		if (confirmPopup.onConfirmed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v83.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
