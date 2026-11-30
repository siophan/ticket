using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	public class TicketWading : MonoBehaviour, IInjectable
	{
		private const float SilentStepsDepth = 0.02f;

		private const float StandingGap = 0.15f;

		[SerializeField]
		private Transform ticketFloor;

		private ThePressConfig config;

		private TicketFlood flood;

		private Player wader;

		private float floorLevel;

		public bool IsStarted { get; private set; }

		public float Depth { get; private set; }

		public bool IsOverEyes => false;

		private TicketFlood Flood => null;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void StartWading(Player player)
		{
		}

		public void StopWading()
		{
		}

		private static void LetGoOf(Player player)
		{
		}

		private void FollowTickets()
		{
		}
	}
}
