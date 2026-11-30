using System.Threading;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class DisableCancellationTokenProvider : MonoBehaviour
	{
		private CancellationTokenSource cancellationTokenSource;

		public CancellationToken Token => default;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private CancellationTokenSource GetOrCreateCancellationTokenSource()
		{
			return null;
		}
	}
}
