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
		private float mouthWidth = 0.45f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float shortestReach = 0.5f;

		[SerializeField]
		private float throwRate = 40f;

		[SerializeField]
		private Vector2 flightTime = new Vector2(0.5f, 1f);

		[SerializeField]
		[Unit(Units.Meter)]
		private float landingSpread = 1.4f;

		[SerializeField]
		[Unit(Units.Degree)]
		private float tumbleSpeed = 720f;

		[SerializeField]
		private int mostInAir = 120;

		private Flight[] flights;

		private int inAir;

		private float due;

		private TicketFlood flood;

		public bool IsStarted { get; private set; }

		// [recovered]
		private void Update()
		{
			if (!IsStarted)
			{
				return;
			}
			ThrowTickets();
			FlyTickets();
		}

		// [recovered]
		public void StandSilent()
		{
			gameObject.SetActive(true);
		}

		// [recovered]
		public void StartPress(TicketFlood flood)
		{
			gameObject.SetActive(true);
			this.flood = flood;
			if (flights == null)
			{
				flights = new Flight[mostInAir];
			}
			IsStarted = true;
			inAir = 0;
		}

		// [recovered]
		public void StopPress()
		{
			IsStarted = false;
			inAir = 0;
		}

		// [recovered]
		private void ThrowTickets()
		{
			if (!(flood.GetLevelAt(mouth.position) < mouth.position.y))
			{
				return;
			}
			due += Time.deltaTime * (flood.FlowShare * throwRate);
			while (due >= 1f && inAir < flights.Length)
			{
				flights[inAir++] = Launch();
				due -= 1f;
			}
			due = Mathf.Min(due, 1f);
		}

		// [recovered]
		private Flight Launch()
		{
			Flight flight = default;
			Vector3 from = mouth.position + mouth.right * (Random.Range(-0.5f, 0.5f) * mouthWidth);
			Vector2 spread = Random.insideUnitCircle * landingSpread;
			Vector3 landing = flood.HeapMiddle.position + new Vector3(spread.x, 0f, spread.y);
			landing = KeepOutInFront(landing, from);
			landing.y = flood.GetLevelAt(landing);
			float time = Random.Range(flightTime.x, flightTime.y);
			flight.From = from;
			flight.Velocity = (landing - from) / time - Physics.gravity * (time * 0.5f);
			flight.Start = mouth.rotation;
			flight.TumbleAxis = Random.onUnitSphere;
			flight.TumbleSpeed = Random.Range(0.3f, 1f) * tumbleSpeed;
			flight.Look = Random.Range(0, flood.Cards.LookCount);
			return flight;
		}

		// [recovered]
		private Vector3 KeepOutInFront(Vector3 landing, Vector3 from)
		{
			Vector3 ahead = Vector3.ProjectOnPlane(mouth.forward, Vector3.up).normalized;
			float reach = Vector3.Dot(landing - from, ahead);
			if (shortestReach > reach)
			{
				return landing + ahead * ((shortestReach - reach) * 2f);
			}
			return landing;
		}

		// [recovered]
		private void FlyTickets()
		{
			for (int i = inAir - 1; i >= 0; i--)
			{
				ref Flight flight = ref flights[i];
				flight.Age += Time.deltaTime;
				Vector3 position = flight.From + flight.Velocity * flight.Age + Physics.gravity * (0.5f * flight.Age * flight.Age);
				if ((flight.Age > ShortestFlight && flood.GetLevelAt(position) >= position.y) || flight.Age > LongestFlight)
				{
					inAir--;
					flights[i] = flights[inAir];
					continue;
				}
				Quaternion rotation = Quaternion.AngleAxis(Mathf.Max(0f, flight.Age - FlatFlight) * flight.TumbleSpeed, flight.TumbleAxis) * flight.Start;
				flood.Cards.AddCard(Matrix4x4.TRS(position, rotation, Vector3.one), flight.Look);
			}
		}
	}
}
