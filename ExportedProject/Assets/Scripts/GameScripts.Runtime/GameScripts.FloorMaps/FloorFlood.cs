using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.FloorMaps
{
	public class FloorFlood
	{
		public readonly struct AvoidedCircle
		{
			public Vector3 Centre { get; }

			public float Radius { get; }

			// [recovered]
			public AvoidedCircle(Vector3 centre, float radius)
			{
				Centre = centre;
				Radius = radius;
			}
		}

		private readonly struct Circle
		{
			public Vector2 Centre { get; }

			public float Radius { get; }

			public bool HoldsStart { get; }

			// [recovered]
			public Circle(Vector2 centre, float radius, bool holdsStart)
			{
				Centre = centre;
				Radius = radius;
				HoldsStart = holdsStart;
			}
		}

		private const float DiagonalStep = 1.4142135f;

		private const int FirstHeapCapacity = 4096;

		// [recovered]
		private static readonly Vector2Int[] Steps = new Vector2Int[8]
		{
			new Vector2Int(1, 0),
			new Vector2Int(-1, 0),
			new Vector2Int(0, 1),
			new Vector2Int(0, -1),
			new Vector2Int(1, 1),
			new Vector2Int(1, -1),
			new Vector2Int(-1, 1),
			new Vector2Int(-1, -1)
		};

		private readonly FloorMap map;

		private readonly List<int> pathCells = new List<int>();

		private readonly List<Circle> circles = new List<Circle>();

		private int[] heapCells;

		private float[] heapDistances;

		private int heapCount;

		private float[] distances;

		private int[] parents;

		private int[] reachedInRun;

		private int[] nearReachedInRun;

		private int[] inCircleInRun;

		private int[] windowCounts;

		private int run;

		private int nearReachedRun;

		private float nearReach;

		private Vector3 startPoint;

		private bool isStartAway;

		// [recovered]
		public FloorFlood(FloorMap map)
		{
			this.map = map;
		}

		// [recovered] (Dijkstra over free cells from the free cell nearest to start; Reach/TryPopNearest inlined)
		public bool Run(Vector3 start, float startReach, IReadOnlyList<AvoidedCircle> avoidedCircles)
		{
			AllocateOnce();
			run++;
			heapCount = 0;
			if (!map.TryFindFreeCellNear(start, startReach, out int startCell))
			{
				return false;
			}
			startPoint = start;
			isStartAway = !map.TryGetCell(start, out int cellAtStart) || cellAtStart != startCell;
			CollectCircles(avoidedCircles, Flat(map.GetCellCentre(startCell)));
			MarkCircleCells();
			Reach(startCell, 0f, -1);
			while (TryPopNearest(out int cell, out float distance))
			{
				if (distance > distances[cell])
				{
					continue;
				}
				ReachNeighbours(cell, distance);
			}
			return true;
		}

		// [recovered]
		public bool IsReached(int cell)
		{
			if (reachedInRun == null)
			{
				return false;
			}
			return reachedInRun[cell] == run;
		}

		// [recovered]
		public float GetDistance(int cell)
		{
			if (!IsReached(cell))
			{
				return float.MaxValue;
			}
			return distances[cell];
		}

		// [recovered]
		public bool IsNearReached(Vector3 point, float reach)
		{
			MarkNearReached(reach);
			if (!map.TryGetCell(point, out int cell))
			{
				return false;
			}
			return nearReachedInRun[cell] == run;
		}

		// [recovered] (nearest-by-flood reached cell whose flat distance to target is within [minReach, maxReach])
		public bool TryFindCellInReach(Vector3 target, float minReach, float maxReach, out int bestCell, out float bestDistance)
		{
			bestCell = -1;
			bestDistance = float.MaxValue;
			if (!map.TryGetCell(target, out int targetCell))
			{
				return false;
			}
			int targetX = targetCell % map.Width;
			int targetZ = targetCell / map.Width;
			int radius = (int)Math.Ceiling(maxReach / map.CellSize);
			for (int dz = -radius; dz <= radius; dz++)
			{
				for (int dx = -radius; dx <= radius; dx++)
				{
					int x = targetX + dx;
					int z = targetZ + dz;
					if (!map.IsInside(x, z))
					{
						continue;
					}
					int cell = map.GetCell(x, z);
					if (!IsReached(cell) || distances[cell] >= bestDistance)
					{
						continue;
					}
					Vector3 centre = map.GetCellCentre(cell);
					float reach = new Vector2(centre.x - target.x, centre.z - target.z).magnitude;
					if (reach < minReach || reach > maxReach)
					{
						continue;
					}
					bestCell = cell;
					bestDistance = distances[cell];
				}
			}
			return bestCell >= 0;
		}

		// [recovered] (string-pulls the parent chain: a corner is kept where the straight stretch stops being clear)
		public void CollectCorners(int endCell, List<Vector3> corners)
		{
			corners.Clear();
			pathCells.Clear();
			for (int cell = endCell; cell >= 0; cell = parents[cell])
			{
				pathCells.Add(cell);
			}
			pathCells.Reverse();
			Vector3 anchor = isStartAway ? map.GetCellCentre(pathCells[0]) : startPoint;
			if (isStartAway && pathCells.Count > 1)
			{
				corners.Add(anchor);
			}
			for (int i = 1; i < pathCells.Count; i++)
			{
				if (!IsStretchClear(anchor, map.GetCellCentre(pathCells[i])))
				{
					anchor = map.GetCellCentre(pathCells[i - 1]);
					corners.Add(anchor);
				}
			}
			corners.Add(map.GetCellCentre(endCell));
		}

		// [recovered]
		private void AllocateOnce()
		{
			if (distances != null)
			{
				return;
			}
			distances = new float[map.Depth * map.Width];
			parents = new int[map.Depth * map.Width];
			reachedInRun = new int[map.Depth * map.Width];
			nearReachedInRun = new int[map.Depth * map.Width];
			inCircleInRun = new int[map.Depth * map.Width];
			windowCounts = new int[map.Depth * map.Width];
			heapCells = new int[FirstHeapCapacity];
			heapDistances = new float[FirstHeapCapacity];
		}

		// [recovered] (two-pass sliding window: a cell is near-reached if a reached cell lies in the square of
		// half-size ceil(reach / cellSize) around it; cached per run and reach)
		private void MarkNearReached(float reach)
		{
			if (nearReachedRun == run && Mathf.Approximately(nearReach, reach))
			{
				return;
			}
			nearReachedRun = run;
			nearReach = reach;
			int radius = (int)Math.Ceiling(reach / map.CellSize);
			int width = map.Width;
			int depth = map.Depth;
			for (int z = 0; z < depth; z++)
			{
				int count = 0;
				for (int x = -radius; x < width; x++)
				{
					int leading = x + radius;
					if (leading < width && IsReached(z * map.Width + leading))
					{
						count++;
					}
					int trailing = x - radius - 1;
					if (trailing >= 0 && IsReached(z * map.Width + trailing))
					{
						count--;
					}
					if (x >= 0)
					{
						windowCounts[z * map.Width + x] = count;
					}
				}
			}
			for (int x = 0; x < width; x++)
			{
				int count = 0;
				for (int z = -radius; z < depth; z++)
				{
					int leading = z + radius;
					if (leading < depth && windowCounts[leading * map.Width + x] > 0)
					{
						count++;
					}
					int trailing = z - radius - 1;
					if (trailing >= 0 && windowCounts[trailing * map.Width + x] > 0)
					{
						count--;
					}
					if (z >= 0 && count > 0)
					{
						nearReachedInRun[z * map.Width + x] = run;
					}
				}
			}
		}

		// [recovered] (diagonal steps need both side cells free)
		private void ReachNeighbours(int cell, float distance)
		{
			int x = cell % map.Width;
			int z = cell / map.Width;
			for (int i = 0; i < Steps.Length; i++)
			{
				int nextX = x + Steps[i].x;
				int nextZ = z + Steps[i].y;
				if (!map.IsInside(nextX, nextZ) || !map.IsFree(map.GetCell(nextX, nextZ)))
				{
					continue;
				}
				bool isDiagonal = Steps[i].x != 0 && Steps[i].y != 0;
				if (isDiagonal && (!map.IsFree(map.GetCell(nextX, z)) || !map.IsFree(map.GetCell(x, nextZ))))
				{
					continue;
				}
				int next = map.GetCell(nextX, nextZ);
				if (!IsStepClear(cell, next))
				{
					continue;
				}
				float nextDistance = distance + (isDiagonal ? DiagonalStep : 1f) * map.CellSize;
				if (IsReached(next) && nextDistance >= distances[next])
				{
					continue;
				}
				Reach(next, nextDistance, cell);
			}
		}

		// [recovered]
		private void CollectCircles(IReadOnlyList<AvoidedCircle> avoidedCircles, Vector2 start)
		{
			circles.Clear();
			for (int i = 0; i < avoidedCircles.Count; i++)
			{
				float radius = avoidedCircles[i].Radius;
				if (radius <= 0f)
				{
					continue;
				}
				Vector2 centre = Flat(avoidedCircles[i].Centre);
				bool holdsStart = (start - centre).sqrMagnitude < radius * radius;
				circles.Add(new Circle(centre, radius, holdsStart));
			}
		}

		// [recovered]
		private void MarkCircleCells()
		{
			for (int i = 0; i < circles.Count; i++)
			{
				Circle circle = circles[i];
				Vector2Int coordinates = map.GetCoordinates(new Vector3(circle.Centre.x, map.FloorHeight, circle.Centre.y));
				int reach = (int)Math.Ceiling(circle.Radius / map.CellSize) + 1;
				for (int z = coordinates.y - reach; z <= coordinates.y + reach; z++)
				{
					for (int x = coordinates.x - reach; x <= coordinates.x + reach; x++)
					{
						if (!map.IsInside(x, z))
						{
							continue;
						}
						int cell = map.GetCell(x, z);
						if ((Flat(map.GetCellCentre(cell)) - circle.Centre).sqrMagnitude < circle.Radius * circle.Radius)
						{
							inCircleInRun[cell] = run;
						}
					}
				}
			}
		}

		// [recovered] (a step may not enter an avoided circle, except moving outward inside the one holding the start)
		private bool IsStepClear(int fromCell, int toCell)
		{
			if (inCircleInRun[toCell] != run)
			{
				return true;
			}
			Vector2 from = Flat(map.GetCellCentre(fromCell));
			Vector2 to = Flat(map.GetCellCentre(toCell));
			for (int i = 0; i < circles.Count; i++)
			{
				Circle circle = circles[i];
				float toDistance = (to - circle.Centre).sqrMagnitude;
				if (toDistance >= circle.Radius * circle.Radius)
				{
					continue;
				}
				if (!circle.HoldsStart)
				{
					return false;
				}
				if ((from - circle.Centre).sqrMagnitude >= toDistance)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		private bool IsStretchClear(Vector3 from, Vector3 to)
		{
			if (!map.IsLineFree(from, to))
			{
				return false;
			}
			Vector2 start = Flat(from);
			Vector2 end = Flat(to);
			for (int i = 0; i < circles.Count; i++)
			{
				Circle circle = circles[i];
				Vector2 offset = start - circle.Centre;
				if (offset.sqrMagnitude < circle.Radius * circle.Radius)
				{
					if (!circle.HoldsStart || Vector2.Dot(end - start, offset) < 0f)
					{
						return false;
					}
				}
				else if (DistanceToStretch(circle.Centre, start, end) < circle.Radius)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		private static float DistanceToStretch(Vector2 point, Vector2 start, Vector2 end)
		{
			Vector2 stretch = end - start;
			float lengthSquared = stretch.sqrMagnitude;
			float t = 0f;
			if (lengthSquared > 0f)
			{
				t = Mathf.Clamp01(Vector2.Dot(point - start, stretch) / lengthSquared);
			}
			return Vector2.Distance(point, start + stretch * t);
		}

		// [recovered]
		private static Vector2 Flat(Vector3 position)
		{
			return new Vector2(position.x, position.z);
		}

		// [recovered]
		private void Reach(int cell, float distance, int parent)
		{
			reachedInRun[cell] = run;
			distances[cell] = distance;
			parents[cell] = parent;
			Push(cell, distance);
		}

		// [recovered] (binary min-heap)
		private void Push(int cell, float distance)
		{
			if (heapCount == heapCells.Length)
			{
				Array.Resize(ref heapCells, heapCount * 2);
				Array.Resize(ref heapDistances, heapCount * 2);
			}
			int index = heapCount++;
			while (index > 0)
			{
				int parent = (index - 1) / 2;
				if (distance >= heapDistances[parent])
				{
					break;
				}
				heapCells[index] = heapCells[parent];
				heapDistances[index] = heapDistances[parent];
				index = parent;
			}
			heapCells[index] = cell;
			heapDistances[index] = distance;
		}

		// [recovered]
		private bool TryPopNearest(out int cell, out float distance)
		{
			cell = -1;
			distance = 0f;
			if (heapCount == 0)
			{
				return false;
			}
			cell = heapCells[0];
			distance = heapDistances[0];
			heapCount--;
			if (heapCount > 0)
			{
				SiftDown(heapCells[heapCount], heapDistances[heapCount]);
			}
			return true;
		}

		// [recovered] (places cell/distance from the root down)
		private void SiftDown(int cell, float distance)
		{
			int index = 0;
			int child = 1;
			while (child < heapCount)
			{
				if (child + 1 < heapCount && heapDistances[child] > heapDistances[child + 1])
				{
					child++;
				}
				if (heapDistances[child] >= distance)
				{
					break;
				}
				heapCells[index] = heapCells[child];
				heapDistances[index] = heapDistances[child];
				index = child;
				child = 2 * child + 1;
			}
			heapCells[index] = cell;
			heapDistances[index] = distance;
		}
	}
}
