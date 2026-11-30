using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Contact Shadow")]
	public class ContactShadowFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		[SerializeField]
		private ContactShadowSettings settings;

		private Material material;

		private ContactShadowPass pass;

		private float strength;

		public void SetStrength(float strength)
		{
		}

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
