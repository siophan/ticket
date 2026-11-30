using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class VideoSettingsApplyButtonClickHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private VideoSettingsChanges changes;

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += Apply;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= Apply;
		}

		// [recovered] (VideoSettingsChanges.ApplyChanges was inlined here)
		private void Apply()
		{
			changes.ApplyChanges();
		}
	}
}
