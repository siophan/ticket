using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings
{
	public class AnalyticsIdLabel : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private LocalizedString format;

		private IAnalyticsService analyticsService;

		[Inject]
		private void Construct(IAnalyticsService analyticsService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowLabel(string text)
		{
		}

		private static string Grouped(string id)
		{
			return null;
		}
	}
}
