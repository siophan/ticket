using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[Serializable]
	public class VolumetricGodRaysSettings
	{
		[field: SerializeField]
		public RenderPassEvent RenderEvent { get; private set; }

		[field: SerializeField]
		public int Downsample { get; private set; }

		[field: SerializeField]
		public int StepCount { get; private set; }

		[field: SerializeField]
		public float Density { get; private set; }

		[field: SerializeField]
		public float Intensity { get; private set; }

		[field: SerializeField]
		public float Scattering { get; private set; }

		[field: SerializeField]
		public float MaxDistance { get; private set; }

		[field: SerializeField]
		public float HeightFalloff { get; private set; }

		[field: SerializeField]
		public float HeightStart { get; private set; }

		[field: SerializeField]
		[field: ColorUsage(false, true)]
		public Color Tint { get; private set; }

		[field: SerializeField]
		public float BlurSize { get; private set; }
	}
}
