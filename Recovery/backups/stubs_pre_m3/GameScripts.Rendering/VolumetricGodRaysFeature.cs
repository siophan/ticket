using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Volumetric God Rays")]
	public class VolumetricGodRaysFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		[SerializeField]
		private VolumetricGodRaysSettings settings;

		private Material material;

		private VolumetricGodRaysPass pass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private static bool HasShadowedMainLight(ref RenderingData renderingData)
		{
			return false;
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
