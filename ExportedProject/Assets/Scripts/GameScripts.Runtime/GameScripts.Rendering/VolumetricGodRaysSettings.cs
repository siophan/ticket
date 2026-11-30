using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	// [recovered] initializers from the Cpp2IL .ctor
	[Serializable]
	public class VolumetricGodRaysSettings
	{
		[field: SerializeField]
		public RenderPassEvent RenderEvent { get; private set; } = RenderPassEvent.BeforeRenderingTransparents;

		[field: SerializeField]
		public int Downsample { get; private set; } = 2;

		[field: SerializeField]
		public int StepCount { get; private set; } = 40;

		[field: SerializeField]
		public float Density { get; private set; } = 0.01f;

		[field: SerializeField]
		public float Intensity { get; private set; } = 1f;

		[field: SerializeField]
		public float Scattering { get; private set; } = 0.45f;

		[field: SerializeField]
		public float MaxDistance { get; private set; } = 30f;

		[field: SerializeField]
		public float HeightFalloff { get; private set; } = 0.08f;

		[field: SerializeField]
		public float HeightStart { get; private set; } = 0f;

		[field: SerializeField]
		[field: ColorUsage(false, true)]
		public Color Tint { get; private set; } = Color.white;

		[field: SerializeField]
		public float BlurSize { get; private set; } = 1f;
	}
}
