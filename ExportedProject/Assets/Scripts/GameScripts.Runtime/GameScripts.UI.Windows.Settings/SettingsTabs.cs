using System;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsTabs : MonoBehaviour, IInjectable
	{
		[Serializable]
		private class TabPage
		{
			[field: SerializeField]
			public SettingsTab Tab { get; private set; }

			[field: SerializeField]
			public SettingsPage Page { get; private set; }
		}

		[SerializeField]
		private TabPage[] tabPages;

		private IInputService inputService;

		[Inject]
		// [recovered]
		private void Construct(IInputService inputService)
		{
			this.inputService = inputService;
		}

		// [recovered]
		private void OnEnable()
		{
			foreach (TabPage tabPage in tabPages)
			{
				tabPage.Tab.OnClicked += Select;
			}
		}

		// [recovered]
		private void OnDisable()
		{
			foreach (TabPage tabPage in tabPages)
			{
				tabPage.Tab.OnClicked -= Select;
			}
		}

		// [recovered]
		private void Start()
		{
			Select(tabPages[0].Tab);
		}

		// [recovered] (IInputService slots 30/31 = WasPrevious/NextTabPressedThisFrame)
		private void Update()
		{
			if (inputService.WasPreviousTabPressedThisFrame)
			{
				PressNeighbour(-1);
			}
			else if (inputService.WasNextTabPressedThisFrame)
			{
				PressNeighbour(1);
			}
		}

		// [recovered]
		private void PressNeighbour(int step)
		{
			int selected = 0;
			for (int i = 0; i < tabPages.Length; i++)
			{
				if (tabPages[i].Tab.IsSelected)
				{
					selected = i;
				}
			}
			SettingsTab tab = tabPages[(tabPages.Length + selected + step) % tabPages.Length].Tab;
			tab.Press();
			if (inputService.IsUsingGamepad && (bool)EventSystem.current)
			{
				EventSystem.current.SetSelectedGameObject(tab.Button);
			}
		}

		// [recovered]
		private void Select(SettingsTab tab)
		{
			foreach (TabPage tabPage in tabPages)
			{
				if (tabPage.Tab == tab)
				{
					tabPage.Tab.ShowSelected();
					tabPage.Page.Show();
				}
				else
				{
					tabPage.Tab.HideSelected();
					tabPage.Page.Hide();
				}
			}
		}
	}
}
