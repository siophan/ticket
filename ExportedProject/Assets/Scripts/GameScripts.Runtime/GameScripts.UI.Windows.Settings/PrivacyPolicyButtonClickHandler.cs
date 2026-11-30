using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class PrivacyPolicyButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		private string policyUrl;

		[Inject]
		// [recovered] (config +0x38 = PrivacyPolicyUrl)
		private void Construct(IConfigsProvider configsProvider)
		{
			policyUrl = configsProvider.GetConfig<CubequadAnalyticsConfig>().PrivacyPolicyUrl;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += OpenPolicy;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= OpenPolicy;
		}

		// [recovered]
		private void OpenPolicy()
		{
			if (!string.IsNullOrWhiteSpace(policyUrl))
			{
				Application.OpenURL(policyUrl);
			}
		}
	}
}
