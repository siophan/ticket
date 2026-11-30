using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Endings;
using GameScripts.Services.TimeService;
using GameScripts.Services.UIService;
using GameScripts.TicketRooms;
using GameScripts.Vaults;

namespace GameScripts.Core.States;

public class LevelCompletedState : LevelFinishedState
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEnterAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelCompletedState _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_002b: Expected VT, but got I4
			//IL_003a: Expected I4, but got I8
			//IL_0043: Expected Obj, but got I4
			//IL_004c: Expected VT, but got I4
			//IL_0092: Expected VT, but got I4
			//IL_00a1: Expected I4, but got I8
			//IL_00aa: Expected VT, but got I4
			//IL_0345: Expected I4, but got I8
			//IL_0391: Invalid comparison between VT and I4
			//IL_01ac: Expected Obj, but got I
			//IL_02ff: Invalid comparison between VT and I4
			//IL_030e: Expected Obj, but got I4
			//IL_031f: Expected VT, but got I4
			//IL_0328: Expected VT, but got I4
			//IL_010f: Expected Obj, but got I4
			//IL_0120: Expected VT, but got I4
			//IL_0129: Expected VT, but got I4
			//IL_0157: Expected VT, but got Ref
			//IL_0165: Expected Ref, but got VT
			//IL_0358: Invalid comparison between VT and I4
			//IL_036f: Expected VT, but got I4
			//IL_0378: Expected VT, but got I4
			//IL_0257: Expected VT, but got I4
			//IL_0260: Expected VT, but got I4
			//IL_028e: Expected VT, but got Ref
			//IL_029c: Expected Ref, but got VT
			LevelCompletedState levelCompletedState = _003C_003E4__this;
			object obj;
			UniTask.Awaiter awaiter3 = default;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
			}
			else
			{
				UniTask.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				if (_003C_003E1__state == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_02a6;
				}
				LevelFinishedState._003CEnterAsync_003Ed__6 obj2 = default;
				obj2.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				obj = 1;
				UniTask.Awaiter awaiter4 = awaiter3;
				awaiter2 = (UniTask.Awaiter)0;
				awaiter = (UniTask.Awaiter)0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj3 = default;
					bool flag2 = obj3 != null;
					obj = 1;
					awaiter4 = awaiter3;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter = (UniTask.Awaiter)0;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v541 @ rax_v24+48]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ rax_v27+20]");
			if ((nint)0 == 0)
			{
				_003CShowDemoEnd_003Ed__6 obj5 = default;
				obj5.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				if (obj == null)
				{
				}
				bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter4 = awaiter3;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj6 = default;
					bool flag4 = obj6 != null;
					awaiter4 = awaiter3;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter = (UniTask.Awaiter)0;
					if (!flag4)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
				goto IL_02a6;
			}
			goto IL_0336;
			IL_02a6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0336;
			IL_0336:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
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

	[StructLayout((LayoutKind)3)]
	private struct _003CShowDemoEnd_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelCompletedState _003C_003E4__this;

		public CancellationToken cancellationToken;

		private TicketRoom _003Croom_003E5__2;

		private int _003CleftCount_003E5__3;

		private UniTask<DemoEndPopup>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Expected Obj, but got I
			//IL_0015: Expected Obj, but got I
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_004d: Expected VT, but got I4
			//IL_009a: Expected I4, but got I8
			//IL_0150: Expected I, but got Obj
			//IL_01e2: Expected Obj, but got I
			//IL_04c6: Invalid comparison between VT and I4
			//IL_0188: Expected Obj, but got I
			//IL_0221: Expected Obj, but got I
			//IL_04e7: Expected Obj, but got I4
			//IL_0519: Expected Obj, but got I
			//IL_0522: Invalid comparison between VT and I4
			//IL_0444: Expected Obj, but got I4
			//IL_0461: Expected Obj, but got I
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Expected Obj, but got Unknown
			//IL_0485: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Expected Obj, but got Unknown
			//IL_0278: Expected Obj, but got I
			//IL_02bf: Expected Obj, but got I
			//IL_02d5: Expected Obj, but got I
			//IL_02ef: Expected Obj, but got I4
			//IL_03dd: Invalid comparison between VT and I4
			LevelCompletedState levelCompletedState = _003C_003E4__this;
			TicketRoom ticketRoom;
			UniTask<DemoEndPopup>.Awaiter awaiter;
			object obj;
			UniTask<DemoEndPopup>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Core.States.LevelCompletedState+<ShowDemoEnd>d__6)+48]");
				obj = 0;
				_003C_003Eu__1 = (UniTask<DemoEndPopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				ticketRoom = null;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<DemoEndPopup>.Awaiter)0;
				goto IL_0553;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v32+28]");
			_003Croom_003E5__2 = (TicketRoom)0;
			CodeTicketDealer component = _003Croom_003E5__2.GetComponent<CodeTicketDealer>();
			int prizeTicketCount = component.PrizeTicketCount;
			TicketRoom ticketRoom2 = _003Croom_003E5__2;
			int num = prizeTicketCount - ticketRoom2.PaidTicketCount__BackingField;
			_003CleftCount_003E5__3 = num;
			IUIService uiFactory = levelCompletedState.uiFactory;
			nint num2 = 0;
			nint num3 = (nint)uiFactory;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v698 @ r10_v12 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_01c8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v698 @ r10_v12 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj2 = 0;
			int num4 = 0;
			while (true)
			{
				object obj3 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ r8_v15+v715 @ rax_v68*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v698 @ r10_v12 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_01c8;
			}
			object obj4 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ r8_v15+8+v770 @ rdx_v35*8]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r15_v12 (Il2CppMethodInfo)+50]");
			object obj5 = num6 + 0;
			object obj6 = obj5 + 19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num3;
			goto IL_01e7;
			IL_0553:
			DemoEndPopup result = awaiter.GetResult();
			levelCompletedState.demoEndPopup = result;
			TicketRoom ticketRoom3 = _003Croom_003E5__2;
			levelCompletedState.demoEndPopup.Show(ticketRoom3.PaidTicketCount__BackingField, _003CleftCount_003E5__3);
			_003C_003E1__state = -2;
			_003Croom_003E5__2 = ticketRoom;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_01c8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r15_v12 (Il2CppMethodInfo)+50]");
			obj2 = 0;
			goto IL_01e7;
			IL_01e7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v787 @ rax_v38+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v814 @ rcx_v31 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v814 @ rcx_v31 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<DemoEndPopup>.Awaiter awaiter4 = default;
			UniTask<DemoEndPopup>.Awaiter awaiter3 = awaiter4;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter3 = awaiter4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rax_v43+18]");
			object obj10 = 0;
			bool flag2 = awaiter3 == (UniTask<DemoEndPopup>.Awaiter)(object)0;
			ticketRoom = null;
			object obj11 = default;
			obj = obj11;
			awaiter = awaiter4;
			awaiter2 = awaiter3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v32+38]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v32+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v841 @ rax_v45+28]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v854 @ rax_v47+12D]");
				object obj14 = (nint)0 & (nint)1;
				bool flag3 = obj14 == null;
				object obj15 = !flag3;
				if (obj15 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj16 = default;
				bool flag4 = obj16 != null;
				ticketRoom = null;
				obj = obj11;
				awaiter = awaiter4;
				awaiter2 = awaiter3;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter4;
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ rdi_v12 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ rdi_v12 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CShowDemoEnd_003Ed__6>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CShowDemoEnd_003Ed__6, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_0553;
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

	private ITimeService timeService;

	private DemoEndPopup demoEndPopup;

	private bool isTimePaused;

	private void Construct(ITimeService timeService)
	{
		this.timeService = timeService;
	}

	protected unsafe override UniTask EnterAsync(CancellationToken cancellationToken)
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CEnterAsync_003Ed__4 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	protected override void OnExit()
	{
		if (demoEndPopup != null)
		{
			demoEndPopup.Hide();
			demoEndPopup = null;
		}
		if (isTimePaused)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			isTimePaused = false;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private unsafe UniTask ShowDemoEnd(CancellationToken cancellationToken)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CShowDemoEnd_003Ed__6 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void HideDemoEnd()
	{
		if (demoEndPopup != null)
		{
			demoEndPopup.Hide();
			demoEndPopup = null;
		}
	}

	private void ResumeTime()
	{
		if (isTimePaused)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			isTimePaused = false;
		}
	}

	public LevelCompletedState()
	{
		base.OnExit();
	}

	private unsafe UniTask _003C_003En__0(CancellationToken cancellationToken)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		LevelFinishedState._003CEnterAsync_003Ed__6 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}
}
