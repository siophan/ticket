using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.WallsAreATicket
{
	[CreateAssetMenu(fileName = "WallsAreATicketConfig", menuName = "Configs/WallsAreATicketConfig")]
	public class WallsAreATicketConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.Meter)]
		public float StrokeWidth { get; private set; }

		[field: SerializeField]
		public int PullingHole { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float PullDuration { get; private set; }

		[field: SerializeField]
		public Ease PullEase { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float PullTurnTime { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float DarkDuration { get; private set; }
	}
}
