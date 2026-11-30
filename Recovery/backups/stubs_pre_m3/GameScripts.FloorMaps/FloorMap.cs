using System.Collections.Generic;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.FloorMaps
{
	[RequireComponent(typeof(TicketRoom))]
	public class FloorMap : MonoBehaviour
	{
		private static readonly RectInt NoFootprint;

		private const float HalfDiagonal = 0.7071068f;

		private const float Epsilon = 1E-06f;

		[SerializeField]
		private Vector2 areaMin;

		[SerializeField]
		private Vector2 areaMax;

		[SerializeField]
		private float cellSize;

		[SerializeField]
		private float stepHeight;

		[SerializeField]
		private float clearanceHeight;

		[SerializeField]
		private float riderRadius;

		private readonly List<Collider> sceneColliders;

		private readonly List<Vector2Int> riderDisc;

		private readonly Dictionary<TicketPile, RectInt[]> cardFootprints;

		private TicketRoom room;

		private TicketPileCore cone;

		private float coneRadius;

		private bool[] isFurniture;

		private bool[] isUnderCone;

		private int[] cardCounts;

		private int[] blockedNearby;

		private int width;

		private int depth;

		public bool IsBuilt { get; private set; }

		public int Width => 0;

		public int Depth => 0;

		public int CellCount => 0;

		public float CellSize => 0f;

		public float FloorHeight => 0f;

		private TicketRoom Room => null;

		private void OnDestroy()
		{
		}

		public void EnsureBuilt()
		{
		}

		public bool TryGetCell(Vector3 position, out int cell)
		{
			cell = default;
			return false;
		}

		public int GetCell(int x, int z)
		{
			return 0;
		}

		public Vector2Int GetCoordinates(int cell)
		{
			return default;
		}

		public Vector2Int GetCoordinates(Vector3 position)
		{
			return default;
		}

		public Vector3 GetCellCentre(int cell)
		{
			return default;
		}

		public bool IsInside(int x, int z)
		{
			return false;
		}

		public bool IsFree(int cell)
		{
			return false;
		}

		public bool IsFree(Vector3 position)
		{
			return false;
		}

		public bool IsLineFree(Vector3 from, Vector3 to)
		{
			return false;
		}

		public bool IsWayFree(Vector3 from, Vector3 to)
		{
			return false;
		}

		public bool TryFindFreeCellNear(Vector3 position, float reach, out int freeCell)
		{
			freeCell = default;
			return false;
		}

		private void CreateCells()
		{
		}

		private void CollectRiderDisc()
		{
		}

		private void MarkAreaBorder()
		{
		}

		private void MarkFurniture()
		{
		}

		private void MarkFurniture(RectInt rect)
		{
		}

		private void MarkFurniture(Collider sceneCollider, RectInt rect)
		{
		}

		private bool IsInShape(Collider sceneCollider, Vector3 cellCentre)
		{
			return false;
		}

		private static bool IsColumnInBox(BoxCollider box, Vector3 bottom, Vector3 top, float margin)
		{
			return false;
		}

		private static bool IsColumnInCapsule(CapsuleCollider capsule, Vector3 bottom, Vector3 top, float margin)
		{
			return false;
		}

		private static bool IsColumnInSphere(SphereCollider sphere, Vector3 bottom, Vector3 top, float margin)
		{
			return false;
		}

		private static float SegmentDistance(Vector3 start, Vector3 end, Vector3 otherStart, Vector3 otherEnd)
		{
			return 0f;
		}

		private static Vector3 Abs(Vector3 vector)
		{
			return default;
		}

		private void MarkCone()
		{
		}

		private void NarrowCone()
		{
		}

		private bool IsUnderCone(int cell, float radius)
		{
			return false;
		}

		private RectInt ToConeRect(float radius)
		{
			return default;
		}

		private void MarkPileCards()
		{
		}

		private void MarkCellsNearBlocked()
		{
		}

		private void FollowPiles()
		{
		}

		private void StopFollowingPiles()
		{
		}

		private void ForgetTakenCard(PileTicket card, Ticket ticket)
		{
		}

		private void ForgetCard(PileTicket card)
		{
		}

		private void PlaceCard(PileTicket card)
		{
		}

		private void PlaceShiftedCards(IReadOnlyList<PileTicket> cards, Vector3 shift)
		{
		}

		private void ReplaceFootprint(PileTicket card, RectInt footprint)
		{
		}

		private void CountCards(RectInt footprint, int change)
		{
		}

		private void UpdateCards(RectInt footprint, int change)
		{
		}

		private bool IsBlocked(int cell)
		{
			return false;
		}

		private void MarkRiderDisc(int cell, int change)
		{
		}

		private RectInt MeasureFootprint(PileTicket card)
		{
			return default;
		}

		private bool IsInRiderHeight(Bounds bounds)
		{
			return false;
		}

		private RectInt ToCellRect(Bounds bounds)
		{
			return default;
		}

		private static bool IsMoving(Collider sceneCollider)
		{
			return false;
		}

		private static bool IsStanding(Collider sceneCollider)
		{
			return false;
		}

		private static bool TryGetBounds(Collider sceneCollider, out Bounds bounds)
		{
			bounds = default;
			return false;
		}

		private static Bounds TransformBounds(Transform frame, Bounds local)
		{
			return default;
		}
	}
}
