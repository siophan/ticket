using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu;

public class PlayButtonClickHandler : MonoBehaviour, IInjectable
{
	private CubequadButton button;

	private GameStateMachine gameStateMachine;

	private IAnalyticsService analyticsService;

	public CubequadButton Button => button;

	private void Construct(GameStateMachine gameStateMachine, IAnalyticsService analyticsService)
	{
		this.gameStateMachine = gameStateMachine;
		this.analyticsService = analyticsService;
	}

	private void OnEnable()
	{
		Action value = StartLevel;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = StartLevel;
		button.OnClickUp -= value;
	}

	private void StartLevel()
	{
		//IL_0042: Expected I, but got Obj
		//IL_004a: Expected I, but got Obj
		//IL_005a: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField == null)
		{
			return;
		}
		nint num = (nint)typeof(MainMenuState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v7+FFFFFFF8+v123 @ rax_v6*8]");
			if (0 == (nint)typeof(MainMenuState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				LevelLoadingState state2 = this.gameStateMachine.GetState<LevelLoadingState>();
				state2.CurrentLevelLoadingAction__BackingField = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
				this.gameStateMachine.Enter<LevelLoadingState>();
			}
		}
	}
}
