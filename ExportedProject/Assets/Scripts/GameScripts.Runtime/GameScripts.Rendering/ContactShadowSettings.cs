using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	// [recovered] initializers from the Cpp2IL .ctor
	[Serializable]
	public class ContactShadowSettings
	{
		[field: SerializeField]
		public RenderPassEvent RenderEvent { get; private set; } = RenderPassEvent.AfterRenderingSkybox;

		[field: SerializeField]
		public int Downsample { get; private set; } = 2;

		[field: SerializeField]
		public float Darkness { get; private set; } = 0.3f;

		[field: SerializeField]
		public float Width { get; private set; } = 0.016f;

		[field: SerializeField]
		public float MinReach { get; private set; } = 0.75f;

		[field: SerializeField]
		public float MaxReach { get; private set; } = 6f;

		[field: SerializeField]
		public float MinGap { get; private set; } = 0.003f;

		[field: SerializeField]
		public float MaxGap { get; private set; } = 0.25f;
	}
}
