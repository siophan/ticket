using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	[CreateAssetMenu(fileName = "ThePressConfig", menuName = "Configs/ThePressConfig")]
	// [recovered] initializers from .ctor
	public class ThePressConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.MetersPerSecond)]
		public float LevelRiseSpeed { get; private set; } = 0.105f;

		[field: SerializeField]
		public float StartFlowShare { get; private set; } = 0.15f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float FullFlowTime { get; private set; } = 5f;

		[field: SerializeField]
		public Ease FlowEase { get; private set; } = Ease.InQuad;

		[field: SerializeField]
		[field: Unit(Units.Degree)]
		public float HeapSlope { get; private set; } = 30f;

		[field: SerializeField]
		[field: Unit(Units.Degree)]
		public float SpreadSlope { get; private set; } = 10f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float SpreadTime { get; private set; } = 8f;

		[field: SerializeField]
		public Ease SpreadEase { get; private set; } = Ease.InOutSine;

		[field: SerializeField]
		[field: Unit(Units.MetersPerSecond)]
		public float LiftSpeed { get; private set; } = 0.05f;

		[field: SerializeField]
		public AnimationCurve WadingSpeedByDepth { get; private set; } = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 0.6f), new Keyframe(1f, 0.35f), new Keyframe(1.25f, 0.2f));

		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float JumpDepth { get; private set; } = 0.3f;

		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float EyeCoverGap { get; private set; } = 0.05f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float CoverTime { get; private set; } = 0.35f;

		[field: SerializeField]
		public float BuriedVolumeShare { get; private set; } = 0.4f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BuriedFadeOutTime { get; private set; } = 3f;
	}
}
