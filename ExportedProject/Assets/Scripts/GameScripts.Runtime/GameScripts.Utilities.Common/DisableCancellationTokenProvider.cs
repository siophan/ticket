using System.Threading;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class DisableCancellationTokenProvider : MonoBehaviour
	{
		private CancellationTokenSource cancellationTokenSource;

		// [recovered]
		public CancellationToken Token => GetOrCreateCancellationTokenSource().Token;

		// [recovered]
		private void OnEnable()
		{
			GetOrCreateCancellationTokenSource();
		}

		// [recovered]
		private void OnDisable()
		{
			cancellationTokenSource?.Cancel();
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = null;
		}

		// [recovered]
		private CancellationTokenSource GetOrCreateCancellationTokenSource()
		{
			if (cancellationTokenSource == null)
			{
				cancellationTokenSource = new CancellationTokenSource();
			}
			return cancellationTokenSource;
		}
	}
}
