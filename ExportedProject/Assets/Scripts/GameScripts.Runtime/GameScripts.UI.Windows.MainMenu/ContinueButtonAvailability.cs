using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Endings;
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

		private bool IsDemoOver => isDemo && playerProgressService.PlayerProgress.TicketRooms.PaidTicketCount >= demoClearedTicketCount; // [recovered]

		private bool IsGameOver => playerProgressService.PlayerProgress.Vault.IsEndingPlayed || IsDemoOver; // [recovered]

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider) // [recovered]
		{
			this.playerProgressService = playerProgressService;
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
			demoClearedTicketCount = configsProvider.GetConfig<EndingConfig>().DemoClearedTicketCount;
		}

		public void Refresh() // [recovered]
		{
			gameObject.SetActive(playerProgressService.HasGameInProgress && !IsGameOver);
		}
	}
}
