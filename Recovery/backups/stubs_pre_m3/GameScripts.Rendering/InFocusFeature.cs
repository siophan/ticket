using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("In Focus")]
	public class InFocusFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		[SerializeField]
		private RenderingLayerMask layer;

		private Material material;

		private InFocusPass pass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
