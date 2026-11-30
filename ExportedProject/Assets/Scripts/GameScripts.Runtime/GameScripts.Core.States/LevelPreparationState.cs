using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.TutorialService;

namespace GameScripts.Core.States
{
	public class LevelPreparationState : AsyncState
	{
		private GameStateMachine gameStateMachine;

		private ILoadingCurtainService loadingCurtainService;

		private ILevelsService levelsService;

		private ITutorialService tutorialService;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ILoadingCurtainService loadingCurtainService, ILevelsService levelsService, ITutorialService tutorialService)
		{
			this.gameStateMachine = gameStateMachine;
			this.loadingCurtainService = loadingCurtainService;
			this.levelsService = levelsService;
			this.tutorialService = tutorialService;
		}

		// [recovered]
		protected override async UniTask EnterAsync(CancellationToken cancellationToken)
		{
			loadingCurtainService.Hide();
			if (!levelsService.IsLevelSpawned)
			{
				await levelsService.RespawnCurrentLevel().AsUniTask().AttachExternalCancellation(cancellationToken);
			}
			await UniTask.WaitUntil(() => levelsService.CurrentLevel, PlayerLoopTiming.Update, cancellationToken);
			tutorialService.TryStartAllUncompletedTutorials();
			gameStateMachine.Enter<LevelLoopState>();
		}
	}
}
