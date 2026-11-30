using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Core.States;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;
using UnityEngine;

namespace GameScripts.UI.Windows.Pause;

public class PausePopup : UIPopup
{
	private IInputService inputService;

	private GameStateMachine gameStateMachine;

	private CameraDepthOfField depthOfField;

	private void Construct(IInputService inputService, GameStateMachine gameStateMachine, ICameraService cameraService)
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00e3: Expected Obj, but got I
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		this.inputService = inputService;
		this.gameStateMachine = gameStateMachine;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r8_v6+v103 @ rax_v14*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r8_v6+8+v161 @ rcx_v14*8]");
		object obj6 = (nint)0 + (nint)19;
		object obj7 = obj6 << 4;
		object obj8 = obj7 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v158 @ rax_v6] (should have been resolved before IL gen)");
		CameraAgent cameraAgent = default;
		CameraDepthOfField cameraDepthOfField = cameraAgent.DepthOfField;
		depthOfField = cameraDepthOfField;
	}

	protected override void OnShow()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		depthOfField.Show(this);
	}

	protected override void OnHide()
	{
		//IL_0057: Expected I, but got Obj
		//IL_0065: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		depthOfField.Hide(this);
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField == null)
		{
			return;
		}
		nint num = (nint)state;
		nint num2 = (nint)typeof(LevelLoopState);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rdx_v4 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rdx_v4 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v9+FFFFFFF8+v132 @ rax_v8*8]");
			if (0 == (nint)typeof(LevelLoopState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
	}

	public PausePopup()
	{
		animationDuration = 0.2f;
		base.scaleAnimationMultiplier = 1.1f;
		((MonoBehaviour)this)._002Ector();
	}
}
