using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsPageResetButtonClickHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += ResetPage;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= ResetPage;
		}

		// [recovered]
		private void ResetPage()
		{
			IResettableSetting[] settings = GetComponentInParent<SettingsPage>().GetComponentsInChildren<IResettableSetting>(true);
			foreach (IResettableSetting setting in settings)
			{
				setting.ResetToDefault();
			}
		}
	}
}
