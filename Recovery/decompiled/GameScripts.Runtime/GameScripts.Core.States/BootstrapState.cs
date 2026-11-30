using System;
using Cpp2ILInjected;
using GameScripts.Achievements;
using GameScripts.Core.Common;
using GameScripts.Services.SceneLoader;
using GameScripts.Services.SteamService;

namespace GameScripts.Core.States;

public class BootstrapState : IState, IInjectable
{
	private GameStateMachine gameStateMachine;

	private ISceneLoader sceneLoader;

	private ISteamService steamService;

	private IAchievementsService achievementsService;

	private void Construct(GameStateMachine gameStateMachine, ISceneLoader sceneLoader, ISteamService steamService, IAchievementsService achievementsService)
	{
		this.sceneLoader = sceneLoader;
		this.gameStateMachine = gameStateMachine;
		this.steamService = steamService;
		IAchievementsService achievementsService2 = default;
		this.achievementsService = achievementsService2;
	}

	public void Enter()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Action action = OnInitialSceneLoaded;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800147F0");
	}

	public void Exit()
	{
	}

	private void OnInitialSceneLoaded()
	{
		gameStateMachine.Enter<InitializationState>();
	}

	public BootstrapState()
	{
		Exit();
	}
}
