using DG.Tweening;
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
		private Vector2 floorSize = new Vector2(6.3f, 9.25f);

		[SerializeField]
		[Unit(Units.Meter)]
		private float ceilingHeight = 4.15f;

		[SerializeField]
		private Transform heapMiddle;

		[SerializeField]
		[Unit(Units.Meter)]
		private float squareSize = 0.2f;

		[SerializeField]
		private int cardsPerSquare = 2;

		[SerializeField]
		[Unit(Units.Meter)]
		private float redealRise = 0.03f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float cardDepth = 0.05f;

		[SerializeField]
		[Unit(Units.Degree)]
		private float cardTilt = 15f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lumpHeight = 0.05f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lumpWidth = 0.8f;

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

		// [recovered]
		public Transform HeapMiddle => heapMiddle;

		// [recovered]
		public FloodCards Cards
		{
			get
			{
				if (cards)
				{
					return cards;
				}
				return cards = GetComponent<FloodCards>();
			}
		}

		// [recovered]
		public TicketWading Wading
		{
			get
			{
				if (wading)
				{
					return wading;
				}
				return wading = GetComponent<TicketWading>();
			}
		}

		// [recovered]
		private float FloorArea => floorSize.x * floorSize.y;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<ThePressConfig>();
		}

		// [recovered]
		private void Update()
		{
			if (IsStarted)
			{
				Pour();
				Spread();
				DrawSurface();
			}
		}

		// [recovered]
		public void StartFlood()
		{
			gameObject.SetActive(true);
			elapsed = 0f;
			pouredVolume = 0f;
			peak = 0f;
			heapPoint = Flatten(transform.InverseTransformPoint(heapMiddle.position));
			lumpSeed = new Vector2(Random.Range(0f, 1000f), Random.Range(0f, 1000f));
			LayOutSquares();
			DealCards();
			IsStarted = true;
			Pour();
			Spread();
		}

		// [recovered]
		public float GetLevelAt(Vector3 position)
		{
			float floorY = transform.position.y;
			if (!IsStarted)
			{
				return floorY;
			}
			Vector2 place = ClampToFloor(Flatten(transform.InverseTransformPoint(position)));
			return GetLevel(place, GetLump(place)) + floorY;
		}

		// [recovered]
		private void Pour()
		{
			elapsed += Time.deltaTime;
			float t = config.FullFlowTime > 0f ? Mathf.Clamp01(elapsed / config.FullFlowTime) : 1f;
			FlowShare = Mathf.Lerp(config.StartFlowShare, 1f, DOVirtual.EasedValue(0f, 1f, t, config.FlowEase));
			float flow = FloorArea * (FlowShare * config.LevelRiseSpeed);
			float capacity = FloorArea * ceilingHeight * 0.99f;
			pouredVolume = Mathf.Min(pouredVolume + Time.deltaTime * flow, capacity);
		}

		// [recovered] binary search of the heap peak holding the poured volume
		private void Spread()
		{
			float t = config.SpreadTime > 0f ? Mathf.Clamp01(elapsed / config.SpreadTime) : 1f;
			float eased = DOVirtual.EasedValue(0f, 1f, t, config.SpreadEase);
			slope = Mathf.Tan(Mathf.Lerp(config.HeapSlope, config.SpreadSlope, eased) * Mathf.Deg2Rad);
			float low = 0f;
			float high = slope * farthestHeapDistance + ceilingHeight + lumpHeight;
			for (int i = 0; i < LevelSearchSteps; i++)
			{
				peak = (low + high) * 0.5f;
				if (GetVolumeHeld() < pouredVolume)
				{
					low = peak;
				}
				else
				{
					high = peak;
				}
			}
			peak = (low + high) * 0.5f;
		}

		// [recovered]
		private float GetVolumeHeld()
		{
			float levels = 0f;
			for (int i = 0; i < squareMiddles.Length; i++)
			{
				levels += Mathf.Clamp(peak - squareHeapDistances[i] * slope + squareLumps[i], 0f, ceilingHeight);
			}
			return levels * squareArea;
		}

		// [recovered]
		private float GetLevel(Vector2 place, float lump)
		{
			return Mathf.Clamp(peak - Vector2.Distance(place, heapPoint) * slope + lump, 0f, ceilingHeight);
		}

		// [recovered]
		private float GetLump(Vector2 place)
		{
			return (Mathf.PerlinNoise(place.x / lumpWidth + lumpSeed.x, place.y / lumpWidth + lumpSeed.y) - 0.5f) * 2f * lumpHeight;
		}

		// [recovered]
		private Vector2 GetLumpSlope(Vector2 place)
		{
			float lump = GetLump(place);
			float x = (GetLump(place + Vector2.right * LumpSlopeStep) - lump) / LumpSlopeStep;
			float y = (GetLump(place + Vector2.up * LumpSlopeStep) - lump) / LumpSlopeStep;
			return new Vector2(x, y);
		}

		// [recovered]
		private void LayOutSquares()
		{
			int columns = Mathf.Max(1, Mathf.CeilToInt(floorSize.x / squareSize));
			int rows = Mathf.Max(1, Mathf.CeilToInt(floorSize.y / squareSize));
			float width = floorSize.x / columns;
			float length = floorSize.y / rows;
			squareArea = width * length;
			int count = columns * rows;
			squareMiddles = new Vector2[count];
			squareHeapDistances = new float[squareMiddles.Length];
			squareLumps = new float[squareMiddles.Length];
			farthestHeapDistance = 0f;
			for (int row = 0; row < rows; row++)
			{
				for (int column = 0; column < columns; column++)
				{
					int i = row * columns + column;
					Vector2 middle = new Vector2((column + 0.5f) * width - floorSize.x * 0.5f, (row + 0.5f) * length - floorSize.y * 0.5f);
					squareMiddles[i] = middle;
					squareHeapDistances[i] = Vector2.Distance(middle, heapPoint);
					squareLumps[i] = GetLump(middle);
					farthestHeapDistance = Mathf.Max(farthestHeapDistance, squareHeapDistances[i]);
				}
			}
		}

		// [recovered]
		private void DealCards()
		{
			dealtCards = new Card[squareMiddles.Length * cardsPerSquare];
			for (int i = 0; i < dealtCards.Length; i++)
			{
				Deal(ref dealtCards[i], i / cardsPerSquare, 0f);
			}
		}

		// [recovered]
		private void Deal(ref Card card, int square, float level)
		{
			float size = Mathf.Sqrt(squareArea);
			Vector2 middle = squareMiddles[square];
			float offsetX = Random.Range(-0.5f, 0.5f);
			float offsetY = Random.Range(-0.5f, 0.5f);
			card.Place = ClampToFloor(middle + new Vector2(offsetX, offsetY) * size);
			card.Lump = GetLump(card.Place);
			card.LumpSlope = GetLumpSlope(card.Place);
			Quaternion yaw = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
			float tiltX = Random.Range(0f - cardTilt, cardTilt);
			float tiltZ = Random.Range(0f - cardTilt, cardTilt);
			card.Turn = yaw * Quaternion.Euler(tiltX, 0f, tiltZ);
			card.Depth = Random.Range(0f, cardDepth);
			card.DealtLevel = level;
			card.Look = Random.Range(0, Cards.LookCount);
		}

		// [recovered]
		private void DrawSurface()
		{
			Matrix4x4 toWorld = transform.localToWorldMatrix;
			for (int i = 0; i < dealtCards.Length; i++)
			{
				ref Card card = ref dealtCards[i];
				float level = GetLevel(card.Place, card.Lump);
				if (level <= 0f)
				{
					continue;
				}
				if (level - card.DealtLevel > redealRise)
				{
					Deal(ref card, i / cardsPerSquare, level);
					level = GetLevel(card.Place, card.Lump);
				}
				Vector3 up = GetSurfaceUp(in card, level);
				float y = Mathf.Max(0f, level - card.Depth);
				Quaternion rotation = Quaternion.FromToRotation(Vector3.up, up) * card.Turn;
				Matrix4x4 pose = Matrix4x4.TRS(new Vector3(card.Place.x, y, card.Place.y), rotation, Vector3.one);
				Cards.AddCard(toWorld * pose, card.Look);
			}
		}

		// [recovered]
		private Vector3 GetSurfaceUp(in Card card, float level)
		{
			if (level >= ceilingHeight)
			{
				return Vector3.up;
			}
			Vector2 heapSlope = (card.Place - heapPoint).normalized * slope;
			Vector2 gradient = card.LumpSlope - heapSlope;
			return new Vector3(0f - gradient.x, 1f, 0f - gradient.y).normalized;
		}

		// [recovered]
		private Vector2 ClampToFloor(Vector2 place)
		{
			Vector2 half = floorSize * 0.5f;
			return new Vector2(Mathf.Clamp(place.x, 0f - half.x, half.x), Mathf.Clamp(place.y, 0f - half.y, half.y));
		}

		// [recovered]
		private static Vector2 Flatten(Vector3 point)
		{
			return new Vector2(point.x, point.z);
		}
	}
}
