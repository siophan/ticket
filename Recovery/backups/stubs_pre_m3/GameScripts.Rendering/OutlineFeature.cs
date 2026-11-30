using System.Collections.Generic;
using GameScripts.Cameras;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Outline")]
	public class OutlineFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		private readonly List<CameraOutline> outlines;

		private readonly List<OutlinePass> passes;

		private Material material;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private OutlinePass GetPass(int outlineIndex)
		{
			return null;
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
