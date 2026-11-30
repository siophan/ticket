using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SteamService;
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

		private UpgradeNodeView Node => null;

		[Inject]
		private void Construct(ISteamService steamService, IAnalyticsService analyticsService, IAudioService audioService, IConfigsProvider configsProvider)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
		}

		private void TryOpenStorePage()
		{
		}
	}
}
