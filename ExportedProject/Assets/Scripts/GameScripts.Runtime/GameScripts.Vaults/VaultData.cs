using System;
using System.Collections.Generic;
using System.Text;
using GameScripts.Endings;
using GameScripts.Owners;
using UnityEngine;

namespace GameScripts.Vaults
{
	[Serializable]
	public class VaultData
	{
		[field: SerializeField]
		public List<CodeFragmentData> Fragments { get; private set; }

		[field: SerializeField]
		public bool IsOpen { get; private set; }

		[field: SerializeField]
		public EndingId Ending { get; private set; }

		[field: SerializeField]
		public bool IsEndingPlayed { get; private set; }

		// [recovered]
		public bool IsCodeDealt => Fragments.Count > 0;

		// [recovered]
		public bool IsAnyFragmentFound
		{
			get
			{
				for (int i = 0; i < Fragments.Count; i++)
				{
					if (Fragments[i].IsFound)
					{
						return true;
					}
				}
				return false;
			}
		}

		// [recovered] digits concatenated in CodePosition order
		public string Code
		{
			get
			{
				StringBuilder sb = new StringBuilder();
				for (int position = 0; position < Fragments.Count; position++)
				{
					for (int i = 0; i < Fragments.Count; i++)
					{
						if (Fragments[i].CodePosition == position)
						{
							sb.Append(Fragments[i].Digits);
						}
					}
				}
				return sb.ToString();
			}
		}

		// [recovered]
		public int GetNumeral(OwnerId owner)
		{
			for (int i = 0; i < Fragments.Count; i++)
			{
				if (Fragments[i].Owner == owner)
				{
					return Fragments[i].CodePosition + 1;
				}
			}
			return 0;
		}

		// [recovered]
		public void DealCode(List<CodeFragmentData> fragments)
		{
			Fragments.Clear();
			Fragments.AddRange(fragments);
			IsOpen = false;
			Ending = EndingId.None;
			IsEndingPlayed = false;
		}

		// [recovered]
		public void Open(EndingId ending)
		{
			IsOpen = true;
			Ending = ending;
			IsEndingPlayed = false;
		}

		// [recovered]
		public void FinishEnding()
		{
			IsEndingPlayed = true;
		}

		// [recovered]
		public VaultData()
		{
			Fragments = new List<CodeFragmentData>();
		}
	}
}
