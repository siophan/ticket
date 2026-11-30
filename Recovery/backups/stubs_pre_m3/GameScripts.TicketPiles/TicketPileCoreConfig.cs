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
		public float SinkStep { get; private set; }

		[field: SerializeField]
		public float SinkDuration { get; private set; }

		[field: SerializeField]
		[field: FormerlySerializedAs("<StepEase>k__BackingField")]
		public Ease SinkEase { get; private set; }

		[field: SerializeField]
		public float MaxWaitForFalls { get; private set; }

		[field: SerializeField]
		public LayerMask SolidLayers { get; private set; }

		[field: SerializeField]
		public int TicketCount { get; private set; }

		[field: SerializeField]
		public int PushedCardCount { get; private set; }

		[field: SerializeField]
		public float PushSpread { get; private set; }

		[field: SerializeField]
		public float PushInterval { get; private set; }

		[field: SerializeField]
		public float SlideDistance { get; private set; }

		[field: SerializeField]
		public float SlideDepth { get; private set; }

		[field: SerializeField]
		public float SlideAcceleration { get; private set; }

		[field: SerializeField]
		public int BareRays { get; private set; }
	}
}
