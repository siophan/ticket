using System;
using System.Collections.Generic;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.Vaults
{
	[CreateAssetMenu(fileName = "VaultCodeConfig", menuName = "Configs/VaultCodeConfig")]
	public class VaultCodeConfig : ScriptableObject, IConfig
	{
		[Serializable]
		public class FragmentHandOut
		{
			[field: SerializeField]
			public float ShareOfRoom { get; private set; }

			[field: SerializeField]
			public bool IsLastTicket { get; private set; }

			[field: SerializeField]
			public bool IsInDemo { get; private set; }

			[field: SerializeField]
			[field: FormerlySerializedAs("<FirstScan>k__BackingField")]
			public int DemoFirstScan { get; private set; }

			[field: SerializeField]
			[field: FormerlySerializedAs("<LastScan>k__BackingField")]
			public int DemoLastScan { get; private set; }
		}

		[field: SerializeField]
		public int DigitsPerFragment { get; private set; }

		[field: SerializeField]
		public List<FragmentHandOut> HandOuts { get; private set; }

		public List<CodeFragmentData> DealCode(IReadOnlyList<OwnerId> owners)
		{
			return null;
		}

		public bool IsInDemo(int fragmentIndex)
		{
			return false;
		}

		private string DealDigits(HashSet<string> dealtDigits)
		{
			return null;
		}

		private static void Shuffle<T>(List<T> list)
		{
		}
	}
}
