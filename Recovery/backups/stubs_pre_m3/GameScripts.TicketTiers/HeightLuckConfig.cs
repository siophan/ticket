using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers
{
	[CreateAssetMenu(fileName = "HeightLuckConfig", menuName = "Configs/HeightLuckConfig")]
	public class HeightLuckConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float StartHeight { get; private set; }

		[field: SerializeField]
		public float TopHeight { get; private set; }

		[field: SerializeField]
		public float LuckAtTop { get; private set; }

		public float GetLuck(float height)
		{
			return 0f;
		}
	}
}
