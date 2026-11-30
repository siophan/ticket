using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.States;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;
using GameScripts.TicketRooms;
using GameScripts.UI.Common;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Tutorials;

[Serializable]
public abstract class SpotlightTutorial : Tutorial
{
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public Collider target;

		public SpotlightTutorial _003C_003E4__this;

		internal bool _003CTeachOnceDue_003Eb__1()
		{
			//IL_00f5: Expected I4, but got Obj
			//IL_00c3: Expected I, but got Obj
			if (_003C_003E4__this != null)
			{
				if (_003C_003E4__this.IsDoneInRoom())
				{
					goto IL_00e1;
				}
				if (_003C_003E4__this != null)
				{
					if (!_003C_003E4__this.IsMoment())
					{
						goto IL_00e1;
					}
					SpotlightTutorial spotlightTutorial = _003C_003E4__this;
					if (_003C_003E4__this != null)
					{
						TicketRoom room = _003C_003E4__this.Room;
						nint num = (nint)spotlightTutorial;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v146 @ r9_v1 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+200] (should have been resolved before IL gen)");
						object obj = default;
						return obj == null;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_00e1:
			return true;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CRoutine_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpotlightTutorial _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0174: Expected VT, but got I4
			//IL_0183: Expected I4, but got I8
			//IL_018c: Expected VT, but got I4
			//IL_019f: Expected Obj, but got I4
			//IL_0015: Expected Obj, but got I4
			//IL_012f: Expected VT, but got I4
			//IL_013e: Expected I4, but got I8
			//IL_0147: Expected VT, but got I4
			//IL_015a: Expected Obj, but got I4
			//IL_00ea: Expected VT, but got I4
			//IL_00f9: Expected I4, but got I8
			//IL_0102: Expected VT, but got I4
			//IL_0115: Expected Obj, but got I4
			//IL_032a: Expected VT, but got Ref
			//IL_0338: Expected Ref, but got VT
			//IL_01e1: Expected Obj, but got I4
			//IL_02dc: Expected I, but got Obj
			//IL_02f5: Expected I4, but got I8
			//IL_0405: Invalid comparison between VT and I4
			//IL_0086: Expected Obj, but got I4
			//IL_03db: Expected VT, but got I4
			//IL_02bc: Expected VT, but got Ref
			//IL_02ca: Expected Ref, but got VT
			//IL_00bd: Expected VT, but got Ref
			//IL_00cb: Expected Ref, but got VT
			//IL_0288: Expected Obj, but got I4
			object obj = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			UniTask.Awaiter awaiter3 = default;
			object obj3;
			UniTask.Awaiter awaiter;
			PlayerLoopTiming playerLoopTiming;
			if (!flag)
			{
				object obj2 = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj3 = 0;
					goto IL_0216;
				}
				if ((nint)obj2 == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj3 = 0;
					goto IL_028d;
				}
				UniTask uniTask = ((Tutorial)_003C_003E4__this).Routine();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj4 = default;
				bool flag2 = obj4 != null;
				UniTask.Awaiter awaiter4 = awaiter3;
				obj3 = 1;
				playerLoopTiming = PlayerLoopTiming.Initialization;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			else
			{
				UniTask.Awaiter awaiter4 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				obj3 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Func<bool> predicate = _003C_003E4__this.IsRoomReady;
			CancellationToken cancellationToken = _003C_003E4__this.CancellationToken;
			if (obj3 == null)
			{
				obj3 = 1;
			}
			bool cancelImmediately = default;
			UniTask uniTask2 = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj5 = default;
			bool flag3 = obj5 == null;
			awaiter = awaiter3;
			playerLoopTiming = PlayerLoopTiming.Update;
			if (!flag3)
			{
				goto IL_0216;
			}
			_003C_003E1__state = 1;
			_003C_003Eu__1 = awaiter3;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
			return;
			IL_0225:
			if (!_003C_003E4__this.IsDoneInRoom())
			{
				_003CTeachOnceDue_003Ed__19 obj6 = default;
				obj6.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				if (obj3 == null)
				{
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj7 = default;
				bool flag4 = obj7 == null;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter = awaiter3;
				playerLoopTiming = PlayerLoopTiming.Initialization;
				if (flag4)
				{
					_003C_003E1__state = 2;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
				goto IL_028d;
			}
			nint num = (nint)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v409 @ rdx_v17 (Il2CppClass<System.Object>)+1B0] (should have been resolved before IL gen)");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0216:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0225;
			IL_028d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0225;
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
	private struct _003CTeachOnceDue_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpotlightTutorial _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0254: Expected VT, but got I4
			//IL_0263: Expected I4, but got I8
			//IL_026c: Expected VT, but got I4
			//IL_027f: Expected Obj, but got I4
			//IL_0026: Expected Obj, but got I4
			//IL_01ff: Expected VT, but got I4
			//IL_020e: Expected I4, but got I8
			//IL_0217: Expected VT, but got I4
			//IL_022a: Expected Obj, but got I4
			//IL_023a: Expected I4, but got VT
			//IL_0643: Expected I4, but got I8
			//IL_034b: Expected Obj, but got I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0734: Invalid comparison between VT and I4
			//IL_01a9: Expected VT, but got I4
			//IL_01b8: Expected I4, but got I8
			//IL_01c1: Expected Obj, but got I4
			//IL_01ca: Expected VT, but got I4
			//IL_01dd: Expected Obj, but got I4
			//IL_05f7: Expected VT, but got I4
			//IL_05a7: Expected I4, but got VT
			//IL_014b: Expected VT, but got I4
			//IL_015a: Expected I4, but got I8
			//IL_0163: Expected Obj, but got I4
			//IL_016c: Expected VT, but got I4
			//IL_017f: Expected Obj, but got I4
			//IL_018f: Expected I4, but got VT
			//IL_06ab: Expected VT, but got I4
			//IL_061c: Expected VT, but got Ref
			//IL_062a: Expected Ref, but got VT
			//IL_02fa: Expected Obj, but got I4
			//IL_03cf: Expected I, but got Obj
			//IL_00e8: Expected Obj, but got I4
			//IL_011e: Expected VT, but got Ref
			//IL_012c: Expected Ref, but got VT
			//IL_0414: Expected Obj, but got I4
			//IL_04b7: Expected I4, but got VT
			//IL_0587: Expected VT, but got I4
			//IL_04f4: Expected VT, but got Ref
			//IL_0502: Expected Ref, but got VT
			//IL_0488: Expected Obj, but got I4
			//IL_05cc: Expected VT, but got Ref
			//IL_05da: Expected Ref, but got VT
			//IL_0559: Expected Obj, but got I4
			SpotlightTutorial spotlightTutorial = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			UniTask.Awaiter awaiter3 = default;
			object obj2;
			PlayerLoopTiming playerLoopTiming2;
			object obj4;
			bool flag3 = default;
			CancellationToken cancellationToken = default;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				PlayerLoopTiming playerLoopTiming = default;
				UniTask.Awaiter awaiter;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					bool flag2 = (byte)playerLoopTiming != 0;
					playerLoopTiming2 = (PlayerLoopTiming)cancellationToken;
					goto IL_0338;
				}
				object obj3 = obj - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj4 = 0;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					bool flag2 = (byte)playerLoopTiming != 0;
					goto IL_0595;
				}
				if ((nint)obj3 == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj4 = 0;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					bool flag2 = (byte)playerLoopTiming != 0;
					playerLoopTiming2 = (PlayerLoopTiming)cancellationToken;
					goto IL_04c5;
				}
				Func<bool> predicate = () => _003C_003E4__this.IsDoneInRoom() || _003C_003E4__this.IsMoment();
				CancellationToken cancellationToken2 = _003C_003E4__this.CancellationToken;
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken2, flag3);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj5 = default;
				bool flag4 = obj5 != null;
				awaiter = awaiter3;
				obj2 = 1;
				cancellationToken = cancellationToken2;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			else
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (!_003C_003E4__this.IsDoneInRoom())
			{
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(spotlightTutorial.settleDelay);
				CancellationToken cancellationToken3 = _003C_003E4__this.CancellationToken;
				if (obj2 == null)
				{
					obj2 = 1;
				}
				bool cancelImmediately = default;
				UniTask uniTask2 = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, (CancellationToken)flag3, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj6 = default;
				bool flag5 = obj6 == null;
				UniTask.Awaiter awaiter = awaiter3;
				bool flag2 = false;
				playerLoopTiming2 = PlayerLoopTiming.Update;
				if (!flag5)
				{
					goto IL_0338;
				}
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter3;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
				return;
			}
			goto IL_0634;
			IL_0350:
			if (!_003C_003E4__this.IsDoneInRoom() && _003C_003E4__this.IsMoment())
			{
				_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass19_0();
				CS_0024_003C_003E8__locals11._003C_003E4__this = _003C_003E4__this;
				TicketRoom room = _003C_003E4__this.Room;
				nint num = (nint)spotlightTutorial;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v782 @ r8_v13 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+1F0] (should have been resolved before IL gen)");
				Collider target = default;
				CS_0024_003C_003E8__locals11.target = target;
				if (obj4 == null)
				{
					obj4 = 1;
				}
				UniTask.Awaiter awaiter;
				bool flag2;
				if (CS_0024_003C_003E8__locals11.target != null)
				{
					_003C_003E4__this.ShowSpotlight(CS_0024_003C_003E8__locals11.target);
					Func<bool> predicate2 = () =>
					{
						//IL_00f5: Expected I4, but got Obj
						//IL_00c3: Expected I, but got Obj
						if (CS_0024_003C_003E8__locals11._003C_003E4__this != null)
						{
							if (CS_0024_003C_003E8__locals11._003C_003E4__this.IsDoneInRoom())
							{
								goto IL_00e1;
							}
							if (CS_0024_003C_003E8__locals11._003C_003E4__this != null)
							{
								if (!CS_0024_003C_003E8__locals11._003C_003E4__this.IsMoment())
								{
									goto IL_00e1;
								}
								SpotlightTutorial spotlightTutorial2 = CS_0024_003C_003E8__locals11._003C_003E4__this;
								if (CS_0024_003C_003E8__locals11._003C_003E4__this != null)
								{
									TicketRoom room2 = CS_0024_003C_003E8__locals11._003C_003E4__this.Room;
									nint num2 = (nint)spotlightTutorial2;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v146 @ r9_v1 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+200] (should have been resolved before IL gen)");
									object obj9 = default;
									return obj9 == null;
								}
							}
						}
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
						IL_00e1:
						return true;
					};
					CancellationToken cancellationToken4 = _003C_003E4__this.CancellationToken;
					if (obj2 == null)
					{
						obj2 = 1;
					}
					UniTask uniTask3 = UniTask.WaitUntil(predicate2, PlayerLoopTiming.Update, cancellationToken4, flag3);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
					object obj7 = default;
					bool flag6 = obj7 == null;
					awaiter = awaiter3;
					flag2 = true;
					playerLoopTiming2 = (PlayerLoopTiming)cancellationToken4;
					if (!flag6)
					{
						goto IL_04c5;
					}
					_003C_003E1__state = 3;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
				_003C_003E4__this.HideSpotlight();
				CancellationToken cancellationToken5 = _003C_003E4__this.CancellationToken;
				if (obj2 == null)
				{
					obj2 = 1;
				}
				UniTask uniTask4 = UniTask.NextFrame(cancellationToken5);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj8 = default;
				bool flag7 = obj8 == null;
				awaiter = awaiter3;
				flag2 = false;
				cancellationToken = (CancellationToken)0;
				if (!flag7)
				{
					goto IL_0595;
				}
				_003C_003E1__state = 2;
				_003C_003Eu__1 = awaiter3;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder4 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
				return;
			}
			_003C_003E4__this.HideSpotlight();
			cancellationToken = (CancellationToken)playerLoopTiming2;
			goto IL_0634;
			IL_0338:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			obj4 = 0;
			goto IL_0350;
			IL_04c5:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0350;
			IL_0634:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0595:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			playerLoopTiming2 = (PlayerLoopTiming)cancellationToken;
			goto IL_0350;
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

	private InputActionReference action;

	private float settleDelay = 1f;

	private ILevelsService levelsService;

	private IUIService uiService;

	private IInputService inputService;

	private bool isSpotlightShown;

	private TicketRoom Room
	{
		get
		{
			//IL_008e: Expected Obj, but got I
			if (levelsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				UnityEngine.Object obj = default;
				if (!(obj != null))
				{
					return null;
				}
				if (levelsService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj2 = default;
					if (obj2 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v8+28]");
						return (TicketRoom)0;
					}
				}
			}
			return (TicketRoom)(object)new NullReferenceException();
		}
	}

	protected virtual LayerMask SightBlockers
	{
		get
		{
			//IL_0149: Expected VT, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ab: Expected Obj, but got I
			//IL_004b: Expected Obj, but got I
			//IL_0054: Expected Obj, but got I4
			//IL_00e3: Expected VT, but got I
			//IL_010d: Expected Obj, but got I
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Expected Obj, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			IConfigsProvider configsProvider = base.configsProvider;
			if (base.configsProvider != null)
			{
				nint num = (nint)configsProvider;
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_008b;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6+v100 @ rax_v12*8]");
					if ((nint)0 == 0)
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_008b;
				}
				object obj5 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6+8+v155 @ rdx_v8*8]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdi_v2 (Il2CppMethodInfo)+50]");
				object obj6 = num3 + 0;
				object obj7 = obj6 + 19;
				object obj8 = obj7 << 4;
				object obj9 = obj8 + num;
				goto IL_009a;
			}
			goto IL_013b;
			IL_009a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rax_v4+8]");
			PlayerConfig playerConfig = ((IConfigsProvider)0).GetConfig<PlayerConfig>();
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v171 @ rax_v5 (GameScripts.Players.PlayerConfig)+8] (should have been resolved before IL gen)");
			object obj10 = default;
			if (obj10 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v6+50]");
				return (LayerMask)0;
			}
			goto IL_013b;
			IL_013b:
			NullReferenceException ex = new NullReferenceException();
			return (LayerMask)ex;
			IL_008b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_009a;
		}
	}

	protected SpotlightTutorial()
	{
	}

	protected SpotlightTutorial(SpotlightTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		: base(config, tutorialService)
	{
		action = authored.action;
		settleDelay = authored.settleDelay;
	}

	private void Construct(ILevelsService levelsService, IUIService uiService, IInputService inputService)
	{
		this.levelsService = levelsService;
		this.uiService = uiService;
		this.inputService = inputService;
	}

	protected abstract bool IsDone(TicketRoom room);

	protected abstract bool IsDue(TicketRoom room);

	protected abstract Collider FindTarget(TicketRoom room);

	protected abstract bool IsStillTarget(TicketRoom room, Collider target);

	public override void Stop()
	{
		//IL_0057: Expected Obj, but got I
		//IL_006d: Expected Obj, but got I
		base.Stop();
		if (isSpotlightShown)
		{
			isSpotlightShown = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v6 (UnityEngine.Object)+88]");
				((SpotlightView)0).HideNow();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v6 (UnityEngine.Object)+70]");
				((InteractionPromptView)0).HideNow();
			}
		}
	}

	protected unsafe override UniTask Routine()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CRoutine_003Ed__18 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe UniTask TeachOnceDue()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CTeachOnceDue_003Ed__19 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private bool IsRoomReady()
	{
		//IL_0065: Expected I4, but got Obj
		TicketRoom room = Room;
		bool flag = room != null;
		if (!flag)
		{
			return flag;
		}
		TicketRoom room2 = Room;
		if ((object)room2 != null)
		{
			return room2.IsRestored__BackingField;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsDoneInRoom()
	{
		//IL_0035: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_0055: Expected Obj, but got I
		bool flag;
		while (true)
		{
			TicketRoom room = Room;
			flag = room != null;
			if (!flag)
			{
				break;
			}
			TicketRoom room2 = Room;
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r8_v2 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+1D0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r8_v2 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+1D8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v68 @ r9_v1 (should have been resolved before IL gen)");
		}
		return flag;
	}

	private bool IsMoment()
	{
		//IL_02c7: Expected I4, but got Obj
		//IL_0092: Expected I, but got Obj
		//IL_009a: Expected I, but got Obj
		//IL_00aa: Expected Obj, but got I
		//IL_00e6: Expected Obj, but got I
		//IL_0289: Expected I, but got Obj
		//IL_0299: Expected Obj, but got I
		//IL_02a9: Expected Obj, but got I
		TicketRoom room = Room;
		if (room != null)
		{
			GameStateMachine gameStateMachine = base.gameStateMachine;
			if ((object)base.gameStateMachine == null)
			{
				goto IL_02b9;
			}
			IState state = gameStateMachine.CurrentState__BackingField;
			if (gameStateMachine.CurrentState__BackingField != null)
			{
				nint num = (nint)typeof(LevelLoopState);
				nint num2 = (nint)state;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v5 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v11+FFFFFFF8+v89 @ rax_v10*8]");
					if (0 == (nint)typeof(LevelLoopState))
					{
						if (uiService == null)
						{
							goto IL_02b9;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						UnityEngine.Object obj3 = default;
						if (obj3 != null)
						{
							if (inputService == null)
							{
								goto IL_02b9;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj4 = default;
							if (obj4 != null && AreHintsShown)
							{
								if ((object)room == null || (object)room.playerHands == null)
								{
									goto IL_02b9;
								}
								if (!room.playerHands.IsHoldingTicket)
								{
									PlayerHands playerHands = room.playerHands;
									if ((object)room.playerHands == null)
									{
										goto IL_02b9;
									}
									if (!playerHands.IsHoldingNote__BackingField)
									{
										nint num4 = (nint)this;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ r8_v8 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+1E0]");
										object obj5 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ r8_v8 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+1E8]");
										object obj6 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v275 @ rax_v18 (should have been resolved before IL gen)");
									}
								}
							}
						}
					}
				}
			}
		}
		return false;
		IL_02b9:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void ShowSpotlight(Collider target)
	{
		//IL_0019: Expected I, but got Obj
		//IL_0041: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I
		//IL_00c8: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v130 @ rdx_v3 (Il2CppClass<GameScripts.Tutorials.SpotlightTutorial>)+1C0] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v4+88]");
		LayerMask sightBlockers = default;
		((SpotlightView)0).Show(target, sightBlockers);
		if (!isSpotlightShown)
		{
			TutorialsConfig.TutorialConfig tutorialConfig = config;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ rdx_v7 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
			object arguments = 0;
			string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(tutorialConfig.Message__BackingField, (object[])arguments);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v4+70]");
			((InteractionPromptView)0).Show(localizedStringOrEmpty, action);
		}
		isSpotlightShown = true;
	}

	private void HideSpotlight()
	{
		//IL_0060: Expected Obj, but got I
		if (isSpotlightShown)
		{
			isSpotlightShown = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B5370");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v5 (UnityEngine.Object)+70]");
				((InteractionPromptView)0).Hide();
			}
		}
	}

	private void HideSpotlightNow()
	{
		//IL_0051: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		if (isSpotlightShown)
		{
			isSpotlightShown = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v5 (UnityEngine.Object)+88]");
				((SpotlightView)0).HideNow();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v5 (UnityEngine.Object)+70]");
				((InteractionPromptView)0).HideNow();
			}
		}
	}

	private unsafe UniTask _003C_003En__0()
	{
		//IL_0017: Expected native int or pointer, but got VT
		UniTask uniTask = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, base.Routine().source);
		return uniTask;
	}

	private bool _003CTeachOnceDue_003Eb__19_0()
	{
		if (IsDoneInRoom())
		{
			return true;
		}
		return IsMoment();
	}
}
