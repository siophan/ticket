using System;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.UI.Buttons;

public class LockedButtonInfoShower : MonoBehaviour
{
	private InfoPopup infoPopup;

	private CubequadButton button;

	private bool IsActive__BackingField = true;

	public bool IsActive
	{
		get
		{
			return IsActive__BackingField;
		}
		private set
		{
			IsActive__BackingField = value;
		}
	}

	public void Deactivate()
	{
		IsActive__BackingField = false;
	}

	public void Activate()
	{
		IsActive__BackingField = true;
	}

	private void Awake()
	{
		Action value = ShowInfoPopup;
		button.OnClickUpInactive -= value;
		Action value2 = ShowInfoPopup;
		button.OnClickUpInactive += value2;
	}

	private void OnDestroy()
	{
		Action value = ShowInfoPopup;
		button.OnClickUpInactive -= value;
	}

	private void ShowInfoPopup()
	{
		if (IsActive__BackingField)
		{
			infoPopup.Show();
		}
	}
}
