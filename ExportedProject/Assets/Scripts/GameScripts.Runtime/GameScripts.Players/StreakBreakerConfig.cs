using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Players
{
	[CreateAssetMenu(fileName = "StreakBreakerConfig", menuName = "Configs/StreakBreakerConfig")]
	public class StreakBreakerConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public TicketTierId LowestTier { get; private set; } = TicketTierId.Rare; // [recovered]
	}
}
