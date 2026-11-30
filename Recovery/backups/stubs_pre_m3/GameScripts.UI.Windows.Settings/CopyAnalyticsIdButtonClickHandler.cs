using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class CopyAnalyticsIdButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		private IAnalyticsService analyticsService;

		[Inject]
		private void Construct(IAnalyticsService analyticsService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void CopyId()
		{
		}
	}
}
