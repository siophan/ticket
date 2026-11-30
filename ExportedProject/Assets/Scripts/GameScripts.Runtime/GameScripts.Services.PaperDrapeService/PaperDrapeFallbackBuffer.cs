using UnityEngine;

namespace GameScripts.Services.PaperDrapeService
{
	public static class PaperDrapeFallbackBuffer
	{
		// [recovered]
		public static readonly int NodesId = Shader.PropertyToID("_PaperDrapeNodes");

		private static GraphicsBuffer buffer;

		// [recovered]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void Bind()
		{
			if (buffer == null)
			{
				buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 210, 4);
			}
			Shader.SetGlobalBuffer(NodesId, buffer);
		}
	}
}
