using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Popups;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.MainMenu;

public class NewGameButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CAskToClear_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public NewGameButtonClickHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<ConfirmPopup>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0109: Expected Obj, but got I
			//IL_0015: Expected Obj, but got I
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_0323: Expected Obj, but got I
			//IL_032c: Invalid comparison between VT and I4
			//IL_005e: Expected Obj, but got I
			//IL_0160: Expected Obj, but got I
			//IL_0078: Expected Obj, but got I
			//IL_01a7: Expected Obj, but got I
			//IL_01bd: Expected Obj, but got I
			//IL_01d7: Expected Obj, but got I4
			//IL_00be: Expected I4, but got I8
			//IL_00c9: Expected Obj, but got Ref
			//IL_028d: Invalid comparison between VT and I4
			object obj = _003C_003E4__this;
			UniTask<ConfirmPopup>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.MainMenu.NewGameButtonClickHandler+<AskToClear>d__12)+30]");
				object obj2 = 0;
				_003C_003Eu__1 = (UniTask<ConfirmPopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				UniTask<ConfirmPopup>.Awaiter awaiter2 = (UniTask<ConfirmPopup>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016510");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ rcx_v19 (Il2CppMethodInfo)+38]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ rcx_v19 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				UniTask<ConfirmPopup>.Awaiter awaiter4 = default;
				UniTask<ConfirmPopup>.Awaiter awaiter3 = awaiter4;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter3 = awaiter4;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v27+18]");
				object obj4 = 0;
				bool flag2 = awaiter3 == (UniTask<ConfirmPopup>.Awaiter)(object)0;
				object obj5 = default;
				object obj2 = obj5;
				awaiter = awaiter4;
				UniTask<ConfirmPopup>.Awaiter awaiter2 = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v20+38]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v20+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v487 @ rax_v29+28]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ rax_v31+12D]");
					object obj8 = (nint)0 & (nint)1;
					bool flag3 = obj8 == null;
					object obj9 = !flag3;
					if (obj9 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num2 = default;
					bool flag4 = num2 != 0;
					obj2 = obj5;
					awaiter = awaiter4;
					awaiter2 = awaiter3;
					if (!flag4)
					{
						_003C_003E1__state = num2;
						_003C_003Eu__1 = awaiter4;
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v518 @ rdi_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CAskToClear_003Ed__12>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CAskToClear_003Ed__12, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			ConfirmPopup result = awaiter.GetResult();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (System.Object)+28]");
			string localizedString = ((LocalizedString)0).GetLocalizedString();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (System.Object)+30]");
			string localizedString2 = ((LocalizedString)0).GetLocalizedString();
			Action onConfirmed = ((NewGameButtonClickHandler)obj).StartNewGame;
			result.Ask(localizedString, localizedString2, onConfirmed);
			_003C_003E1__state = -2;
			object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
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

	private BaseButton button;

	private LocalizedString questionTitle;

	private LocalizedString questionMessage;

	private GameStateMachine gameStateMachine;

	private IPlayerProgressService playerProgressService;

	private ICurrencyService currencyService;

	private IUIService uiService;

	private IAnalyticsService analyticsService;

	private void Construct(GameStateMachine gameStateMachine, IPlayerProgressService playerProgressService, ICurrencyService currencyService, IUIService uiService, IAnalyticsService analyticsService)
	{
		IAnalyticsService analyticsService2 = default;
		this.analyticsService = analyticsService2;
		this.gameStateMachine = gameStateMachine;
		this.playerProgressService = playerProgressService;
		this.currencyService = currencyService;
		IUIService iUIService = default;
		this.uiService = iUIService;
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
		//IL_0099: Expected I, but got Obj
		//IL_00a1: Expected I, but got Obj
		//IL_00b1: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
			_003CAskToClear_003Ed__12 stateMachine = default;
			asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField == null)
		{
			return;
		}
		nint num = (nint)typeof(MainMenuState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdx_v4 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdx_v4 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v9+FFFFFFF8+v275 @ rax_v8*8]");
			if (0 == (nint)typeof(MainMenuState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				LevelLoadingState state2 = this.gameStateMachine.GetState<LevelLoadingState>();
				state2.CurrentLevelLoadingAction__BackingField = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
				this.gameStateMachine.Enter<LevelLoadingState>();
			}
		}
	}

	private UniTaskVoid AskToClear(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CAskToClear_003Ed__12 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void StartNewGame()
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
		nint num = (nint)typeof(MainMenuState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v7+FFFFFFF8+v151 @ rax_v6*8]");
			if (0 == (nint)typeof(MainMenuState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				LevelLoadingState state2 = this.gameStateMachine.GetState<LevelLoadingState>();
				state2.CurrentLevelLoadingAction__BackingField = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
				this.gameStateMachine.Enter<LevelLoadingState>();
			}
		}
	}

	public NewGameButtonClickHandler()
	{
		LocalizedString localizedString = new LocalizedString();
		questionTitle = localizedString;
		questionMessage = new LocalizedString();
		base._002Ector();
	}
}
