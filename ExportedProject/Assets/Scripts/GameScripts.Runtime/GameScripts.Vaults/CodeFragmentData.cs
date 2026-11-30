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

		// [recovered]
		public CodeFragmentData(OwnerId owner, string digits, int codePosition, int handOutScan)
		{
			Owner = owner;
			Digits = digits;
			CodePosition = codePosition;
			HandOutScan = handOutScan;
		}

		// [recovered]
		public void HandOut()
		{
			IsHandedOut = true;
		}

		// [recovered]
		public void Find()
		{
			IsFound = true;
		}
	}
}
