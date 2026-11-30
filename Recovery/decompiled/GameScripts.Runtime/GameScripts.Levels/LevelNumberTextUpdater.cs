using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.PlayerProgressService;
using TMPro;
using UnityEngine;

namespace GameScripts.Levels;

public class LevelNumberTextUpdater : MonoBehaviour, IInjectable
{
	private TMP_Text textField;

	private string pattern;

	private IPlayerProgressService playerProgressService;

	private GameStateMachine gameStateMachine;

	private bool isSubscribed;

	private void Construct(IPlayerProgressService playerProgressService, GameStateMachine gameStateMachine)
	{
		this.gameStateMachine = gameStateMachine;
		this.playerProgressService = playerProgressService;
		if (isActiveAndEnabled)
		{
			Subscribe();
			UpdateNumber();
		}
	}

	private void OnEnable()
	{
		Subscribe();
		UpdateNumber();
	}

	private void OnDisable()
	{
		if (isSubscribed)
		{
			bool flag = gameStateMachine == null;
			if (!flag)
			{
				isSubscribed = flag;
				Action<IState> value = GameStateMachineOnOnStateChanged;
				gameStateMachine.OnStateChanged -= value;
			}
		}
	}

	private void Subscribe()
	{
		if (!isSubscribed && gameStateMachine != null)
		{
			isSubscribed = true;
			Action<IState> value = GameStateMachineOnOnStateChanged;
			gameStateMachine.OnStateChanged += value;
		}
	}

	private void Unsubscribe()
	{
		if (isSubscribed)
		{
			bool flag = gameStateMachine == null;
			if (!flag)
			{
				isSubscribed = flag;
				Action<IState> value = GameStateMachineOnOnStateChanged;
				gameStateMachine.OnStateChanged -= value;
			}
		}
	}

	private void GameStateMachineOnOnStateChanged(IState state)
	{
		UpdateNumber();
	}

	private void UpdateNumber()
	{
		//IL_007d: Expected I, but got Obj
		if (playerProgressService != null && (bool)textField)
		{
			TMP_Text tMP_Text = textField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			int num = default;
			string arg = num.ToString();
			string text = string.Format(pattern, arg);
			nint num2 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		}
	}

	public LevelNumberTextUpdater()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839290B6]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		pattern = "Level {0}";
		base._002Ector();
	}
}
