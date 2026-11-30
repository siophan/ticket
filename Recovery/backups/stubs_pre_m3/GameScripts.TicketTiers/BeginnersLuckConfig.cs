using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers
{
	[CreateAssetMenu(fileName = "BeginnersLuckConfig", menuName = "Configs/BeginnersLuckConfig")]
	public class BeginnersLuckConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public int TicketCount { get; private set; }

		[field: SerializeField]
		public TicketTierId Tier { get; private set; }
	}
}
