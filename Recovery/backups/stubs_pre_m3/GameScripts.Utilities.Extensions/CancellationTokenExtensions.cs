using System.Threading;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class CancellationTokenExtensions
	{
		public static CancellationToken GetCancellationTokenOnDisable(this MonoBehaviour behaviour)
		{
			return default;
		}
	}
}
