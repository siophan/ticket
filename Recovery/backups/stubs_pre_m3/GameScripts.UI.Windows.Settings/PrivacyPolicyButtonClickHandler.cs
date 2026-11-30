using GameScripts.Core.Common;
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
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OpenPolicy()
		{
		}
	}
}
