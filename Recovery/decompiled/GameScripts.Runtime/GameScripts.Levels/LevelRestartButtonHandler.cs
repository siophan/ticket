using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.Levels;

public class LevelRestartButtonHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CRestartLevel_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public LevelRestartButtonHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<VignetteView>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00dd: Expected I, but got Obj
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_016f: Expected Obj, but got I
			//IL_0115: Expected Obj, but got I
			//IL_01b8: Expected Obj, but got I
			//IL_046a: Expected Obj, but got I4
			//IL_049c: Expected Obj, but got I
			//IL_04a5: Invalid comparison between VT and I4
			//IL_03e6: Expected Obj, but got I4
			//IL_0403: Expected Obj, but got I
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Expected Obj, but got Unknown
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Expected Obj, but got Unknown
			//IL_00a2: Expected I4, but got I8
			//IL_00ad: Expected Obj, but got Ref
			//IL_020f: Expected Obj, but got I
			//IL_0256: Expected Obj, but got I
			//IL_026c: Expected Obj, but got I
			//IL_0286: Expected Obj, but got I4
			//IL_037f: Invalid comparison between VT and I4
			LevelRestartButtonHandler levelRestartButtonHandler = _003C_003E4__this;
			UniTask<VignetteView>.Awaiter awaiter;
			nint num;
			UniTask<VignetteView>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Levels.LevelRestartButtonHandler+<RestartLevel>d__7)+30]");
				num = 0;
				_003C_003Eu__1 = (UniTask<VignetteView>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<VignetteView>.Awaiter)0;
				goto IL_04d7;
			}
			IUIService uiFactory = levelRestartButtonHandler.uiFactory;
			nint num2 = 0;
			nint num3 = (nint)uiFactory;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v9 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0155;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v9 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			int num4 = 0;
			while (true)
			{
				object obj2 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ r8_v9+v317 @ rax_v54*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v9 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0155;
			}
			object obj3 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ r8_v9+8+v447 @ rdx_v28*8]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r14_v9 (Il2CppMethodInfo)+50]");
			object obj4 = num6 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num3;
			goto IL_0174;
			IL_04d7:
			VignetteView result = awaiter.GetResult();
			result.HideAll();
			LevelLoadingState state = levelRestartButtonHandler.gameStateMachine.GetState<LevelLoadingState>();
			state.CurrentLevelLoadingAction__BackingField = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
			levelRestartButtonHandler.gameStateMachine.Enter<LevelLoadingState>();
			_003C_003E1__state = -2;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0155:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r14_v9 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0174;
			IL_0174:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v464 @ rax_v24+8] (should have been resolved before IL gen)");
			UniTask<VignetteView>.Awaiter awaiter3 = (UniTask<VignetteView>.Awaiter)cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v575 @ rcx_v21 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v575 @ rcx_v21 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<VignetteView>.Awaiter awaiter5 = default;
			UniTask<VignetteView>.Awaiter awaiter4 = awaiter5;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter4 = awaiter5;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v29+18]");
			object obj10 = 0;
			bool flag2 = awaiter4 == (UniTask<VignetteView>.Awaiter)(object)0;
			nint num8 = 0;
			IntPtr intPtr = default;
			num = intPtr;
			awaiter = awaiter5;
			awaiter2 = awaiter4;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v22+38]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v22+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v665 @ rax_v31+28]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v690 @ rax_v33+12D]");
				object obj13 = (nint)0 & (nint)1;
				bool flag3 = obj13 == null;
				object obj14 = !flag3;
				if (obj14 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj15 = default;
				bool flag4 = obj15 != null;
				awaiter3 = awaiter4;
				num8 = intPtr;
				num = intPtr;
				awaiter = awaiter5;
				awaiter2 = awaiter4;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter5;
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v632 @ rdi_v9 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v632 @ rdi_v9 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CRestartLevel_003Ed__7>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CRestartLevel_003Ed__7, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_04d7;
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

	private CubequadButton button;

	private GameStateMachine gameStateMachine;

	private IUIService uiFactory;

	private void Construct(GameStateMachine gameStateMachine, IUIService uiFactory)
	{
		this.uiFactory = uiFactory;
		this.gameStateMachine = gameStateMachine;
	}

	private void OnEnable()
	{
		Action value = TryRestartLevel;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = TryRestartLevel;
		button.OnClickUp -= value;
	}

	private void TryRestartLevel()
	{
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CRestartLevel_003Ed__7 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid RestartLevel(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CRestartLevel_003Ed__7 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
