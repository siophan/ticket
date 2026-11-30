using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.StoryNotes;

public class StoryNotesConfig : ScriptableObject, IConfig
{
	public List<StoryNoteConfig> Notes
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

	public List<StoryNoteConfig> ExtraNotes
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

	public StoryNotesConfig()
	{
		List<StoryNoteConfig> list = new List<StoryNoteConfig>();
		Notes__BackingField = list;
		ExtraNotes__BackingField = new List<StoryNoteConfig>();
		base._002Ector();
	}
}
