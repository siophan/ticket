using System;
using Cpp2ILInjected;
using UnityEngine.Localization;

namespace GameScripts.StoryNotes;

[Serializable]
public class StoryNoteConfig
{
	public StoryNotePaper Paper
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public LocalizedString Message
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool ComesFromPiles
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int HandOutScan
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool IsInDemo
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public StoryNoteConfig()
	{
		LocalizedString localizedString = new LocalizedString();
		Message__BackingField = localizedString;
		ComesFromPiles__BackingField = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
