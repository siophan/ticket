using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;

namespace GameScripts.Core.States;

public abstract class LevelFinishedState : AsyncState
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEnterAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelFinishedState _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<VignetteView>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Expected I, but got Obj
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_014b: Expected Obj, but got I
			//IL_00f1: Expected Obj, but got I
			//IL_018a: Expected Obj, but got I
			//IL_0453: Expected Obj, but got I4
			//IL_0485: Expected Obj, but got I
			//IL_048e: Invalid comparison between VT and I4
			//IL_03b0: Expected Obj, but got I4
			//IL_03cd: Expected Obj, but got I
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Expected Obj, but got Unknown
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f6: Expected Obj, but got Unknown
			//IL_0084: Expected I4, but got I8
			//IL_01e1: Expected Obj, but got I
			//IL_0432: Invalid comparison between VT and I4
			//IL_0228: Expected Obj, but got I
			//IL_023e: Expected Obj, but got I
			//IL_0258: Expected Obj, but got I4
			//IL_0349: Invalid comparison between VT and I4
			LevelFinishedState levelFinishedState = _003C_003E4__this;
			UniTask<VignetteView>.Awaiter awaiter;
			nint num;
			UniTask<VignetteView>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Core.States.LevelFinishedState+<EnterAsync>d__6)+38]");
				num = 0;
				_003C_003Eu__1 = (UniTask<VignetteView>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<VignetteView>.Awaiter)0;
				goto IL_04c0;
			}
			IUIService uiFactory = levelFinishedState.uiFactory;
			nint num2 = 0;
			nint num3 = (nint)uiFactory;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v8 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v8 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			int num4 = 0;
			while (true)
			{
				object obj2 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ r8_v10+v315 @ rax_v55*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v8 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0131;
			}
			object obj3 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ r8_v10+8+v443 @ rdx_v26*8]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r14_v8 (Il2CppMethodInfo)+50]");
			object obj4 = num6 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num3;
			goto IL_0150;
			IL_04c0:
			VignetteView result = awaiter.GetResult();
			result.HideAll();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			_ = 1;
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0131:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r14_v8 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0150;
			IL_0150:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v460 @ rax_v25+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v577 @ rcx_v23 (Il2CppMethodInfo)+38]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v577 @ rcx_v23 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<VignetteView>.Awaiter awaiter4 = default;
			UniTask<VignetteView>.Awaiter awaiter3 = awaiter4;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter3 = awaiter4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v30+18]");
			object obj9 = 0;
			bool flag2 = awaiter3 == (UniTask<VignetteView>.Awaiter)(object)0;
			nint num8 = 0;
			IntPtr intPtr = default;
			num = intPtr;
			awaiter = awaiter4;
			awaiter2 = awaiter3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v24+38]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v24+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v657 @ rax_v32+28]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v686 @ rax_v34+12D]");
				object obj12 = (nint)0 & (nint)1;
				bool flag3 = obj12 == null;
				object obj13 = !flag3;
				if (obj13 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj14 = default;
				bool flag4 = obj14 != null;
				num8 = intPtr;
				num = intPtr;
				awaiter = awaiter4;
				awaiter2 = awaiter3;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter4;
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v612 @ rdi_v8 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v612 @ rdi_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CEnterAsync_003Ed__6>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CEnterAsync_003Ed__6, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_04c0;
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

	protected GameStateMachine gameStateMachine;

	protected IConfigsProvider configsProvider;

	protected IUIService uiFactory;

	protected IPlayerProgressService playerProgressService;

	protected ILevelsService levelsService;

	private void Construct(GameStateMachine gameStateMachine, IConfigsProvider configsProvider, IUIService uiFactory, IPlayerProgressService playerProgressService, ILevelsService levelsService)
	{
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
		IPlayerProgressService playerProgressService2 = default;
		this.playerProgressService = playerProgressService2;
		this.uiFactory = uiFactory;
		this.configsProvider = configsProvider;
		this.gameStateMachine = gameStateMachine;
	}

	protected unsafe override UniTask EnterAsync(CancellationToken cancellationToken)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CEnterAsync_003Ed__6 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	protected void TryLoadNextState()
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

	protected void TryRestartLevel()
	{
		LevelLoadingState state = gameStateMachine.GetState<LevelLoadingState>();
		state.CurrentLevelLoadingAction__BackingField = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
		gameStateMachine.Enter<LevelLoadingState>();
	}

	private void SetPlayedFirstTime()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		_ = 1;
	}

	protected LevelFinishedState()
	{
		base.OnExit();
	}
}
