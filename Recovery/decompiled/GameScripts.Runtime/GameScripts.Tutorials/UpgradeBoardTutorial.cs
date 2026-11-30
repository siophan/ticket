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
using GameScripts.Services.TimeService;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;
using GameScripts.TicketRooms;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.Upgrades;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Tutorials;

[Serializable]
public class UpgradeBoardTutorial : Tutorial
{
	[StructLayout((LayoutKind)3)]
	private struct _003CFreezeUntilBoardOpens_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpgradeBoardTutorial _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00d8: Expected Obj, but got I4
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected Obj, but got I4
			//IL_003b: Expected VT, but got I4
			//IL_0081: Expected VT, but got I4
			//IL_0090: Expected I4, but got I8
			//IL_00a0: Expected VT, but got I4
			//IL_00a9: Expected VT, but got I4
			//IL_012f: Expected VT, but got I4
			//IL_03a6: Expected I4, but got I8
			//IL_0353: Expected VT, but got Ref
			//IL_0361: Expected Ref, but got VT
			//IL_0163: Expected Obj, but got I4
			//IL_03f7: Invalid comparison between VT and I4
			//IL_01c8: Expected VT, but got Ref
			//IL_01d6: Expected Ref, but got VT
			//IL_03de: Expected I4, but got VT
			//IL_0302: Expected Obj, but got I
			//IL_031e: Expected I4, but got VT
			UpgradeBoardTutorial CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			object obj;
			CancellationToken cancellationToken;
			UniTask.Awaiter awaiter3 = default;
			bool flag2 = default;
			PlayerLoopTiming playerLoopTiming;
			UniTask.Awaiter awaiter;
			PlayerLoopTiming playerLoopTiming2 = default;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E1__state == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					bool flag = default;
					playerLoopTiming = (flag ? PlayerLoopTiming.LastInitialization : PlayerLoopTiming.Initialization);
					cancellationToken = (CancellationToken)playerLoopTiming2;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_0298;
				}
				bool hasFrozen = CS_0024_003C_003E8__locals10.hasFrozen;
				obj = 0;
				if (hasFrozen)
				{
					goto IL_01e0;
				}
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(CS_0024_003C_003E8__locals10.settleDelay);
				CancellationToken cancellationToken2 = CS_0024_003C_003E8__locals10.CancellationToken;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, (CancellationToken)flag2, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj2 = default;
				bool flag3 = obj2 == null;
				playerLoopTiming2 = PlayerLoopTiming.Update;
				obj = 1;
				awaiter = awaiter3;
				if (flag3)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (CS_0024_003C_003E8__locals10.IsFreezeDue())
			{
				goto IL_01e0;
			}
			goto IL_0397;
			IL_0397:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_01e0:
			CS_0024_003C_003E8__locals10.Freeze();
			Func<bool> predicate = () =>
			{
				if (CS_0024_003C_003E8__locals10.IsBoardOpen())
				{
					return true;
				}
				bool flag7 = CS_0024_003C_003E8__locals10.IsInPlayWithoutMenu();
				return (byte)((flag7 ? 1u : 0u) ^ 1u) != 0;
			};
			CancellationToken cancellationToken3 = CS_0024_003C_003E8__locals10.CancellationToken;
			if (obj == null)
			{
			}
			UniTask uniTask2 = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken3, flag2);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj3 = default;
			bool flag4 = obj3 == null;
			playerLoopTiming = PlayerLoopTiming.Update;
			cancellationToken = cancellationToken3;
			awaiter = awaiter3;
			if (!flag4)
			{
				goto IL_0298;
			}
			_003C_003E1__state = 1;
			_003C_003Eu__1 = awaiter3;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
			return;
			IL_0298:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			CS_0024_003C_003E8__locals10.isFrozen = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj4 = default;
			if (obj4 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B5370");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v654 @ rax_v25 (UnityEngine.Object)+78]");
				((InteractionPromptView)0).Hide();
			}
			bool flag5 = CS_0024_003C_003E8__locals10.IsInPlayWithoutMenu();
			bool flag6 = !flag5;
			playerLoopTiming2 = (PlayerLoopTiming)cancellationToken;
			if (!flag6)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				playerLoopTiming2 = (PlayerLoopTiming)cancellationToken;
			}
			goto IL_0397;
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
	private struct _003CGuideOnBoard_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpgradeBoardTutorial _003C_003E4__this;

		private UpgradeBoard _003Cboard_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_026f: Expected I4, but got I8
			//IL_0286: Invalid comparison between VT and I4
			//IL_01e0: Invalid comparison between VT and I4
			UpgradeBoardTutorial upgradeBoardTutorial = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				UpgradeBoard board = _003C_003E4__this.Board;
				_003Cboard_003E5__2 = board;
				upgradeBoardTutorial.isGuiding = true;
				UpgradeBoardGuide guide = _003Cboard_003E5__2.Guide;
				guide.Show(upgradeBoardTutorial.rank);
				Func<bool> predicate = () =>
				{
					if (_003C_003E4__this.IsOwned())
					{
						return true;
					}
					bool flag2 = _003C_003E4__this.IsBoardOpen();
					return (byte)((flag2 ? 1u : 0u) ^ 1u) != 0;
				};
				CancellationToken cancellationToken = _003C_003E4__this.CancellationToken;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj = default;
				bool flag = obj == null;
				UniTask.Awaiter awaiter2 = default;
				UniTask.Awaiter awaiter = awaiter2;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rbx_v11 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CGuideOnBoard_003Ed__22>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CGuideOnBoard_003Ed__22, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			upgradeBoardTutorial.isGuiding = false;
			if ((bool)_003Cboard_003E5__2)
			{
				UpgradeBoardGuide guide2 = _003Cboard_003E5__2.Guide;
				guide2.Hide();
			}
			_003C_003E1__state = -2;
			_003Cboard_003E5__2 = null;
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
	private struct _003CRoutine_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpgradeBoardTutorial _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_01de: Expected VT, but got I4
			//IL_01ed: Expected I4, but got I8
			//IL_01f6: Expected VT, but got I4
			//IL_0209: Expected Obj, but got I4
			//IL_0015: Expected Obj, but got I4
			//IL_0199: Expected VT, but got I4
			//IL_01a8: Expected I4, but got I8
			//IL_01b1: Expected VT, but got I4
			//IL_01c4: Expected Obj, but got I4
			//IL_0478: Expected I, but got Obj
			//IL_0491: Expected I4, but got I8
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_05c2: Invalid comparison between VT and I4
			//IL_0154: Expected VT, but got I4
			//IL_0163: Expected I4, but got I8
			//IL_016c: Expected VT, but got I4
			//IL_017f: Expected Obj, but got I4
			//IL_0107: Expected VT, but got I4
			//IL_0116: Expected I4, but got I8
			//IL_0127: Expected VT, but got I4
			//IL_013a: Expected Obj, but got I4
			//IL_0581: Expected VT, but got I4
			//IL_058f: Expected VT, but got I8
			//IL_0598: Expected VT, but got I4
			//IL_0458: Expected VT, but got Ref
			//IL_0466: Expected Ref, but got VT
			//IL_0283: Expected Obj, but got I4
			//IL_0420: Expected VT, but got Ref
			//IL_042e: Expected Ref, but got VT
			//IL_03ec: Expected Obj, but got I4
			//IL_00a3: Expected Obj, but got I4
			//IL_0529: Expected VT, but got I4
			//IL_0537: Expected VT, but got I8
			//IL_0540: Expected VT, but got I4
			//IL_038d: Expected VT, but got Ref
			//IL_039b: Expected Ref, but got VT
			//IL_00da: Expected VT, but got Ref
			//IL_00e8: Expected Ref, but got VT
			//IL_0351: Expected Obj, but got I4
			UpgradeBoardTutorial upgradeBoardTutorial = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			UniTask.Awaiter awaiter3 = default;
			object obj2;
			_003CFreezeUntilBoardOpens_003Ed__21 obj4;
			_003CGuideOnBoard_003Ed__22 obj5 = default;
			UniTask.Awaiter awaiter2;
			UniTask.Awaiter awaiter;
			PlayerLoopTiming playerLoopTiming;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_02b6;
				}
				object obj3 = obj - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_03f1;
				}
				if ((nint)obj3 == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj4 = (_003CFreezeUntilBoardOpens_003Ed__21)obj5;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_0356;
				}
				UniTask uniTask = ((Tutorial)_003C_003E4__this).Routine();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj6 = default;
				bool flag2 = obj6 != null;
				awaiter = awaiter3;
				obj2 = 1;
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
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_020e;
			IL_02b6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			UniTask.Awaiter awaiter4;
			if (!_003C_003E4__this.IsGuideDue())
			{
				if (!_003C_003E4__this.IsFreezeDue())
				{
					goto IL_020e;
				}
				_003CFreezeUntilBoardOpens_003Ed__21 obj7 = default;
				obj7.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				if (obj2 == null)
				{
					obj2 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj8 = default;
				bool flag3 = obj8 == null;
				awaiter4 = (UniTask.Awaiter)0;
				obj4 = (_003CFreezeUntilBoardOpens_003Ed__21)4294967295L;
				awaiter2 = (UniTask.Awaiter)0;
				awaiter = awaiter3;
				playerLoopTiming = PlayerLoopTiming.Initialization;
				if (flag3)
				{
					_003C_003E1__state = 3;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
				goto IL_0356;
			}
			obj5.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj9 = default;
			bool flag4 = obj9 == null;
			awaiter4 = (UniTask.Awaiter)0;
			obj5 = (_003CGuideOnBoard_003Ed__22)4294967295L;
			awaiter2 = (UniTask.Awaiter)0;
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
			goto IL_03f1;
			IL_020e:
			if (!_003C_003E4__this.IsOwned())
			{
				Func<bool> predicate = () => _003C_003E4__this.IsOwned() || _003C_003E4__this.IsGuideDue() || _003C_003E4__this.IsFreezeDue();
				CancellationToken cancellationToken = _003C_003E4__this.CancellationToken;
				if (obj2 == null)
				{
					obj2 = 1;
				}
				bool cancelImmediately = default;
				UniTask uniTask2 = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj10 = default;
				bool flag5 = obj10 == null;
				awaiter = awaiter3;
				playerLoopTiming = PlayerLoopTiming.Update;
				if (!flag5)
				{
					goto IL_02b6;
				}
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter3;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder4 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
				return;
			}
			nint num = (nint)upgradeBoardTutorial;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v509 @ rdx_v31 (Il2CppClass<GameScripts.Tutorials.UpgradeBoardTutorial>)+1B0] (should have been resolved before IL gen)");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0356:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			obj5 = (_003CGuideOnBoard_003Ed__22)obj4;
			goto IL_020e;
			IL_03f1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_020e;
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

	private UpgradeRank rank;

	private InputActionReference boardAction;

	private float settleDelay = 1f;

	private IUpgradesService upgradesService;

	private IUIService uiService;

	private IInputService inputService;

	private ILevelsService levelsService;

	private ITimeService timeService;

	private bool hasFrozen;

	private bool isFrozen;

	private bool isGuiding;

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

	private UpgradeBoard Board
	{
		get
		{
			//IL_000d: Expected I, but got Obj
			//IL_00a5: Expected Obj, but got I
			//IL_004b: Expected Obj, but got I
			//IL_0054: Expected Obj, but got I4
			//IL_00e8: Expected Obj, but got I
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			IUIService iUIService = uiService;
			nint num;
			object obj2 = default;
			object obj;
			if (uiService != null)
			{
				num = (nint)iUIService;
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_008b;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
				obj = 0;
				obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r8_v1+v61 @ rax_v9*8]");
					if ((nint)0 == 0)
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_008b;
				}
				goto IL_00be;
			}
			return (UpgradeBoard)(object)new NullReferenceException();
			IL_00be:
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r8_v1+8+v116 @ rdx_v7*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdi_v1 (Il2CppMethodInfo)+50]");
			object obj6 = num3 + 0;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_00aa;
			IL_00aa:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v133 @ rax_v4+8] (should have been resolved before IL gen)");
			goto IL_00be;
			IL_008b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdi_v1 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_00aa;
		}
	}

	public UpgradeBoardTutorial()
	{
	}

	private UpgradeBoardTutorial(UpgradeBoardTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		: base(config, tutorialService)
	{
		rank = authored.rank;
		boardAction = authored.boardAction;
		settleDelay = authored.settleDelay;
	}

	public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		UpgradeBoardTutorial upgradeBoardTutorial = (UpgradeBoardTutorial)new Tutorial(config, tutorialService);
		upgradeBoardTutorial.settleDelay = 1f;
		if (this != null)
		{
			upgradeBoardTutorial.rank = rank;
			upgradeBoardTutorial.boardAction = boardAction;
			upgradeBoardTutorial.settleDelay = settleDelay;
			return upgradeBoardTutorial;
		}
		return (Tutorial)(object)new NullReferenceException();
	}

	private void Construct(IUpgradesService upgradesService, IUIService uiService, IInputService inputService, ILevelsService levelsService, ITimeService timeService)
	{
		this.upgradesService = upgradesService;
		this.uiService = uiService;
		this.inputService = inputService;
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
		ITimeService timeService2 = default;
		this.timeService = timeService2;
	}

	public override void Stop()
	{
		//IL_0062: Expected Obj, but got I
		//IL_0078: Expected Obj, but got I
		base.Stop();
		if (isFrozen)
		{
			isFrozen = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v15 (UnityEngine.Object)+88]");
				((SpotlightView)0).HideNow();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v15 (UnityEngine.Object)+78]");
				((InteractionPromptView)0).HideNow();
			}
			if (IsInPlayWithoutMenu())
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
		if (isGuiding)
		{
			isGuiding = false;
			UpgradeBoard board = Board;
			if ((bool)board)
			{
				UpgradeBoardGuide guide = board.Guide;
				guide.HideNow();
			}
		}
	}

	protected unsafe override UniTask Routine()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CRoutine_003Ed__20 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe UniTask FreezeUntilBoardOpens()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CFreezeUntilBoardOpens_003Ed__21 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe UniTask GuideOnBoard()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CGuideOnBoard_003Ed__22 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private bool IsOwned()
	{
		//IL_0111: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d5: Expected Obj, but got I
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		IUpgradesService upgradesService = this.upgradesService;
		if (this.upgradesService != null)
		{
			nint num = (nint)upgradesService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+v60 @ rax_v10*8]");
				if (0 == (nint)typeof(IUpgradesService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+8+v118 @ rcx_v9*8]");
			object obj6 = (nint)0 + (nint)2;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0094;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v115 @ rax_v3] (should have been resolved before IL gen)");
		object obj10 = default;
		return obj10 == null;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	private bool IsGuideDue()
	{
		//IL_008d: Expected I4, but got Obj
		if (AreHintsShown && IsInPlay() && IsBoardOpen())
		{
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
				bool result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	private bool IsFreezeDue()
	{
		//IL_01f3: Expected I4, but got Obj
		//IL_0091: Expected Obj, but got I
		//IL_0142: Expected Obj, but got I
		//IL_0164: Expected Obj, but got I
		UnityEngine.Object obj2;
		if (levelsService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (!(obj != null))
			{
				obj2 = null;
				goto IL_01f8;
			}
			if (levelsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj3 = default;
				if (obj3 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v19+28]");
					obj2 = (UnityEngine.Object)0;
					goto IL_01f8;
				}
			}
		}
		goto IL_01e5;
		IL_01e5:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01f8:
		if (!AreHintsShown || !(obj2 != null) || !IsInPlayWithoutMenu())
		{
			goto IL_01df;
		}
		if ((object)obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rbx_v3 (UnityEngine.Object)+28]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rbx_v3 (UnityEngine.Object)+28]");
				if (((PlayerHands)0).IsHoldingTicket)
				{
					goto IL_01df;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rbx_v3 (UnityEngine.Object)+28]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rbx_v3 (UnityEngine.Object)+28]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v16+170]");
					if ((nint)0 != 0)
					{
						goto IL_01df;
					}
					if (upgradesService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
						bool result = default;
						return result;
					}
				}
			}
		}
		goto IL_01e5;
		IL_01df:
		return false;
	}

	private bool IsInPlay()
	{
		//IL_0118: Expected I4, but got Obj
		//IL_0042: Expected I, but got Obj
		//IL_004a: Expected I, but got Obj
		//IL_005a: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		GameStateMachine gameStateMachine = base.gameStateMachine;
		if ((object)base.gameStateMachine != null)
		{
			IState state = gameStateMachine.CurrentState__BackingField;
			if (gameStateMachine.CurrentState__BackingField != null)
			{
				nint num = (nint)typeof(LevelLoopState);
				nint num2 = (nint)state;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdx_v3 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r8_v3 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v8+FFFFFFF8+v85 @ rax_v7*8]");
					if (0 == (nint)typeof(LevelLoopState))
					{
						if (uiService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							UnityEngine.Object obj3 = default;
							return obj3 != null;
						}
						goto IL_010a;
					}
				}
			}
			return false;
		}
		goto IL_010a;
		IL_010a:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsInPlayWithoutMenu()
	{
		//IL_007f: Expected I4, but got Obj
		if (IsInPlay())
		{
			if (timeService == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				bool flag = IsBoardOpen();
				return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
			}
		}
		return false;
	}

	private bool IsBoardOpen()
	{
		//IL_005a: Expected I4, but got Obj
		UpgradeBoard board = Board;
		bool flag = board;
		if (!flag)
		{
			return flag;
		}
		if ((object)board != null)
		{
			return ((UIPopup)board).IsOpen__BackingField;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void Freeze()
	{
		//IL_0038: Expected I, but got Obj
		//IL_0041: Expected Obj, but got I4
		//IL_0082: Expected I, but got Obj
		//IL_008b: Expected Obj, but got I4
		//IL_00a7: Expected I, but got Obj
		//IL_013f: Expected Obj, but got I
		//IL_0143: Expected I, but got Obj
		//IL_0153: Expected Obj, but got I
		//IL_00df: Expected Obj, but got I
		//IL_00e8: Expected Obj, but got I4
		//IL_01c9: Expected I, but got VT
		//IL_03df: Expected Obj, but got I
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected Obj, but got Unknown
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_01ff: Expected Obj, but got I
		//IL_0237: Expected I, but got Obj
		//IL_027c: Expected I, but got Obj
		//IL_028c: Expected Obj, but got I
		//IL_02ab: Expected Obj, but got I
		//IL_02d6: Expected I, but got Obj
		//IL_02e6: Expected Obj, but got I
		//IL_0464: Expected I, but got Obj
		//IL_0366: Expected I, but got Obj
		//IL_049a: Expected Obj, but got I
		hasFrozen = true;
		bool flag = inputService == null;
		IUIService iUIService = (IUIService)inputService;
		IntPtr intPtr = default;
		nint num = intPtr;
		UpgradesConfig upgradesConfig = (UpgradesConfig)(object)this;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			iUIService = uiService;
			bool flag2 = uiService == null;
			num = (nint)typeof(IInputService);
			upgradesConfig = (UpgradesConfig)50;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				UpgradesConfig upgradesConfig2 = (UpgradesConfig)configsProvider;
				bool flag3 = configsProvider == null;
				num = (nint)typeof(IUIService);
				upgradesConfig = (UpgradesConfig)7;
				if (!flag3)
				{
					nint num2 = 0;
					nint num3 = (nint)upgradesConfig2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r10_v4 (Il2CppClass<GameScripts.Upgrades.UpgradesConfig>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_011f;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r10_v4 (Il2CppClass<GameScripts.Upgrades.UpgradesConfig>)+90]");
					object obj = 0;
					object obj2 = 0;
					while (true)
					{
						object obj3 = obj2 + obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r8_v14+v267 @ rax_v34*8]");
						if ((nint)0 == 0)
						{
							break;
						}
						obj2++;
						object obj4 = obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r10_v4 (Il2CppClass<GameScripts.Upgrades.UpgradesConfig>)+126]");
						if ((nint)obj4 < 0)
						{
							continue;
						}
						goto IL_011f;
					}
					object obj5 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r8_v14+8+v358 @ rdx_v25*8]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rsi_v4 (Il2CppMethodInfo)+50]");
					object obj6 = num4 + 0;
					object obj7 = obj6 + 19;
					object obj8 = obj7 << 4;
					object obj9 = obj8 + num3;
					goto IL_012e;
				}
			}
		}
		goto IL_049b;
		IL_049b:
		throw new NullReferenceException();
		IL_011f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_012e;
		IL_012e:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v11+8]");
		nint num5 = (nint)((IConfigsProvider)0).GetConfig<UpgradesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ rax_v12 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+8]");
		iUIService = (IUIService)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v374 @ rax_v12 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+8] (should have been resolved before IL gen)");
		UpgradesConfig upgradesConfig3 = default;
		bool flag4 = (object)upgradesConfig3 == null;
		nint num6 = 0;
		num = num5;
		upgradesConfig = (UpgradesConfig)configsProvider;
		if (!flag4)
		{
			UpgradeRankConfig upgradeRankConfig = upgradesConfig3.GetRank(rank);
			bool flag5 = upgradeRankConfig == null;
			num6 = 0;
			iUIService = null;
			num = (nint)rank;
			upgradesConfig = upgradesConfig3;
			if (!flag5)
			{
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v446 @ rdx_v12 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
				object obj10 = 0;
				string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(((UpgradeCardConfig)upgradeRankConfig).Title__BackingField, (object[])obj10);
				object obj11 = default;
				bool flag6 = obj11 == null;
				num6 = 0;
				iUIService = null;
				num = (nint)obj10;
				upgradesConfig = (UpgradesConfig)(object)((UpgradeCardConfig)upgradeRankConfig).Title__BackingField;
				if (!flag6)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+88]");
					bool flag7 = (nint)0 == 0;
					num6 = 0;
					iUIService = null;
					num = (nint)obj10;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+88]");
					upgradesConfig = (UpgradesConfig)0;
					if (!flag7)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+88]");
						((SpotlightView)0).Show();
						TutorialsConfig.TutorialConfig tutorialConfig = config;
						bool flag8 = config == null;
						num6 = 0;
						iUIService = null;
						num = unchecked((nint)null);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+88]");
						upgradesConfig = (UpgradesConfig)0;
						if (!flag8)
						{
							object[] array = new object[1];
							bool flag9 = array == null;
							num6 = 0;
							iUIService = null;
							num = 1;
							upgradesConfig = (UpgradesConfig)(object)typeof(object[]);
							if (!flag9)
							{
								if (localizedStringOrEmpty != null)
								{
									nint num8 = (nint)array;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v458 @ rdx_v21 (Il2CppClass<System.Object[]>)+40]");
									num = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
									object obj12 = default;
									bool flag10 = obj12 == null;
									num6 = 0;
									iUIService = null;
									upgradesConfig = (UpgradesConfig)(object)localizedStringOrEmpty;
									if (flag10)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
										object obj13 = default;
										throw obj13;
									}
								}
								array[0] = localizedStringOrEmpty;
								string localizedStringOrEmpty2 = LocalizedStringExtensions.GetLocalizedStringOrEmpty(tutorialConfig.Message__BackingField, array);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+78]");
								bool flag11 = (nint)0 == 0;
								num6 = 0;
								iUIService = null;
								num = (nint)array;
								upgradesConfig = (UpgradesConfig)(object)tutorialConfig.Message__BackingField;
								if (!flag11)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+78]");
									((InteractionPromptView)0).Show(localizedStringOrEmpty2, boardAction);
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_049b;
	}

	private void Unfreeze()
	{
		//IL_005b: Expected Obj, but got I
		isFrozen = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		UnityEngine.Object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B5370");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4 (UnityEngine.Object)+78]");
			((InteractionPromptView)0).Hide();
		}
		if (IsInPlayWithoutMenu())
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void UnfreezeNow()
	{
		//IL_005c: Expected Obj, but got I
		//IL_0072: Expected Obj, but got I
		if (isFrozen)
		{
			isFrozen = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v5 (UnityEngine.Object)+88]");
				((SpotlightView)0).HideNow();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v5 (UnityEngine.Object)+78]");
				((InteractionPromptView)0).HideNow();
			}
			if (IsInPlayWithoutMenu())
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
	}

	private void HandBackControls()
	{
		if (IsInPlayWithoutMenu())
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void StopGuidingNow()
	{
		if (isGuiding)
		{
			isGuiding = false;
			UpgradeBoard board = Board;
			if ((bool)board)
			{
				UpgradeBoardGuide guide = board.Guide;
				guide.HideNow();
			}
		}
	}

	private bool _003CRoutine_003Eb__20_0()
	{
		if (!IsOwned() && !IsGuideDue())
		{
			return IsFreezeDue();
		}
		return true;
	}

	private unsafe UniTask _003C_003En__0()
	{
		//IL_0017: Expected native int or pointer, but got VT
		UniTask uniTask = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, base.Routine().source);
		return uniTask;
	}

	private bool _003CFreezeUntilBoardOpens_003Eb__21_0()
	{
		if (IsBoardOpen())
		{
			return true;
		}
		bool flag = IsInPlayWithoutMenu();
		return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
	}

	private bool _003CGuideOnBoard_003Eb__22_0()
	{
		if (IsOwned())
		{
			return true;
		}
		bool flag = IsBoardOpen();
		return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
	}
}
