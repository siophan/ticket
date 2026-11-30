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

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ISceneLoader sceneLoader, ISteamService steamService, IAchievementsService achievementsService)
		{
		}

		public void Enter()
		{
		}

		public void Exit()
		{
		}

		private void OnInitialSceneLoaded()
		{
		}
	}
}
