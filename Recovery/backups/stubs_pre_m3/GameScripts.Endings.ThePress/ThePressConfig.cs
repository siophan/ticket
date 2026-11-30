using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	[CreateAssetMenu(fileName = "ThePressConfig", menuName = "Configs/ThePressConfig")]
	public class ThePressConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.MetersPerSecond)]
		public float LevelRiseSpeed { get; private set; }

		[field: SerializeField]
		public float StartFlowShare { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float FullFlowTime { get; private set; }

		[field: SerializeField]
		public Ease FlowEase { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Degree)]
		public float HeapSlope { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Degree)]
		public float SpreadSlope { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float SpreadTime { get; private set; }

		[field: SerializeField]
		public Ease SpreadEase { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.MetersPerSecond)]
		public float LiftSpeed { get; private set; }

		[field: SerializeField]
		public AnimationCurve WadingSpeedByDepth { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float JumpDepth { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float EyeCoverGap { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float CoverTime { get; private set; }

		[field: SerializeField]
		public float BuriedVolumeShare { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BuriedFadeOutTime { get; private set; }
	}
}
