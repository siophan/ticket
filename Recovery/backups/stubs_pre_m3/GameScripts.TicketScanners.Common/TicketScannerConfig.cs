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
			public int Multiplier { get; private set; }

			[field: SerializeField]
			public float Weight { get; private set; }

			public bool IsJackpot { get; private set; }

			public ScanMultiplier()
			{
			}

			public ScanMultiplier(int multiplier, float weight, bool isJackpot)
			{
			}
		}

		private readonly List<ItemWithProbability<int>> rollCandidates;

		[field: SerializeField]
		public int QueueCapacity { get; private set; }

		[field: SerializeField]
		public float ScanDuration { get; private set; }

		[field: SerializeField]
		public ScanMultiplier[] Multipliers { get; private set; }

		[field: SerializeField]
		public float MultiplierLockDuration { get; private set; }

		[field: SerializeField]
		public float ReelSpinDuration { get; private set; }

		[field: SerializeField]
		public float JackpotWeight { get; private set; }

		[field: SerializeField]
		public SoundId JackpotPaidOutSound { get; private set; }

		[field: SerializeField]
		public EffectId JackpotPaidOutEffect { get; private set; }

		public ScanMultiplier[] BuildFaces(int jackpotMultiplier, int faceMultiplier)
		{
			return null;
		}

		public int RollFaceIndex(IReadOnlyList<ScanMultiplier> faces)
		{
			return 0;
		}

		private int FindSmallestFaceIndex()
		{
			return 0;
		}
	}
}
