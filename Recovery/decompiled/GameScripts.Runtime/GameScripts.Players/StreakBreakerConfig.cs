using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Players;

public class StreakBreakerConfig : ScriptableObject, IConfig
{
	public TicketTierId LowestTier
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = TicketTierId.Rare;
}
