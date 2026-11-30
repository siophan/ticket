using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.WallsAreATicket
{
	[CreateAssetMenu(fileName = "WallsAreATicketConfig", menuName = "Configs/WallsAreATicketConfig")]
	// [recovered] initializers from .ctor
	public class WallsAreATicketConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float StrokeWidth { get; private set; } = 0.11f;

		[field: SerializeField]
		public int PullingHole { get; private set; } = 4;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float PullDuration { get; private set; } = 1.2f;

		[field: SerializeField]
		public Ease PullEase { get; private set; } = Ease.InQuad;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float PullTurnTime { get; private set; } = 0.15f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float DarkDuration { get; private set; } = 1f;
	}
}
