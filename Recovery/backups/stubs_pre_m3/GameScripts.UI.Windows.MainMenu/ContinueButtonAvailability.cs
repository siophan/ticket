using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu
{
	public class ContinueButtonAvailability : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private bool isDemo;

		private int demoClearedTicketCount;

		private bool IsDemoOver => false;

		private bool IsGameOver => false;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		public void Refresh()
		{
		}
	}
}
