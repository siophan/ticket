using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine.Localization;

namespace GameScripts.Services.TutorialService;

public class TutorialsConfig : ConfigsContainerDictionary<TutorialsConfig.TutorialConfig, TutorialId>
{
	[Serializable]
	public class TutorialConfig
	{
		public TutorialId Id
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

		public Tutorial Script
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

		public TutorialId[] BlockingTutorials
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

		public TutorialConfig()
		{
			LocalizedString localizedString = new LocalizedString();
			Message__BackingField = localizedString;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	public bool SkipAllTutorialsInEditor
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

	public TutorialsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
