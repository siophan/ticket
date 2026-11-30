using System;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.StoryNotes
{
	[Serializable]
	public class StoryNoteConfig
	{
		[field: SerializeField]
		public StoryNotePaper Paper { get; private set; }

		[field: SerializeField]
		public LocalizedString Message { get; private set; } = new LocalizedString(); // [recovered] initializer from .ctor

		[field: SerializeField]
		public bool ComesFromPiles { get; private set; } = true; // [recovered] initializer from .ctor

		[field: SerializeField]
		public int HandOutScan { get; private set; }

		[field: SerializeField]
		public bool IsInDemo { get; private set; }
	}
}
