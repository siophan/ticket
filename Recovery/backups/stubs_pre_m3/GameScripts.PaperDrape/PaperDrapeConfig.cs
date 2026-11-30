using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.PaperDrape
{
	[CreateAssetMenu(fileName = "PaperDrapeConfig", menuName = "Configs/PaperDrapeConfig")]
	public class PaperDrapeConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float OverhangDroop { get; private set; }

		[field: SerializeField]
		public float MaxSink { get; private set; }

		[field: SerializeField]
		public float MaxCurl { get; private set; }

		[field: SerializeField]
		public float Clearance { get; private set; }

		[field: SerializeField]
		public float SupportReach { get; private set; }

		[field: SerializeField]
		public float TouchDistance { get; private set; }

		[field: SerializeField]
		public LayerMask SupportMask { get; private set; }

		[field: SerializeField]
		public float ReshapeDuration { get; private set; }

		[field: SerializeField]
		public int SolverIterations { get; private set; }

		[field: SerializeField]
		public ComputeShader UploadShader { get; private set; }
	}
}
