using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	[Serializable]
	public class ContactShadowSettings
	{
		[field: SerializeField]
		public RenderPassEvent RenderEvent { get; private set; }

		[field: SerializeField]
		public int Downsample { get; private set; }

		[field: SerializeField]
		public float Darkness { get; private set; }

		[field: SerializeField]
		public float Width { get; private set; }

		[field: SerializeField]
		public float MinReach { get; private set; }

		[field: SerializeField]
		public float MaxReach { get; private set; }

		[field: SerializeField]
		public float MinGap { get; private set; }

		[field: SerializeField]
		public float MaxGap { get; private set; }
	}
}
