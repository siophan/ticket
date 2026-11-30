using System;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class VideoSettingsCancelButtonClickHandler : MonoBehaviour
{
	private BaseButton button;

	private VideoSettingsChanges changes;

	private void OnEnable()
	{
		Action value = Cancel;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Cancel;
		button.OnClickUp -= value;
	}

	private void Cancel()
	{
		changes.DiscardChanges();
	}
}
