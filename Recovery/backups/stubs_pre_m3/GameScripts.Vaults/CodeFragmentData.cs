using System;
using GameScripts.Owners;
using UnityEngine;

namespace GameScripts.Vaults
{
	[Serializable]
	public class CodeFragmentData
	{
		[field: SerializeField]
		public OwnerId Owner { get; private set; }

		[field: SerializeField]
		public string Digits { get; private set; }

		[field: SerializeField]
		public int CodePosition { get; private set; }

		[field: SerializeField]
		public int HandOutScan { get; private set; }

		[field: SerializeField]
		public bool IsHandedOut { get; private set; }

		[field: SerializeField]
		public bool IsFound { get; private set; }

		public CodeFragmentData(OwnerId owner, string digits, int codePosition, int handOutScan)
		{
		}

		public void HandOut()
		{
		}

		public void Find()
		{
		}
	}
}
