using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class LockedButtonInfoShower : MonoBehaviour
	{
		[SerializeField]
		private InfoPopup infoPopup;

		[SerializeField]
		private CubequadButton button;

		public bool IsActive { get; private set; } = true; // [recovered] ctor

		public void Deactivate()
		{
			// [recovered]
			IsActive = false;
		}

		public void Activate()
		{
			// [recovered]
			IsActive = true;
		}

		private void Awake()
		{
			// [recovered]
			button.OnClickUpInactive -= ShowInfoPopup;
			button.OnClickUpInactive += ShowInfoPopup;
		}

		private void OnDestroy()
		{
			// [recovered]
			button.OnClickUpInactive -= ShowInfoPopup;
		}

		private void ShowInfoPopup()
		{
			// [recovered]
			if (IsActive)
			{
				infoPopup.Show();
			}
		}
	}
}
