using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	[RequireComponent(typeof(FloodCards))]
	[RequireComponent(typeof(TicketWading))]
	public class TicketFlood : MonoBehaviour, IInjectable
	{
		private struct Card
		{
			public Vector2 Place;

			public float Lump;

			public Vector2 LumpSlope;

			public Quaternion Turn;

			public float Depth;

			public float DealtLevel;

			public int Look;
		}

		private const int LevelSearchSteps = 14;

		private const float LumpSlopeStep = 0.05f;

		[SerializeField]
		private Vector2 floorSize;

		[SerializeField]
		[Unit(Units.Meter)]
		private float ceilingHeight;

		[SerializeField]
		private Transform heapMiddle;

		[SerializeField]
		[Unit(Units.Meter)]
		private float squareSize;

		[SerializeField]
		private int cardsPerSquare;

		[SerializeField]
		[Unit(Units.Meter)]
		private float redealRise;

		[SerializeField]
		[Unit(Units.Meter)]
		private float cardDepth;

		[SerializeField]
		[Unit(Units.Degree)]
		private float cardTilt;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lumpHeight;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lumpWidth;

		private ThePressConfig config;

		private FloodCards cards;

		private TicketWading wading;

		private Card[] dealtCards;

		private Vector2[] squareMiddles;

		private float[] squareHeapDistances;

		private float[] squareLumps;

		private float squareArea;

		private Vector2 heapPoint;

		private Vector2 lumpSeed;

		private float farthestHeapDistance;

		private float elapsed;

		private float pouredVolume;

		private float slope;

		private float peak;

		public bool IsStarted { get; private set; }

		public float FlowShare { get; private set; }

		public Transform HeapMiddle => null;

		public FloodCards Cards => null;

		public TicketWading Wading => null;

		private float FloorArea => 0f;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void Update()
		{
		}

		public void StartFlood()
		{
		}

		public float GetLevelAt(Vector3 position)
		{
			return 0f;
		}

		private void Pour()
		{
		}

		private void Spread()
		{
		}

		private float GetVolumeHeld()
		{
			return 0f;
		}

		private float GetLevel(Vector2 place, float lump)
		{
			return 0f;
		}

		private float GetLump(Vector2 place)
		{
			return 0f;
		}

		private Vector2 GetLumpSlope(Vector2 place)
		{
			return default;
		}

		private void LayOutSquares()
		{
		}

		private void DealCards()
		{
		}

		private void Deal(ref Card card, int square, float level)
		{
		}

		private void DrawSurface()
		{
		}

		private Vector3 GetSurfaceUp(in Card card, float level)
		{
			return default;
		}

		private Vector2 ClampToFloor(Vector2 place)
		{
			return default;
		}

		private static Vector2 Flatten(Vector3 point)
		{
			return default;
		}
	}
}
