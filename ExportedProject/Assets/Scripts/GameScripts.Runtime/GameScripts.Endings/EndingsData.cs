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

		// [recovered]
		public EndingId Draw(List<EndingId> endings)
		{
			List<EndingId> unseen = FindUnseen(endings);
			if (unseen.Count == 0)
			{
				SeenEndings.Clear();
				unseen = FindUnseen(endings);
				if (unseen.Count > 1)
				{
					unseen.Remove(LastSeenEnding);
				}
			}
			if (unseen.Count == 0)
			{
				return EndingId.None;
			}
			return unseen[UnityEngine.Random.Range(0, unseen.Count)];
		}

		// [recovered]
		public void See(EndingId ending)
		{
			if (!SeenEndings.Contains(ending))
			{
				SeenEndings.Add(ending);
			}
			LastSeenEnding = ending;
		}

		// [recovered]
		public void AddMissingLists()
		{
			if (SeenEndings == null)
			{
				SeenEndings = new List<EndingId>();
			}
		}

		// [recovered]
		private List<EndingId> FindUnseen(List<EndingId> endings)
		{
			List<EndingId> unseen = new List<EndingId>();
			for (int i = 0; i < endings.Count; i++)
			{
				if (!SeenEndings.Contains(endings[i]))
				{
					unseen.Add(endings[i]);
				}
			}
			return unseen;
		}

		// [recovered]
		public EndingsData()
		{
			SeenEndings = new List<EndingId>();
		}
	}
}
