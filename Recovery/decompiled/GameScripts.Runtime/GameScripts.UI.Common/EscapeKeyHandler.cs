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
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using GameScripts.UI.Windows.DebugMenu.Report;
using GameScripts.UI.Windows.Pause;
using GameScripts.UI.Windows.Settings;
using GameScripts.UI.Windows.Upgrades;
using UnityEngine;

namespace GameScripts.UI.Common;

public class EscapeKeyHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003COpenPause_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public EscapeKeyHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private PausePopup _003Cpause_003E5__2;

		private UniTask<PausePopup>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0031: Expected VT, but got I4
			//IL_0046: Expected I4, but got I8
			//IL_0062: Expected VT, but got I4
			//IL_037b: Expected I, but got Obj
			//IL_0268: Expected VT, but got I4
			//IL_0277: Expected I4, but got I8
			//IL_0289: Expected VT, but got I4
			//IL_040d: Expected Obj, but got I
			//IL_0086: Expected Obj, but got I4
			//IL_03b3: Expected Obj, but got I
			//IL_09b8: Invalid comparison between VT and I4
			//IL_07cd: Expected I4, but got I8
			//IL_07e2: Expected Obj, but got Ref
			//IL_0456: Expected Obj, but got I
			//IL_0911: Expected Obj, but got I4
			//IL_049d: Expected Obj, but got I
			//IL_04a6: Invalid comparison between VT and I4
			//IL_06d1: Expected Obj, but got I4
			//IL_06ee: Expected Obj, but got I
			//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fc: Expected Obj, but got Unknown
			//IL_0712: Unknown result type (might be due to invalid IL or missing references)
			//IL_0717: Expected Obj, but got Unknown
			//IL_00ae: Expected I, but got Obj
			//IL_08f7: Expected Obj, but got I4
			//IL_04f1: Expected Obj, but got I
			//IL_0988: Expected VT, but got I
			//IL_09aa: Expected I, but got Obj
			//IL_02d2: Expected Obj, but got I
			//IL_00e5: Expected Obj, but got I
			//IL_0538: Expected Obj, but got I
			//IL_054e: Expected Obj, but got I
			//IL_0568: Expected Obj, but got I4
			//IL_08c5: Expected Obj, but got I4
			//IL_082b: Expected Obj, but got I4
			//IL_077a: Expected Obj, but got I4
			//IL_0790: Expected Obj, but got I
			//IL_0799: Unknown result type (might be due to invalid IL or missing references)
			//IL_079e: Expected Obj, but got Unknown
			//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b9: Expected Obj, but got Unknown
			//IL_0729: Expected Obj, but got I4
			//IL_073f: Expected Obj, but got I
			//IL_0748: Unknown result type (might be due to invalid IL or missing references)
			//IL_074d: Expected Obj, but got Unknown
			//IL_0763: Unknown result type (might be due to invalid IL or missing references)
			//IL_0768: Expected Obj, but got Unknown
			//IL_0863: Invalid comparison between VT and I4
			//IL_066a: Invalid comparison between VT and I4
			//IL_01ec: Invalid comparison between VT and I4
			//IL_08a4: Expected I, but got Obj
			//IL_09dc: Expected Obj, but got I
			EscapeKeyHandler escapeKeyHandler = _003C_003E4__this;
			int num2;
			UniTask<PausePopup>.Awaiter awaiter;
			nint num;
			UniTask<PausePopup>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.EscapeKeyHandler+<OpenPause>d__10)+38]");
				num = 0;
				_003C_003Eu__1 = (UniTask<PausePopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				num2 = 0;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<PausePopup>.Awaiter)0;
				goto IL_0933;
			}
			UniTask.Awaiter awaiter3;
			UniTask.Awaiter awaiter4;
			if (_003C_003E1__state == 1)
			{
				awaiter3 = _003C_003Eu__2;
				_003C_003Eu__2 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				num2 = 0;
				awaiter4 = (UniTask.Awaiter)0;
				goto IL_09af;
			}
			IUIService uiService = escapeKeyHandler.uiService;
			nint num3 = 0;
			nint num4 = (nint)uiService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ r10_v15 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03f3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ r10_v15 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			int num5 = 0;
			while (true)
			{
				object obj2 = num5 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v780 @ r8_v34+v538 @ rax_v106*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num5++;
				int num6 = num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ r10_v15 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num6 < (nint)0)
				{
					continue;
				}
				goto IL_03f3;
			}
			object obj3 = num5 + num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v780 @ r8_v34+8+v782 @ rdx_v48*8]");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r14_v14 (Il2CppMethodInfo)+50]");
			object obj4 = num7 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num4;
			goto IL_0412;
			IL_0311:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj9 = default;
			object obj8 = obj9;
			goto IL_0978;
			IL_0933:
			PausePopup result = awaiter.GetResult();
			_003Cpause_003E5__2 = result;
			PausePopup pausePopup = _003Cpause_003E5__2;
			bool flag = ((UIPopup)pausePopup).IsOpen__BackingField;
			PausePopup pausePopup2 = (PausePopup)num2;
			if (flag)
			{
				goto IL_07be;
			}
			IBugReportService bugReportService = escapeKeyHandler.bugReportService;
			nint num8 = (nint)bugReportService;
			int num9 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ r10_v3 (Il2CppClass<GameScripts.BugReports.IBugReportService>)+126]");
			if ((nint)num9 >= (nint)0)
			{
				goto IL_0124;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ r10_v3 (Il2CppClass<GameScripts.BugReports.IBugReportService>)+90]");
			object obj10 = 0;
			int num10 = num2;
			while (true)
			{
				object obj11 = num10 + num10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1007 @ r8_v13+v1034 @ rax_v44*8]");
				if (0 == (nint)typeof(IBugReportService))
				{
					break;
				}
				num10++;
				int num11 = num10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ r10_v3 (Il2CppClass<GameScripts.BugReports.IBugReportService>)+126]");
				if ((nint)num11 < (nint)0)
				{
					continue;
				}
				goto IL_0124;
			}
			object obj12 = num10 + num10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1007 @ r8_v13+8+v1079 @ rcx_v35*8]");
			object obj13 = (nint)0 + (nint)3;
			object obj14 = obj13 + 19;
			object obj15 = obj14 << 4;
			object obj16 = obj15 + num8;
			goto IL_0959;
			IL_0124:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj17 = default;
			obj16 = obj17;
			goto IL_0959;
			IL_0959:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1087 @ r9_v4+8]");
			nint num12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1087 @ r9_v4] (should have been resolved before IL gen)");
			UniTask.Awaiter awaiter5 = default;
			bool flag2 = awaiter5 == (UniTask.Awaiter)(object)0;
			awaiter3 = awaiter5;
			UniTask<PausePopup>.Awaiter awaiter6 = (UniTask<PausePopup>.Awaiter)cancellationToken;
			awaiter4 = (UniTask.Awaiter)awaiter2;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r12d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj18 = default;
				bool flag3 = obj18 != null;
				awaiter3 = awaiter5;
				awaiter6 = (UniTask<PausePopup>.Awaiter)awaiter5;
				IntPtr intPtr = default;
				num12 = intPtr;
				awaiter4 = (UniTask.Awaiter)awaiter2;
				if (!flag3)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter5;
					nint num13 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v720 @ rbx_v4 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenPause_003Ed__10>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenPause_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num14 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1389 @ r9_v8 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
					object obj19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014D90");
					return;
				}
			}
			goto IL_09af;
			IL_09af:
			if (awaiter3 == (UniTask.Awaiter)(object)0)
			{
				goto IL_08a9;
			}
			UniTask task = awaiter3.task;
			int num15 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v454 @ r10_v6 (Cysharp.Threading.Tasks.UniTask)+126]");
			if ((nint)num15 >= (nint)0)
			{
				goto IL_0311;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v454 @ r10_v6 (Cysharp.Threading.Tasks.UniTask)+90]");
			object obj20 = 0;
			int num16 = num2;
			while (true)
			{
				object obj21 = num16 + num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v676 @ r8_v21+v703 @ rax_v58*8]");
				if (0 == (nint)typeof(IUniTaskSource))
				{
					break;
				}
				num16++;
				int num17 = num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v454 @ r10_v6 (Cysharp.Threading.Tasks.UniTask)+126]");
				if ((nint)num17 < (nint)0)
				{
					continue;
				}
				goto IL_0311;
			}
			object obj22 = num16 + num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v676 @ r8_v21+8+v992 @ rcx_v51*8]");
			object obj23 = (nint)0 + (nint)2;
			object obj24 = obj23 + 19;
			object obj25 = obj24 << 4;
			obj8 = obj25 + task;
			goto IL_0978;
			IL_07be:
			_003C_003E1__state = -2;
			_003Cpause_003E5__2 = pausePopup2;
			object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_03f3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r14_v14 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0412;
			IL_0412:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v799 @ rax_v77+8] (should have been resolved before IL gen)");
			awaiter6 = (UniTask<PausePopup>.Awaiter)cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num18 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1039 @ rcx_v72 (Il2CppMethodInfo)+38]");
			object obj27 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1039 @ rcx_v72 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v82+18]");
			object obj28 = 0;
			UniTask<PausePopup>.Awaiter awaiter7 = default;
			bool flag4 = awaiter7 == (UniTask<PausePopup>.Awaiter)(object)0;
			num12 = 0;
			num2 = 0;
			IntPtr intPtr2 = default;
			num = intPtr2;
			awaiter = awaiter7;
			UniTask<PausePopup>.Awaiter awaiter8 = default;
			awaiter2 = awaiter8;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rcx_v73+38]");
				object obj29 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rcx_v73+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1136 @ rax_v84+28]");
				object obj30 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1161 @ rax_v86+12D]");
				object obj31 = (nint)0 & (nint)1;
				bool flag5 = obj31 == null;
				object obj32 = !flag5;
				if (obj32 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj33 = default;
				bool flag6 = obj33 != null;
				awaiter6 = awaiter7;
				num12 = intPtr2;
				num2 = 0;
				num = intPtr2;
				awaiter = awaiter7;
				awaiter2 = awaiter8;
				if (!flag6)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter7;
					nint num19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v885 @ rbx_v19 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v885 @ rbx_v19 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenPause_003Ed__10>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenPause_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num20 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_0933;
			IL_08a9:
			UIPopup uIPopup = _003Cpause_003E5__2;
			if (!uIPopup.IsOpen__BackingField)
			{
				uIPopup.Show();
			}
			pausePopup2 = (PausePopup)num2;
			awaiter2 = (UniTask<PausePopup>.Awaiter)awaiter4;
			goto IL_07be;
			IL_0978:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v999 @ r8_v16+8]");
			awaiter6 = (UniTask<PausePopup>.Awaiter)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v999 @ r8_v16] (should have been resolved before IL gen)");
			num12 = (nint)typeof(IUniTaskSource);
			goto IL_08a9;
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

	private IInputService inputService;

	private IUIService uiService;

	private GameStateMachine gameStateMachine;

	private IBugReportService bugReportService;

	private void Construct(IInputService inputService, IUIService uiService, GameStateMachine gameStateMachine, IBugReportService bugReportService)
	{
		this.inputService = inputService;
		this.uiService = uiService;
		this.gameStateMachine = gameStateMachine;
		IBugReportService bugReportService2 = default;
		this.bugReportService = bugReportService2;
	}

	private void Update()
	{
		//IL_00b3: Expected I, but got Obj
		//IL_00bb: Expected I, but got Obj
		//IL_00cb: Expected Obj, but got I
		//IL_0107: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			if (obj2 != null)
			{
				bool flag = CloseTopMenu();
			}
		}
		else
		{
			if (CloseTopMenu())
			{
				return;
			}
			GameStateMachine gameStateMachine = this.gameStateMachine;
			IState state = gameStateMachine.CurrentState__BackingField;
			if (gameStateMachine.CurrentState__BackingField == null)
			{
				return;
			}
			nint num = (nint)typeof(LevelLoopState);
			nint num2 = (nint)state;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ rax_v11+FFFFFFF8+v239 @ rax_v10*8]");
				if (0 == (nint)typeof(LevelLoopState))
				{
					CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
					_003COpenPause_003Ed__10 stateMachine = default;
					asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				}
			}
		}
	}

	private void StepBackOrPause()
	{
		//IL_0051: Expected I, but got Obj
		//IL_0059: Expected I, but got Obj
		//IL_0069: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I
		if (CloseTopMenu())
		{
			return;
		}
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField == null)
		{
			return;
		}
		nint num = (nint)typeof(LevelLoopState);
		nint num2 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v7+FFFFFFF8+v94 @ rax_v6*8]");
			if (0 == (nint)typeof(LevelLoopState))
			{
				CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003COpenPause_003Ed__10 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
	}

	private bool CloseTopMenu()
	{
		//IL_0232: Expected I4, but got Obj
		//IL_0086: Expected I, but got Obj
		//IL_011e: Expected Obj, but got I
		//IL_00c4: Expected Obj, but got I
		//IL_00cd: Expected Obj, but got I4
		//IL_01e2: Expected Obj, but got I
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		if (TryClose<DebugMenuPopup>(UIElementId.DebugMenu) || TryClose<CrashReportPopup>(UIElementId.CrashReportPopup) || TryClose<ConfirmPopup>(UIElementId.ConfirmPopup) || TryClose<ConfirmPopup>(UIElementId.DemoQuitPopup) || TryClose<SettingsPopup>(UIElementId.SettingsPopup))
		{
			goto IL_01b2;
		}
		IUIService iUIService = uiService;
		object obj;
		if (uiService != null)
		{
			nint num = (nint)iUIService;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v3 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0104;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v3 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v335 @ r8_v8+v280 @ rax_v24*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v3 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0104;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v335 @ r8_v8+8+v334 @ rdx_v17*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rsi_v3 (Il2CppMethodInfo)+50]");
			object obj6 = num3 + 0;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0123;
		}
		goto IL_0224;
		IL_0224:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01b2:
		return true;
		IL_0104:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rsi_v3 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_0123;
		IL_0123:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v352 @ rax_v13+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		if ((bool)obj10)
		{
			if ((object)obj10 == null)
			{
				goto IL_0224;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ rax_v14 (UnityEngine.Object)+59]");
			if ((nint)0 != 0)
			{
				((UpgradeBoard)obj10).Close();
				goto IL_01b2;
			}
		}
		return TryClose<PausePopup>(UIElementId.PausePopup);
	}

	private bool TryClose<T>(UIElementId id) where T : UIPopup
	{
		//IL_01ff: Expected I4, but got Obj
		//IL_005e: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got I4
		//IL_01bd: Expected Obj, but got I
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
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
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r9_v2+v128 @ rax_v18*8]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r9_v2+8+v182 @ rdx_v9*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v3 (Il2CppMethodInfo)+50]");
			object obj6 = num3 + 0;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0103;
		}
		goto IL_01f1;
		IL_00e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v3 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_0103;
		IL_0103:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v200 @ rax_v6+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		if ((bool)obj10)
		{
			if ((object)obj10 == null)
			{
				goto IL_01f1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ rax_v7 (UnityEngine.Object)+59]");
			if ((nint)0 != 0)
			{
				((UIPopup)obj10).Hide();
				return true;
			}
		}
		return false;
		IL_01f1:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool TryCloseUpgradeBoard()
	{
		//IL_01a6: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_00a5: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0164: Expected Obj, but got I
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		IUIService iUIService = uiService;
		object obj;
		if (uiService != null)
		{
			nint num = (nint)iUIService;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_008b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v2+v105 @ rax_v17*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_008b;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v2+8+v160 @ rdx_v10*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdi_v2 (Il2CppMethodInfo)+50]");
			object obj6 = num3 + 0;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_00aa;
		}
		goto IL_0198;
		IL_00aa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v177 @ rax_v5+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		if ((bool)obj10)
		{
			if ((object)obj10 == null)
			{
				goto IL_0198;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ rax_v6 (UnityEngine.Object)+59]");
			if ((nint)0 != 0)
			{
				((UpgradeBoard)obj10).Close();
				return true;
			}
		}
		return false;
		IL_0198:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdi_v2 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00aa;
	}

	private UniTaskVoid OpenPause(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COpenPause_003Ed__10 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
