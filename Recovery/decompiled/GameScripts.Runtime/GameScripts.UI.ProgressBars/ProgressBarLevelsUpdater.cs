using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.UI.ProgressBars;

public class ProgressBarLevelsUpdater : MonoBehaviour, IInjectable
{
	private ProgressBarLevels progressBarLevels;

	private GameStateMachine gameStateMachine;

	private IPlayerProgressService playerProgressService;

	private void Construct(IPlayerProgressService playerProgressService, GameStateMachine gameStateMachine)
	{
		this.gameStateMachine = gameStateMachine;
		this.playerProgressService = playerProgressService;
	}

	private void OnEnable()
	{
		Action<IState> value = GameStateMachineOnOnStateChanged;
		gameStateMachine.OnStateChanged += value;
	}

	private void OnDisable()
	{
		Action<IState> value = GameStateMachineOnOnStateChanged;
		gameStateMachine.OnStateChanged -= value;
	}

	private void GameStateMachineOnOnStateChanged(IState state)
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		if (state == null)
		{
			return;
		}
		nint num = (nint)typeof(LevelPreparationState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.LevelPreparationState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.LevelPreparationState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v4+FFFFFFF8+v42 @ rax_v3*8]");
			if (0 == (nint)typeof(LevelPreparationState))
			{
				InitializeProgressBar();
			}
		}
	}

	private void InitializeProgressBar()
	{
		//IL_002a: Expected Obj, but got I
		//IL_0045: Expected Obj, but got I
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected I4, but got Unknown
		//IL_00dd: Expected Obj, but got I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_011c: Expected Obj, but got I4
		//IL_0125: Expected Obj, but got I4
		//IL_01e5: Expected Obj, but got I
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+10]");
		object obj = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+10]");
		object obj2 = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edx\"");
		object obj3 = obj2 >> 1;
		object obj4 = obj3 >> 31;
		object obj5 = obj3 + obj4;
		object obj6 = obj5 * 4;
		object obj7 = obj5 + obj6;
		int firstsNumber = obj7 + 1;
		this.progressBarLevels.CreateBars(5, firstsNumber);
		ProgressBarLevels progressBarLevels = this.progressBarLevels;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ebp\"");
		object obj8 = 2 * 4;
		object obj9 = 2 + obj8;
		object obj10 = obj - obj9;
		List<ProgressBarStepsNumber> items = progressBarLevels.items;
		object obj11 = obj10 - 1;
		object obj12 = 0;
		object obj13 = 0;
		ProgressBarStepsNumber progressBarStepsNumber = default;
		while ((nint)obj13 < items._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				progressBarStepsNumber.SetNotCompleted();
			}
			else
			{
				progressBarStepsNumber.SetCompleted();
			}
			items = progressBarLevels.items;
			obj12++;
			obj13 = obj12;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v13+38]");
		GameObject gameObject = ((Component)0).gameObject;
		gameObject.SetActive(value: true);
	}
}
