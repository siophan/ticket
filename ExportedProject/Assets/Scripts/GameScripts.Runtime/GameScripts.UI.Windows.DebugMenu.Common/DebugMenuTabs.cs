using System;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DebugMenuTabs : MonoBehaviour, IInjectable
	{
		[Serializable]
		private class TabPage
		{
			[field: SerializeField]
			public SettingsTab Tab { get; private set; }

			[field: SerializeField]
			public DebugMenuPage Page { get; private set; }
		}

		[SerializeField]
		private TabPage[] tabPages;

		private IInputService inputService;

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService)
		{
			this.inputService = inputService;
		}

		// [recovered]
		private void OnEnable()
		{
			for (int i = 0; i < tabPages.Length; i++)
			{
				tabPages[i].Tab.OnClicked += Select;
			}
		}

		// [recovered]
		private void OnDisable()
		{
			for (int i = 0; i < tabPages.Length; i++)
			{
				tabPages[i].Tab.OnClicked -= Select;
			}
		}

		// [recovered]
		private void Start()
		{
			Select(tabPages[0].Tab);
		}

		// [recovered] interface slots 30/31 = WasPreviousTabPressedThisFrame / WasNextTabPressedThisFrame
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

		// [recovered] Press() on the first active tab found walking from the selected one
		private void PressNeighbour(int step)
		{
			int current = 0;
			for (int i = 0; i < tabPages.Length; i++)
			{
				if (tabPages[i].Tab.IsSelected)
				{
					current = i;
				}
			}
			for (int i = 1; i < tabPages.Length; i++)
			{
				int index = (tabPages.Length + step * i + current) % tabPages.Length;
				SettingsTab tab = tabPages[index].Tab;
				if (tab.gameObject.activeSelf)
				{
					tab.Press();
					break;
				}
			}
		}

		// [recovered] SettingsTab.ShowSelected/HideSelected and DebugMenuPage.Show/Hide were inlined
		private void Select(SettingsTab tab)
		{
			for (int i = 0; i < tabPages.Length; i++)
			{
				if (tabPages[i].Tab == tab)
				{
					tabPages[i].Tab.ShowSelected();
					tabPages[i].Page.Show();
				}
				else
				{
					tabPages[i].Tab.HideSelected();
					tabPages[i].Page.Hide();
				}
			}
		}
	}
}
