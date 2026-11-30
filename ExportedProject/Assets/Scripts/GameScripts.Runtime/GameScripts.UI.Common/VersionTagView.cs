using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Common
{
	public class VersionTagView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private string format = "v{0}";

		[SerializeField]
		private LocalizedString demoFormat = new LocalizedString();

		private bool isDemo;

		[Inject]
		private void Construct(IConfigsProvider configsProvider) // [recovered]
		{
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
		}

		private void OnEnable() // [recovered]
		{
			if (isDemo)
			{
				demoFormat.Arguments = new object[] { Application.version };
				demoFormat.StringChanged += ShowTag;
			}
			else
			{
				label.text = string.Format(format, Application.version);
			}
		}

		private void OnDisable() // [recovered]
		{
			demoFormat.StringChanged -= ShowTag;
		}

		private void ShowTag(string tag) // [recovered]
		{
			label.text = tag;
		}
	}
}
