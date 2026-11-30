using System.Threading;
using GameScripts.Utilities.Common;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class CancellationTokenExtensions
	{
		// [recovered]
		public static CancellationToken GetCancellationTokenOnDisable(this MonoBehaviour behaviour)
		{
			DisableCancellationTokenProvider provider = behaviour.GetComponent<DisableCancellationTokenProvider>();
			if (!provider)
			{
				provider = behaviour.gameObject.AddComponent<DisableCancellationTokenProvider>();
			}
			return provider.Token;
		}
	}
}
