using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.Configs
{
	[CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/GameConfig")]
	public class GameConfig : ScriptableObject, IConfig
	{
		[SerializeField]
		[FormerlySerializedAs("<IsDemo>k__BackingField")]
		private bool isDemoInEditor;

		[field: SerializeField]
		public bool UseMainMenu { get; private set; }

		[field: SerializeField]
		public string SteamStoreUrl { get; private set; }

		[field: SerializeField]
		public string FeedbackUrl { get; private set; }

		// [recovered] constant in the shipped (demo) build; isDemoInEditor is unused there.
		public bool IsDemo => true;
	}
}
