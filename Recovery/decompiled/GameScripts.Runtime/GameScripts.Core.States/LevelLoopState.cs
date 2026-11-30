using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States;

public class LevelLoopState : IState, IInjectable
{
	private IUIService uiFactory;

	private ICameraService cameraService;

	private IInputService inputService;

	private IAudioService audioService;

	private IPlayerProgressService playerProgressService;

	private SoundId LevelMusic
	{
		get
		{
			//IL_00ab: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v4+18]");
						bool flag = (nint)0 == 0;
						SoundId result = SoundId.GameplayMusic;
						if (!flag)
						{
							result = SoundId.VaultMusic;
						}
						return result;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (SoundId)ex;
		}
	}

	private void Construct(IUIService uiFactory, ICameraService cameraService, IInputService inputService, IAudioService audioService, IPlayerProgressService playerProgressService)
	{
		IAudioService audioService2 = default;
		this.audioService = audioService2;
		this.uiFactory = uiFactory;
		this.cameraService = cameraService;
		this.inputService = inputService;
		IPlayerProgressService playerProgressService2 = default;
		this.playerProgressService = playerProgressService2;
	}

	public void Enter()
	{
		//IL_0024: Expected Obj, but got I
		//IL_004c: Expected Obj, but got I4
		//IL_0063: Expected Obj, but got I4
		//IL_0089: Expected I, but got Obj
		//IL_00c1: Expected Obj, but got I
		//IL_00ca: Expected Obj, but got I4
		//IL_0173: Expected Obj, but got I
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v5+48]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v6+18]");
		bool flag = (nint)0 != 0;
		object obj2 = 156;
		if (!flag)
		{
			obj2 = 98;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		IUIService iUIService = uiFactory;
		nint num = (nint)iUIService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0101;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r8_v12+v247 @ rax_v18*8]");
			if (0 == (nint)typeof(IUIService))
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_0101;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r8_v12+8+v305 @ rcx_v18*8]");
		object obj8 = (nint)0 + (nint)7;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + num;
		goto IL_0110;
		IL_0110:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v302 @ rax_v9] (should have been resolved before IL gen)");
		object obj13 = default;
		object obj12 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v323 @ rdx_v8+1A0] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_0101:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0110;
	}

	public void Exit()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}
}
