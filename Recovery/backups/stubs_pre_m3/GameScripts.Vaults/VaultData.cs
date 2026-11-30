using System;
using System.Collections.Generic;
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

		public bool IsCodeDealt => false;

		public bool IsAnyFragmentFound => false;

		public string Code => null;

		public int GetNumeral(OwnerId owner)
		{
			return 0;
		}

		public void DealCode(List<CodeFragmentData> fragments)
		{
		}

		public void Open(EndingId ending)
		{
		}

		public void FinishEnding()
		{
		}
	}
}
