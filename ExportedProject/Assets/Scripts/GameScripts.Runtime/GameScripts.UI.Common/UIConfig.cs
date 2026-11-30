using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.UI.Common
{
	[CreateAssetMenu(fileName = "UIConfig", menuName = "Configs/UI/UIConfig")]
	public class UIConfig : ConfigsContainerDictionary<UIElementConfig, UIElementId>
	{
		[field: SerializeField]
		public UIElementConfig UIRootConfig { get; private set; }
	}
}
