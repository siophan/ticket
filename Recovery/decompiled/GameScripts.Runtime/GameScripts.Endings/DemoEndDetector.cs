using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Endings;

public class DemoEndDetector : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEndAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DemoEndDetector _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_01bc: Expected VT, but got I4
			//IL_01cb: Expected I4, but got I8
			//IL_01d4: Expected VT, but got I4
			//IL_01f0: Expected Obj, but got I4
			//IL_0015: Expected Obj, but got I4
			//IL_020f: Expected Obj, but got I
			//IL_0177: Expected VT, but got I4
			//IL_0186: Expected I4, but got I8
			//IL_018f: Expected VT, but got I4
			//IL_01a2: Expected Obj, but got I4
			//IL_013b: Expected VT, but got I4
			//IL_014a: Expected I4, but got I8
			//IL_0153: Expected VT, but got I4
			//IL_069f: Expected Obj, but got I
			//IL_0253: Expected Obj, but got I
			//IL_05b6: Expected Obj, but got I4
			//IL_04a3: Expected Obj, but got I
			//IL_04b2: Expected I4, but got I8
			//IL_04bd: Expected Obj, but got Ref
			//IL_02bf: Expected F8, but got I
			//IL_04da: Expected Obj, but got I4
			//IL_04f0: Expected Obj, but got I
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Expected Obj, but got Unknown
			//IL_05fb: Expected VT, but got I4
			//IL_0652: Invalid comparison between VT and I4
			//IL_0665: Expected VT, but got Obj
			//IL_02f1: Expected Obj, but got I4
			//IL_0612: Invalid comparison between VT and I4
			//IL_0625: Expected VT, but got Obj
			//IL_0636: Expected VT, but got I4
			//IL_042b: Expected VT, but got Obj
			//IL_0555: Invalid comparison between VT and I4
			//IL_0568: Expected VT, but got Obj
			//IL_057a: Expected Obj, but got I4
			//IL_032e: Expected VT, but got Obj
			//IL_033f: Expected VT, but got I4
			//IL_046b: Expected VT, but got Ref
			//IL_0479: Expected Ref, but got VT
			//IL_00bc: Expected VT, but got Obj
			//IL_00ce: Expected Obj, but got I4
			//IL_036d: Expected VT, but got Ref
			//IL_037b: Expected Ref, but got VT
			//IL_010e: Expected VT, but got Ref
			//IL_011c: Expected Ref, but got VT
			object CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj2;
			UniTask.Awaiter awaiter3 = default;
			bool flag2 = default;
			int num;
			UniTask.Awaiter awaiter4;
			UniTask.Awaiter awaiter;
			UniTask.Awaiter awaiter6;
			CancellationToken cancellationToken;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_0385;
				}
				if ((nint)obj == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_0483;
				}
				Func<bool> predicate = () =>
				{
					//IL_0022: Expected I4, but got Obj
					if (((DemoEndDetector)CS_0024_003C_003E8__locals4).cameraService == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					bool result = default;
					return result;
				};
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, this.cancellationToken, flag2);
				bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter5 = (UniTask.Awaiter)uniTask.source;
				num = 0;
				obj2 = 1;
				awaiter6 = awaiter3;
				cancellationToken = this.cancellationToken;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj3 = default;
					bool flag4 = obj3 != null;
					awaiter5 = (UniTask.Awaiter)uniTask.source;
					num = 0;
					obj2 = 1;
					awaiter6 = awaiter3;
					cancellationToken = this.cancellationToken;
					if (!flag4)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			else
			{
				UniTask.Awaiter awaiter5 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				num = 0;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015690");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r15_v1 (System.Object)+28]");
			object obj4 = 0;
			object obj5 = obj4;
			int num2 = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r10_v1+126]");
			if ((nint)num2 >= (nint)0)
			{
				goto IL_0292;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r10_v1+90]");
			object obj6 = 0;
			int num3 = num;
			while (true)
			{
				object obj7 = num3 + num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v678 @ r8_v11+v681 @ rax_v30*8]");
				if (0 == (nint)typeof(ICameraService))
				{
					break;
				}
				num3++;
				int num4 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r10_v1+126]");
				if ((nint)num4 < (nint)0)
				{
					continue;
				}
				goto IL_0292;
			}
			object obj8 = num3 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v678 @ r8_v11+8+v814 @ rcx_v26*8]");
			object obj9 = (nint)0 + (nint)9;
			object obj10 = obj9 + 19;
			object obj11 = obj10 << 4;
			object obj12 = obj11 + obj5;
			goto IL_0685;
			IL_0292:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj13 = default;
			obj12 = obj13;
			goto IL_0685;
			IL_0385:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Func<bool> predicate2 = () =>
			{
				//IL_0113: Expected I4, but got Obj
				//IL_0042: Expected I, but got Obj
				//IL_004a: Expected I, but got Obj
				//IL_005a: Expected Obj, but got I
				//IL_0096: Expected Obj, but got I
				//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fa: Expected I4, but got Unknown
				GameStateMachine gameStateMachine = ((DemoEndDetector)CS_0024_003C_003E8__locals4).gameStateMachine;
				if ((object)((DemoEndDetector)CS_0024_003C_003E8__locals4).gameStateMachine != null)
				{
					IState state = gameStateMachine.CurrentState__BackingField;
					if (gameStateMachine.CurrentState__BackingField != null)
					{
						nint num5 = (nint)typeof(LevelLoopState);
						nint num6 = (nint)state;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
						object obj18 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
						nint num7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
						if (num7 >= 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
							object obj19 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v8+FFFFFFF8+v83 @ rax_v7*8]");
							if (0 == (nint)typeof(LevelLoopState))
							{
								if (((DemoEndDetector)CS_0024_003C_003E8__locals4).cameraService != null)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
									object obj20 = default;
									return (byte)(obj20 ^ 1) != 0;
								}
								goto IL_0105;
							}
						}
					}
					return false;
				}
				goto IL_0105;
				IL_0105:
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			};
			if (obj2 == null)
			{
			}
			UniTask uniTask2 = UniTask.WaitUntil(predicate2, PlayerLoopTiming.Update, this.cancellationToken, flag2);
			bool flag5 = awaiter3 == (UniTask.Awaiter)(object)0;
			awaiter4 = (UniTask.Awaiter)uniTask2.source;
			awaiter6 = awaiter3;
			cancellationToken = this.cancellationToken;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj14 = default;
				bool flag6 = obj14 != null;
				awaiter4 = (UniTask.Awaiter)uniTask2.source;
				awaiter6 = awaiter3;
				cancellationToken = this.cancellationToken;
				if (!flag6)
				{
					_003C_003E1__state = 2;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_0483;
			IL_0685:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v822 @ r8_v3] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r15_v1 (System.Object)+38]");
			object obj15 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ rax_v8+1C]");
			TimeSpan delayTimeSpan = TimeSpan.FromSeconds(0.0);
			if (obj2 == null)
			{
				obj2 = 1;
			}
			bool cancelImmediately = default;
			UniTask uniTask3 = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, (CancellationToken)flag2, cancelImmediately);
			bool flag7 = awaiter3 == (UniTask.Awaiter)(object)0;
			awaiter = (UniTask.Awaiter)uniTask3.source;
			awaiter6 = awaiter3;
			cancellationToken = (CancellationToken)8;
			if (!flag7)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj16 = default;
				bool flag8 = obj16 != null;
				awaiter = (UniTask.Awaiter)uniTask3.source;
				awaiter6 = awaiter3;
				cancellationToken = (CancellationToken)8;
				if (!flag8)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_0385;
			IL_0483:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r15_v1 (System.Object)+20]");
			((GameStateMachine)0).Enter<LevelCompletedState>();
			_003C_003E1__state = -2;
			object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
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

	private GameStateMachine gameStateMachine;

	private ICameraService cameraService;

	private IAudioService audioService;

	private EndingConfig config;

	private bool isDemo;

	private TicketRoom room;

	private bool isEnding;

	private void Construct(GameStateMachine gameStateMachine, ICameraService cameraService, IAudioService audioService, IConfigsProvider configsProvider)
	{
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_01c0: Expected Obj, but got I
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_016e: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		//IL_0117: Expected Obj, but got I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0218: Expected Obj, but got I
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		this.gameStateMachine = gameStateMachine;
		this.cameraService = cameraService;
		this.audioService = audioService;
		nint num = 0;
		object obj2 = default;
		object obj = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v2+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v2+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ r8_v10+v120 @ rax_v30*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v2+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ r8_v10+8+v175 @ rdx_v19*8]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rbp_v3 (Il2CppMethodInfo)+50]");
		object obj8 = num2 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + obj;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ rax_v7+8]");
		EndingConfig endingConfig = ((IConfigsProvider)0).GetConfig<EndingConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v192 @ rax_v8 (GameScripts.Endings.EndingConfig)+8] (should have been resolved before IL gen)");
		EndingConfig endingConfig2 = default;
		config = endingConfig2;
		nint num3 = 0;
		object obj12 = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r9_v3+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_014e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r9_v3+90]");
		object obj13 = 0;
		object obj14 = 0;
		while (true)
		{
			object obj15 = obj14 + obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rcx_v17+v250 @ rax_v19*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj14++;
			object obj16 = obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r9_v3+126]");
			if ((nint)obj16 < 0)
			{
				continue;
			}
			goto IL_014e;
		}
		object obj17 = obj14 + obj14;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rcx_v17+8+v306 @ rdx_v16*8]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ rbp_v4 (Il2CppMethodInfo)+50]");
		object obj18 = num4 + 0;
		object obj19 = obj18 + 19;
		object obj20 = obj19 << 4;
		object obj21 = obj20 + obj12;
		goto IL_015d;
		IL_015d:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ rax_v11+8]");
		GameConfig gameConfig = ((IConfigsProvider)0).GetConfig<GameConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v322 @ rax_v12 (GameScripts.Configs.GameConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
		return;
		IL_014e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_015d;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
	}

	private void Start()
	{
		if (!isDemo)
		{
			return;
		}
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			Action value = StartWatching;
			ticketRoom.OnRestored += value;
			return;
		}
		Action value2 = EndIfCleared;
		room.OnPaidTicketCountChanged += value2;
		if (!isEnding)
		{
			TicketRoom ticketRoom2 = room;
			EndingConfig endingConfig = config;
			if (ticketRoom2.PaidTicketCount__BackingField >= endingConfig.DemoClearedTicketCount__BackingField)
			{
				isEnding = true;
				CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003CEndAsync_003Ed__13 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
	}

	private void OnDestroy()
	{
		Action value = StartWatching;
		room.OnRestored -= value;
		Action value2 = EndIfCleared;
		room.OnPaidTicketCountChanged -= value2;
	}

	private void StartWatching()
	{
		Action value = EndIfCleared;
		room.OnPaidTicketCountChanged += value;
		if (!isEnding)
		{
			TicketRoom ticketRoom = room;
			EndingConfig endingConfig = config;
			if (ticketRoom.PaidTicketCount__BackingField >= endingConfig.DemoClearedTicketCount__BackingField)
			{
				isEnding = true;
				CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003CEndAsync_003Ed__13 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
	}

	private void EndIfCleared()
	{
		if (!isEnding)
		{
			TicketRoom ticketRoom = room;
			EndingConfig endingConfig = config;
			if (ticketRoom.PaidTicketCount__BackingField >= endingConfig.DemoClearedTicketCount__BackingField)
			{
				isEnding = true;
				CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003CEndAsync_003Ed__13 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
	}

	private UniTaskVoid EndAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CEndAsync_003Ed__13 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private bool _003CEndAsync_003Eb__13_0()
	{
		//IL_0022: Expected I4, but got Obj
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool _003CEndAsync_003Eb__13_1()
	{
		//IL_0113: Expected I4, but got Obj
		//IL_0042: Expected I, but got Obj
		//IL_004a: Expected I, but got Obj
		//IL_005a: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected I4, but got Unknown
		GameStateMachine gameStateMachine = this.gameStateMachine;
		if ((object)this.gameStateMachine != null)
		{
			IState state = gameStateMachine.CurrentState__BackingField;
			if (gameStateMachine.CurrentState__BackingField != null)
			{
				nint num = (nint)typeof(LevelLoopState);
				nint num2 = (nint)state;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v8+FFFFFFF8+v83 @ rax_v7*8]");
					if (0 == (nint)typeof(LevelLoopState))
					{
						if (cameraService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj3 = default;
							return (byte)(obj3 ^ 1) != 0;
						}
						goto IL_0105;
					}
				}
			}
			return false;
		}
		goto IL_0105;
		IL_0105:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
