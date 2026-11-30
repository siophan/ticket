using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers;

public class LadyLuckConfig : ScriptableObject, IConfig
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
