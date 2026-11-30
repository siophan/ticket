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

			public AvoidedCircle(Vector3 centre, float radius)
			{
				Centre = default;
				Radius = 0f;
			}
		}

		private readonly struct Circle
		{
			public Vector2 Centre { get; }

			public float Radius { get; }

			public bool HoldsStart { get; }

			public Circle(Vector2 centre, float radius, bool holdsStart)
			{
				Centre = default;
				Radius = 0f;
				HoldsStart = false;
			}
		}

		private const float DiagonalStep = 1.4142135f;

		private const int FirstHeapCapacity = 4096;

		private static readonly Vector2Int[] Steps;

		private readonly FloorMap map;

		private readonly List<int> pathCells;

		private readonly List<Circle> circles;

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

		public FloorFlood(FloorMap map)
		{
		}

		public bool Run(Vector3 start, float startReach, IReadOnlyList<AvoidedCircle> avoidedCircles)
		{
			return false;
		}

		public bool IsReached(int cell)
		{
			return false;
		}

		public float GetDistance(int cell)
		{
			return 0f;
		}

		public bool IsNearReached(Vector3 point, float reach)
		{
			return false;
		}

		public bool TryFindCellInReach(Vector3 target, float minReach, float maxReach, out int bestCell, out float bestDistance)
		{
			bestCell = default;
			bestDistance = default;
			return false;
		}

		public void CollectCorners(int endCell, List<Vector3> corners)
		{
		}

		private void AllocateOnce()
		{
		}

		private void MarkNearReached(float reach)
		{
		}

		private void ReachNeighbours(int cell, float distance)
		{
		}

		private void CollectCircles(IReadOnlyList<AvoidedCircle> avoidedCircles, Vector2 start)
		{
		}

		private void MarkCircleCells()
		{
		}

		private bool IsStepClear(int fromCell, int toCell)
		{
			return false;
		}

		private bool IsStretchClear(Vector3 from, Vector3 to)
		{
			return false;
		}

		private static float DistanceToStretch(Vector2 point, Vector2 start, Vector2 end)
		{
			return 0f;
		}

		private static Vector2 Flat(Vector3 position)
		{
			return default;
		}

		private void Reach(int cell, float distance, int parent)
		{
		}

		private void Push(int cell, float distance)
		{
		}

		private bool TryPopNearest(out int cell, out float distance)
		{
			cell = default;
			distance = default;
			return false;
		}

		private void SiftDown(int cell, float distance)
		{
		}
	}
}
