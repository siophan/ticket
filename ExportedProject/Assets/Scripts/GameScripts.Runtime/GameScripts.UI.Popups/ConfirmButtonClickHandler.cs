using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Popups
{
	public class ConfirmButtonClickHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		private ConfirmPopup popup;

		private ConfirmPopup Popup // [recovered]
		{
			get
			{
				if ((bool)popup)
				{
					return popup;
				}
				return popup = GetComponentInParent<ConfirmPopup>(true);
			}
		}

		private void OnEnable() // [recovered]
		{
			button.OnClickUp += Confirm;
		}

		private void OnDisable() // [recovered]
		{
			button.OnClickUp -= Confirm;
		}

		private void Confirm() // [recovered] (ConfirmPopup.Confirm inlined by IL2CPP)
		{
			Popup.Confirm();
		}
	}
}
