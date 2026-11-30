using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	public class TicketPress : MonoBehaviour
	{
		private struct Flight
		{
			public Vector3 From;

			public Vector3 Velocity;

			public Quaternion Start;

			public Vector3 TumbleAxis;

			public float TumbleSpeed;

			public float Age;

			public int Look;
		}

		private const float LongestFlight = 4f;

		private const float ShortestFlight = 0.1f;

		private const float FlatFlight = 0.15f;

		[SerializeField]
		private Transform mouth;

		[SerializeField]
		[Unit(Units.Meter)]
		private float mouthWidth;

		[SerializeField]
		[Unit(Units.Meter)]
		private float shortestReach;

		[SerializeField]
		private float throwRate;

		[SerializeField]
		private Vector2 flightTime;

		[SerializeField]
		[Unit(Units.Meter)]
		private float landingSpread;

		[SerializeField]
		[Unit(Units.Degree)]
		private float tumbleSpeed;

		[SerializeField]
		private int mostInAir;

		private Flight[] flights;

		private int inAir;

		private float due;

		private TicketFlood flood;

		public bool IsStarted { get; private set; }

		private void Update()
		{
		}

		public void StandSilent()
		{
		}

		public void StartPress(TicketFlood flood)
		{
		}

		public void StopPress()
		{
		}

		private void ThrowTickets()
		{
		}

		private Flight Launch()
		{
			return default;
		}

		private Vector3 KeepOutInFront(Vector3 landing, Vector3 from)
		{
			return default;
		}

		private void FlyTickets()
		{
		}
	}
}
