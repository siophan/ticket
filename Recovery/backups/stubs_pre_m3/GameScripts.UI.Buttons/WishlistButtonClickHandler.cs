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
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OpenStorePage()
		{
		}
	}
}
