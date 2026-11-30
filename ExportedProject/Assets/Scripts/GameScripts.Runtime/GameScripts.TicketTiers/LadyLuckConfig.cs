using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers
{
	[CreateAssetMenu(fileName = "LadyLuckConfig", menuName = "Configs/LadyLuckConfig")]
	public class LadyLuckConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public TicketTierId LowestTier { get; private set; } = TicketTierId.Rare;
	}
}
