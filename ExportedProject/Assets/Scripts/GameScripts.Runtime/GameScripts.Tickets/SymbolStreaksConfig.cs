using System;
using GameScripts.Cameras;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	[CreateAssetMenu(fileName = "SymbolStreaksConfig", menuName = "Configs/SymbolStreaksConfig")]
	public class SymbolStreaksConfig : ConfigsContainerDictionary<SymbolStreaksConfig.SymbolStreakConfig, TicketTierId>
	{
		[Serializable]
		public class SymbolStreakConfig
		{
			[field: SerializeField]
			public CameraShakeId Shake { get; private set; }

			[field: SerializeField]
			public CameraShakeId LongShake { get; private set; }

			[field: SerializeField]
			public float GlowPeak { get; private set; } = 0.45f;

			[field: SerializeField]
			public float LongGlowPeak { get; private set; } = 0.6f;

			[field: SerializeField]
			public float ToolSlowdown { get; private set; } = 0.35f;

			[field: SerializeField]
			public float LongToolSlowdown { get; private set; } = 0.45f;

			[field: SerializeField]
			public float GripDuration { get; private set; } = 0.35f;
		}

		[field: SerializeField]
		public int LongStreakLength { get; private set; } = 3;
	}
}
