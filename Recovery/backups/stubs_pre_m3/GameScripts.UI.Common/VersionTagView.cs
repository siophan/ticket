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
		private string format;

		[SerializeField]
		private LocalizedString demoFormat;

		private bool isDemo;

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

		private void ShowTag(string tag)
		{
		}
	}
}
