using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.TutorialService;
using UnityEngine;

namespace GameScripts.Core.States;

public class LevelPreparationState : AsyncState
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEnterAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelPreparationState _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected Obj, but got I4
			//IL_003b: Expected VT, but got I4
			//IL_00dc: Expected Obj, but got I4
			//IL_0081: Expected VT, but got I4
			//IL_0090: Expected I4, but got I8
			//IL_0099: Expected VT, but got I4
			//IL_0125: Expected VT, but got Ref
			//IL_02a6: Expected Obj, but got I
			//IL_02b5: Expected I4, but got I8
			//IL_037a: Invalid comparison between VT and I4
			//IL_0155: Expected Obj, but got I4
			//IL_015e: Expected VT, but got I4
			//IL_02ea: Expected VT, but got Ref
			//IL_02f8: Expected Ref, but got VT
			//IL_033c: Invalid comparison between VT and I4
			//IL_0361: Expected VT, but got Obj
			//IL_0231: Expected VT, but got Obj
			//IL_025f: Expected VT, but got Ref
			//IL_026d: Expected Ref, but got VT
			object CS_0024_003C_003E8__locals1 = _003C_003E4__this;
			object obj;
			UniTask.Awaiter awaiter3 = default;
			CancellationToken cancellationToken2;
			CancellationToken cancellationToken;
			UniTask.Awaiter awaiter4;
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
				if (_003C_003E1__state == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_0277;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj2 = default;
				bool flag = obj2 != null;
				obj = 0;
				if (flag)
				{
					goto IL_0183;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Task task = default;
				UniTask uniTask = UniTaskExtensions.AsUniTask(task);
				cancellationToken = this.cancellationToken;
				IUniTaskSource uniTaskSource = default;
				UniTask uniTask2 = UniTaskExtensions.AttachExternalCancellation((UniTask)(&uniTaskSource), this.cancellationToken);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj3 = default;
				bool flag2 = obj3 == null;
				obj = 1;
				cancellationToken2 = (CancellationToken)0;
				UniTask.Awaiter awaiter = awaiter3;
				if (flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0183;
			IL_0277:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r14_v1 (System.Object)+18]");
			((GameStateMachine)0).Enter<LevelLoopState>();
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0183:
			Func<bool> predicate = () =>
			{
				//IL_0034: Expected I4, but got Obj
				if (((LevelPreparationState)CS_0024_003C_003E8__locals1).levelsService == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				UnityEngine.Object obj5 = default;
				return obj5;
			};
			if (obj == null)
			{
			}
			bool cancelImmediately = default;
			UniTask uniTask3 = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, this.cancellationToken, cancelImmediately);
			bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
			cancellationToken2 = this.cancellationToken;
			cancellationToken = (CancellationToken)awaiter3;
			awaiter4 = (UniTask.Awaiter)uniTask3.source;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj4 = default;
				bool flag4 = obj4 != null;
				cancellationToken2 = this.cancellationToken;
				cancellationToken = (CancellationToken)awaiter3;
				awaiter4 = (UniTask.Awaiter)uniTask3.source;
				if (!flag4)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_0277;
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

	private ILoadingCurtainService loadingCurtainService;

	private ILevelsService levelsService;

	private ITutorialService tutorialService;

	private void Construct(GameStateMachine gameStateMachine, ILoadingCurtainService loadingCurtainService, ILevelsService levelsService, ITutorialService tutorialService)
	{
		ITutorialService tutorialService2 = default;
		this.tutorialService = tutorialService2;
		this.levelsService = levelsService;
		this.loadingCurtainService = loadingCurtainService;
		this.gameStateMachine = gameStateMachine;
	}

	protected unsafe override UniTask EnterAsync(CancellationToken cancellationToken)
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CEnterAsync_003Ed__5 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public LevelPreparationState()
	{
		base.OnExit();
	}

	private bool _003CEnterAsync_003Eb__5_0()
	{
		//IL_0034: Expected I4, but got Obj
		if (levelsService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			return obj;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
