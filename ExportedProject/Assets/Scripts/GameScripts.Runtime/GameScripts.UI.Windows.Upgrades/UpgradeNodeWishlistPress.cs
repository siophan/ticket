using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SteamService;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.Upgrades
{
	[RequireComponent(typeof(UpgradeNodeView))]
	public class UpgradeNodeWishlistPress : MonoBehaviour, IInjectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
	{
		private ISteamService steamService;

		private IAnalyticsService analyticsService;

		private IAudioService audioService;

		private string storeUrl;

		private UpgradeNodeView node;

		// [recovered]
		private UpgradeNodeView Node => node ? node : (node = GetComponent<UpgradeNodeView>());

		[Inject]
		private void Construct(ISteamService steamService, IAnalyticsService analyticsService, IAudioService audioService, IConfigsProvider configsProvider)
		{
			// [recovered]
			this.steamService = steamService;
			this.analyticsService = analyticsService;
			this.audioService = audioService;
			storeUrl = configsProvider.GetConfig<GameConfig>().SteamStoreUrl;
			enabled = true;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			// [recovered]
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				TryOpenStorePage();
			}
		}

		public void OnSubmit(BaseEventData eventData)
		{
			// [recovered]
			TryOpenStorePage();
		}

		private void TryOpenStorePage()
		{
			// [recovered]
			if (Node.State != UpgradeRankState.FullGame || string.IsNullOrWhiteSpace(storeUrl))
			{
				return;
			}
			if (!steamService.TryOpenStoreOverlay())
			{
				Application.OpenURL(storeUrl);
			}
			audioService.PlayAtListener(SoundId.ButtonClick, 1f);
			analyticsService.SendWishlistOpened(WishlistSource.UpgradeBoard);
		}
	}
}
