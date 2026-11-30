using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.PaperDrape
{
	[CreateAssetMenu(fileName = "PaperDrapeConfig", menuName = "Configs/PaperDrapeConfig")]
	// [recovered] field initializers from .ctor
	public class PaperDrapeConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float OverhangDroop { get; private set; } = 0.03f;

		[field: SerializeField]
		public float MaxSink { get; private set; } = 0.06f;

		[field: SerializeField]
		public float MaxCurl { get; private set; } = 0.6f;

		[field: SerializeField]
		public float Clearance { get; private set; } = 0.0005f;

		[field: SerializeField]
		public float SupportReach { get; private set; } = 0.12f;

		[field: SerializeField]
		public float TouchDistance { get; private set; } = 0.004f;

		[field: SerializeField]
		public LayerMask SupportMask { get; private set; }

		[field: SerializeField]
		public float ReshapeDuration { get; private set; } = 0.3f;

		[field: SerializeField]
		public int SolverIterations { get; private set; } = 40;

		[field: SerializeField]
		public ComputeShader UploadShader { get; private set; }
	}
}
