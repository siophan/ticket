using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Services.TutorialService
{
	[Serializable]
	public abstract class Tutorial : IInjectable
	{
		protected IPlayerProgressService playerProgressService;

		protected IConfigsProvider configsProvider;

		protected GameStateMachine gameStateMachine;

		private TutorialService tutorialService;

		private ISettingsService settingsService;

		protected TutorialsConfig.TutorialConfig config;

		private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

		// [recovered]
		protected CancellationToken CancellationToken => cancellationTokenSource.Token;

		// [recovered]
		protected bool AreHintsShown => settingsService.IsOn(SettingId.TutorialHints);

		// [recovered]
		protected Tutorial()
		{
		}

		// [recovered]
		protected Tutorial(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			this.tutorialService = tutorialService;
			ServicesInjector.Inject(this, InjectionMethod.ClassHierarchy);
			this.config = config;
		}

		public abstract Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService);

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, GameStateMachine gameStateMachine, ISettingsService settingsService)
		{
			this.gameStateMachine = gameStateMachine;
			this.configsProvider = configsProvider;
			this.playerProgressService = playerProgressService;
			this.settingsService = settingsService;
		}

		// [recovered]
		public virtual void Start()
		{
			Stop();
			Routine().Forget();
		}

		// [recovered]
		protected virtual async UniTask Routine()
		{
			await UniTask.WaitUntil(() => playerProgressService.PlayerProgress.Tutorials.AreTutorialsCompleted(config.BlockingTutorials), PlayerLoopTiming.Update, CancellationToken);
		}

		// [recovered]
		public virtual void Stop()
		{
			cancellationTokenSource.Cancel();
			cancellationTokenSource.Dispose();
			cancellationTokenSource = new CancellationTokenSource();
		}

		// [recovered]
		protected virtual void Complete()
		{
			playerProgressService.PlayerProgress.Tutorials.CompletedTutorials.TryAdd(config.Id);
			playerProgressService.Save();
			tutorialService.StopTutorial(config.Id);
			Debug.Log(string.Format("<color=yellow>Tutorial {0} completed.</color>", config.Id));
		}
	}
}
