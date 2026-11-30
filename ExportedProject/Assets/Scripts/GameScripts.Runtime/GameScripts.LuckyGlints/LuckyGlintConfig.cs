using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.LuckyGlints
{
	[CreateAssetMenu(fileName = "LuckyGlintConfig", menuName = "Configs/LuckyGlintConfig")]
	public class LuckyGlintConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public TicketTierId LowestTier { get; private set; } = TicketTierId.Rare; // [recovered] initializer from .ctor

		[field: SerializeField]
		public int TicketsBetweenGlints { get; private set; } = 12; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float MinDistance { get; private set; } = 1.5f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float MaxDistance { get; private set; } = 6f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float RelocateDistance { get; private set; } = 10f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public LayerMask CoverMask { get; private set; } = 1; // [recovered] initializer from .ctor (LayerMask from int 1)

		[field: SerializeField]
		public float CoverCheckHeight { get; private set; } = 1f; // [recovered] initializer from .ctor
	}
}
