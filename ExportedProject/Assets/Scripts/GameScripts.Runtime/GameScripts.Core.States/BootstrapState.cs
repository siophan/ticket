using GameScripts.Achievements;
using GameScripts.Core.Common;
using GameScripts.Services.SceneLoader;
using GameScripts.Services.SteamService;

namespace GameScripts.Core.States
{
	public class BootstrapState : IState, IInjectable
	{
		private GameStateMachine gameStateMachine;

		private ISceneLoader sceneLoader;

		private ISteamService steamService;

		private IAchievementsService achievementsService;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ISceneLoader sceneLoader, ISteamService steamService, IAchievementsService achievementsService)
		{
			this.gameStateMachine = gameStateMachine;
			this.sceneLoader = sceneLoader;
			this.steamService = steamService;
			this.achievementsService = achievementsService;
		}

		// [recovered]
		public void Enter()
		{
			steamService.Initialize();
			achievementsService.Initialize();
			sceneLoader.LoadInitialSceneAsync(null, OnInitialSceneLoaded);
		}

		public void Exit()
		{
		}

		// [recovered]
		private void OnInitialSceneLoaded()
		{
			gameStateMachine.Enter<InitializationState>();
		}
	}
}
