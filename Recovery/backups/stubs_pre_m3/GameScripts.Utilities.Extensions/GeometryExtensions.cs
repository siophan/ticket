using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class GeometryExtensions
	{
		public static Vector2 ClosestPointOnCircle(Vector2 circleCenter, Vector2 point, float circleRadius)
		{
			return default;
		}

		public static Vector3 ClosestPointOnSphere(Vector3 sphereCenter, Vector3 point, float sphereRadius)
		{
			return default;
		}

		public static Vector2 Centroid(List<Vector2> points)
		{
			return default;
		}

		public static Vector2 GetCenterPoint(List<Vector2> points)
		{
			return default;
		}

		public static Vector3 GetCenterPoint<T>(this IList<T> items) where T : MonoBehaviour
		{
			return default;
		}

		public static void SortPolygonClockwise(ref List<Vector2> points)
		{
		}

		public static bool IsPointBetweenTwoCircles(Vector2 circleCenter, float circleARadius, float circleBRadius, Vector2 point)
		{
			return false;
		}

		public static bool IsPointInsideCircle(Vector2 center, float radius, Vector2 point)
		{
			return false;
		}

		public static bool IsPointOutsideCircle(Vector2 center, float radius, Vector2 point)
		{
			return false;
		}

		public static bool IsPointInPolygon(Vector2 point, IReadOnlyList<Vector2> polygon)
		{
			return false;
		}

		public static bool IsPointInPolygon(Vector2 point, IReadOnlyList<Vector2Int> polygon)
		{
			return false;
		}

		public static bool IsPathInPolygon(IReadOnlyList<Vector2> path, IReadOnlyList<Vector2> polygon)
		{
			return false;
		}

		public static bool IsPointBetweenTwoParallelLines(Vector2 lineA1, Vector2 lineA2, Vector2 lineB1, Vector2 lineB2, Vector2 M)
		{
			return false;
		}

		public static bool IsLeftPointToLine(Vector2 lineA, Vector2 lineB, Vector2 c, bool isLeft)
		{
			return false;
		}

		public static bool IsLeftPointToLineCheap(Vector2 lineA, Vector2 lineB, Vector2 c, bool isLeft)
		{
			return false;
		}

		public static bool IsPointOnInfiniteLine(Vector2 lineA, Vector2 lineB, Vector2 c)
		{
			return false;
		}

		public static Vector2 GetPerpendicular(Vector2 from, Vector2 to, float side = 1f)
		{
			return default;
		}

		public static Vector2 GetThirdTrianglePoint(Vector2 A, Vector2 B, float AC, float BC)
		{
			return default;
		}

		public static int FindLineCircleIntersections(Vector2 circleCenter, float radius, Vector2 point1, Vector2 point2, out Vector2 intersection1, out Vector2 intersection2)
		{
			intersection1 = default;
			intersection2 = default;
			return 0;
		}

		public static bool FindLinesIntersection(Vector2 startLineA, Vector2 endLineA, Vector2 startLineB, Vector2 endLineB, out Vector2 intersection, bool excludeSharedEndPoints = false)
		{
			intersection = default;
			return false;
		}

		public static bool FindLinePolygonIntersections(List<Vector2> sortedPolygon, Vector2 lineStart, Vector2 lineEnd, out List<Vector2> intersections)
		{
			intersections = null;
			return false;
		}

		public static bool FindLinePolygonIntersection(List<Vector2> sortedPolygon, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, bool excludeSharedEndPoints = false)
		{
			intersection = default;
			return false;
		}

		public static bool FindLinePathIntersection(List<Vector2> path, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, bool excludeSharedEndPoints = false)
		{
			intersection = default;
			return false;
		}

		public static bool FindLinePathIntersection(List<Vector2> path, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, out Vector2 segmentStart, out Vector2 segmentEnd, bool excludeSharedEndPoints = false)
		{
			intersection = default;
			segmentStart = default;
			segmentEnd = default;
			return false;
		}

		public static Vector3 ClosestPointOutsideBounds(Vector3 point, Bounds bounds)
		{
			return default;
		}

		public static bool RaySphereIntersection(Vector3 ray_pos, Vector3 ray_dir, Vector3 spos, float r, out float tResult)
		{
			tResult = default;
			return false;
		}

		private static bool AreRaysIntersect(Vector2 point1, Vector2 direction1, Vector2 point2, Vector2 direction2, out Vector2 intersection)
		{
			intersection = default;
			return false;
		}

		private static Vector2 PerpendicularCounterClockWise(this Vector2 vector)
		{
			return default;
		}

		public static float CalculatePolygonArea(IReadOnlyList<Vector2> orderedPoints)
		{
			return 0f;
		}

		public static float CalculatePolygonArea(IReadOnlyList<Vector3> orderedPoints)
		{
			return 0f;
		}

		public static void SplitPathAtPoint(List<Vector2> path, Vector2 intersectionPoint, out List<Vector2> firstHalf, out List<Vector2> secondHalf)
		{
			firstHalf = null;
			secondHalf = null;
		}

		public static void SplitPathAtPoint(List<Vector2> path, Vector2 intersectionPoint, Vector2 origin, out List<Vector2> closerToOriginPathHalf, out List<Vector2> furtherFromOriginPathHalf)
		{
			closerToOriginPathHalf = null;
			furtherFromOriginPathHalf = null;
		}

		public static bool IsPointOnLine(Vector2 a, Vector2 b, Vector2 p)
		{
			return false;
		}

		public static float CalculateLength(this IList<Vector2> points)
		{
			return 0f;
		}

		public static bool ArePolygonsIntersect(List<Vector2> polygonA, List<Vector2> polygonB)
		{
			return false;
		}

		public static bool DoesPathIntersectPolygon(List<Vector2> path, List<Vector2> polygon)
		{
			return false;
		}

		public static bool AreLinesIntersectRaw(Vector2 lineAStart, Vector2 lineAEnd, Vector2 lineBStart, Vector2 lineBEnd)
		{
			return false;
		}

		public static bool AreLinesIntersect(Vector2 lineAStart, Vector2 lineAEnd, Vector2 lineBStart, Vector2 lineBEnd)
		{
			return false;
		}

		private static int Orientation(Vector2 a, Vector2 b, Vector2 c)
		{
			return 0;
		}
	}
}
