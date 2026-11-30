using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.UIService;
using GameScripts.Services.VibrationsService;

namespace GameScripts.Core.States;

public class MainMenuLoadingState : IState, IInjectable
{
	private GameStateMachine gameStateMachine;

	private IUIService uiFactory;

	private ILoadingCurtainService loadingCurtainService;

	private ILevelsService levelsService;

	private void Construct(GameStateMachine gameStateMachine, IUIService uiFactory, IVibrationsService vibrationsService, IAudioService audioService, ILoadingCurtainService loadingCurtainService, ILevelsService levelsService)
	{
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
		ILoadingCurtainService loadingCurtainService2 = default;
		this.loadingCurtainService = loadingCurtainService2;
		this.uiFactory = uiFactory;
		this.gameStateMachine = gameStateMachine;
	}

	public void Enter()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		gameStateMachine.Enter<MainMenuState>();
	}

	public void Exit()
	{
	}

	public MainMenuLoadingState()
	{
		Exit();
	}
}
