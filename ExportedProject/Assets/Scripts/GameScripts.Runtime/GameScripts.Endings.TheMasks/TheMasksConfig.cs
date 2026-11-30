using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.TheMasks
{
	[CreateAssetMenu(fileName = "TheMasksConfig", menuName = "Configs/TheMasksConfig")]
	// [recovered] initializers from .ctor
	public class TheMasksConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RiseDuration { get; private set; } = 1.2f;

		[field: SerializeField]
		public Ease RiseEase { get; private set; } = Ease.InOutSine;

		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float FaceDistance { get; private set; } = 0.08f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float CloseInDuration { get; private set; } = 0.5f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float VaultLookTime { get; private set; } = 1f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BlinkShutDuration { get; private set; } = 0.3f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float DarkTime { get; private set; } = 0.5f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BlinkOpenDuration { get; private set; } = 0.4f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float PortraitViewTime { get; private set; } = 10f;

		[field: SerializeField]
		public float TurnYawLimit { get; private set; } = 30f;

		[field: SerializeField]
		public float TurnPitchLimit { get; private set; } = 15f;
	}
}
