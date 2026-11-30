using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers;

public class BeginnersLuckConfig : ScriptableObject, IConfig
{
	public int TicketCount
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 2;

	public TicketTierId Tier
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
