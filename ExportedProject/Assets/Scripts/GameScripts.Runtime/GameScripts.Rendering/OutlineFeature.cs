using System.Collections.Generic;
using GameScripts.Cameras;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[DisallowMultipleRendererFeature("Outline")]
	public class OutlineFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader shader;

		// [recovered] initializers from the Cpp2IL .ctor
		private readonly List<CameraOutline> outlines = new List<CameraOutline>();

		private readonly List<OutlinePass> passes = new List<OutlinePass>();

		private Material material;

		// [recovered]
		public override void Create()
		{
			passes.Clear();
			if (shader != null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
			}
		}

		// [recovered] one pass per visible CameraOutline on the camera
		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (material == null)
			{
				return;
			}
			renderingData.cameraData.camera.GetComponents(outlines);
			for (int i = 0; i < outlines.Count; i++)
			{
				if (outlines[i].IsVisible)
				{
					OutlinePass pass = GetPass(i);
					pass.Setup(outlines[i]);
					renderer.EnqueuePass(pass);
				}
			}
		}

		// [recovered]
		private OutlinePass GetPass(int outlineIndex)
		{
			while (passes.Count <= outlineIndex)
			{
				passes.Add(new OutlinePass(material)
				{
					renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
				});
			}
			return passes[outlineIndex];
		}

		// [recovered]
		protected override void Dispose(bool disposing)
		{
			passes.Clear();
			CoreUtils.Destroy(material);
			material = null;
		}
	}
}
