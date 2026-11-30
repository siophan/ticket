using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using UnityEngine;

namespace GameScripts.Core.States
{
	public abstract class AsyncState : IState, IInjectable
	{
		private CancellationTokenSource entryCancellation;

		// [recovered]
		public void Enter()
		{
			RenewEntryCancellation();
			EnterAsync(entryCancellation.Token).Forget();
		}

		// [recovered]
		public void Exit()
		{
			CancelEntry();
			OnExit();
		}

		protected abstract UniTask EnterAsync(CancellationToken cancellationToken);

		protected virtual void OnExit()
		{
		}

		// [recovered] entry token is linked to Application.exitCancellationToken.
		private void RenewEntryCancellation()
		{
			CancelEntry();
			entryCancellation = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
		}

		// [recovered]
		private void CancelEntry()
		{
			if (entryCancellation != null)
			{
				entryCancellation.Cancel();
				entryCancellation.Dispose();
				entryCancellation = null;
			}
		}
	}
}
