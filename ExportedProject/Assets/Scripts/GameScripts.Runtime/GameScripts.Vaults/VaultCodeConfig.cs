using System;
using System.Collections.Generic;
using System.Text;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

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
		public int DigitsPerFragment { get; private set; } = 2;

		[field: SerializeField]
		public List<FragmentHandOut> HandOuts { get; private set; } = new List<FragmentHandOut>();

		// [recovered]
		public List<CodeFragmentData> DealCode(IReadOnlyList<OwnerId> owners)
		{
			if (HandOuts.Count > owners.Count)
			{
				Debug.LogError($"{name} hands out {HandOuts.Count} secret tickets, but only {owners.Count} owners can wear them.", this);
			}
			int count = Mathf.Min(HandOuts.Count, owners.Count);
			List<OwnerId> shuffledOwners = new List<OwnerId>(owners);
			Shuffle(shuffledOwners);
			List<int> positions = new List<int>(count);
			for (int i = 0; i < count; i++)
			{
				positions.Add(i);
			}
			Shuffle(positions);
			HashSet<string> dealtDigits = new HashSet<string>();
			List<CodeFragmentData> fragments = new List<CodeFragmentData>(count);
			for (int i = 0; i < count; i++)
			{
				FragmentHandOut handOut = HandOuts[i];
				int handOutScan = Random.Range(handOut.DemoFirstScan, Mathf.Max(handOut.DemoFirstScan, handOut.DemoLastScan) + 1);
				OwnerId owner = shuffledOwners[i];
				string digits = DealDigits(dealtDigits);
				fragments.Add(new CodeFragmentData(owner, digits, positions[i], handOutScan));
			}
			return fragments;
		}

		// [recovered]
		public bool IsInDemo(int fragmentIndex)
		{
			if (fragmentIndex >= HandOuts.Count)
			{
				return false;
			}
			return HandOuts[fragmentIndex].IsInDemo;
		}

		// [recovered]
		private string DealDigits(HashSet<string> dealtDigits)
		{
			string digits;
			do
			{
				StringBuilder sb = new StringBuilder(DigitsPerFragment);
				for (int i = 0; i < DigitsPerFragment; i++)
				{
					sb.Append((char)(Random.Range(0, 10) + '0'));
				}
				digits = sb.ToString();
			}
			while (!dealtDigits.Add(digits));
			return digits;
		}

		// [recovered]
		private static void Shuffle<T>(List<T> list)
		{
			for (int i = list.Count - 1; i > 0; i--)
			{
				int j = Random.Range(0, i + 1);
				T tmp = list[i];
				list[i] = list[j];
				list[j] = tmp;
			}
		}
	}
}
