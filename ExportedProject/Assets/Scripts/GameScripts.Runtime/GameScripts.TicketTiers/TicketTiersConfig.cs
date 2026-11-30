using System;
using System.Collections.Generic;
using GameScripts.Currency.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace GameScripts.TicketTiers
{
	[CreateAssetMenu(fileName = "TicketTiersConfig", menuName = "Configs/TicketTiersConfig")]
	public class TicketTiersConfig : ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>
	{
		[Serializable]
		public class TicketTierConfig
		{
			[field: SerializeField]
			public LocalizedString DisplayName { get; private set; } = new LocalizedString();

			[field: SerializeField]
			public AssetReferenceGameObject StampLetteringPrefab { get; private set; } = new AssetReferenceGameObject("");

			[field: SerializeField]
			public Color Color { get; private set; } = Color.white; // [recovered:inferred] static Color read at 182F47C60, assumed white

			[field: SerializeField]
			public Texture2D Symbol { get; private set; }

			[field: SerializeField]
			public float Weight { get; private set; } = 1f;

			[field: SerializeField]
			public float WeightPerLuck { get; private set; }

			[field: SerializeField]
			public Price Payout { get; private set; } = new Price();

			[field: SerializeField]
			public SoundId RevealSound { get; private set; }

			[field: SerializeField]
			public int RevealSparkles { get; private set; }

			[field: SerializeField]
			public EffectId RevealEffect { get; private set; }

			[field: SerializeField]
			public EffectId ScanStartedEffect { get; private set; }

			[field: SerializeField]
			public SoundId PaidOutSound { get; private set; }

			[field: SerializeField]
			public EffectId PaidOutEffect { get; private set; }
		}

		private readonly List<ItemWithProbability<TicketTierId>> rollCandidates = new List<ItemWithProbability<TicketTierId>>();

		[field: SerializeField]
		public float NearMissChance { get; private set; } = 0.3f;

		// [recovered]
		public TicketTierId RollTier(float luck, TicketTierId lowestTier)
		{
			rollCandidates.Clear();
			foreach (KeyValuePair<TicketTierId, TicketTierConfig> pair in Configs)
			{
				if (pair.Key >= lowestTier)
				{
					rollCandidates.Add(new ItemWithProbability<TicketTierId>(pair.Key, GetWeight(pair.Value, luck)));
				}
			}
			return rollCandidates.ReturnRandom().Item;
		}

		// [recovered]
		public float GetChance(TicketTierId tierId, float luck, TicketTierId lowestTier)
		{
			if (tierId < lowestTier)
			{
				return 0f;
			}
			float totalWeight = 0f;
			foreach (KeyValuePair<TicketTierId, TicketTierConfig> pair in Configs)
			{
				if (pair.Key >= lowestTier)
				{
					totalWeight += GetWeight(pair.Value, luck);
				}
			}
			return GetWeight(GetConfig(tierId), luck) / totalWeight;
		}

		// [recovered]
		private static float GetWeight(TicketTierConfig tier, float luck)
		{
			float weight = luck * tier.WeightPerLuck + tier.Weight;
			return (0f < weight) ? weight : 0f;
		}
	}
}
