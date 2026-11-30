using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;

namespace GameScripts.Services.TutorialService
{
	public class TutorialService : ITutorialService, IService, IInjectable
	{
		private readonly Dictionary<TutorialId, Tutorial> activeTutorials;

		private IUIService uiFactory;

		private IPlayerProgressService playerProgressService;

		private IConfigsProvider configsProvider;

		[Inject]
		private void Construct(IUIService uiFactory, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		public void TryStartAllUncompletedTutorials()
		{
		}

		public void StartTutorial(TutorialId id)
		{
		}

		public void StopTutorial(TutorialId id)
		{
		}
	}
}
