using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.StoryNotes
{
	[Serializable]
	public class StoryNotesData
	{
		[field: SerializeField]
		public int HandedOutCount { get; private set; }

		[field: SerializeField]
		public int ReadCount { get; private set; }

		[field: SerializeField]
		public List<int> FoundExtraNotes { get; private set; }

		[field: SerializeField]
		public List<int> ReadExtraNotes { get; private set; }

		public bool HasUnreadNote => false;

		public int UnreadExtraNote => 0;

		public void HandOutNext()
		{
		}

		public void HandOutThrough(int index)
		{
		}

		public void ReadNext()
		{
		}

		public bool IsExtraNoteFound(int index)
		{
			return false;
		}

		public bool IsExtraNoteRead(int index)
		{
			return false;
		}

		public void FindExtraNote(int index)
		{
		}

		public void ReadExtraNote(int index)
		{
		}

		public void AddMissingLists()
		{
		}

		public void Clear()
		{
		}
	}
}
