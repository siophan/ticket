using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class DemoBuildOnly : MonoBehaviour, IInjectable
	{
		[Inject]
		private void Construct(IConfigsProvider configsProvider) // [recovered]
		{
			gameObject.SetActive(configsProvider.GetConfig<GameConfig>().IsDemo);
		}
	}
}
