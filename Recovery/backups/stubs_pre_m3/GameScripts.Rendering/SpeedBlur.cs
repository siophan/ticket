using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Rendering
{
	[Serializable]
	[VolumeComponentMenu("Game/Speed Blur")]
	public class SpeedBlur : VolumeComponent, IPostProcessComponent
	{
		// [recovered] initial values from the Cpp2IL .ctor (stub constructors are empty, and URP
		// instantiates every VolumeComponent when the pipeline is created: null parameters crash it).
		[Tooltip("How much of the blur shows; 0 is off.")]
		public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("How far each point streaks toward the middle at full intensity, as a share of its way there.")]
		public ClampedFloatParameter length = new ClampedFloatParameter(0.5f, 0f, 1f);

		[Tooltip("Radius around the middle left sharp, in screen heights.")]
		public ClampedFloatParameter clearRadius = new ClampedFloatParameter(0.05f, 0f, 1f);

		[Tooltip("Screen heights over which the blur grows from the sharp middle to its full length.")]
		public ClampedFloatParameter clearFalloff = new ClampedFloatParameter(0.3f, 0f, 1f);

		// [recovered] Cpp2IL: intensity.value <= 0 -> false; then length.value > 0
		public bool IsActive()
		{
			return intensity.value > 0f && length.value > 0f;
		}
	}
}
