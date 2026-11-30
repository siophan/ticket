using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.StoryNotes
{
	[CreateAssetMenu(fileName = "StoryNotesConfig", menuName = "Configs/StoryNotesConfig")]
	public class StoryNotesConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public List<StoryNoteConfig> Notes { get; private set; }

		[field: SerializeField]
		public List<StoryNoteConfig> ExtraNotes { get; private set; }
	}
}
