using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Services.TutorialService
{
	[CreateAssetMenu(fileName = "TutorialsConfig", menuName = "Configs/TutorialsConfig")]
	public class TutorialsConfig : ConfigsContainerDictionary<TutorialsConfig.TutorialConfig, TutorialId>
	{
		[Serializable]
		public class TutorialConfig
		{
			[field: SerializeField]
			public TutorialId Id { get; private set; }

			[field: SerializeField]
			[field: SerializeReference]
			public Tutorial Script { get; private set; }

			[field: SerializeField]
			public LocalizedString Message { get; private set; } = new LocalizedString(); // [recovered] initializer from .ctor

			[field: SerializeField]
			public TutorialId[] BlockingTutorials { get; private set; }
		}

		[field: SerializeField]
		public bool SkipAllTutorialsInEditor { get; private set; }
	}
}
