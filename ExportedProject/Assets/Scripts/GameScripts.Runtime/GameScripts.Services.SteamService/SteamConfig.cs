using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.SteamService
{
	[CreateAssetMenu(fileName = "SteamConfig", menuName = "Configs/SteamConfig")]
	public class SteamConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public uint AppId { get; private set; }

		[field: SerializeField]
		public uint DemoAppId { get; private set; }
	}
}
