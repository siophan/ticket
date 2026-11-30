using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.Tutorials;
using Unity.IL2CPP.Metadata;

namespace GameScripts.Services.TutorialService;

public class TutorialService : ITutorialService, IService, IInjectable
{
	private readonly Dictionary<TutorialId, Tutorial> activeTutorials;

	private IUIService uiFactory;

	private IPlayerProgressService playerProgressService;

	private IConfigsProvider configsProvider;

	private void Construct(IUIService uiFactory, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		this.configsProvider = configsProvider;
		this.playerProgressService = playerProgressService;
		this.uiFactory = uiFactory;
	}

	public void TryStartAllUncompletedTutorials()
	{
		//IL_0034: Expected Obj, but got I
		//IL_0050: Expected Obj, but got I4
		//IL_008f: Expected Obj, but got I
		//IL_009c: Expected Obj, but got I4
		//IL_00c5: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v6+18]");
		Dictionary<TutorialId, TutorialsConfig.TutorialConfig>.ValueCollection values = ((Dictionary<TutorialId, TutorialsConfig.TutorialConfig>)0).Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj = 0;
		object obj2 = default;
		object obj3 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj2 != null)
			{
				if (obj3 == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rax_v5+28]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ stack_-30+10]");
				bool flag = ((TutorialsData)num).IsTutorialCompleted(TutorialId.None);
				obj = 0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ stack_-30+10]");
					StartTutorial(TutorialId.None);
					obj = 0;
				}
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	public void StartTutorial(TutorialId id)
	{
		//IL_0029: Expected Obj, but got I
		//IL_0089: Expected I, but got Obj
		//IL_00b8: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v4+28]");
		if (!((TutorialsData)0).IsTutorialCompleted(id))
		{
			StopTutorial(id);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			ConfigsContainerDictionary<TutorialsConfig.TutorialConfig, TutorialId> configsContainerDictionary = default;
			TutorialsConfig.TutorialConfig config = configsContainerDictionary.GetConfig(id);
			Tutorial tutorial = config.Script__BackingField;
			nint num = (nint)tutorial;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v233 @ r9_v3 (Il2CppClass<GameScripts.Services.TutorialService.Tutorial>)+170] (should have been resolved before IL gen)");
			System.__Canon _Canon = default;
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)activeTutorials).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, _Canon);
			nint num2 = (nint)_Canon;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v234 @ rdx_v10 (Il2CppClass<System.__Canon>)+180] (should have been resolved before IL gen)");
		}
	}

	public void StopTutorial(TutorialId id)
	{
		//IL_003d: Expected I, but got Obj
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)activeTutorials).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, out System.__Canon value))
		{
			nint num = (nint)value;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v137 @ rdx_v4 (Il2CppClass<System.__Canon>)+1A0] (should have been resolved before IL gen)");
			bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)activeTutorials).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
		}
	}

	public TutorialService()
	{
		Dictionary<TutorialId, Tutorial> dictionary = new Dictionary<TutorialId, Tutorial>();
		activeTutorials = dictionary;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
