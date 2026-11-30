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

		// [recovered] initializer from .ctor
		[field: SerializeField]
		public List<int> FoundExtraNotes { get; private set; } = new List<int>();

		// [recovered] initializer from .ctor
		[field: SerializeField]
		public List<int> ReadExtraNotes { get; private set; } = new List<int>();

		// [recovered]
		public bool HasUnreadNote => ReadCount < HandedOutCount;

		// [recovered]
		public int UnreadExtraNote
		{
			get
			{
				for (int i = 0; i < FoundExtraNotes.Count; i++)
				{
					if (!ReadExtraNotes.Contains(FoundExtraNotes[i]))
					{
						return FoundExtraNotes[i];
					}
				}
				return -1;
			}
		}

		// [recovered]
		public void HandOutNext()
		{
			HandedOutCount++;
		}

		// [recovered]
		public void HandOutThrough(int index)
		{
			while (HandedOutCount <= index)
			{
				HandOutNext();
			}
		}

		// [recovered]
		public void ReadNext()
		{
			ReadCount = Mathf.Min(ReadCount + 1, HandedOutCount);
		}

		// [recovered]
		public bool IsExtraNoteFound(int index)
		{
			return FoundExtraNotes.Contains(index);
		}

		// [recovered]
		public bool IsExtraNoteRead(int index)
		{
			return ReadExtraNotes.Contains(index);
		}

		// [recovered]
		public void FindExtraNote(int index)
		{
			if (!FoundExtraNotes.Contains(index))
			{
				FoundExtraNotes.Add(index);
			}
		}

		// [recovered]
		public void ReadExtraNote(int index)
		{
			if (FoundExtraNotes.Contains(index) && !ReadExtraNotes.Contains(index))
			{
				ReadExtraNotes.Add(index);
			}
		}

		// [recovered]
		public void AddMissingLists()
		{
			if (FoundExtraNotes == null)
			{
				FoundExtraNotes = new List<int>();
			}
			if (ReadExtraNotes == null)
			{
				ReadExtraNotes = new List<int>();
			}
		}

		// [recovered]
		public void Clear()
		{
			HandedOutCount = 0;
			ReadCount = 0;
			FoundExtraNotes.Clear();
			ReadExtraNotes.Clear();
		}
	}
}
