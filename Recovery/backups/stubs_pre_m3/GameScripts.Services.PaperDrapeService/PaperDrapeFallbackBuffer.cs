using UnityEngine;

namespace GameScripts.Services.PaperDrapeService
{
	public static class PaperDrapeFallbackBuffer
	{
		public static readonly int NodesId;

		private static GraphicsBuffer buffer;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void Bind()
		{
		}
	}
}
