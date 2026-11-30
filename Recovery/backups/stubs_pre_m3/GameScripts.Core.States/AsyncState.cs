using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;

namespace GameScripts.Core.States
{
	public abstract class AsyncState : IState, IInjectable
	{
		private CancellationTokenSource entryCancellation;

		public void Enter()
		{
		}

		public void Exit()
		{
		}

		protected abstract UniTask EnterAsync(CancellationToken cancellationToken);

		protected virtual void OnExit()
		{
		}

		private void RenewEntryCancellation()
		{
		}

		private void CancelEntry()
		{
		}
	}
}
