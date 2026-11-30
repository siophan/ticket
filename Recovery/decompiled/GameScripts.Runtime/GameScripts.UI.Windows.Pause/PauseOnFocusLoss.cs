using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.SteamService;
using GameScripts.Services.TimeService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using GameScripts.UI.Windows.DebugMenu.Report;
using GameScripts.UI.Windows.Settings;
using GameScripts.UI.Windows.Upgrades;
using UnityEngine;

namespace GameScripts.UI.Windows.Pause;

public class PauseOnFocusLoss : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003COpenPause_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public PauseOnFocusLoss _003C_003E4__this;

		public CancellationToken cancellationToken;

		private PausePopup _003Cpause_003E5__2;

		private UniTask<PausePopup>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0058: Expected VT, but got I
			//IL_0063: Expected VT, but got I4
			//IL_0078: Expected I4, but got I8
			//IL_0085: Expected Obj, but got I8
			//IL_0098: Expected VT, but got I4
			//IL_029b: Expected VT, but got I4
			//IL_02aa: Expected I4, but got I8
			//IL_02c1: Expected Obj, but got I8
			//IL_02ca: Expected VT, but got I4
			//IL_093a: Expected VT, but got Ref
			//IL_038b: Expected Obj, but got I
			//IL_08bb: Expected VT, but got Ref
			//IL_044c: Expected Obj, but got I
			//IL_0316: Expected VT, but got Ref
			//IL_03f6: Expected Obj, but got I
			//IL_09c5: Expected I4, but got I8
			//IL_09d0: Expected Obj, but got Ref
			//IL_0495: Expected Obj, but got I
			//IL_04dc: Expected Obj, but got I
			//IL_04e5: Invalid comparison between VT and I4
			//IL_04f9: Expected VT, but got I
			//IL_0756: Expected Obj, but got I
			//IL_075f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0764: Expected Obj, but got Unknown
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Expected Obj, but got Unknown
			//IL_0527: Expected Obj, but got I
			//IL_056e: Expected Obj, but got I
			//IL_0584: Expected Obj, but got I
			//IL_059e: Expected Obj, but got I4
			//IL_05ef: Expected VT, but got I
			//IL_086a: Invalid comparison between VT and I4
			//IL_0667: Invalid comparison between VT and I4
			//IL_06a8: Invalid comparison between VT and I4
			//IL_01c6: Invalid comparison between VT and I4
			//IL_0713: Expected VT, but got Ref
			//IL_024d: Expected VT, but got Ref
			PauseOnFocusLoss pauseOnFocusLoss = _003C_003E4__this;
			if (_003C_003E1__state > 1)
			{
				if ((object)_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				pauseOnFocusLoss.isOpening = true;
			}
			object obj = default;
			UniTask<PausePopup>.Awaiter awaiter2;
			UniTask<PausePopup>.Awaiter awaiter3;
			UniTask.Awaiter awaiter;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rcx_v1 (GameScripts.UI.Windows.Pause.PauseOnFocusLoss+<OpenPause>d__17)+38]");
				awaiter = (UniTask.Awaiter)0;
				_003C_003Eu__1 = (UniTask<PausePopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				obj = 4294967295L;
				awaiter2 = _003C_003Eu__1;
				awaiter3 = (UniTask<PausePopup>.Awaiter)0;
				goto IL_0918;
			}
			UniTask.Awaiter awaiter5 = default;
			if ((nint)obj == 1)
			{
				UniTask.Awaiter awaiter4 = _003C_003Eu__2;
				_003C_003Eu__2 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter5 = _003C_003Eu__2;
				obj = 4294967295L;
				awaiter = (UniTask.Awaiter)0;
				goto IL_088e;
			}
			object obj2 = default;
			object obj5;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+20]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+20]");
				if ((nint)0 != 0)
				{
					nint num = 0;
					object obj4 = obj3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v624 @ r10_v5+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0432;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v624 @ r10_v5+90]");
					obj5 = 0;
					PausePopup pausePopup = null;
					while (true)
					{
						object obj6 = (object)pausePopup + (object)pausePopup;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1012 @ r8_v12+v893 @ rax_v86*8]");
						if ((nint)0 == 0)
						{
							break;
						}
						pausePopup = (PausePopup)(pausePopup + 1);
						PausePopup pausePopup2 = pausePopup;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v624 @ r10_v5+126]");
						if ((nint)pausePopup2 < 0)
						{
							continue;
						}
						goto IL_0432;
					}
					object obj7 = (object)pausePopup + (object)pausePopup;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1012 @ r8_v12+8+v1014 @ rdx_v34*8]");
					nint num2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ rsi_v6 (Il2CppMethodInfo)+50]");
					object obj8 = num2 + 0;
					object obj9 = obj8 + 19;
					object obj10 = obj9 << 4;
					object obj11 = obj10 + obj4;
					goto IL_0451;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_0432:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ rsi_v6 (Il2CppMethodInfo)+50]");
			obj5 = 0;
			goto IL_0451;
			IL_0451:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1031 @ rax_v55+8] (should have been resolved before IL gen)");
			UniTask<PausePopup>.Awaiter awaiter6 = (UniTask<PausePopup>.Awaiter)cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1244 @ rcx_v37 (Il2CppMethodInfo)+38]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1244 @ rcx_v37 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rax_v60+18]");
			object obj13 = 0;
			UniTask<PausePopup>.Awaiter awaiter7 = default;
			bool flag = awaiter7 == (UniTask<PausePopup>.Awaiter)(object)0;
			nint num4 = 0;
			IntPtr intPtr = default;
			awaiter = (UniTask.Awaiter)(nint)intPtr;
			awaiter2 = awaiter7;
			UniTask<PausePopup>.Awaiter awaiter8 = default;
			awaiter3 = awaiter8;
			_003COpenPause_003Ed__17 obj19;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rcx_v38+38]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ rcx_v38+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1303 @ rax_v62+28]");
				object obj15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1329 @ rax_v64+12D]");
				object obj16 = (nint)0 & (nint)1;
				bool flag2 = obj16 == null;
				object obj17 = !flag2;
				if (obj17 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj18 = default;
				bool flag3 = obj18 != null;
				awaiter6 = awaiter7;
				num4 = intPtr;
				awaiter = (UniTask.Awaiter)(nint)intPtr;
				awaiter2 = awaiter7;
				awaiter3 = awaiter8;
				if (!flag3)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter7;
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ rdi_v9 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenPause_003Ed__17>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenPause_003Ed__17, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						if (0 < 0)
						{
							bool flag4 = obj2 == null;
							obj19 = (_003COpenPause_003Ed__17)(&awaiter2);
							if (flag4)
							{
								throw new NullReferenceException();
							}
							_ = 0;
						}
						return;
					}
					throw new NullReferenceException();
				}
			}
			goto IL_0918;
			IL_09b6:
			_003C_003E1__state = -2;
			object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0918:
			PausePopup result = awaiter2.GetResult();
			_003Cpause_003E5__2 = result;
			obj19 = (_003COpenPause_003Ed__17)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			PausePopup pausePopup3 = _003Cpause_003E5__2;
			if ((object)_003Cpause_003E5__2 != null)
			{
				UniTask.Awaiter awaiter4;
				if (!((UIPopup)pausePopup3).IsOpen__BackingField)
				{
					if (obj2 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+30]");
						num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+30]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800165E0");
							bool flag5 = awaiter5 == (UniTask.Awaiter)(object)0;
							awaiter6 = (UniTask<PausePopup>.Awaiter)awaiter5;
							awaiter4 = (UniTask.Awaiter)awaiter3;
							if (!flag5)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
								object obj21 = default;
								bool flag6 = obj21 != null;
								awaiter6 = (UniTask<PausePopup>.Awaiter)awaiter5;
								awaiter4 = (UniTask.Awaiter)awaiter3;
								if (!flag6)
								{
									_003C_003E1__state = 1;
									_003C_003Eu__2 = awaiter5;
									nint num7 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rdi_v3 (Il2CppMethodInfo)+38]");
									if ((nint)0 == 0)
									{
									}
									if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
									{
										Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenPause_003Ed__17>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenPause_003Ed__17, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
									if (1 < 0)
									{
										bool flag7 = obj2 == null;
										UniTask.Awaiter awaiter9 = default;
										obj19 = (_003COpenPause_003Ed__17)(&awaiter9);
										if (flag7)
										{
											throw new NullReferenceException();
										}
										_ = 0;
									}
									return;
								}
							}
							goto IL_088e;
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				if ((nint)obj < 0)
				{
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					_ = 0;
				}
				awaiter4 = (UniTask.Awaiter)awaiter3;
				goto IL_09b6;
			}
			throw new NullReferenceException();
			IL_088e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			UIPopup uIPopup = _003Cpause_003E5__2;
			bool flag8 = (object)_003Cpause_003E5__2 == null;
			obj19 = (_003COpenPause_003Ed__17)(&awaiter5);
			if (!flag8)
			{
				if (!uIPopup.IsOpen__BackingField)
				{
					_003Cpause_003E5__2.Show();
				}
				_003Cpause_003E5__2 = null;
				obj19 = (_003COpenPause_003Ed__17)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
				if ((nint)obj < 0)
				{
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					_ = 0;
				}
				goto IL_09b6;
			}
			throw new NullReferenceException();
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

	private IUIService uiService;

	private GameStateMachine gameStateMachine;

	private IBugReportService bugReportService;

	private ISteamService steamService;

	private ITimeService timeService;

	private bool isOpening;

	private bool isHoldingTimeUnderBoard;

	private static bool IsGameWindowFocused => Application.isFocused;

	private void Construct(IUIService uiService, GameStateMachine gameStateMachine, IBugReportService bugReportService, ISteamService steamService, ITimeService timeService)
	{
		this.uiService = uiService;
		this.gameStateMachine = gameStateMachine;
		this.bugReportService = bugReportService;
		ISteamService steamService2 = default;
		this.steamService = steamService2;
		ITimeService timeService2 = default;
		this.timeService = timeService2;
	}

	private void Update()
	{
		if (Application.isFocused)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				if (isHoldingTimeUnderBoard)
				{
					isHoldingTimeUnderBoard = false;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				return;
			}
		}
		PauseGameInPlay();
	}

	private void OnDisable()
	{
		if (isHoldingTimeUnderBoard)
		{
			isHoldingTimeUnderBoard = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void PauseGameInPlay()
	{
		//IL_0051: Expected I, but got Obj
		//IL_0059: Expected I, but got Obj
		//IL_0069: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I
		if (isOpening)
		{
			return;
		}
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField != null)
		{
			nint num = (nint)typeof(LevelLoopState);
			nint num2 = (nint)state;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r8_v5 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r8_v5 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ rax_v11+FFFFFFF8+v265 @ rax_v10*8]");
				if (0 == (nint)typeof(LevelLoopState))
				{
					if (IsOpen<UpgradeBoard>(UIElementId.UpgradeBoard) && !IsAnyMenuOpen())
					{
						if (!isHoldingTimeUnderBoard)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj3 = default;
							if (obj3 == null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
								isHoldingTimeUnderBoard = true;
							}
						}
						return;
					}
					if (isHoldingTimeUnderBoard)
					{
						isHoldingTimeUnderBoard = false;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					}
					if (!IsAnyMenuOpen())
					{
						CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
						_003COpenPause_003Ed__17 stateMachine = default;
						asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					}
					return;
				}
			}
		}
		if (isHoldingTimeUnderBoard)
		{
			isHoldingTimeUnderBoard = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private bool IsAnyMenuOpen()
	{
		if (!IsOpen<PausePopup>(UIElementId.PausePopup) && !IsOpen<SettingsPopup>(UIElementId.SettingsPopup) && !IsOpen<ConfirmPopup>(UIElementId.ConfirmPopup) && !IsOpen<DebugMenuPopup>(UIElementId.DebugMenu))
		{
			return IsOpen<CrashReportPopup>(UIElementId.CrashReportPopup);
		}
		return true;
	}

	private void HoldTimeUnderBoard()
	{
		if (!isHoldingTimeUnderBoard)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				isHoldingTimeUnderBoard = true;
			}
		}
	}

	private void ReleaseTimeUnderBoard()
	{
		if (isHoldingTimeUnderBoard)
		{
			isHoldingTimeUnderBoard = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private bool IsOpen<T>(UIElementId id) where T : UIPopup
	{
		//IL_01cc: Expected I4, but got Obj
		//IL_005e: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got I4
		//IL_0166: Expected Obj, but got I
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		IUIService iUIService = uiService;
		object obj;
		if (uiService != null)
		{
			nint num = (nint)iUIService;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00e4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				object obj4 = obj3 + obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r9_v2+v128 @ rax_v16*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj3++;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
				{
					continue;
				}
				goto IL_00e4;
			}
			object obj5 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r9_v2+8+v182 @ rdx_v8*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v3 (Il2CppMethodInfo)+50]");
			object obj6 = num3 + 0;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0103;
		}
		goto IL_01be;
		IL_00e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v3 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_0103;
		IL_0103:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v200 @ rax_v6+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		bool flag = obj10;
		if (!flag)
		{
			return flag;
		}
		if ((object)obj10 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rax_v7 (UnityEngine.Object)+59]");
			return false;
		}
		goto IL_01be;
		IL_01be:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private UniTaskVoid OpenPause(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COpenPause_003Ed__17 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
