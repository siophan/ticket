using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using UnityEngine;

namespace GameScripts.Core.States;

public abstract class AsyncState : IState, IInjectable
{
	private CancellationTokenSource entryCancellation;

	public unsafe void Enter()
	{
		//IL_0087: Expected I, but got Obj
		//IL_009a: Expected VT, but got Ref
		if (entryCancellation != null)
		{
			entryCancellation.Cancel();
			entryCancellation.Dispose();
			entryCancellation = null;
		}
		CancellationToken[] tokens = new CancellationToken[1];
		CancellationToken exitCancellationToken = Application.exitCancellationToken;
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(tokens);
		entryCancellation = cancellationTokenSource;
		CancellationToken token = entryCancellation.Token;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v218 @ r9_v1 (Il2CppClass<GameScripts.Core.States.AsyncState>)+190] (should have been resolved before IL gen)");
		object obj = default;
		UniTaskExtensions.Forget((UniTask)(&obj));
	}

	public void Exit()
	{
		//IL_004b: Expected I, but got Obj
		//IL_005b: Expected Obj, but got I
		//IL_006b: Expected Obj, but got I
		if (entryCancellation != null)
		{
			entryCancellation.Cancel();
			entryCancellation.Dispose();
			entryCancellation = null;
		}
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.AsyncState>)+1A0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v2 (Il2CppClass<GameScripts.Core.States.AsyncState>)+1A8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v46 @ rax_v2 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Warning: Method ends with non empty stack (-28), the output could be wrong!");
		/*Error: End of method reached without returning.*/;
	}

	protected abstract UniTask EnterAsync(CancellationToken cancellationToken);

	protected virtual void OnExit()
	{
	}

	private void RenewEntryCancellation()
	{
		if (entryCancellation != null)
		{
			entryCancellation.Cancel();
			entryCancellation.Dispose();
			entryCancellation = null;
		}
		CancellationToken[] tokens = new CancellationToken[1];
		CancellationToken exitCancellationToken = Application.exitCancellationToken;
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(tokens);
		entryCancellation = cancellationTokenSource;
	}

	private void CancelEntry()
	{
		if (entryCancellation != null)
		{
			entryCancellation.Cancel();
			entryCancellation.Dispose();
			entryCancellation = null;
		}
	}

	protected AsyncState()
	{
		OnExit();
	}
}
