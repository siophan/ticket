using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States;

public class MainMenuState : IState, IInjectable
{
	private IUIService uiFactory;

	private ILevelsService levelsService;

	private ITutorialService tutorialService;

	private IAudioService audioService;

	private void Construct(IUIService uiFactory, ILevelsService levelsService, ITutorialService tutorialService, IAudioService audioService)
	{
		IAudioService audioService2 = default;
		this.audioService = audioService2;
		this.tutorialService = tutorialService;
		this.levelsService = levelsService;
		this.uiFactory = uiFactory;
	}

	public void Enter()
	{
		//IL_0035: Expected I, but got Obj
		//IL_006d: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I4
		//IL_011f: Expected Obj, but got I
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		IUIService iUIService = uiFactory;
		nint num = (nint)iUIService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ad;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v178 @ r8_v11+v181 @ rax_v15*8]");
			if (0 == (nint)typeof(IUIService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00ad;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v178 @ r8_v11+8+v239 @ rcx_v15*8]");
		object obj6 = (nint)0 + (nint)8;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00bc;
		IL_00ad:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00bc;
		IL_00bc:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v236 @ rax_v6] (should have been resolved before IL gen)");
		object obj11 = default;
		object obj10 = obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v257 @ rdx_v7+1A0] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	public void Exit()
	{
	}

	public MainMenuState()
	{
		Exit();
	}
}
