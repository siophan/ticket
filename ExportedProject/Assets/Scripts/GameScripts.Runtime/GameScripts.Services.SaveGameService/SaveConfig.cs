using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.SaveGameService
{
	[CreateAssetMenu(fileName = "SaveConfig", menuName = "Configs/SaveConfig")]
	public class SaveConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float AutosaveInterval { get; private set; } = 120f;
	}
}
