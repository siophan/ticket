using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SaveGameService;
using GameScripts.Services.UpdateProvider;
using UnityEngine;
using UnityEngine.Profiling;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;

public class CubequadAnalyticsClient
{
	private struct LoggedError
	{
		public readonly LogType Type;

		public readonly string Message;

		public readonly string Where;

		public LoggedError(LogType type, string message, string where)
		{
			//IL_0038: Expected I, but got Obj
			//IL_0048: Expected Obj, but got I
			//IL_005b: Expected I, but got Obj
			//IL_006b: Expected Obj, but got I
			Type = type;
			string text = default;
			object message2 = default;
			if (text == null)
			{
				nint num = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ rax_v6 (Il2CppClass<System.String>)+98]");
				message2 = 0;
			}
			Message = (string)message2;
			bool flag = where != null;
			string text2 = where;
			if (!flag)
			{
				nint num2 = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v5 (Il2CppClass<System.String>)+98]");
				object obj = 0;
				text2 = (string)obj;
			}
			Where = text2;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CRunLoop_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CubequadAnalyticsClient _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_008f: Expected Obj, but got I4
			//IL_0098: Expected Obj, but got I4
			//IL_00a1: Expected Obj, but got I4
			//IL_00a6: Expected VT, but got Ref
			//IL_0021: Expected VT, but got I4
			//IL_0030: Expected I4, but got I8
			//IL_0039: Expected Obj, but got I4
			//IL_0042: Expected Obj, but got I4
			//IL_004b: Expected Obj, but got I4
			//IL_0054: Expected VT, but got I4
			//IL_0068: Expected Obj, but got VT
			//IL_006d: Expected VT, but got Ref
			//IL_0381: Expected VT, but got Ref
			//IL_038a: Expected Ref, but got VT
			//IL_00c9: Expected VT, but got I4
			//IL_00d8: Expected I4, but got I8
			//IL_00e1: Expected Obj, but got I4
			//IL_00ea: Expected Obj, but got I4
			//IL_00f3: Expected Obj, but got I4
			//IL_00fc: Expected VT, but got I4
			//IL_010b: Expected VT, but got Ref
			//IL_0474: Expected I4, but got I8
			//IL_046f: Expected native int or pointer, but got VT
			//IL_047f: Expected Obj, but got Ref
			//IL_013e: Expected Obj, but got I4
			//IL_0183: Expected Obj, but got I4
			//IL_0293: Expected Obj, but got I4
			//IL_0196: Expected Obj, but got I4
			//IL_0434: Invalid comparison between VT and I4
			//IL_044c: Expected I4, but got VT
			//IL_0454: Expected VT, but got Obj
			//IL_040d: Invalid comparison between VT and I4
			//IL_0222: Expected VT, but got Ref
			//IL_02d5: Expected I4, but got VT
			//IL_02dd: Expected VT, but got Obj
			//IL_02f4: Expected native int or pointer, but got VT
			//IL_030e: Expected VT, but got Ref
			//IL_031c: Expected Ref, but got VT
			//IL_01f4: Expected VT, but got Ref
			//IL_0202: Expected Ref, but got VT
			CubequadAnalyticsClient cubequadAnalyticsClient = _003C_003E4__this;
			object obj;
			object obj2;
			object obj3;
			UniTask.Awaiter awaiter2 = default;
			IUniTaskSource uniTaskSource;
			_003CRunLoop_003Ed__87 obj4;
			UniTask.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				obj2 = 0;
				obj3 = 0;
				awaiter = (UniTask.Awaiter)0;
				awaiter2 = _003C_003Eu__1;
				uniTaskSource = (IUniTaskSource)_003C_003Eu__1;
				obj4 = (_003CRunLoop_003Ed__87)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				goto IL_0367;
			}
			bool flag = _003C_003E1__state != 1;
			obj = 0;
			obj2 = 0;
			obj3 = 0;
			obj4 = (_003CRunLoop_003Ed__87)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (flag)
			{
				goto IL_0110;
			}
			UniTask.Awaiter awaiter3 = _003C_003Eu__1;
			_003C_003Eu__1 = (UniTask.Awaiter)0;
			_003C_003E1__state = -1;
			obj = 0;
			obj2 = 0;
			obj3 = 0;
			awaiter = (UniTask.Awaiter)0;
			awaiter2 = _003C_003Eu__1;
			obj4 = (_003CRunLoop_003Ed__87)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			goto IL_0326;
			IL_0110:
			if (obj3 == null)
			{
				obj3 = 1;
			}
			CancellationToken cancellationToken = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			UniTask.Awaiter awaiter4;
			PlayerLoopTiming playerLoopTiming;
			if (!((CancellationToken*)cancellationToken)->IsCancellationRequested)
			{
				CubequadAnalyticsConfig config = cubequadAnalyticsClient.config;
				if (obj2 == null)
				{
					obj2 = 1;
				}
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(config.HeartbeatSeconds__BackingField);
				if (obj == null)
				{
					obj = 1;
				}
				CancellationToken cancellationToken2 = default;
				bool cancelImmediately = default;
				uniTaskSource = UniTask.Delay(delayTimeSpan, DelayType.Realtime, PlayerLoopTiming.Update, cancellationToken2, cancelImmediately).source;
				if (awaiter2 != (UniTask.Awaiter)(object)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj5 = default;
					if (obj5 == null)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter2;
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				awaiter4 = awaiter2;
				playerLoopTiming = PlayerLoopTiming.Update;
				obj4 = (_003CRunLoop_003Ed__87)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				goto IL_0367;
			}
			((_003CRunLoop_003Ed__87*)(nint)obj4)->_003C_003E1__state = -2;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0326:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0110;
			IL_0367:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			cubequadAnalyticsClient.TrackHeartbeat(isFinal: false);
			cubequadAnalyticsClient.queue.Save();
			UniTask uniTask = cubequadAnalyticsClient.SendWaiting(isIgnoringDelay: false, this.cancellationToken);
			if (obj == null)
			{
				obj = 1;
			}
			bool flag2 = awaiter2 == (UniTask.Awaiter)(object)0;
			awaiter4 = awaiter2;
			playerLoopTiming = (PlayerLoopTiming)this.cancellationToken;
			awaiter3 = (UniTask.Awaiter)uniTaskSource;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj7 = default;
				bool flag3 = obj7 != null;
				awaiter4 = awaiter2;
				playerLoopTiming = (PlayerLoopTiming)this.cancellationToken;
				awaiter3 = (UniTask.Awaiter)uniTaskSource;
				if (!flag3)
				{
					((_003CRunLoop_003Ed__87*)(nint)obj4)->_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter2;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			goto IL_0326;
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
	private struct _003CSendBeforeQuitting_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CubequadAnalyticsClient _003C_003E4__this;

		private CancellationTokenSource _003Chold_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0105: Expected VT, but got I
			//IL_0121: Expected Obj, but got I4
			//IL_012a: Expected Obj, but got I4
			//IL_013a: Expected VT, but got I
			//IL_0147: Expected Obj, but got I8
			//IL_017c: Expected VT, but got I
			//IL_0198: Expected Obj, but got I4
			//IL_01a8: Expected VT, but got I
			//IL_01b5: Expected Obj, but got I8
			//IL_0070: Expected VT, but got Obj
			//IL_0209: Expected Obj, but got I
			//IL_0383: Expected Obj, but got I
			//IL_00a9: Expected F8, but got I
			//IL_0680: Expected Obj, but got Ref
			//IL_00c7: Expected Obj, but got I
			//IL_00d0: Expected VT, but got I4
			//IL_05af: Invalid comparison between VT and I4
			//IL_05be: Expected Obj, but got I4
			//IL_05db: Expected VT, but got Obj
			//IL_051f: Expected VT, but got I
			//IL_0607: Invalid comparison between VT and I4
			//IL_026a: Expected Obj, but got I4
			//IL_0287: Expected VT, but got Obj
			//IL_02b1: Expected VT, but got Ref
			//IL_02c2: Expected Ref, but got VT
			//IL_0449: Expected VT, but got Ref
			//IL_045a: Expected Ref, but got VT
			CubequadAnalyticsClient cubequadAnalyticsClient = _003C_003E4__this;
			if (_003C_003E1__state > 1)
			{
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				_003Chold_003E5__2 = cancellationTokenSource;
			}
			object obj = default;
			if ((nint)obj > 1)
			{
				if (_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				_003CSendBeforeQuitting_003Ed__93 obj2 = (_003CSendBeforeQuitting_003Ed__93)cubequadAnalyticsClient.config;
				if ((object)cubequadAnalyticsClient.config == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rcx_v55 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsClient+<SendBeforeQuitting>d__93)+48]");
				TimeSpan delay = TimeSpan.FromSeconds(0.0);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
				((CancellationTokenSource)0).CancelAfter(delay);
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
			}
			object obj3 = default;
			object obj4;
			UniTask.Awaiter awaiter3 = default;
			CubequadAnalyticsClient CS_0024_003C_003E8__locals2 = default;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = default;
			ref _003CSendBeforeQuitting_003Ed__93 reference = default;
			if (obj3 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+20]");
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				_ = 0;
				reference = ref *(_003CSendBeforeQuitting_003Ed__93*)4294967295L;
				obj4 = 0;
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+20]");
				awaiter3 = (UniTask.Awaiter)0;
				obj3 = 4294967295L;
			}
			else
			{
				UniTask.Awaiter awaiter2;
				if ((nint)obj3 == 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+20]");
					awaiter2 = (UniTask.Awaiter)0;
					_ = 0;
					reference = ref *(_003CSendBeforeQuitting_003Ed__93*)4294967295L;
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+20]");
					awaiter3 = (UniTask.Awaiter)0;
					obj3 = 4294967295L;
					goto IL_04db;
				}
				Func<bool> predicate = () => !CS_0024_003C_003E8__locals2.isSending;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
				CancellationToken token = ((CancellationTokenSource)0).Token;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, token, cancelImmediately);
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				obj4 = 1;
				CancellationToken cancellationToken = token;
				UniTask.Awaiter awaiter = awaiter3;
				awaiter2 = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj6 = default;
					bool flag2 = obj6 != null;
					obj4 = 1;
					cancellationToken = token;
					awaiter = awaiter3;
					awaiter2 = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						reference = ref *(_003CSendBeforeQuitting_003Ed__93*)null;
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
						((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref reference);
						asyncUniTaskVoidMethodBuilder2.AwaitUnsafeOnCompleted(ref awaiter3, ref reference);
						if (0 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
							if ((nint)0 != 0)
							{
								Type typeFromHandle = typeof(IDisposable);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
								((AsyncUniTaskVoidMethodBuilder*)null)->AwaitUnsafeOnCompleted(ref *(UniTask.Awaiter*)typeFromHandle, ref *(_003CSendBeforeQuitting_003Ed__93*)null);
							}
						}
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
				CancellationToken token2 = ((CancellationTokenSource)0).Token;
				if (CS_0024_003C_003E8__locals2 != null)
				{
					UniTask uniTask2 = CS_0024_003C_003E8__locals2.SendWaiting(isIgnoringDelay: true, token2);
					if (obj4 == null)
					{
					}
					bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
					CancellationToken cancellationToken = token2;
					UniTask.Awaiter awaiter = awaiter3;
					if (!flag3)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
						object obj7 = default;
						bool flag4 = obj7 != null;
						cancellationToken = token2;
						awaiter = awaiter3;
						if (!flag4)
						{
							reference = ref *(_003CSendBeforeQuitting_003Ed__93*)1;
							AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
							((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref reference);
							asyncUniTaskVoidMethodBuilder2.AwaitUnsafeOnCompleted(ref awaiter3, ref reference);
							if (1 < 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
								if ((nint)0 != 0)
								{
									Type typeFromHandle2 = typeof(IDisposable);
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
									((AsyncUniTaskVoidMethodBuilder*)null)->AwaitUnsafeOnCompleted(ref *(UniTask.Awaiter*)typeFromHandle2, ref *(_003CSendBeforeQuitting_003Ed__93*)null);
								}
							}
							return;
						}
					}
					goto IL_04db;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_04db:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA160");
			if ((nint)obj3 < 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ stack_8_v2 (<SendBeforeQuitting>d__93&)+18]");
					UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
			}
			ref _003CSendBeforeQuitting_003Ed__93 reference2 = ref *(_003CSendBeforeQuitting_003Ed__93*)4294967294L;
			_ = 0;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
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

	[StructLayout((LayoutKind)3)]
	private struct _003CSendWaiting_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CubequadAnalyticsClient _003C_003E4__this;

		public bool isIgnoringDelay;

		public CancellationToken cancellationToken;

		private CubequadSessionEvents _003Cbatch_003E5__2;

		private UniTask<CubequadAnalyticsSender.Outcome>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0afb: Expected Obj, but got I4
			//IL_0ceb: Expected Obj, but got I4
			//IL_0cf9: Expected Obj, but got I4
			//IL_0cfe: Expected VT, but got Ref
			//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b2b: Expected VT, but got Unknown
			//IL_0b34: Expected Ref, but got VT
			//IL_010e: Expected VT, but got I4
			//IL_011d: Expected I4, but got I8
			//IL_0126: Expected Obj, but got I4
			//IL_0134: Expected Obj, but got I4
			//IL_0141: Expected I4, but got I8
			//IL_0152: Expected VT, but got Ref
			//IL_015c: Expected VT, but got Ref
			//IL_0b56: Expected Obj, but got Ref
			//IL_045a: Invalid comparison between VT and I4
			//IL_0b18: Expected I4, but got I8
			//IL_018f: Expected Obj, but got I4
			//IL_0d1a: Invalid comparison between VT and I4
			//IL_08d7: Expected Obj, but got Ref
			//IL_01c1: Expected Obj, but got I
			//IL_04b4: Expected VT, but got I
			//IL_04ca: Expected Obj, but got I
			//IL_04e4: Expected Obj, but got I4
			//IL_04ec: Expected I4, but got VT
			//IL_09d8: Expected I4, but got VT
			//IL_09d8: Expected I4, but got Obj
			//IL_09d8: Expected Obj, but got I4
			//IL_051c: Expected I4, but got VT
			//IL_009b: Expected Obj, but got I4
			//IL_0a8f: Expected VT, but got Obj
			//IL_0503: Expected Ref, but got VT
			//IL_078a: Expected Obj, but got I
			//IL_0b93: Expected Obj, but got I
			//IL_07bc: Expected Obj, but got I
			//IL_0671: Expected Obj, but got I
			//IL_00ea: Expected Obj, but got I4
			//IL_0bcb: Expected native int or pointer, but got VT
			//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bde: Expected VT, but got Unknown
			//IL_0bfa: Expected Obj, but got I4
			//IL_0853: Expected F8, but got I
			//IL_0853: Expected F8, but got I
			//IL_024e: Expected VT, but got Obj
			//IL_06c4: Expected Obj, but got I
			//IL_05e4: Expected Obj, but got I4
			//IL_08ca: Expected VT, but got Ref
			//IL_0409: Expected VT, but got Obj
			//IL_0409: Expected Obj, but got I
			//IL_0409: Expected Obj, but got Ref
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Expected Obj, but got Unknown
			//IL_0713: Expected Obj, but got I
			//IL_0432: Expected Obj, but got I4
			//IL_0920: Expected native int or pointer, but got VT
			//IL_092e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0933: Expected VT, but got Unknown
			//IL_0944: Expected Ref, but got VT
			//IL_0944: Expected Ref, but got VT
			//IL_074d: Expected native int or pointer, but got VT
			//IL_0951: Expected Obj, but got Ref
			//IL_0cc2: Expected VT, but got I4
			//IL_0979: Expected Obj, but got Ref
			CubequadAnalyticsClient cubequadAnalyticsClient = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj = 0;
			if (!flag)
			{
				if (cubequadAnalyticsClient.isSending || !cubequadAnalyticsClient.IsActive || !cubequadAnalyticsClient.isSendingEnabled)
				{
					goto IL_0157;
				}
				bool flag2 = isIgnoringDelay;
				obj = 0;
				if (!flag2)
				{
					DateTime utcNow = DateTime.UtcNow;
					if (utcNow < cubequadAnalyticsClient.nextSendUtc)
					{
						goto IL_0157;
					}
					obj = 1;
				}
				cubequadAnalyticsClient.isSending = true;
			}
			int num = default;
			bool flag3 = num != 0;
			object obj2 = 0;
			CubequadSessionEvents cubequadSessionEvents = null;
			object obj3 = 0;
			_003CSendWaiting_003Ed__90 obj4 = (_003CSendWaiting_003Ed__90)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (flag3)
			{
				goto IL_0161;
			}
			_003C_003Eu__1 = (UniTask<CubequadAnalyticsSender.Outcome>.Awaiter)0;
			_003C_003E1__state = -1;
			obj2 = 0;
			cubequadSessionEvents = null;
			obj3 = 0;
			num = -1;
			UniTask<CubequadAnalyticsSender.Outcome>.Awaiter awaiter = _003C_003Eu__1;
			obj4 = (_003CSendWaiting_003Ed__90)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			goto IL_0449;
			IL_0161:
			if (obj3 == null)
			{
				obj3 = 1;
			}
			CancellationToken cancellationToken = (CancellationToken)(obj4 + 40);
			bool isCancellationRequested = ((CancellationToken*)cancellationToken)->IsCancellationRequested;
			DateTime dateTime = (DateTime)cancellationToken;
			CubequadSessionEvents cubequadSessionEvents2 = default;
			_003CSendWaiting_003Ed__90 obj7 = default;
			if (!isCancellationRequested)
			{
				if (cubequadSessionEvents2 == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+58]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+58]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				CubequadSessionEvents cubequadSessionEvents3 = cubequadSessionEvents;
				CubequadSessionEvents cubequadSessionEvents5 = default;
				CubequadSessionEvents cubequadSessionEvents7;
				int num3;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r13_v7+20]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r13_v7+20]");
					if ((nint)0 != 0)
					{
						CubequadSessionEvents cubequadSessionEvents4 = cubequadSessionEvents3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1889 @ rax_v52+18]");
						if ((nint)cubequadSessionEvents4 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							bool flag4 = cubequadSessionEvents5 == null;
							cubequadSessionEvents = cubequadSessionEvents5;
							if (!flag4)
							{
								cancellationToken = (CancellationToken)cubequadSessionEvents5.events;
								bool flag5 = cubequadSessionEvents5.events == null;
								cubequadSessionEvents = cubequadSessionEvents5;
								if (!flag5)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1336 @ rcx_v65 (System.Threading.CancellationToken)+18]");
									if ((nint)0 == 0)
									{
										cubequadSessionEvents3 = (CubequadSessionEvents)(cubequadSessionEvents3 + 1);
										continue;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+F0]");
									nint num2 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1336 @ rcx_v65 (System.Threading.CancellationToken)+18]");
									int count = Math.Min((int)num2, 0);
									CubequadSessionEvents cubequadSessionEvents6 = new CubequadSessionEvents();
									bool flag6 = cubequadSessionEvents6 == null;
									cubequadSessionEvents = cubequadSessionEvents5;
									if (!flag6)
									{
										cubequadSessionEvents6.envelope = cubequadSessionEvents5.envelope;
										bool flag7 = cubequadSessionEvents5.events == null;
										cubequadSessionEvents = cubequadSessionEvents5;
										if (!flag7)
										{
											List<CubequadEvent> range = cubequadSessionEvents5.events.GetRange(0, count);
											cubequadSessionEvents6.events = range;
											cubequadSessionEvents7 = cubequadSessionEvents6;
											num3 = 0;
											break;
										}
										throw new NullReferenceException();
									}
									throw new NullReferenceException();
								}
								throw new NullReferenceException();
							}
							throw new NullReferenceException();
						}
						cubequadSessionEvents7 = null;
						num3 = 0;
						break;
					}
					throw new NullReferenceException();
				}
				System.Runtime.CompilerServices.Unsafe.Write(&((_003CSendWaiting_003Ed__90*)(nint)obj7)->_003Cbatch_003E5__2, cubequadSessionEvents7);
				dateTime = (DateTime)(obj7 + 48);
				bool flag8 = obj7._003Cbatch_003E5__2 == null;
				cubequadSessionEvents = (CubequadSessionEvents)num3;
				if (!flag8)
				{
					bool flag9 = cubequadSessionEvents2 == null;
					cancellationToken = (CancellationToken)dateTime;
					if (!flag9)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+60]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+60]");
							object obj8 = default;
							UniTask<CubequadAnalyticsSender.Outcome> uniTask = ((CubequadAnalyticsSender)(&obj8)).Send((CubequadSessionEvents)0, (CancellationToken)obj7._003Cbatch_003E5__2);
							bool isCompleted = awaiter.IsCompleted;
							bool flag10 = !isCompleted;
							cubequadSessionEvents = (CubequadSessionEvents)num3;
							obj4 = obj7;
							if (!flag10)
							{
								goto IL_0449;
							}
							_003C_003E1__state = num3;
							System.Runtime.CompilerServices.Unsafe.Write(&((_003CSendWaiting_003Ed__90*)(nint)obj7)->_003C_003Eu__1, _003C_003Eu__1);
							AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)(obj7 + 8);
							((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref *(_003CSendWaiting_003Ed__90*)obj7);
							object obj9 = (object)(&num);
							if ((nint)obj9 < 0)
							{
								object obj10 = (object)(&cubequadSessionEvents2);
								object obj11 = obj10;
								if (obj10 == null)
								{
									throw new NullReferenceException();
								}
								_ = 0;
							}
							bool flag11 = num3 != 0;
							AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)num3;
							if (!flag11)
							{
								return;
							}
							asyncUniTaskMethodBuilder = asyncUniTaskMethodBuilder2;
							throw asyncUniTaskMethodBuilder2;
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
			}
			goto IL_0b4e;
			IL_0449:
			nint num4 = 0;
			List<CubequadEvent> list;
			if (_003C_003Eu__1 != (UniTask<CubequadAnalyticsSender.Outcome>.Awaiter)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v418 @ rcx_v7 (Il2CppMethodInfo)+38]");
				bool flag12 = false;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v418 @ rcx_v7 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					flag12 = ((UniTask<CubequadAnalyticsSender.Outcome>.Awaiter*)null)->IsCompleted;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v687 @ rax_v40 (System.Boolean)+40]");
				UniTask<CubequadAnalyticsSender.Outcome>.Awaiter awaiter2 = (UniTask<CubequadAnalyticsSender.Outcome>.Awaiter)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v688 @ rax_v41 (Cysharp.Threading.Tasks.UniTask`1<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsSender+Outcome>+Awaiter<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadA…");
				object obj12 = (nint)0 & (nint)1;
				bool flag13 = obj12 == null;
				object obj13 = !flag13;
				bool index = (byte)(int)awaiter2 != 0;
				if (obj13 == null)
				{
					index = ((UniTask<CubequadAnalyticsSender.Outcome>.Awaiter*)awaiter2)->IsCompleted;
				}
				list = ((List<CubequadEvent>)null).GetRange(index ? 1 : 0, (int)_003C_003Eu__1);
			}
			else
			{
				List<CubequadEvent> list2 = default;
				list = list2;
			}
			if ((nint)list == 2)
			{
				CubequadSessionEvents cubequadSessionEvents8 = obj4._003Cbatch_003E5__2;
				if (obj4._003Cbatch_003E5__2 == null)
				{
					throw new NullReferenceException();
				}
				List<CubequadEvent> events = cubequadSessionEvents8.events;
				if (cubequadSessionEvents8.events == null)
				{
					throw new NullReferenceException();
				}
				if (events._size > 1)
				{
					if (obj2 == null)
					{
						obj2 = 1;
					}
					int val = events._size >> 1;
					int num5 = Math.Max(1, val);
					bool flag14 = cubequadSessionEvents2 == null;
					cubequadSessionEvents = cubequadSessionEvents2;
					if (!flag14)
					{
						cubequadSessionEvents = null;
						goto IL_0161;
					}
					throw new NullReferenceException();
				}
			}
			else if ((nint)list == 3)
			{
				if (cubequadSessionEvents2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+E0]");
					object obj14 = (nint)0 + (nint)1;
					if (cubequadSessionEvents2 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+40]");
						object obj15 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+40]");
						if ((nint)0 != 0)
						{
							if (obj2 == null)
							{
							}
							double y = (double)obj14 - 1.0;
							double num6 = Math.Pow(2.0, y);
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm1,xmm0\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1773 @ rcx_v14+50]");
							nint num7 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1773 @ rcx_v14+4C]");
							double value = Math.Min(num7, 0.0);
							if (obj == null)
							{
							}
							DateTime utcNow2 = DateTime.UtcNow;
							DateTime dateTime3 = default;
							DateTime dateTime2 = dateTime3.AddSeconds(value);
							if (cubequadSessionEvents2 != null)
							{
								dateTime = (DateTime)(&dateTime3);
								goto IL_0b4e;
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)cubequadSessionEvents;
				throw new NullReferenceException();
			}
			if (cubequadSessionEvents2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+58]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+58]");
					((CubequadAnalyticsQueue)0).Remove(obj4._003Cbatch_003E5__2);
					if (cubequadSessionEvents2 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+58]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+58]");
							((CubequadAnalyticsQueue)0).Save();
							if (cubequadSessionEvents2 != null)
							{
								if (cubequadSessionEvents2 != null)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+40]");
									object obj16 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ stack_20_v3 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadSessionEvents)+40]");
									if ((nint)0 != 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1485 @ rax_v21+54]");
										_ = 0;
										System.Runtime.CompilerServices.Unsafe.Write(&((_003CSendWaiting_003Ed__90*)(nint)obj4)->_003Cbatch_003E5__2, cubequadSessionEvents);
										goto IL_0161;
									}
									throw new NullReferenceException();
								}
								throw new NullReferenceException();
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_0157:
			_003CSendWaiting_003Ed__90 obj17 = (_003CSendWaiting_003Ed__90)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			goto IL_0b09;
			IL_0b09:
			_003C_003E1__state = -2;
			if (obj17._003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				List<CubequadEvent> range2 = ((List<CubequadEvent>)2).GetRange((int)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise), (int)obj17._003C_003Et__builder);
			}
			return;
			IL_0b4e:
			object obj18 = (object)(&num);
			if ((nint)obj18 < 0)
			{
				object obj19 = (object)(&cubequadSessionEvents2);
				object obj20 = obj19;
				if (obj19 == null)
				{
					throw new NullReferenceException();
				}
				_ = 0;
			}
			if (cubequadSessionEvents == null)
			{
				obj17 = obj7;
				goto IL_0b09;
			}
			throw cubequadSessionEvents;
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

	private const string PlayerRecordKey = "analytics";

	private const string MachineRecordKey = "analytics";

	private const string MachineFile = "Analytics.es3";

	private const string QueueFileName = "PendingEvents.json";

	private const int FpsBucketCount = 13;

	private static CubequadAnalyticsClient current;

	private readonly Dictionary<string, long> counters;

	private readonly Dictionary<string, object> gauges;

	private readonly HashSet<string> trackedThisRun;

	private readonly HashSet<string> reportedErrors;

	private readonly ConcurrentQueue<LoggedError> loggedErrors;

	private readonly int[] fpsHistogram;

	private CubequadAnalyticsConfig config;

	private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

	private IUpdateProvider updateProvider;

	private CubequadAnalyticsQueue queue;

	private CubequadAnalyticsSender sender;

	private CubequadPlayerRecord playerRecord;

	private CubequadMachineRecord machineRecord;

	private CubequadSessionEnvelope envelope;

	private CancellationTokenSource loopCancellation;

	private Dictionary<string, object> sessionStartWaiting;

	private string previousSessionId;

	private bool hasPreviousSessionEnded;

	private bool isFirstLaunch;

	private bool isSendingEnabled;

	private bool isPlaying;

	private bool isSending;

	private bool isQuitting;

	private bool isQuitApproved;

	private string quitReason;

	private long nextSeq;

	private float focusedSeconds;

	private float playSeconds;

	private float heartbeatFocusedSeconds;

	private long playFrames;

	private double playFrameSeconds;

	private long slowFrames;

	private float secondSeconds;

	private int secondFrames;

	private int failedSends;

	private DateTime nextSendUtc;

	private int batchSize;

	private string scrubDataPath;

	private string scrubSavePath;

	private string scrubHomePath;

	private string scrubUserName;

	private bool IsReady__BackingField;

	private Action m_OnHeartbeatDue;

	public bool IsReady
	{
		get
		{
			return IsReady__BackingField;
		}
		private set
		{
			IsReady__BackingField = value;
		}
	}

	public string PlayerId
	{
		get
		{
			//IL_0069: Expected I, but got Obj
			//IL_0079: Expected Obj, but got I
			CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
			string result;
			if (playerRecord != null)
			{
				result = cubequadPlayerRecord.PlayerId;
				if (cubequadPlayerRecord.PlayerId != null)
				{
					goto IL_0086;
				}
			}
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v4 (Il2CppClass<System.String>)+98]");
			object obj = 0;
			result = (string)obj;
			goto IL_0086;
			IL_0086:
			return result;
		}
	}

	public float RunPlaytimeSeconds
	{
		get
		{
			//IL_0039: Expected F4, but got I4
			CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
			if (playerRecord != null)
			{
				return cubequadPlayerRecord.RunPlaytimeSeconds;
			}
			return 0f;
		}
	}

	private bool IsActive
	{
		get
		{
			//IL_00e1: Expected I4, but got Obj
			CubequadAnalyticsConfig cubequadAnalyticsConfig = config;
			if ((object)config != null)
			{
				if (string.IsNullOrWhiteSpace(cubequadAnalyticsConfig.EndpointUrl__BackingField) || string.IsNullOrWhiteSpace(cubequadAnalyticsConfig.GameId__BackingField) || string.IsNullOrWhiteSpace(cubequadAnalyticsConfig.IngestKey__BackingField))
				{
					return false;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
				object obj = default;
				if (obj == null)
				{
					return true;
				}
				CubequadAnalyticsConfig cubequadAnalyticsConfig2 = config;
				if ((object)config != null)
				{
					return cubequadAnalyticsConfig2.SendFromEditor__BackingField;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsCollecting
	{
		get
		{
			if (IsReady__BackingField && isSendingEnabled && IsActive)
			{
				return !isQuitApproved;
			}
			return false;
		}
	}

	public event Action OnHeartbeatDue
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHeartbeatDue;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnHeartbeatDue;
				Delegate obj4;
				if ((object)obj == this.m_OnHeartbeatDue)
				{
					this.m_OnHeartbeatDue = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnHeartbeatDue;
				}
				object obj5 = this + 288;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHeartbeatDue;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnHeartbeatDue;
				Delegate obj4;
				if ((object)obj == this.m_OnHeartbeatDue)
				{
					this.m_OnHeartbeatDue = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnHeartbeatDue;
				}
				object obj5 = this + 288;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IConfigsProvider configsProvider, GameScripts.Services.SaveGameService.SaveGameService saveGameService, IUpdateProvider updateProvider)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_010c: Expected Obj, but got I
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v5+v71 @ rcx_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v5+8+v124 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rsi_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v4+8]");
		CubequadAnalyticsConfig cubequadAnalyticsConfig = ((IConfigsProvider)0).GetConfig<CubequadAnalyticsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v141 @ rax_v5 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsConfig)+8] (should have been resolved before IL gen)");
		CubequadAnalyticsConfig cubequadAnalyticsConfig2 = default;
		config = cubequadAnalyticsConfig2;
		this.saveGameService = saveGameService;
		this.updateProvider = updateProvider;
	}

	public unsafe void Initialize(string edition, bool hasProgress)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0650: Expected I, but got Obj
		//IL_0666: Expected Obj, but got I
		//IL_068d: Expected VT, but got Ref
		//IL_06a5: Expected Ref, but got VT
		//IL_0168: Expected VT, but got Ref
		//IL_0171: Expected Ref, but got VT
		//IL_0194: Expected I4, but got F8
		//IL_02bb: Expected I, but got Obj
		//IL_02cb: Expected Obj, but got I
		//IL_034d: Expected Obj, but got Ref
		//IL_0472: Expected I4, but got Obj
		//IL_0611: Expected VT, but got Ref
		//IL_061e: Expected Ref, but got VT
		//IL_0632: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = (nint)typeof(CubequadAnalyticsClient);
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v2 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsClient>)+98]");
		object obj3 = 0;
		obj3 = this;
		string dataPath = Application.dataPath;
		scrubDataPath = dataPath;
		string persistentDataPath = Application.persistentDataPath;
		scrubSavePath = persistentDataPath;
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		scrubHomePath = folderPath;
		string userName = Environment.UserName;
		scrubUserName = userName;
		CubequadAnalyticsConfig cubequadAnalyticsConfig = config;
		batchSize = cubequadAnalyticsConfig.MaxEventsPerRequest__BackingField;
		LoadRecords(hasProgress);
		CubequadSessionEnvelope cubequadSessionEnvelope = new CubequadSessionEnvelope();
		CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
		cubequadSessionEnvelope.player = cubequadPlayerRecord.PlayerId;
		CubequadMachineRecord cubequadMachineRecord = machineRecord;
		cubequadSessionEnvelope.install = cubequadMachineRecord.InstallId;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		_ = 0;
		Guid guid = Guid.NewGuid();
		Guid guid2 = (Guid)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 49));
		_ = guid._a;
		string session = ((Guid*)guid2)->ToString("N");
		cubequadSessionEnvelope.session = session;
		TimeZoneInfo local = TimeZoneInfo.Local;
		DateTime now = DateTime.Now;
		TimeSpan utcOffset = local.GetUtcOffset(now);
		TimeSpan timeSpan = (TimeSpan)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		double totalMinutes = ((TimeSpan*)timeSpan)->TotalMinutes;
		double num2 = Math.Round(totalMinutes);
		cubequadSessionEnvelope.tzMinutes = (int)num2;
		CubequadBuild cubequadBuild = new CubequadBuild();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj4 = default;
		string kind;
		if (obj4 != null)
		{
			kind = "editor";
		}
		else
		{
			bool isDebugBuild = Debug.isDebugBuild;
			bool flag = !isDebugBuild;
			kind = "release";
			if (!flag)
			{
				kind = "development";
			}
		}
		cubequadBuild.kind = kind;
		cubequadBuild.edition = edition;
		string version = Application.version;
		cubequadBuild.version = version;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj5 = default;
		string text;
		if (obj5 == null)
		{
			text = Application.buildGUID;
			if (text != null)
			{
				goto IL_02d8;
			}
		}
		nint num3 = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rax_v106 (Il2CppClass<System.String>)+98]");
		object obj6 = 0;
		text = (string)obj6;
		goto IL_02d8;
		IL_02d8:
		if (text._stringLength > 8)
		{
			text = text.Substring(0, 8);
		}
		cubequadBuild.buildId = text;
		RuntimePlatform platform = Application.platform;
		_ = typeof(RuntimePlatform);
		Enum obj7 = (Enum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 17));
		_ = -1;
		string platform2 = obj7.ToString();
		cubequadBuild.platform = platform2;
		cubequadSessionEnvelope.build = cubequadBuild;
		envelope = cubequadSessionEnvelope;
		CubequadSessionEnvelope cubequadSessionEnvelope2 = envelope;
		CubequadMachineRecord cubequadMachineRecord2 = machineRecord;
		cubequadMachineRecord2.LastSessionId = cubequadSessionEnvelope2.session;
		CubequadMachineRecord cubequadMachineRecord3 = machineRecord;
		cubequadMachineRecord3.LastSessionEnded = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929908]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", machineRecord, "Analytics.es3");
		string persistentDataPath2 = Application.persistentDataPath;
		string path = Path.Combine(persistentDataPath2, "Analytics", "PendingEvents.json");
		CubequadAnalyticsConfig cubequadAnalyticsConfig2 = config;
		CubequadAnalyticsQueue cubequadAnalyticsQueue = new CubequadAnalyticsQueue(null, (int)"PendingEvents.json");
		List<CubequadSessionEvents> sessions = new List<CubequadSessionEvents>();
		cubequadAnalyticsQueue.sessions = sessions;
		cubequadAnalyticsQueue.path = path;
		cubequadAnalyticsQueue.maxEvents = cubequadAnalyticsConfig2.MaxQueuedEvents__BackingField;
		queue = cubequadAnalyticsQueue;
		queue.Load();
		if (!isSendingEnabled || !IsActive)
		{
			ForgetQueue();
		}
		CubequadAnalyticsSender cubequadAnalyticsSender = new CubequadAnalyticsSender(null);
		cubequadAnalyticsSender.config = config;
		sender = cubequadAnalyticsSender;
		Subscribe();
		IsReady__BackingField = true;
		if (IsActive)
		{
			_ = 0;
			if (loopCancellation != null)
			{
				loopCancellation.Cancel();
				loopCancellation.Dispose();
				loopCancellation = null;
			}
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			loopCancellation = cancellationTokenSource;
			CancellationToken token = loopCancellation.Token;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 4294967295L;
			ref _003CRunLoop_003Ed__87 stateMachine = ref System.Runtime.CompilerServices.Unsafe.As<object, _003CRunLoop_003Ed__87>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 17));
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
			((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->Start(ref stateMachine);
			_ = 0;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 103));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	public unsafe void EnableSending()
	{
		//IL_00c9: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929900]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (isSendingEnabled)
		{
			return;
		}
		bool flag = sessionStartWaiting == null;
		isSendingEnabled = true;
		if (!flag)
		{
			sessionStartWaiting = null;
			Track("SessionStarted", sessionStartWaiting);
			if (loopCancellation != null)
			{
				CancellationToken token = loopCancellation.Token;
				UniTask uniTask = SendWaiting(isIgnoringDelay: false, token);
				object obj = default;
				UniTaskExtensions.Forget((UniTask)(&obj));
			}
		}
	}

	public void DisableSending()
	{
		bool flag = queue == null;
		isSendingEnabled = false;
		if (!flag)
		{
			ForgetQueue();
		}
	}

	public unsafe void StartSession(Dictionary<string, object> gameFields)
	{
		//IL_00bf: Expected I, but got Obj
		//IL_00cf: Expected Obj, but got I
		//IL_01b3: Expected VT, but got Ref
		Dictionary<string, object> dictionary = CubequadAnalyticsEnvironment.Collect();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm0,xmm6\"");
		double num = Math.Round(0.0, 1, MidpointRounding.ToEven);
		double num2 = default;
		System.__Canon value = (System.__Canon)(object)num2;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item((System.__Canon)(object)"bootS", value);
		bool flag = default;
		System.__Canon value2 = (System.__Canon)(object)flag;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item((System.__Canon)(object)"firstLaunch", value2);
		System.__Canon value3 = (System.__Canon)(object)previousSessionId;
		if (previousSessionId == null)
		{
			nint num3 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v38 (Il2CppClass<System.String>)+98]");
			object obj = 0;
			value3 = (System.__Canon)obj;
		}
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item((System.__Canon)(object)"prevSession", value3);
		bool flag2 = default;
		System.__Canon value4 = (System.__Canon)(object)flag2;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item((System.__Canon)(object)"prevEnded", value4);
		bool flag3 = default;
		System.__Canon value5 = (System.__Canon)(object)flag3;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item((System.__Canon)(object)"runPre", value5);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
		System.__Canon _Canon = null;
		nint num4 = 0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = default;
		System.__Canon key = default;
		System.__Canon _Canon2 = default;
		while (enumerator.MoveNext())
		{
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item(key, _Canon2);
			_Canon = _Canon2;
			num4 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		if (isSendingEnabled)
		{
			Track("SessionStarted", dictionary);
			if (loopCancellation != null)
			{
				CancellationToken token = loopCancellation.Token;
				UniTask uniTask = SendWaiting(isIgnoringDelay: false, token);
				IUniTaskSource uniTaskSource = default;
				UniTaskExtensions.Forget((UniTask)(&uniTaskSource));
			}
		}
		else
		{
			sessionStartWaiting = dictionary;
		}
	}

	public void StartNewRun(bool hadProgress)
	{
		if (hadProgress)
		{
			CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			Guid guid = Guid.NewGuid();
			Guid guid2 = default;
			string runId = guid2.ToString("N");
			cubequadPlayerRecord.RunId = runId;
		}
		CubequadPlayerRecord cubequadPlayerRecord2 = playerRecord;
		cubequadPlayerRecord2.RunPlaytimeSeconds = 0f;
		cubequadPlayerRecord2.RunStartedBeforeAnalytics = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929907]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", playerRecord);
	}

	public void StartPlayTime()
	{
		isPlaying = true;
	}

	public void StopPlayTime()
	{
		isPlaying = false;
	}

	public void NoteQuitReason(string reason)
	{
		quitReason = reason;
	}

	public void Track(string eventName, Dictionary<string, object> properties = null)
	{
		//IL_011f: Expected I8, but got Obj
		if (!IsReady__BackingField || !isSendingEnabled || !IsActive || isQuitApproved)
		{
			return;
		}
		CubequadEvent cubequadEvent = new CubequadEvent();
		long num = nextSeq + 1;
		nextSeq = num;
		cubequadEvent.seq = nextSeq;
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DateTimeOffset dateTimeOffset = default;
		long t = dateTimeOffset.ToUnixTimeMilliseconds();
		cubequadEvent.t = t;
		CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
		cubequadEvent.run = cubequadPlayerRecord.RunId;
		cubequadEvent.name = eventName;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,dword ptr [rax+20h]\"");
		cubequadEvent.pt = (long)playerRecord;
		Dictionary<string, object> p;
		if (properties != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816B5470");
			object obj = default;
			bool flag = (nint)obj > 0;
			p = properties;
			if (flag)
			{
				goto IL_01af;
			}
		}
		p = null;
		goto IL_01af;
		IL_01af:
		cubequadEvent.p = p;
		queue.Add(envelope, cubequadEvent);
	}

	public void TrackOncePerRun(string eventName, Dictionary<string, object> properties = null)
	{
		if (IsReady__BackingField && isSendingEnabled && IsActive && !isQuitApproved && trackedThisRun.Add(eventName))
		{
			Track(eventName, properties);
		}
	}

	public void Count(string counter, long amount = 1L)
	{
		bool flag = counters.TryGetValue(counter, out var value);
		long value2 = value + amount;
		((Dictionary<System.__Canon, long>)(object)counters).set_Item((System.__Canon)(object)counter, value2);
	}

	public void SetGauge(string gauge, object value)
	{
		((Dictionary<System.__Canon, System.__Canon>)(object)gauges).set_Item((System.__Canon)(object)gauge, (System.__Canon)value);
	}

	private void LoadRecords(bool hasProgress)
	{
		CubequadPlayerRecord cubequadPlayerRecord = saveGameService.Load<CubequadPlayerRecord>("analytics", null);
		playerRecord = cubequadPlayerRecord;
		if (playerRecord != null)
		{
			CubequadPlayerRecord cubequadPlayerRecord2 = playerRecord;
			if (!string.IsNullOrEmpty(cubequadPlayerRecord2.PlayerId))
			{
				CubequadPlayerRecord cubequadPlayerRecord3 = playerRecord;
				if (!string.IsNullOrEmpty(cubequadPlayerRecord3.RunId))
				{
					goto IL_0195;
				}
			}
		}
		CubequadPlayerRecord cubequadPlayerRecord4 = new CubequadPlayerRecord();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Guid guid = Guid.NewGuid();
		Guid guid2 = default;
		string playerId = guid2.ToString("N");
		cubequadPlayerRecord4.PlayerId = playerId;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Guid guid3 = Guid.NewGuid();
		string runId = guid2.ToString("N");
		cubequadPlayerRecord4.RunId = runId;
		cubequadPlayerRecord4.RunStartedBeforeAnalytics = hasProgress;
		playerRecord = cubequadPlayerRecord4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929907]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", playerRecord);
		goto IL_0195;
		IL_0195:
		CubequadMachineRecord cubequadMachineRecord = default;
		if (saveGameService.FileExists("Analytics.es3"))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A14D70");
		}
		else
		{
			cubequadMachineRecord = null;
		}
		machineRecord = cubequadMachineRecord;
		bool flag;
		if (machineRecord == null)
		{
			flag = true;
		}
		else
		{
			CubequadMachineRecord cubequadMachineRecord2 = machineRecord;
			flag = string.IsNullOrEmpty(cubequadMachineRecord2.InstallId);
		}
		isFirstLaunch = flag;
		if (flag)
		{
			CubequadMachineRecord cubequadMachineRecord3 = new CubequadMachineRecord();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			Guid guid4 = Guid.NewGuid();
			string installId = guid2.ToString("N");
			cubequadMachineRecord3.InstallId = installId;
			machineRecord = cubequadMachineRecord3;
		}
		CubequadMachineRecord cubequadMachineRecord4 = machineRecord;
		previousSessionId = cubequadMachineRecord4.LastSessionId;
		CubequadMachineRecord cubequadMachineRecord5 = machineRecord;
		hasPreviousSessionEnded = cubequadMachineRecord5.LastSessionEnded;
	}

	private void SavePlayerRecord()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929907]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", playerRecord);
	}

	private void SaveMachineRecord()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929908]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", machineRecord, "Analytics.es3");
	}

	private void ForgetQueue()
	{
		CubequadAnalyticsQueue cubequadAnalyticsQueue = queue;
		List<CubequadSessionEvents> sessions = cubequadAnalyticsQueue.sessions;
		int version = sessions._version + 1;
		sessions._version = version;
		sessions._size = 0;
		if (sessions._size > 0)
		{
			Array.Clear(sessions._items, 0, sessions._size);
		}
		cubequadAnalyticsQueue.EventCount__BackingField = 0;
		queue.Save();
		sessionStartWaiting = null;
	}

	private void Subscribe()
	{
		Action action = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action value = SaveOnGameSave;
		saveGameService.OnSave -= value;
		Action value2 = SaveOnGameSave;
		saveGameService.OnSave += value2;
		Func<bool> value3 = OnWantsToQuit;
		Application.wantsToQuit -= value3;
		Func<bool> value4 = OnWantsToQuit;
		Application.wantsToQuit += value4;
		Action value5 = OnQuitting;
		Application.quitting -= value5;
		Action value6 = OnQuitting;
		Application.quitting += value6;
		Application.LogCallback value7 = OnLogMessage;
		Application.logMessageReceivedThreaded -= value7;
		Application.LogCallback value8 = OnLogMessage;
		Application.logMessageReceivedThreaded += value8;
	}

	private void Unsubscribe()
	{
		Action action = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action value = SaveOnGameSave;
		saveGameService.OnSave -= value;
		Func<bool> value2 = OnWantsToQuit;
		Application.wantsToQuit -= value2;
		Action value3 = OnQuitting;
		Application.quitting -= value3;
		Application.LogCallback value4 = OnLogMessage;
		Application.logMessageReceivedThreaded -= value4;
	}

	private void SaveOnGameSave()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929907]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", playerRecord);
		queue.Save();
	}

	private void Update()
	{
		//IL_007c: Invalid comparison between I4 and F4
		if (Application.isFocused)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			bool flag = !isPlaying;
			float num = unscaledDeltaTime + focusedSeconds;
			focusedSeconds = num;
			if (!flag)
			{
				float timeScale = Time.timeScale;
				if (0f < timeScale)
				{
					float unscaledDeltaTime2 = Time.unscaledDeltaTime;
					CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
					float num2 = unscaledDeltaTime2 + playSeconds;
					playSeconds = num2;
					float deltaTime = Time.deltaTime;
					float runPlaytimeSeconds = cubequadPlayerRecord.RunPlaytimeSeconds + deltaTime;
					cubequadPlayerRecord.RunPlaytimeSeconds = runPlaytimeSeconds;
				}
			}
		}
		if (isPlaying && Application.isFocused)
		{
			float unscaledDeltaTime3 = Time.unscaledDeltaTime;
			long num3 = playFrames + 1;
			playFrames = num3;
			CubequadAnalyticsConfig cubequadAnalyticsConfig = config;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm2\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm1,qword ptr [rbx+0C8h]\"");
			playFrameSeconds = 0.0;
			if (!(unscaledDeltaTime3 < cubequadAnalyticsConfig.SlowFrameSeconds__BackingField))
			{
				long num4 = slowFrames + 1;
				slowFrames = num4;
			}
			float num5 = unscaledDeltaTime3 + secondSeconds;
			int num6 = ++secondFrames;
			secondSeconds = num5;
			if (!(1f > num5))
			{
				int[] array = fpsHistogram;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				if (num6 < 0)
				{
					num6 = 0;
				}
				else if (num6 > 12)
				{
					num6 = 12;
				}
				int num7 = array[num6] + 1;
				array[num6] = num7;
				secondSeconds = 0f;
			}
		}
		ReportLoggedErrors();
	}

	private void CountTime()
	{
		//IL_007c: Invalid comparison between I4 and F4
		if (!Application.isFocused)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		bool flag = !isPlaying;
		float num = unscaledDeltaTime + focusedSeconds;
		focusedSeconds = num;
		if (!flag)
		{
			float timeScale = Time.timeScale;
			if (0f < timeScale)
			{
				float unscaledDeltaTime2 = Time.unscaledDeltaTime;
				float num2 = unscaledDeltaTime2 + playSeconds;
				playSeconds = num2;
				CubequadPlayerRecord cubequadPlayerRecord = playerRecord;
				float deltaTime = Time.deltaTime;
				float runPlaytimeSeconds = cubequadPlayerRecord.RunPlaytimeSeconds + deltaTime;
				cubequadPlayerRecord.RunPlaytimeSeconds = runPlaytimeSeconds;
			}
		}
	}

	private void CountFrame()
	{
		if (!isPlaying || !Application.isFocused)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		long num = playFrames + 1;
		playFrames = num;
		CubequadAnalyticsConfig cubequadAnalyticsConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm2\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm1,qword ptr [rbx+0C8h]\"");
		playFrameSeconds = 0.0;
		if (!(unscaledDeltaTime < cubequadAnalyticsConfig.SlowFrameSeconds__BackingField))
		{
			long num2 = slowFrames + 1;
			slowFrames = num2;
		}
		float num3 = unscaledDeltaTime + secondSeconds;
		int num4 = ++secondFrames;
		secondSeconds = num3;
		if (!(1f > num3))
		{
			int[] array = fpsHistogram;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
			if (num4 < 0)
			{
				num4 = 0;
			}
			else if (num4 > 12)
			{
				num4 = 12;
			}
			int num5 = array[num4] + 1;
			array[num4] = num5;
			secondSeconds = 0f;
		}
	}

	private void StartLoop()
	{
		if (loopCancellation != null)
		{
			loopCancellation.Cancel();
			loopCancellation.Dispose();
			loopCancellation = null;
		}
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		loopCancellation = cancellationTokenSource;
		CancellationToken token = loopCancellation.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CRunLoop_003Ed__87 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private void StopLoop()
	{
		if (loopCancellation != null)
		{
			loopCancellation.Cancel();
			loopCancellation.Dispose();
			loopCancellation = null;
		}
	}

	private UniTaskVoid RunLoop(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CRunLoop_003Ed__87 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private unsafe void SendSoon()
	{
		//IL_004f: Expected VT, but got Ref
		if (loopCancellation != null)
		{
			CancellationToken token = loopCancellation.Token;
			UniTask uniTask = SendWaiting(isIgnoringDelay: false, token);
			object obj = default;
			UniTaskExtensions.Forget((UniTask)(&obj));
		}
	}

	private unsafe void TrackHeartbeat(bool isFinal)
	{
		//IL_0385: Expected F4, but got I4
		//IL_038e: Expected F4, but got I4
		//IL_041b: Expected I8, but got Obj
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_010b: Expected I, but got Obj
		//IL_03aa: Expected I, but got Obj
		//IL_03ba: Expected Obj, but got I
		//IL_03ca: Expected F4, but got I
		//IL_03ea: Invalid comparison between F4 and I
		//IL_0526: Invalid comparison between F4 and Obj
		//IL_013e: Expected I8, but got Obj
		//IL_00a5: Expected F4, but got I
		//IL_01cb: Expected I8, but got Obj
		//IL_020a: Expected Obj, but got I4
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_02a7: Expected I8, but got Obj
		//IL_02ef: Expected I8, but got Obj
		float num = 0f;
		float num2 = 0f;
		if (!isFinal)
		{
			float num3 = heartbeatFocusedSeconds - focusedSeconds;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj = num3 & 0;
			float num4 = focusedSeconds;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = num4 & 0;
			float num5 = heartbeatFocusedSeconds;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj3 = num5 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
			{
				obj2 = obj3;
			}
			nint num6 = (nint)typeof(Mathf);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rax_v59 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rcx_v46+4]");
			num = 0f;
			num2 = (float)obj2 * 1E-06f;
			float num7 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rcx_v46+4]");
			if (!(num7 > 0f))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rcx_v46+4]");
				num2 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				return;
			}
		}
		heartbeatFocusedSeconds = focusedSeconds;
		Action onHeartbeatDue = this.m_OnHeartbeatDue;
		if (this.m_OnHeartbeatDue != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v114.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,dword ptr [rdi+0B0h]\"");
		object obj5 = default;
		System.__Canon value = (System.__Canon)(object)(long)obj5;
		bool flag = dictionary == null;
		nint num8 = (nint)typeof(long);
		if (!flag)
		{
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"focusedS", value);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,dword ptr [rdi+0B4h]\"");
			object obj6 = default;
			System.__Canon value2 = (System.__Canon)(object)(long)obj6;
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"playS", value2);
			object obj7 = (object)playerRecord ^ (object)playerRecord;
			object obj8 = (object)playerRecord & obj7;
			bool flag2 = (nint)obj8 < 0;
			bool flag3 = (nint)playerRecord < 0;
			bool flag4 = playerRecord == null;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,dword ptr [rax+20h]\"");
				CubequadPlayerRecord cubequadPlayerRecord = default;
				System.__Canon value3 = (System.__Canon)(object)(long)cubequadPlayerRecord;
				((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"runS", value3);
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				bool flag5 = flag3 == flag2;
				object obj9 = !flag5;
				object obj10 = obj9 | flag4;
				if (obj10 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm6,r14\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm6,xmm7\"");
					double num9 = Math.Round(0.0, 1, MidpointRounding.ToEven);
				}
				double num10 = default;
				System.__Canon value4 = (System.__Canon)(object)num10;
				((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"fpsAvg", value4);
				long num11 = default;
				System.__Canon value5 = (System.__Canon)(object)num11;
				((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"slowFrames", value5);
				string value6 = string.Join(",", fpsHistogram);
				((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"fpsHist", (System.__Canon)(object)value6);
				long totalReservedMemoryLong = Profiler.GetTotalReservedMemoryLong();
				System.__Canon _Canon = default;
				System.__Canon value7 = (System.__Canon)(object)(long)_Canon;
				((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"memAppMb", value7);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
				System.__Canon _Canon2 = null;
				nint num12 = 0;
				Dictionary<System.__Canon, long>.Enumerator enumerator = default;
				System.__Canon key = default;
				while (enumerator.MoveNext())
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
					System.__Canon _Canon3 = (System.__Canon)(object)(long)_Canon;
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item(key, _Canon3);
					_Canon2 = _Canon3;
					num12 = 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				bool flag6 = gauges == null;
				num8 = (nint)(&enumerator);
				if (!flag6)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
					System.__Canon _Canon4 = null;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
					System.__Canon _Canon5 = default;
					while (enumerator2.MoveNext())
					{
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).set_Item((System.__Canon)null, _Canon5);
						_Canon4 = _Canon5;
						num12 = 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					Track("Heartbeat", dictionary);
					return;
				}
				throw new NullReferenceException();
			}
		}
		throw new NullReferenceException();
	}

	private unsafe UniTask SendWaiting(bool isIgnoringDelay, CancellationToken cancellationToken)
	{
		//IL_0052: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CSendWaiting_003Ed__90 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private static bool OnWantsToQuit()
	{
		//IL_0174: Expected I, but got Obj
		//IL_0184: Expected Obj, but got I
		//IL_0166: Expected I4, but got Obj
		nint num = (nint)typeof(CubequadAnalyticsClient);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rcx_v2 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsClient>)+98]");
		object obj = 0;
		if (obj == null)
		{
			return true;
		}
		CubequadAnalyticsClient cubequadAnalyticsClient = (CubequadAnalyticsClient)obj;
		if (!cubequadAnalyticsClient.isQuitApproved)
		{
			cubequadAnalyticsClient.EndSession();
			if (cubequadAnalyticsClient.IsReady__BackingField && cubequadAnalyticsClient.isSendingEnabled && cubequadAnalyticsClient.IsActive && !cubequadAnalyticsClient.isQuitApproved)
			{
				CubequadAnalyticsQueue cubequadAnalyticsQueue = cubequadAnalyticsClient.queue;
				if (cubequadAnalyticsClient.queue == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				if (cubequadAnalyticsQueue.EventCount__BackingField != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
					object obj2 = default;
					if (obj2 == null)
					{
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
						_003CSendBeforeQuitting_003Ed__93 stateMachine = default;
						asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool HoldQuitToSend()
	{
		//IL_013e: Expected I4, but got Obj
		if (!isQuitApproved)
		{
			EndSession();
			if (IsReady__BackingField && isSendingEnabled && IsActive && !isQuitApproved)
			{
				CubequadAnalyticsQueue cubequadAnalyticsQueue = queue;
				if (queue == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				if (cubequadAnalyticsQueue.EventCount__BackingField != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
					object obj = default;
					if (obj == null)
					{
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
						_003CSendBeforeQuitting_003Ed__93 stateMachine = default;
						asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						return false;
					}
				}
			}
		}
		return true;
	}

	private UniTaskVoid SendBeforeQuitting()
	{
		//IL_0013: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSendBeforeQuitting_003Ed__93 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void EndSession()
	{
		if (isQuitting)
		{
			return;
		}
		isQuitting = true;
		TrackHeartbeat(isFinal: true);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		System.__Canon value = (System.__Canon)(object)quitReason;
		if (quitReason == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
			object obj = default;
			bool flag = obj != null;
			value = (System.__Canon)(object)"EditorStop";
			if (!flag)
			{
				value = (System.__Canon)(object)"WindowClosed";
			}
		}
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"how", value);
		Track("SessionEnded", dictionary);
		queue.Save();
	}

	private static void OnQuitting()
	{
		//IL_001e: Expected I, but got Obj
		//IL_002e: Expected Obj, but got I
		nint num = (nint)typeof(CubequadAnalyticsClient);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rax_v2 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsClient>)+98]");
		((CubequadAnalyticsClient)(object)0)?.Shutdown();
	}

	private void Shutdown()
	{
		//IL_019e: Expected I, but got Obj
		//IL_01ae: Expected Obj, but got I
		//IL_01d3: Expected Obj, but got I4
		EndSession();
		if (loopCancellation != null)
		{
			loopCancellation.Cancel();
			loopCancellation.Dispose();
			loopCancellation = null;
		}
		CubequadMachineRecord cubequadMachineRecord = machineRecord;
		cubequadMachineRecord.LastSessionEnded = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929908]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", machineRecord, "Analytics.es3");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929907]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("analytics", playerRecord);
		queue.Save();
		Action action = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action value = SaveOnGameSave;
		saveGameService.OnSave -= value;
		Func<bool> value2 = OnWantsToQuit;
		Application.wantsToQuit -= value2;
		Action value3 = OnQuitting;
		Application.quitting -= value3;
		Application.LogCallback value4 = OnLogMessage;
		Application.logMessageReceivedThreaded -= value4;
		nint num = (nint)typeof(CubequadAnalyticsClient);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rcx_v27 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsClient>)+98]");
		object obj = 0;
		if (obj == this)
		{
			obj = 0;
		}
	}

	private unsafe static void OnLogMessage(string message, string stackTrace, LogType type)
	{
		//IL_014b: Expected Obj, but got I8
		//IL_0165: Expected Obj, but got I4
		//IL_0030: Expected I, but got Obj
		//IL_0040: Expected Obj, but got I
		//IL_0102: Expected I, but got Obj
		//IL_0112: Expected Obj, but got I
		//IL_0134: Expected VT, but got Ref
		//IL_0134: Expected Obj, but got I
		object obj = (long)type & 0xFFFFFFFAL;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 != null || type == (LogType)5)
		{
			return;
		}
		nint num = (nint)typeof(CubequadAnalyticsClient);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v130 @ rax_v3 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsClient>)+98]");
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 == null)
		{
			return;
		}
		string text4;
		if (!string.IsNullOrEmpty(stackTrace))
		{
			int num2 = stackTrace.IndexOf('\n');
			bool flag2 = num2 < 0;
			string text = stackTrace;
			if (!flag2)
			{
				string text2 = stackTrace.Substring(0, num2);
				text = text2;
			}
			string text3 = text.Trim();
			text4 = text3;
		}
		else
		{
			nint num3 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rcx_v12 (Il2CppClass<System.String>)+98]");
			object obj5 = 0;
			text4 = (string)obj5;
		}
		if (message == null)
		{
		}
		if (text4 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v4+30]");
			object obj6 = default;
			((ConcurrentQueue<LoggedError>)0).Enqueue((LoggedError)(&obj6));
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Warning: Method ends with non empty stack (-68), the output could be wrong!");
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void ReportLoggedErrors()
	{
		//IL_009b: Expected Obj, but got VT
		//IL_029b: Expected I4, but got I8
		//IL_01fd: Expected Obj, but got Ref
		//IL_023e: Expected VT, but got Obj
		uint num = 0u;
		ConcurrentQueue<LoggedError> concurrentQueue = loggedErrors;
		LoggedError result;
		LoggedError loggedError = default;
		string text2 = default;
		while (concurrentQueue.TryDequeue(out result))
		{
			HashSet<string> hashSet = reportedErrors;
			CubequadAnalyticsConfig cubequadAnalyticsConfig = config;
			if (hashSet._count < cubequadAnalyticsConfig.MaxErrorsPerSession__BackingField)
			{
				uint num2 = 0u;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v10 (System.UInt32)+10]");
				string text;
				if ((nint)0 > (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm1,8\"");
					text = (string)result + " @ " + null;
					loggedError = result;
				}
				else
				{
					text = text2;
				}
				string text3 = Scrub(text);
				bool flag = text3._stringLength <= 200;
				string text4 = text3;
				if (!flag)
				{
					string text5 = text3.Substring(0, 200);
					text4 = text5;
				}
				int i = 0;
				uint num3 = 2166136261u;
				for (; i < text4._stringLength; i++)
				{
					char c = text4.get_Chars(i);
					int num4 = (int)(c ^ num3);
					num3 = (uint)(num4 * 16777619);
				}
				string text6 = num.ToString("x8");
				bool flag2 = reportedErrors.Add(text6);
				bool flag3 = !flag2;
				num = num3;
				if (!flag3)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"message", (System.__Canon)(object)text4);
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"hash", (System.__Canon)(object)text6);
					string value = ((Enum)(&loggedError)).ToString();
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"type", (System.__Canon)(object)value);
					Track("ErrorLogged", dictionary);
					num = num3;
					loggedError = (LoggedError)typeof(LogType);
				}
			}
			concurrentQueue = loggedErrors;
		}
	}

	private string Scrub(string text)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929916]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		string text2 = scrubDataPath;
		bool flag = string.IsNullOrEmpty(scrubDataPath);
		string text3 = text;
		if (!flag)
		{
			if (scrubDataPath == null)
			{
				goto IL_0247;
			}
			bool flag2 = text2._stringLength < 3;
			text3 = text;
			if (!flag2)
			{
				if (text == null)
				{
					goto IL_0247;
				}
				string text4 = text.Replace(scrubDataPath, "<game>");
				text3 = text4;
			}
		}
		string text5 = scrubSavePath;
		if (!string.IsNullOrEmpty(scrubSavePath))
		{
			if (scrubSavePath == null)
			{
				goto IL_0247;
			}
			if (text5._stringLength >= 3)
			{
				if (text3 == null)
				{
					goto IL_0247;
				}
				string text6 = text3.Replace(scrubSavePath, "<save>");
				text3 = text6;
			}
		}
		string text7 = scrubHomePath;
		if (!string.IsNullOrEmpty(scrubHomePath))
		{
			if (scrubHomePath == null)
			{
				goto IL_0247;
			}
			if (text7._stringLength >= 3)
			{
				if (text3 == null)
				{
					goto IL_0247;
				}
				string text8 = text3.Replace(scrubHomePath, "~");
				text3 = text8;
			}
		}
		string text9 = scrubUserName;
		if (!string.IsNullOrEmpty(scrubUserName))
		{
			if (scrubUserName == null)
			{
				goto IL_0247;
			}
			if (text9._stringLength >= 3)
			{
				if (text3 == null)
				{
					goto IL_0247;
				}
				string text10 = text3.Replace(scrubUserName, "<user>");
				text3 = text10;
			}
		}
		return text3;
		IL_0247:
		return (string)(object)new NullReferenceException();
	}

	private static string ReplaceIfAny(string text, string value, string replacement)
	{
		if (!string.IsNullOrEmpty(value))
		{
			if (value != null)
			{
				if (value._stringLength < 3)
				{
					goto IL_0091;
				}
				if (text != null)
				{
					return text.Replace(value, replacement);
				}
			}
			return (string)(object)new NullReferenceException();
		}
		goto IL_0091;
		IL_0091:
		return text;
	}

	private static string FirstLine(string text)
	{
		//IL_00ca: Expected I, but got Obj
		//IL_00da: Expected Obj, but got I
		if (!string.IsNullOrEmpty(text))
		{
			if (text != null)
			{
				int num = text.IndexOf('\n');
				bool flag = num < 0;
				string text2 = text;
				if (!flag)
				{
					string text3 = text.Substring(0, num);
					bool flag2 = text3 == null;
					text2 = text3;
					if (flag2)
					{
						goto IL_00df;
					}
				}
				return text2.Trim();
			}
			goto IL_00df;
		}
		nint num2 = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rax_v2 (Il2CppClass<System.String>)+98]");
		return (string)0;
		IL_00df:
		return (string)(object)new NullReferenceException();
	}

	private static uint Fnv1a(string text)
	{
		//IL_0025: Expected I4, but got I8
		//IL_00ba: Expected I4, but got Obj
		bool flag = text == null;
		int num = 0;
		uint num2 = 2166136261u;
		int num3 = 0;
		if (!flag)
		{
			while (num < text._stringLength)
			{
				char c = text.get_Chars(num3);
				int num4 = (int)(c ^ num2);
				num2 = (uint)(num4 * 16777619);
				num3++;
				num = num3;
			}
			return num2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	private static string NewId()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Guid guid = Guid.NewGuid();
		Guid guid2 = default;
		return guid2.ToString("N");
	}

	public CubequadAnalyticsClient()
	{
		//IL_009b: Expected I8, but got I4
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		counters = dictionary;
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		gauges = dictionary2;
		HashSet<string> hashSet = (HashSet<string>)(object)new HashSet<System.__Canon>();
		trackedThisRun = hashSet;
		HashSet<string> hashSet2 = (HashSet<string>)(object)new HashSet<System.__Canon>();
		reportedErrors = hashSet2;
		ConcurrentQueue<LoggedError> concurrentQueue = new ConcurrentQueue<LoggedError>();
		loggedErrors = concurrentQueue;
		int[] array = new int[13];
		fpsHistogram = array;
		nextSeq = 1L;
		heartbeatFocusedSeconds = -1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private bool _003CSendBeforeQuitting_003Eb__93_0()
	{
		return !isSending;
	}
}
