using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Services.VibrationsService;
using GameScripts.UI.Windows;
using GameScripts.UI.Windows.FailWindow;

namespace GameScripts.Core.States;

public class LevelFailedState : LevelFinishedState
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEnterAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelFailedState _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<FailWindow>.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0542: Expected VT, but got I4
			//IL_0551: Expected I4, but got I8
			//IL_0564: Expected VT, but got I4
			//IL_0576: Expected Obj, but got I4
			//IL_0026: Expected Obj, but got I4
			//IL_01ff: Expected VT, but got I4
			//IL_020e: Expected I4, but got I8
			//IL_0221: Expected VT, but got I4
			//IL_023f: Expected Obj, but got I
			//IL_0120: Expected Obj, but got I
			//IL_012b: Expected VT, but got I4
			//IL_0140: Expected I4, but got I8
			//IL_0153: Expected VT, but got I4
			//IL_02da: Expected Obj, but got I
			//IL_0825: Invalid comparison between VT and I4
			//IL_0849: Expected VT, but got Obj
			//IL_0289: Expected Obj, but got I
			//IL_0319: Expected Obj, but got I
			//IL_07e3: Expected Obj, but got I4
			//IL_0190: Expected Obj, but got I
			//IL_01a0: Expected Obj, but got I
			//IL_0624: Expected VT, but got Obj
			//IL_0360: Expected Obj, but got I
			//IL_0369: Invalid comparison between VT and I4
			//IL_06e6: Expected Obj, but got I4
			//IL_0703: Expected Obj, but got I
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0711: Expected Obj, but got Unknown
			//IL_01d5: Expected I4, but got I8
			//IL_0768: Invalid comparison between VT and I4
			//IL_077f: Expected VT, but got I4
			//IL_0788: Expected VT, but got I4
			//IL_079a: Expected Obj, but got I4
			//IL_03a5: Expected Obj, but got I
			//IL_07c2: Invalid comparison between VT and I4
			//IL_0685: Invalid comparison between VT and I4
			//IL_03ec: Expected Obj, but got I
			//IL_0402: Expected Obj, but got I
			//IL_041c: Expected Obj, but got I4
			//IL_00af: Expected VT, but got I4
			//IL_00b8: Expected VT, but got I4
			//IL_00ca: Expected Obj, but got I4
			//IL_00f8: Expected VT, but got Ref
			//IL_0106: Expected Ref, but got VT
			//IL_04d3: Invalid comparison between VT and I4
			object obj = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			int num;
			UniTask<FailWindow>.Awaiter awaiter4;
			UniTask.Awaiter awaiter2 = default;
			object obj5;
			UniTask.Awaiter awaiter6;
			UniTask.Awaiter awaiter;
			object obj3;
			UniTask<FailWindow>.Awaiter awaiter5;
			if (!flag)
			{
				object obj2 = _003C_003E1__state - 1;
				UniTask.Awaiter awaiter3;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__1;
					awaiter3 = (UniTask.Awaiter)0;
					num = 0;
					goto IL_0857;
				}
				if ((nint)obj2 == 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Core.States.LevelFailedState+<EnterAsync>d__3)+48]");
					obj3 = 0;
					_003C_003Eu__2 = (UniTask<FailWindow>.Awaiter)0;
					_ = 0;
					_003C_003E1__state = -1;
					awaiter4 = _003C_003Eu__2;
					awaiter5 = (UniTask<FailWindow>.Awaiter)0;
					goto IL_0805;
				}
				LevelFinishedState._003CEnterAsync_003Ed__6 obj4 = default;
				obj4.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				bool flag2 = awaiter2 == (UniTask.Awaiter)(object)0;
				awaiter6 = awaiter2;
				awaiter3 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter7 = (UniTask.Awaiter)0;
				num = 0;
				obj5 = 1;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj6 = default;
					bool flag3 = obj6 != null;
					awaiter6 = awaiter2;
					awaiter3 = (UniTask.Awaiter)0;
					awaiter7 = (UniTask.Awaiter)0;
					num = 0;
					obj5 = 1;
					if (!flag3)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter2;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
			}
			else
			{
				UniTask.Awaiter awaiter7 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
				UniTask.Awaiter awaiter3 = (UniTask.Awaiter)0;
				num = 0;
				obj5 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			TimeSpan delayTimeSpan = TimeSpan.FromSeconds(0.5);
			if (obj5 == null)
			{
			}
			CancellationToken cancellationToken = default;
			bool cancelImmediately = default;
			UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
			bool flag4 = awaiter2 == (UniTask.Awaiter)(object)0;
			PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update;
			awaiter6 = awaiter2;
			awaiter = (UniTask.Awaiter)uniTask.source;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj7 = default;
				bool flag5 = obj7 != null;
				playerLoopTiming = PlayerLoopTiming.Update;
				awaiter6 = awaiter2;
				awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag5)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter2;
					nint num2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ rbx_v9 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CEnterAsync_003Ed__3>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CEnterAsync_003Ed__3, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			goto IL_0857;
			IL_0805:
			FailWindow result = awaiter4.GetResult();
			Action value = ((LevelFailedState)obj).FailWindowOnContinueClicked;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r13_v1 (System.Object)+48]");
			((RunFinishedWindow)0).OnContinueClicked += value;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r13_v1 (System.Object)+48]");
			object obj8 = 0;
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1167 @ rdx_v22+1A0] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_02df:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1028 @ rax_v6+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1136 @ rcx_v11 (Il2CppMethodInfo)+38]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1136 @ rcx_v11 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v356 @ rax_v11+18]");
			object obj11 = 0;
			UniTask<FailWindow>.Awaiter awaiter8 = default;
			bool flag6 = awaiter8 == (UniTask<FailWindow>.Awaiter)(object)0;
			awaiter4 = awaiter8;
			object obj12 = default;
			obj3 = obj12;
			UniTask<FailWindow>.Awaiter awaiter9 = default;
			awaiter5 = awaiter9;
			if (!flag6)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rcx_v12+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rcx_v12+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1211 @ rax_v13+28]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1241 @ rax_v15+12D]");
				object obj15 = (nint)0 & (nint)1;
				bool flag7 = obj15 == null;
				object obj16 = !flag7;
				if (obj16 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj17 = default;
				bool flag8 = obj17 != null;
				awaiter4 = awaiter8;
				obj3 = obj12;
				awaiter5 = awaiter9;
				if (!flag8)
				{
					_003C_003E1__state = 2;
					_003C_003Eu__2 = awaiter8;
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rbx_v5 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CEnterAsync_003Ed__3>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CEnterAsync_003Ed__3, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_0805;
			IL_02c0:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ rdi_v2 (Il2CppMethodInfo)+50]");
			object obj18 = 0;
			goto IL_02df;
			IL_0857:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r13_v1 (System.Object)+28]");
			object obj19 = 0;
			nint num6 = 0;
			object obj20 = obj19;
			int num7 = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ r9_v2+126]");
			if ((nint)num7 >= (nint)0)
			{
				goto IL_02c0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ r9_v2+90]");
			obj18 = 0;
			while (true)
			{
				object obj21 = num + num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1009 @ r8_v2+v829 @ rax_v35*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num++;
				int num8 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ r9_v2+126]");
				if ((nint)num8 < (nint)0)
				{
					continue;
				}
				goto IL_02c0;
			}
			object obj22 = num + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1009 @ r8_v2+8+v1011 @ rdx_v16*8]");
			nint num9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ rdi_v2 (Il2CppMethodInfo)+50]");
			object obj23 = num9 + 0;
			object obj24 = obj23 + 19;
			object obj25 = obj24 << 4;
			object obj26 = obj25 + obj20;
			goto IL_02df;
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

	private IVibrationsService vibrationsService;

	private FailWindow failWindow;

	private void Construct(IVibrationsService vibrationsService)
	{
		this.vibrationsService = vibrationsService;
	}

	protected unsafe override UniTask EnterAsync(CancellationToken cancellationToken)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CEnterAsync_003Ed__3 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	protected override void OnExit()
	{
		if (failWindow != null)
		{
			Action value = FailWindowOnContinueClicked;
			failWindow.OnContinueClicked -= value;
			failWindow = null;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void UnsubscribeFromFailWindow()
	{
		if (failWindow != null)
		{
			Action value = FailWindowOnContinueClicked;
			failWindow.OnContinueClicked -= value;
			failWindow = null;
		}
	}

	private void FailWindowOnContinueClicked()
	{
		LevelLoadingState state = gameStateMachine.GetState<LevelLoadingState>();
		state.CurrentLevelLoadingAction__BackingField = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
		gameStateMachine.Enter<LevelLoadingState>();
	}

	public LevelFailedState()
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
