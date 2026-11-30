using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LocalizationService;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Core.Common;

public class Bootstrapper : MonoBehaviour
{
	private GameStateMachine gameStateMachine;

	private ServicesProvider servicesProvider;

	private static Bootstrapper Instance
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0023: Expected Obj, but got I
			nint num = (nint)typeof(Bootstrapper);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rax_v2 (Il2CppClass<GameScripts.Core.Common.Bootstrapper>)+98]");
			return (Bootstrapper)0;
		}
		set
		{
			//IL_0013: Expected I, but got Obj
			//IL_0023: Expected Obj, but got I
			nint num = (nint)typeof(Bootstrapper);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rax_v2 (Il2CppClass<GameScripts.Core.Common.Bootstrapper>)+98]");
			object obj = 0;
			obj = value;
		}
	}

	private void Awake()
	{
		//IL_022b: Expected I, but got Obj
		//IL_023b: Expected Obj, but got I
		//IL_0152: Expected I, but got Obj
		//IL_0162: Expected Obj, but got I
		//IL_019c: Expected I, but got Obj
		//IL_01b6: Expected Obj, but got I
		nint num = (nint)typeof(Bootstrapper);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v3 (Il2CppClass<GameScripts.Core.Common.Bootstrapper>)+98]");
		object obj = 0;
		if (!((UnityEngine.Object)obj == null))
		{
			GameObject gameObject = base.gameObject;
			Scene scene = gameObject.scene;
			ServicesInjector.InjectAllGameObjectsInScene(scene);
			GameObject obj2 = base.gameObject;
			UnityEngine.Object.Destroy(obj2);
			return;
		}
		nint num2 = (nint)typeof(Bootstrapper);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v14 (Il2CppClass<GameScripts.Core.Common.Bootstrapper>)+98]");
		object obj3 = 0;
		obj3 = this;
		GameObject target = base.gameObject;
		UnityEngine.Object.DontDestroyOnLoad(target);
		ServicesProvider servicesProvider = this.servicesProvider;
		servicesProvider.gameStateMachine = gameStateMachine;
		nint num3 = (nint)typeof(ServicesProvider);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rax_v23 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
		object obj4 = 0;
		Dictionary<Type, IService> services = new Dictionary<Type, IService>();
		servicesProvider.services = services;
		servicesProvider.RegisterServices();
		IConfigsProvider service = servicesProvider.GetService<IConfigsProvider>();
		ServicesInjector.TryInjectConstructorForTypeHierarchy((object)service);
		IConfigsProvider service2 = servicesProvider.GetService<IConfigsProvider>();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		servicesProvider.TryToInjectParametersForEachService();
		servicesProvider.LoadAllServicesData();
		GameObject gameObject2 = base.gameObject;
		Scene scene2 = gameObject2.scene;
		ServicesInjector.InjectAllGameObjectsInScene(scene2);
		gameStateMachine.AddState<BootstrapState>();
		gameStateMachine.AddState<InitializationState>();
		gameStateMachine.AddState<MainMenuState>();
		gameStateMachine.AddState<LevelLoadingState>();
		gameStateMachine.AddState<LevelPreparationState>();
		gameStateMachine.AddState<LevelLoopState>();
		gameStateMachine.AddState<LevelCompletedState>();
		gameStateMachine.AddState<LevelFailedState>();
		gameStateMachine.AddState<MainMenuLoadingState>();
	}

	private void Start()
	{
		//IL_0068: Expected I, but got Obj
		//IL_0078: Expected Obj, but got I
		nint num = (nint)typeof(Bootstrapper);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v3 (Il2CppClass<GameScripts.Core.Common.Bootstrapper>)+98]");
		object obj = 0;
		if ((UnityEngine.Object)obj == this)
		{
			ILocalizationService service = servicesProvider.GetService<ILocalizationService>();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			gameStateMachine.Enter<BootstrapState>();
		}
	}
}
