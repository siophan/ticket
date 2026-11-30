using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.TheMasks
{
	[CreateAssetMenu(fileName = "TheMasksConfig", menuName = "Configs/TheMasksConfig")]
	public class TheMasksConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RiseDuration { get; private set; }

		[field: SerializeField]
		public Ease RiseEase { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float FaceDistance { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float CloseInDuration { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float VaultLookTime { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BlinkShutDuration { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float DarkTime { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BlinkOpenDuration { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float PortraitViewTime { get; private set; }

		[field: SerializeField]
		public float TurnYawLimit { get; private set; }

		[field: SerializeField]
		public float TurnPitchLimit { get; private set; }
	}
}
