using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.Tutorials;

namespace GameScripts.Services.TutorialService
{
	public class TutorialService : ITutorialService, IService, IInjectable
	{
		private readonly Dictionary<TutorialId, Tutorial> activeTutorials = new Dictionary<TutorialId, Tutorial>();

		private IUIService uiFactory;

		private IPlayerProgressService playerProgressService;

		private IConfigsProvider configsProvider;

		// [recovered]
		[Inject]
		private void Construct(IUIService uiFactory, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.configsProvider = configsProvider;
			this.playerProgressService = playerProgressService;
			this.uiFactory = uiFactory;
		}

		// [recovered]
		public void TryStartAllUncompletedTutorials()
		{
			TutorialsData tutorials = playerProgressService.PlayerProgress.Tutorials;
			foreach (TutorialsConfig.TutorialConfig config in configsProvider.GetConfig<TutorialsConfig>().Configs.Values)
			{
				if (!tutorials.IsTutorialCompleted(config.Id))
				{
					StartTutorial(config.Id);
				}
			}
		}

		// [recovered]
		public void StartTutorial(TutorialId id)
		{
			if (!playerProgressService.PlayerProgress.Tutorials.IsTutorialCompleted(id))
			{
				StopTutorial(id);
				TutorialsConfig.TutorialConfig config = configsProvider.GetConfig<TutorialsConfig>().GetConfig(id);
				Tutorial tutorial = config.Script.CreateInstance(config, this);
				activeTutorials.Add(id, tutorial);
				tutorial.Start();
			}
		}

		// [recovered]
		public void StopTutorial(TutorialId id)
		{
			if (activeTutorials.TryGetValue(id, out Tutorial tutorial))
			{
				tutorial.Stop();
				activeTutorials.Remove(id);
			}
		}
	}
}
