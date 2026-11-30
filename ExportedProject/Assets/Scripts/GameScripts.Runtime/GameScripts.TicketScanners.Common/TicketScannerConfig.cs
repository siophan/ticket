using System;
using System.Collections.Generic;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.TicketScanners.Common
{
	[CreateAssetMenu(fileName = "TicketScannerConfig", menuName = "Configs/TicketScannerConfig")]
	public class TicketScannerConfig : ScriptableObject, IConfig
	{
		[Serializable]
		public class ScanMultiplier
		{
			[field: SerializeField]
			public int Multiplier { get; private set; } = 1; // [recovered]

			[field: SerializeField]
			public float Weight { get; private set; } = 1f; // [recovered]

			public bool IsJackpot { get; private set; }

			public ScanMultiplier()
			{
			}

			// [recovered]
			public ScanMultiplier(int multiplier, float weight, bool isJackpot)
			{
				Weight = weight;
				Multiplier = multiplier;
				IsJackpot = isJackpot;
			}
		}

		private readonly List<ItemWithProbability<int>> rollCandidates = new List<ItemWithProbability<int>>(); // [recovered]

		[field: SerializeField]
		public int QueueCapacity { get; private set; } = 3; // [recovered]

		[field: SerializeField]
		public float ScanDuration { get; private set; } = 2f; // [recovered]

		[field: SerializeField]
		public ScanMultiplier[] Multipliers { get; private set; } = Array.Empty<ScanMultiplier>(); // [recovered]

		[field: SerializeField]
		public float MultiplierLockDuration { get; private set; } = 0.4f; // [recovered]

		[field: SerializeField]
		public float ReelSpinDuration { get; private set; } = 2f; // [recovered]

		[field: SerializeField]
		public float JackpotWeight { get; private set; } = 1f; // [recovered]

		[field: SerializeField]
		public SoundId JackpotPaidOutSound { get; private set; }

		[field: SerializeField]
		public EffectId JackpotPaidOutEffect { get; private set; }

		// [recovered] Faces = configured multipliers scaled by faceMultiplier; when a jackpot is unlocked it is
		// appended as the last face and its weight is taken from the smallest face (FindSmallestFaceIndex inlined).
		public ScanMultiplier[] BuildFaces(int jackpotMultiplier, int faceMultiplier)
		{
			bool hasJackpot = jackpotMultiplier > 0;
			int smallestIndex = FindSmallestFaceIndex();
			ScanMultiplier[] result = new ScanMultiplier[Multipliers.Length + (hasJackpot ? 1 : 0)];
			for (int i = 0; i < Multipliers.Length; i++)
			{
				ScanMultiplier source = Multipliers[i];
				float weight = source.Weight;
				if (hasJackpot && i == smallestIndex)
				{
					weight = Mathf.Max(0f, source.Weight - JackpotWeight);
				}
				result[i] = new ScanMultiplier(source.Multiplier * faceMultiplier, weight, isJackpot: false);
			}
			if (hasJackpot)
			{
				result[result.Length - 1] = new ScanMultiplier(jackpotMultiplier * faceMultiplier, JackpotWeight, isJackpot: true);
			}
			return result;
		}

		// [recovered]
		public int RollFaceIndex(IReadOnlyList<ScanMultiplier> faces)
		{
			rollCandidates.Clear();
			for (int i = 0; i < faces.Count; i++)
			{
				rollCandidates.Add(new ItemWithProbability<int>(i, faces[i].Weight));
			}
			return rollCandidates.ReturnRandom().Item;
		}

		// [recovered]
		private int FindSmallestFaceIndex()
		{
			int smallest = 0;
			for (int i = 1; i < Multipliers.Length; i++)
			{
				if (Multipliers[i].Multiplier < Multipliers[smallest].Multiplier)
				{
					smallest = i;
				}
			}
			return smallest;
		}
	}
}
