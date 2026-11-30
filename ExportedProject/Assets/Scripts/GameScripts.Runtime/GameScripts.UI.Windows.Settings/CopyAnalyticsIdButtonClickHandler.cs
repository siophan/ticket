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
		// [recovered]
		private void Construct(IAnalyticsService analyticsService)
		{
			this.analyticsService = analyticsService;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += CopyId;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= CopyId;
		}

		// [recovered] (IAnalyticsService slot 0 = PlayerId)
		private void CopyId()
		{
			GUIUtility.systemCopyBuffer = analyticsService.PlayerId;
		}
	}
}
