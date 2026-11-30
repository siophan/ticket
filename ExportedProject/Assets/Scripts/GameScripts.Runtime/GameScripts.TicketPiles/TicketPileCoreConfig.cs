using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.TicketPiles
{
	[CreateAssetMenu(fileName = "TicketPileCoreConfig", menuName = "Configs/TicketPileCoreConfig")]
	public class TicketPileCoreConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float SinkStep { get; private set; } = 0.02f; // [recovered]

		[field: SerializeField]
		public float SinkDuration { get; private set; } = 1f; // [recovered]

		[field: SerializeField]
		[field: FormerlySerializedAs("<StepEase>k__BackingField")]
		public Ease SinkEase { get; private set; } = Ease.InOutSine; // [recovered]

		[field: SerializeField]
		public float MaxWaitForFalls { get; private set; } = 2f; // [recovered]

		[field: SerializeField]
		public LayerMask SolidLayers { get; private set; } // default set via an unresolved LayerMask call; serialized value used

		[field: SerializeField]
		public int TicketCount { get; private set; } = 100000; // [recovered]

		[field: SerializeField]
		public int PushedCardCount { get; private set; } = 6; // [recovered]

		[field: SerializeField]
		public float PushSpread { get; private set; } = 0.03f; // [recovered]

		[field: SerializeField]
		public float PushInterval { get; private set; } = 0.12f; // [recovered]

		[field: SerializeField]
		public float SlideDistance { get; private set; } = 0.9f; // [recovered]

		[field: SerializeField]
		public float SlideDepth { get; private set; } = 0.4f; // [recovered]

		[field: SerializeField]
		public float SlideAcceleration { get; private set; } = 4f; // [recovered]

		[field: SerializeField]
		public int BareRays { get; private set; } = 4; // [recovered]
	}
}
