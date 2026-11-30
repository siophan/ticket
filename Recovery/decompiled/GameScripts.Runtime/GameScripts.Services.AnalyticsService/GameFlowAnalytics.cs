using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService;

public class GameFlowAnalytics : MonoBehaviour, IInjectable
{
	private GameStateMachine gameStateMachine;

	private IUpgradesService upgradesService;

	private IPlayerProgressService playerProgressService;

	private IAnalyticsService analyticsService;

	private IState reportedState;

	private void Construct(GameStateMachine gameStateMachine, IUpgradesService upgradesService, IPlayerProgressService playerProgressService, IAnalyticsService analyticsService)
	{
		this.gameStateMachine = gameStateMachine;
		this.upgradesService = upgradesService;
		this.playerProgressService = playerProgressService;
		IAnalyticsService analyticsService2 = default;
		this.analyticsService = analyticsService2;
	}

	private void Start()
	{
		Action<IState> value = ReportStateEntered;
		gameStateMachine.OnStateChanged -= value;
		Action<IState> value2 = ReportStateEntered;
		gameStateMachine.OnStateChanged += value2;
		Action<IState> value3 = ReportStateLeft;
		gameStateMachine.OnStateExit -= value3;
		Action<IState> value4 = ReportStateLeft;
		gameStateMachine.OnStateExit += value4;
		Action<UpgradeRank> action = ReportPurchase;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<UpgradeRank> action2 = ReportPurchase;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		Action<IState> value = ReportStateEntered;
		gameStateMachine.OnStateChanged -= value;
		Action<IState> value2 = ReportStateLeft;
		gameStateMachine.OnStateExit -= value2;
		Action<UpgradeRank> action = ReportPurchase;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void ReportStateEntered(IState state)
	{
		//IL_003a: Expected I, but got Obj
		//IL_0042: Expected I, but got Obj
		//IL_0052: Expected Obj, but got I
		//IL_00e8: Expected I, but got Obj
		//IL_00f8: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I
		//IL_0134: Expected Obj, but got I
		if (state == reportedState)
		{
			return;
		}
		reportedState = state;
		if (state == null)
		{
			return;
		}
		nint num = (nint)typeof(MainMenuState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rax_v11+FFFFFFF8+v174 @ rax_v4*8]");
			if (0 == (nint)typeof(MainMenuState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180017990");
				return;
			}
		}
		nint num4 = (nint)typeof(LevelLoopState);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num5 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v9+FFFFFFF8+v57 @ rax_v8*8]");
			if (0 == (nint)typeof(LevelLoopState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
	}

	private void ReportStateLeft(IState state)
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		if (state == null)
		{
			return;
		}
		nint num = (nint)typeof(LevelLoopState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v4+FFFFFFF8+v44 @ rax_v3*8]");
			if (0 == (nint)typeof(LevelLoopState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
	}

	private void ReportPurchase(UpgradeRank rank)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
	}
}
