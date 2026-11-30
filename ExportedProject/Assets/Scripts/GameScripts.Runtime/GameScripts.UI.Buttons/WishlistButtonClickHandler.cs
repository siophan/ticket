using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SteamService;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class WishlistButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private WishlistSource source;

		private ISteamService steamService;

		private IAnalyticsService analyticsService;

		private string storeUrl;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, ISteamService steamService, IAnalyticsService analyticsService)
		{
			// [recovered]
			this.steamService = steamService;
			this.analyticsService = analyticsService;
			storeUrl = configsProvider.GetConfig<GameConfig>().SteamStoreUrl;
			enabled = true;
			gameObject.SetActive(!string.IsNullOrWhiteSpace(storeUrl));
		}

		private void OnEnable()
		{
			// [recovered]
			button.OnClickUp += OpenStorePage;
		}

		private void OnDisable()
		{
			// [recovered]
			button.OnClickUp -= OpenStorePage;
		}

		private void OpenStorePage()
		{
			// [recovered] (ISteamService slot 10 = TryOpenStoreOverlay, IAnalyticsManager slot 18 = SendWishlistOpened)
			if (!steamService.TryOpenStoreOverlay())
			{
				Application.OpenURL(storeUrl);
			}
			analyticsService.SendWishlistOpened(source);
		}
	}
}
