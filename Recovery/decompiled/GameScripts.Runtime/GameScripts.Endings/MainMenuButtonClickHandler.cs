using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.Endings;

public class MainMenuButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private GameStateMachine gameStateMachine;

	private void Construct(GameStateMachine gameStateMachine)
	{
		this.gameStateMachine = gameStateMachine;
	}

	private void OnEnable()
	{
		Action value = OnClick;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = OnClick;
		button.OnClickUp -= value;
	}

	private void OnClick()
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
		nint num = (nint)typeof(LevelCompletedState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.LevelCompletedState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.LevelCompletedState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rax_v6+FFFFFFF8+v54 @ rax_v5*8]");
			if (0 == (nint)typeof(LevelCompletedState))
			{
				this.gameStateMachine.Enter<MainMenuLoadingState>();
			}
		}
	}
}
