using System;
using System.Collections.Generic;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.FloorMaps
{
	[RequireComponent(typeof(TicketRoom))]
	public class FloorMap : MonoBehaviour
	{
		private static readonly RectInt NoFootprint = default(RectInt); // [recovered]

		private const float HalfDiagonal = 0.7071068f;

		private const float Epsilon = 1E-06f;

		[SerializeField]
		private Vector2 areaMin = new Vector2(-5f, -5f); // [recovered]

		[SerializeField]
		private Vector2 areaMax = new Vector2(5f, 25f); // [recovered]

		[SerializeField]
		private float cellSize = 0.1f; // [recovered]

		[SerializeField]
		private float stepHeight = 0.06f; // [recovered]

		[SerializeField]
		private float clearanceHeight = 1.15f; // [recovered]

		[SerializeField]
		private float riderRadius = 0.4f; // [recovered]

		private readonly List<Collider> sceneColliders = new List<Collider>();

		private readonly List<Vector2Int> riderDisc = new List<Vector2Int>();

		private readonly Dictionary<TicketPile, RectInt[]> cardFootprints = new Dictionary<TicketPile, RectInt[]>();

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

		public int Width => width; // [recovered]

		public int Depth => depth; // [recovered]

		public int CellCount => depth * width; // [recovered]

		public float CellSize => cellSize; // [recovered]

		public float FloorHeight => transform.position.y; // [recovered]

		// [recovered]
		private TicketRoom Room
		{
			get
			{
				if ((bool)room)
				{
					return room;
				}
				return room = GetComponent<TicketRoom>();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			StopFollowingPiles();
		}

		// [recovered] (all Mark* steps inlined in the original)
		public void EnsureBuilt()
		{
			if (IsBuilt)
			{
				return;
			}
			IsBuilt = true;
			CreateCells();
			CollectRiderDisc();
			MarkAreaBorder();
			MarkFurniture();
			MarkCone();
			MarkPileCards();
			MarkCellsNearBlocked();
			FollowPiles();
		}

		// [recovered]
		public bool TryGetCell(Vector3 position, out int cell)
		{
			Vector2Int coordinates = GetCoordinates(position);
			cell = GetCell(coordinates.x, coordinates.y);
			return IsInside(coordinates.x, coordinates.y);
		}

		// [recovered]
		public int GetCell(int x, int z)
		{
			return z * width + x;
		}

		// [recovered]
		public Vector2Int GetCoordinates(int cell)
		{
			return new Vector2Int(cell % width, cell / width);
		}

		// [recovered]
		public Vector2Int GetCoordinates(Vector3 position)
		{
			int x = (int)Math.Floor((position.x - areaMin.x) / cellSize);
			int z = (int)Math.Floor((position.z - areaMin.y) / cellSize);
			return new Vector2Int(x, z);
		}

		// [recovered]
		public Vector3 GetCellCentre(int cell)
		{
			int z = cell / width;
			int x = cell % width;
			return new Vector3(areaMin.x + ((float)x + 0.5f) * cellSize, transform.position.y, areaMin.y + ((float)z + 0.5f) * cellSize);
		}

		// [recovered]
		public bool IsInside(int x, int z)
		{
			return x >= 0 && x < width && z >= 0 && z < depth;
		}

		// [recovered]
		public bool IsFree(int cell)
		{
			return blockedNearby[cell] == 0;
		}

		// [recovered]
		public bool IsFree(Vector3 position)
		{
			return TryGetCell(position, out int cell) && blockedNearby[cell] == 0;
		}

		// [recovered] (samples every half cell along the line, at floor height)
		public bool IsLineFree(Vector3 from, Vector3 to)
		{
			Vector3 start = new Vector3(from.x, transform.position.y, from.z);
			Vector3 end = new Vector3(to.x, transform.position.y, to.z);
			int steps = (int)Math.Ceiling(Vector3.Distance(start, end) / (cellSize * 0.5f));
			for (int i = 0; i <= steps; i++)
			{
				float t = steps == 0 ? 0f : (float)i / steps;
				if (!IsFree(Vector3.Lerp(start, end, t)))
				{
					return false;
				}
			}
			return true;
		}

		// [recovered] (like IsLineFree, but blocked cells before the first free one are allowed)
		public bool IsWayFree(Vector3 from, Vector3 to)
		{
			Vector3 start = new Vector3(from.x, transform.position.y, from.z);
			Vector3 end = new Vector3(to.x, transform.position.y, to.z);
			int steps = (int)Math.Ceiling(Vector3.Distance(start, end) / (cellSize * 0.5f));
			bool hasLeftBlocked = false;
			for (int i = 0; i <= steps; i++)
			{
				float t = steps == 0 ? 0f : (float)i / steps;
				if (IsFree(Vector3.Lerp(start, end, t)))
				{
					hasLeftBlocked = true;
				}
				else if (hasLeftBlocked)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		public bool TryFindFreeCellNear(Vector3 position, float reach, out int freeCell)
		{
			freeCell = -1;
			if (!TryGetCell(position, out int cell))
			{
				return false;
			}
			if (blockedNearby[cell] == 0)
			{
				freeCell = cell;
				return true;
			}
			int cellX = cell % width;
			int cellZ = cell / width;
			int radius = (int)Math.Ceiling(reach / cellSize);
			float nearest = float.MaxValue;
			for (int dz = -radius; dz <= radius; dz++)
			{
				for (int dx = -radius; dx <= radius; dx++)
				{
					int x = cellX + dx;
					int z = cellZ + dz;
					if (!IsInside(x, z) || blockedNearby[GetCell(x, z)] != 0)
					{
						continue;
					}
					int distance = dx * dx + dz * dz;
					if ((float)distance < nearest && distance <= radius * radius)
					{
						freeCell = GetCell(x, z);
						nearest = distance;
					}
				}
			}
			return freeCell >= 0;
		}

		// [recovered]
		private void CreateCells()
		{
			width = (int)Math.Ceiling((areaMax.x - areaMin.x) / cellSize);
			depth = (int)Math.Ceiling((areaMax.y - areaMin.y) / cellSize);
			isFurniture = new bool[depth * width];
			isUnderCone = new bool[depth * width];
			cardCounts = new int[depth * width];
			blockedNearby = new int[depth * width];
		}

		// [recovered]
		private void CollectRiderDisc()
		{
			riderDisc.Clear();
			float radius = riderRadius / cellSize;
			int reach = (int)Math.Ceiling(radius);
			for (int z = -reach; z <= reach; z++)
			{
				for (int x = -reach; x <= reach; x++)
				{
					if ((float)(x * x + z * z) <= radius * radius)
					{
						riderDisc.Add(new Vector2Int(x, z));
					}
				}
			}
		}

		// [recovered]
		private void MarkAreaBorder()
		{
			MarkFurniture(new RectInt(0, 0, width, 1));
			MarkFurniture(new RectInt(0, depth - 1, width, 1));
			MarkFurniture(new RectInt(0, 0, 1, depth));
			MarkFurniture(new RectInt(width - 1, 0, 1, depth));
		}

		// [recovered]
		private void MarkFurniture()
		{
			GameObject[] roots = gameObject.scene.GetRootGameObjects();
			for (int i = 0; i < roots.Length; i++)
			{
				roots[i].GetComponentsInChildren(true, sceneColliders);
				for (int j = 0; j < sceneColliders.Count; j++)
				{
					Collider sceneCollider = sceneColliders[j];
					if (sceneCollider.isTrigger || !sceneCollider.enabled || sceneCollider.transform.IsChildOf(Room.transform))
					{
						continue;
					}
					if (IsMoving(sceneCollider) || !IsStanding(sceneCollider))
					{
						continue;
					}
					if (TryGetBounds(sceneCollider, out Bounds bounds) && IsInRiderHeight(bounds))
					{
						MarkFurniture(sceneCollider, ToCellRect(bounds));
					}
				}
			}
			sceneColliders.Clear();
		}

		// [recovered]
		private void MarkFurniture(RectInt rect)
		{
			for (int z = rect.yMin; z < rect.yMax; z++)
			{
				for (int x = rect.xMin; x < rect.xMax; x++)
				{
					isFurniture[z * width + x] = true;
				}
			}
		}

		// [recovered]
		private void MarkFurniture(Collider sceneCollider, RectInt rect)
		{
			for (int z = rect.yMin; z < rect.yMax; z++)
			{
				for (int x = rect.xMin; x < rect.xMax; x++)
				{
					int cell = z * width + x;
					if (!isFurniture[cell] && IsInShape(sceneCollider, GetCellCentre(cell)))
					{
						isFurniture[cell] = true;
					}
				}
			}
		}

		// [recovered] (IsColumnInSphere inlined; other collider types fill their whole bounds)
		private bool IsInShape(Collider sceneCollider, Vector3 cellCentre)
		{
			float bottomHeight = transform.position.y + stepHeight;
			float topHeight = transform.position.y + clearanceHeight;
			float margin = cellSize * HalfDiagonal;
			Vector3 bottom = new Vector3(cellCentre.x, bottomHeight, cellCentre.z);
			Vector3 top = new Vector3(cellCentre.x, topHeight, cellCentre.z);
			if (sceneCollider is BoxCollider box)
			{
				return IsColumnInBox(box, bottom, top, margin);
			}
			if (sceneCollider is CapsuleCollider capsule)
			{
				return IsColumnInCapsule(capsule, bottom, top, margin);
			}
			if (sceneCollider is SphereCollider sphere)
			{
				return IsColumnInSphere(sphere, bottom, top, margin);
			}
			return true;
		}

		// [recovered] (slab test of the column segment in the box's local space)
		private static bool IsColumnInBox(BoxCollider box, Vector3 bottom, Vector3 top, float margin)
		{
			Transform frame = box.transform;
			Vector3 scale = Abs(frame.lossyScale);
			Vector3 localBottom = frame.InverseTransformPoint(bottom) - box.center;
			Vector3 localTop = frame.InverseTransformPoint(top) - box.center;
			float enter = 0f;
			float exit = 1f;
			for (int axis = 0; axis < 3; axis++)
			{
				float halfExtent = box.size[axis] * 0.5f + margin / Mathf.Max(scale[axis], Epsilon);
				float direction = localTop[axis] - localBottom[axis];
				if (Mathf.Abs(direction) < Epsilon)
				{
					if (Mathf.Abs(localBottom[axis]) > halfExtent)
					{
						return false;
					}
					continue;
				}
				float near = (-halfExtent - localBottom[axis]) / direction;
				float far = (halfExtent - localBottom[axis]) / direction;
				enter = Mathf.Max(enter, Mathf.Min(near, far));
				exit = Mathf.Min(exit, Mathf.Max(near, far));
				if (enter > exit)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		private static bool IsColumnInCapsule(CapsuleCollider capsule, Vector3 bottom, Vector3 top, float margin)
		{
			Transform frame = capsule.transform;
			Vector3 scale = Abs(frame.lossyScale);
			int axis = capsule.direction;
			float radius = capsule.radius * Mathf.Max(scale[(axis + 1) % 3], scale[(axis + 2) % 3]);
			float halfLine = Mathf.Max(0f, capsule.height * 0.5f * scale[axis] - radius);
			Vector3 centre = frame.TransformPoint(capsule.center);
			Vector3 localDirection = axis == 0 ? Vector3.right : (axis == 1 ? Vector3.up : Vector3.forward);
			Vector3 direction = frame.TransformDirection(localDirection);
			return SegmentDistance(bottom, top, centre - direction * halfLine, centre + direction * halfLine) <= radius + margin;
		}

		// [recovered]
		private static bool IsColumnInSphere(SphereCollider sphere, Vector3 bottom, Vector3 top, float margin)
		{
			Vector3 scale = Abs(sphere.transform.lossyScale);
			float radius = sphere.radius;
			Vector3 centre = sphere.transform.TransformPoint(sphere.center);
			float distance = SegmentDistance(bottom, top, centre, centre);
			return Mathf.Max(scale.x, Mathf.Max(scale.y, scale.z)) * radius + margin >= distance;
		}

		// [recovered] (closest points of two segments; only the second segment is checked for being degenerate)
		private static float SegmentDistance(Vector3 start, Vector3 end, Vector3 otherStart, Vector3 otherEnd)
		{
			Vector3 d1 = end - start;
			Vector3 d2 = otherEnd - otherStart;
			Vector3 r = start - otherStart;
			float a = Vector3.Dot(d1, d1);
			float e = Vector3.Dot(d2, d2);
			float f = Vector3.Dot(d2, r);
			float c = Vector3.Dot(d1, r);
			float s;
			float t;
			if (e <= Epsilon)
			{
				s = Mathf.Clamp01(-c / a);
				t = 0f;
			}
			else
			{
				float b = Vector3.Dot(d1, d2);
				float denominator = a * e - b * b;
				s = denominator > Epsilon ? Mathf.Clamp01((b * f - c * e) / denominator) : 0f;
				t = (b * s + f) / e;
				if (t < 0f)
				{
					t = 0f;
					s = Mathf.Clamp01(-c / a);
				}
				else if (t > 1f)
				{
					t = 1f;
					s = Mathf.Clamp01((b - c) / a);
				}
			}
			return Vector3.Distance(start + d1 * s, otherStart + d2 * t);
		}

		// [recovered]
		private static Vector3 Abs(Vector3 vector)
		{
			return new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
		}

		// [recovered]
		private void MarkCone()
		{
			cone = Room.GetComponentInChildren<TicketPileCore>();
			if (cone == null)
			{
				return;
			}
			coneRadius = cone.FloorRadius;
			RectInt rect = ToConeRect(coneRadius);
			for (int z = rect.yMin; z < rect.yMax; z++)
			{
				for (int x = rect.xMin; x < rect.xMax; x++)
				{
					int cell = z * width + x;
					isUnderCone[cell] = IsUnderCone(cell, coneRadius);
				}
			}
		}

		// [recovered] (the cone sinks: re-test the cells under its old radius)
		private void NarrowCone()
		{
			RectInt rect = ToConeRect(coneRadius);
			coneRadius = cone.FloorRadius;
			for (int z = rect.yMin; z < rect.yMax; z++)
			{
				for (int x = rect.xMin; x < rect.xMax; x++)
				{
					int cell = z * width + x;
					bool isUnder = IsUnderCone(cell, coneRadius);
					if (isUnderCone[cell] == isUnder)
					{
						continue;
					}
					bool wasBlocked = IsBlocked(cell);
					isUnderCone[cell] = isUnder;
					if (IsBlocked(cell) != wasBlocked)
					{
						MarkRiderDisc(cell, wasBlocked ? -1 : 1);
					}
				}
			}
		}

		// [recovered]
		private bool IsUnderCone(int cell, float radius)
		{
			Vector3 offset = GetCellCentre(cell) - cone.transform.position;
			if (radius <= 0f)
			{
				return false;
			}
			return new Vector2(offset.x, offset.z).magnitude <= radius + cellSize * HalfDiagonal;
		}

		// [recovered]
		private RectInt ToConeRect(float radius)
		{
			Vector3 conePosition = cone.transform.position;
			Vector3 centre = new Vector3(conePosition.x, transform.position.y, conePosition.z);
			return ToCellRect(new Bounds(centre, new Vector3(radius + radius, 0f, radius + radius)));
		}

		// [recovered]
		private void MarkPileCards()
		{
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				RectInt[] footprints = new RectInt[piles[i].CardCount];
				cardFootprints[piles[i]] = footprints;
				for (int j = 0; j < footprints.Length; j++)
				{
					PileTicket card = piles[i].GetCard(j);
					RectInt footprint = card != null && !card.IsAwake ? MeasureFootprint(card) : NoFootprint;
					footprints[j] = footprint;
					CountCards(footprint, 1);
				}
			}
		}

		// [recovered]
		private void MarkCellsNearBlocked()
		{
			for (int cell = 0; cell < blockedNearby.Length; cell++)
			{
				if (IsBlocked(cell))
				{
					MarkRiderDisc(cell, 1);
				}
			}
		}

		// [recovered]
		private void FollowPiles()
		{
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				piles[i].OnCardTaken += ForgetTakenCard;
				piles[i].OnCardWoken += ForgetCard;
				piles[i].OnCardFrozen += PlaceCard;
				piles[i].OnCardsShifted += PlaceShiftedCards;
				piles[i].OnCardReturnedToCone += ForgetCard;
			}
			if (cone != null)
			{
				cone.OnSunk += NarrowCone;
			}
		}

		// [recovered]
		private void StopFollowingPiles()
		{
			if (!IsBuilt)
			{
				return;
			}
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				piles[i].OnCardTaken -= ForgetTakenCard;
				piles[i].OnCardWoken -= ForgetCard;
				piles[i].OnCardFrozen -= PlaceCard;
				piles[i].OnCardsShifted -= PlaceShiftedCards;
				piles[i].OnCardReturnedToCone -= ForgetCard;
			}
			if (cone != null)
			{
				cone.OnSunk -= NarrowCone;
			}
		}

		// [recovered] (same body as ForgetCard in the build)
		private void ForgetTakenCard(PileTicket card, Ticket ticket)
		{
			ReplaceFootprint(card, NoFootprint);
		}

		// [recovered]
		private void ForgetCard(PileTicket card)
		{
			ReplaceFootprint(card, NoFootprint);
		}

		// [recovered]
		private void PlaceCard(PileTicket card)
		{
			ReplaceFootprint(card, MeasureFootprint(card));
		}

		// [recovered]
		private void PlaceShiftedCards(IReadOnlyList<PileTicket> cards, Vector3 shift)
		{
			for (int i = 0; i < cards.Count; i++)
			{
				ReplaceFootprint(cards[i], MeasureFootprint(cards[i]));
			}
		}

		// [recovered]
		private void ReplaceFootprint(PileTicket card, RectInt footprint)
		{
			RectInt[] footprints = cardFootprints[card.Pile];
			UpdateCards(footprints[card.Index], -1);
			footprints[card.Index] = footprint;
			UpdateCards(footprint, 1);
		}

		// [recovered]
		private void CountCards(RectInt footprint, int change)
		{
			for (int z = footprint.yMin; z < footprint.yMax; z++)
			{
				for (int x = footprint.xMin; x < footprint.xMax; x++)
				{
					cardCounts[z * width + x] += change;
				}
			}
		}

		// [recovered]
		private void UpdateCards(RectInt footprint, int change)
		{
			for (int z = footprint.yMin; z < footprint.yMax; z++)
			{
				for (int x = footprint.xMin; x < footprint.xMax; x++)
				{
					int cell = z * width + x;
					bool wasBlocked = IsBlocked(cell);
					cardCounts[cell] += change;
					bool isBlocked = IsBlocked(cell);
					if (isBlocked != wasBlocked)
					{
						MarkRiderDisc(cell, isBlocked ? 1 : -1);
					}
				}
			}
		}

		// [recovered]
		private bool IsBlocked(int cell)
		{
			return isFurniture[cell] || isUnderCone[cell] || cardCounts[cell] > 0;
		}

		// [recovered]
		private void MarkRiderDisc(int cell, int change)
		{
			int x = cell % width;
			int z = cell / width;
			for (int i = 0; i < riderDisc.Count; i++)
			{
				int discX = x + riderDisc[i].x;
				int discZ = z + riderDisc[i].y;
				if (IsInside(discX, discZ))
				{
					blockedNearby[discZ * width + discX] += change;
				}
			}
		}

		// [recovered] (IsInRiderHeight inlined)
		private RectInt MeasureFootprint(PileTicket card)
		{
			BoxCollider box = card.Collider;
			Bounds bounds = TransformBounds(box.transform, new Bounds(box.center, box.size));
			if (!IsInRiderHeight(bounds))
			{
				return NoFootprint;
			}
			return ToCellRect(bounds);
		}

		// [recovered]
		private bool IsInRiderHeight(Bounds bounds)
		{
			return bounds.max.y > transform.position.y + stepHeight && bounds.min.y < transform.position.y + clearanceHeight;
		}

		// [recovered]
		private RectInt ToCellRect(Bounds bounds)
		{
			int xMin = Mathf.Clamp((int)Math.Floor((bounds.min.x - areaMin.x) / cellSize), 0, width);
			int xMax = Mathf.Clamp((int)Math.Floor((bounds.max.x - areaMin.x) / cellSize) + 1, 0, width);
			int zMin = Mathf.Clamp((int)Math.Floor((bounds.min.z - areaMin.y) / cellSize), 0, depth);
			int zMax = Mathf.Clamp((int)Math.Floor((bounds.max.z - areaMin.y) / cellSize) + 1, 0, depth);
			return new RectInt(xMin, zMin, Mathf.Max(0, xMax - xMin), Mathf.Max(0, zMax - zMin));
		}

		// [recovered]
		private static bool IsMoving(Collider sceneCollider)
		{
			if (sceneCollider is CharacterController)
			{
				return true;
			}
			return sceneCollider.GetComponentInParent<Rigidbody>(true) != null;
		}

		// [recovered]
		private static bool IsStanding(Collider sceneCollider)
		{
			if (sceneCollider.gameObject.activeInHierarchy)
			{
				return true;
			}
			return sceneCollider.GetComponentInParent<TicketScanner>(true) != null;
		}

		// [recovered] (inactive colliders report no bounds, so box/mesh bounds are rebuilt by hand)
		private static bool TryGetBounds(Collider sceneCollider, out Bounds bounds)
		{
			if (sceneCollider.gameObject.activeInHierarchy)
			{
				bounds = sceneCollider.bounds;
				return true;
			}
			if (sceneCollider is BoxCollider box)
			{
				bounds = TransformBounds(box.transform, new Bounds(box.center, box.size));
				return true;
			}
			if (sceneCollider is MeshCollider meshCollider && meshCollider.sharedMesh != null)
			{
				bounds = TransformBounds(meshCollider.transform, meshCollider.sharedMesh.bounds);
				return true;
			}
			bounds = default(Bounds);
			return false;
		}

		// [recovered]
		private static Bounds TransformBounds(Transform frame, Bounds local)
		{
			Bounds world = new Bounds(frame.TransformPoint(local.center), Vector3.zero);
			Vector3 extents = local.extents;
			for (int corner = 0; corner < 8; corner++)
			{
				Vector3 offset = new Vector3((corner & 1) != 0 ? extents.x : -extents.x, (corner & 2) != 0 ? extents.y : -extents.y, (corner & 4) != 0 ? extents.z : -extents.z);
				world.Encapsulate(frame.TransformPoint(local.center + offset));
			}
			return world;
		}
	}
}
