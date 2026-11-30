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

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void PressNeighbour(int step)
		{
		}

		private void Select(SettingsTab tab)
		{
		}
	}
}
