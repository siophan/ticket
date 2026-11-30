using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class VideoSettingsCancelButtonClickHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private VideoSettingsChanges changes;

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += Cancel;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= Cancel;
		}

		// [recovered]
		private void Cancel()
		{
			changes.DiscardChanges();
		}
	}
}
