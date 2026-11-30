using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Endings
{
	[Serializable]
	public class EndingsData
	{
		[field: SerializeField]
		public List<EndingId> SeenEndings { get; private set; }

		[field: SerializeField]
		public EndingId LastSeenEnding { get; private set; }

		public EndingId Draw(List<EndingId> endings)
		{
			return EndingId.None;
		}

		public void See(EndingId ending)
		{
		}

		public void AddMissingLists()
		{
		}

		private List<EndingId> FindUnseen(List<EndingId> endings)
		{
			return null;
		}
	}
}
