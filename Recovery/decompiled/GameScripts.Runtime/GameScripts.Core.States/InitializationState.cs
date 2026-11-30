using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.EffectsFactory;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.InputService;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SceneLoader;
using GameScripts.Services.TimeService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States;

public class InitializationState : IState, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CInitializeAsyncServices_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public InitializationState _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Expected Obj, but got I
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected VT, but got I4
			//IL_0121: Expected Obj, but got I
			//IL_0569: Expected Obj, but got I4
			//IL_01e3: Expected Obj, but got I
			//IL_018a: Expected Obj, but got I4
			//IL_01a0: Expected Obj, but got I
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Expected Obj, but got Unknown
			//IL_0087: Expected I4, but got I8
			//IL_0548: Invalid comparison between VT and I4
			//IL_0228: Expected Obj, but got I
			//IL_05af: Expected Obj, but got I4
			//IL_02dc: Expected Obj, but got I
			//IL_0291: Expected Obj, but got I4
			//IL_02a7: Expected Obj, but got I
			//IL_0321: Expected Obj, but got I
			//IL_05f5: Expected Obj, but got I4
			//IL_038a: Expected Obj, but got I4
			//IL_03a0: Expected Obj, but got I
			//IL_063c: Invalid comparison between VT and I4
			//IL_0653: Expected VT, but got I4
			//IL_0660: Expected VT, but got Obj
			//IL_041d: Expected VT, but got I4
			//IL_042a: Expected VT, but got Obj
			//IL_04bd: Invalid comparison between VT and I4
			object obj = _003C_003E4__this;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder;
			UniTask.Awaiter awaiter2 = default;
			UniTask.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
				awaiter2 = _003C_003Eu__1;
				goto IL_066e;
			}
			UniTask[] tasks = new UniTask[3];
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v1 (System.Object)+68]");
			object obj2 = 0;
			object obj3 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ r10_v10+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0161;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ r10_v10+90]");
			object obj4 = 0;
			int num = 0;
			while (true)
			{
				object obj5 = num + num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ r8_v45+v377 @ rax_v94*8]");
				if (0 == (nint)typeof(IAudioService))
				{
					break;
				}
				num++;
				int num2 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ r10_v10+126]");
				if ((nint)num2 < (nint)0)
				{
					continue;
				}
				goto IL_0161;
			}
			object obj6 = num + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ r8_v45+8+v586 @ rcx_v78*8]");
			object obj7 = (nint)0 + (nint)5;
			object obj8 = obj7 + 19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + obj3;
			goto IL_0593;
			IL_0361:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj12 = default;
			object obj11 = obj12;
			goto IL_061f;
			IL_061f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v988 @ r9_v18] (should have been resolved before IL gen)");
			UniTask uniTask = UniTask.WhenAll(tasks);
			bool flag = awaiter2 == (UniTask.Awaiter)(object)0;
			UniTask.Awaiter awaiter3 = awaiter2;
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
			awaiter = (UniTask.Awaiter)uniTask.source;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj13 = default;
				bool flag2 = obj13 != null;
				awaiter3 = awaiter2;
				asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
				awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ rbx_v14 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ rbx_v14 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CInitializeAsyncServices_003Ed__17>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CInitializeAsyncServices_003Ed__17, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			goto IL_066e;
			IL_066e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			Action action = ((InitializationState)obj).TryLoadNextState;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800147F0");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Action continuation = default;
				PlayerLoopHelper.AddContinuation(PlayerLoopTiming.LastPostLateUpdate, continuation);
				_003C_003Et__builder = asyncUniTaskVoidMethodBuilder;
			}
			return;
			IL_0268:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj15 = default;
			object obj14 = obj15;
			goto IL_05d9;
			IL_05d9:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v891 @ r8_v20] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v1 (System.Object)+28]");
			object obj16 = 0;
			object obj17 = obj16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r10_v15+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0361;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r10_v15+90]");
			object obj18 = 0;
			int num4 = 0;
			while (true)
			{
				object obj19 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v923 @ r8_v33+v926 @ rax_v84*8]");
				if (0 == (nint)typeof(IUIService))
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r10_v15+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0361;
			}
			object obj20 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v923 @ r8_v33+8+v982 @ rcx_v66*8]");
			object obj21 = (nint)0 + (nint)19;
			object obj22 = obj21 << 4;
			obj11 = obj22 + obj17;
			goto IL_061f;
			IL_0161:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj23 = default;
			obj10 = obj23;
			goto IL_0593;
			IL_0593:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v593 @ r8_v15] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v1 (System.Object)+30]");
			object obj24 = 0;
			object obj25 = obj24;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ r10_v14+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0268;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ r10_v14+90]");
			object obj26 = 0;
			int num6 = 0;
			while (true)
			{
				object obj27 = num6 + num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v822 @ r8_v37+v825 @ rax_v89*8]");
				if (0 == (nint)typeof(IEffectsFactory))
				{
					break;
				}
				num6++;
				int num7 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ r10_v14+126]");
				if ((nint)num7 < (nint)0)
				{
					continue;
				}
				goto IL_0268;
			}
			object obj28 = num6 + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v822 @ r8_v37+8+v886 @ rcx_v72*8]");
			object obj29 = (nint)0 + (nint)19;
			object obj30 = obj29 << 4;
			obj14 = obj30 + obj25;
			goto IL_05d9;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GameStateMachine gameStateMachine;

	private ICameraService cameraService;

	private IInputService inputService;

	private IUIService uiService;

	private IEffectsFactory effectsFactory;

	private ILoadingCurtainService loadingCurtainService;

	private IGraphicsSettingsService graphicsSettingsService;

	private ISceneLoader sceneLoader;

	private IConfigsProvider configsProvider;

	private ICurrencyService currencyService;

	private IPlayerProgressService playerProgressService;

	private IAudioService audioService;

	private IAnalyticsService analyticsService;

	private ITimeService timeService;

	private void Construct(GameStateMachine gameStateMachine, ICameraService cameraService, IInputService inputService, IUIService uiFactory, IEffectsFactory effectsFactory, ILoadingCurtainService loadingCurtainService, IGraphicsSettingsService graphicsSettingsService, ISceneLoader sceneLoader, IConfigsProvider configsProvider, ICurrencyService currencyService, IPlayerProgressService playerProgressService, IAudioService audioService, IAnalyticsService analyticsService, ITimeService timeService)
	{
		//IL_003c: Expected Obj, but got I
		ITimeService timeService2 = default;
		this.timeService = timeService2;
		IAnalyticsService analyticsService2 = default;
		this.analyticsService = analyticsService2;
		IAudioService audioService2 = default;
		this.audioService = audioService2;
		IPlayerProgressService playerProgressService2 = default;
		this.playerProgressService = playerProgressService2;
		IntPtr intPtr = default;
		this.currencyService = (ICurrencyService)(nint)intPtr;
		this.configsProvider = (IConfigsProvider)timeService;
		this.sceneLoader = (ISceneLoader)analyticsService;
		this.graphicsSettingsService = (IGraphicsSettingsService)audioService;
		this.gameStateMachine = gameStateMachine;
		this.cameraService = cameraService;
		this.inputService = inputService;
		uiService = (IUIService)configsProvider;
		this.effectsFactory = (IEffectsFactory)currencyService;
		this.loadingCurtainService = (ILoadingCurtainService)playerProgressService;
	}

	public void Enter()
	{
		//IL_0071: Expected I, but got Obj
		//IL_00a9: Expected Obj, but got I
		//IL_00b2: Expected VT, but got I4
		//IL_0182: Expected Obj, but got VT
		//IL_0131: Expected Obj, but got VT
		//IL_0147: Expected Obj, but got I
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected VT, but got Unknown
		//IL_00d5: Invalid comparison between VT and I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		IAnalyticsService analyticsService = this.analyticsService;
		nint num = (nint)analyticsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v1 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00e9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v1 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+90]");
		object obj = 0;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
		while (true)
		{
			object obj2 = asyncUniTaskVoidMethodBuilder + asyncUniTaskVoidMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r8_v13+v232 @ rax_v20*8]");
			if (0 == (nint)typeof(IAnalyticsManager))
			{
				break;
			}
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)(asyncUniTaskVoidMethodBuilder + 1);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = asyncUniTaskVoidMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v1 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
			if (asyncUniTaskVoidMethodBuilder2 < (object)0)
			{
				continue;
			}
			goto IL_00e9;
		}
		object obj3 = asyncUniTaskVoidMethodBuilder + asyncUniTaskVoidMethodBuilder;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r8_v13+8+v290 @ rcx_v20*8]");
		object obj4 = (nint)0 + (nint)1;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num;
		goto IL_00f8;
		IL_00e9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00f8;
		IL_00f8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v287 @ rax_v10] (should have been resolved before IL gen)");
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = default;
		_003CInitializeAsyncServices_003Ed__17 stateMachine = default;
		asyncUniTaskVoidMethodBuilder3.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	public void Exit()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private UniTaskVoid InitializeAsyncServices()
	{
		//IL_0013: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CInitializeAsyncServices_003Ed__17 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void LoadMainScene()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Action action = TryLoadNextState;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800147F0");
	}

	private void TryLoadNextState()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+18]");
		if ((nint)0 == 0)
		{
			gameStateMachine.Enter<LevelLoadingState>();
		}
		else
		{
			gameStateMachine.Enter<MainMenuLoadingState>();
		}
	}
}
