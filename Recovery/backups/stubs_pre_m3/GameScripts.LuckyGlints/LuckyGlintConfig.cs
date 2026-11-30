using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.LuckyGlints
{
	[CreateAssetMenu(fileName = "LuckyGlintConfig", menuName = "Configs/LuckyGlintConfig")]
	public class LuckyGlintConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public TicketTierId LowestTier { get; private set; }

		[field: SerializeField]
		public int TicketsBetweenGlints { get; private set; }

		[field: SerializeField]
		public float MinDistance { get; private set; }

		[field: SerializeField]
		public float MaxDistance { get; private set; }

		[field: SerializeField]
		public float RelocateDistance { get; private set; }

		[field: SerializeField]
		public LayerMask CoverMask { get; private set; }

		[field: SerializeField]
		public float CoverCheckHeight { get; private set; }
	}
}
