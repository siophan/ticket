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
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class CrashReportOffer : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003COffer_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CrashReportOffer _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<CrashReportPopup>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00ae: Expected I, but got Obj
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_0140: Expected Obj, but got I
			//IL_00e6: Expected Obj, but got I
			//IL_0065: Expected I4, but got I8
			//IL_0070: Expected Obj, but got Ref
			//IL_0189: Expected Obj, but got I
			//IL_043b: Expected Obj, but got I4
			//IL_046d: Expected Obj, but got I
			//IL_0476: Invalid comparison between VT and I4
			//IL_03b7: Expected Obj, but got I4
			//IL_03d4: Expected Obj, but got I
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Expected Obj, but got Unknown
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Expected Obj, but got Unknown
			//IL_01e0: Expected Obj, but got I
			//IL_0227: Expected Obj, but got I
			//IL_023d: Expected Obj, but got I
			//IL_0257: Expected Obj, but got I4
			//IL_0350: Invalid comparison between VT and I4
			CrashReportOffer crashReportOffer = _003C_003E4__this;
			UniTask<CrashReportPopup>.Awaiter awaiter;
			nint num;
			UniTask<CrashReportPopup>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.DebugMenu.Report.CrashReportOffer+<Offer>d__7)+30]");
				num = 0;
				_003C_003Eu__1 = (UniTask<CrashReportPopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<CrashReportPopup>.Awaiter)0;
				goto IL_04a8;
			}
			crashReportOffer.isOffered = true;
			IUIService uiService = crashReportOffer.uiService;
			nint num2 = 0;
			nint num3 = (nint)uiService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v5 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0126;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v5 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			int num4 = 0;
			while (true)
			{
				object obj2 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ r8_v5+v298 @ rax_v44*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v5 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0126;
			}
			object obj3 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ r8_v5+8+v414 @ rdx_v22*8]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rsi_v5 (Il2CppMethodInfo)+50]");
			object obj4 = num6 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num3;
			goto IL_0145;
			IL_04a8:
			CrashReportPopup result = awaiter.GetResult();
			result.Show();
			_003C_003E1__state = -2;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0126:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rsi_v5 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0145;
			IL_0145:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v431 @ rax_v14+8] (should have been resolved before IL gen)");
			UniTask<CrashReportPopup>.Awaiter awaiter3 = (UniTask<CrashReportPopup>.Awaiter)cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ rcx_v16 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ rcx_v16 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<CrashReportPopup>.Awaiter awaiter5 = default;
			UniTask<CrashReportPopup>.Awaiter awaiter4 = awaiter5;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter4 = awaiter5;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v19+18]");
			object obj10 = 0;
			bool flag2 = awaiter4 == (UniTask<CrashReportPopup>.Awaiter)(object)0;
			nint num8 = 0;
			IntPtr intPtr = default;
			num = intPtr;
			awaiter = awaiter5;
			awaiter2 = awaiter4;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rcx_v17+38]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rcx_v17+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v492 @ rax_v21+28]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v505 @ rax_v23+12D]");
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
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rdi_v7 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rdi_v7 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COffer_003Ed__7>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COffer_003Ed__7, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_04a8;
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

	private IBugReportService bugReportService;

	private IUIService uiService;

	private GameStateMachine gameStateMachine;

	private bool isOffered;

	private void Construct(IBugReportService bugReportService, IUIService uiService, GameStateMachine gameStateMachine)
	{
		this.bugReportService = bugReportService;
		this.uiService = uiService;
		this.gameStateMachine = gameStateMachine;
	}

	private void Update()
	{
		//IL_009a: Expected I, but got Obj
		//IL_00a2: Expected I, but got Obj
		//IL_00b2: Expected Obj, but got I
		//IL_0126: Expected I, but got Obj
		//IL_0136: Expected Obj, but got I
		//IL_00ee: Expected Obj, but got I
		//IL_0172: Expected Obj, but got I
		if (isOffered)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r8_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r9_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r8_v3 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r9_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rax_v18+FFFFFFF8+v219 @ rax_v6*8]");
			if (0 == (nint)typeof(MainMenuState))
			{
				goto IL_019f;
			}
		}
		nint num4 = (nint)typeof(LevelLoopState);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rdx_v13 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r9_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rdx_v13 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num5 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r9_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v17+FFFFFFF8+v72 @ rax_v16*8]");
			if (0 == (nint)typeof(LevelLoopState))
			{
				goto IL_019f;
			}
			return;
		}
		return;
		IL_019f:
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COffer_003Ed__7 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private bool IsTimeToOffer()
	{
		//IL_01b5: Expected I4, but got Obj
		//IL_008e: Expected I, but got Obj
		//IL_0096: Expected I, but got Obj
		//IL_00a6: Expected Obj, but got I
		//IL_011a: Expected I, but got Obj
		//IL_012a: Expected Obj, but got I
		//IL_00e2: Expected Obj, but got I
		//IL_0166: Expected Obj, but got I
		if (bugReportService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool flag = default;
			if (!flag)
			{
				return flag;
			}
			GameStateMachine gameStateMachine = this.gameStateMachine;
			if ((object)this.gameStateMachine != null)
			{
				IState state = gameStateMachine.CurrentState__BackingField;
				if (gameStateMachine.CurrentState__BackingField != null)
				{
					nint num = (nint)typeof(MainMenuState);
					nint num2 = (nint)state;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v4 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r9_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v4 (Il2CppClass<GameScripts.Core.States.MainMenuState>)+128]");
					if (num3 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r9_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ rax_v14+FFFFFFF8+v158 @ rax_v8*8]");
						if (0 == (nint)typeof(MainMenuState))
						{
							goto IL_0193;
						}
					}
					nint num4 = (nint)typeof(LevelLoopState);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rdx_v8 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r9_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rdx_v8 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
					if (num5 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r9_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
						object obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rax_v13+FFFFFFF8+v173 @ rax_v12*8]");
						if (0 == (nint)typeof(LevelLoopState))
						{
							goto IL_0193;
						}
					}
				}
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0193:
		return true;
	}

	private UniTaskVoid Offer(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COffer_003Ed__7 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
