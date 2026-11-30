using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class GeometryExtensions
	{
		// [recovered]
		public static Vector2 ClosestPointOnCircle(Vector2 circleCenter, Vector2 point, float circleRadius)
		{
			Vector2 direction = (point - circleCenter).normalized;
			return circleCenter + direction * circleRadius;
		}

		// [recovered]
		public static Vector3 ClosestPointOnSphere(Vector3 sphereCenter, Vector3 point, float sphereRadius)
		{
			Vector3 offset = point - sphereCenter;
			if (offset.sqrMagnitude > sphereRadius * sphereRadius)
			{
				offset = offset.normalized * sphereRadius;
			}
			return sphereCenter + offset;
		}

		// [recovered] Note: like the original, this appends points[0] to the caller's list (closing the polygon)
		// and never removes it again.
		public static Vector2 Centroid(List<Vector2> points)
		{
			if (points.Count == 0)
			{
				return default;
			}
			if (points.Count == 1)
			{
				return points[0];
			}
			int count = points.Count;
			if (count == 2)
			{
				return GetCenterPoint(points);
			}
			points.Add(points[0]);
			float area = 0f;
			float cx = 0f;
			float cy = 0f;
			for (int i = 0; i < count; i++)
			{
				Vector2 a = points[i];
				Vector2 b = points[i + 1];
				float cross = a.x * b.y - b.x * a.y;
				area += cross;
				cx += (a.x + b.x) * cross;
				cy += (a.y + b.y) * cross;
			}
			area *= 0.5f;
			cx /= 6f * area;
			cy /= 6f * area;
			return new Vector2(cx, cy);
		}

		// [recovered]
		public static Vector2 GetCenterPoint(List<Vector2> points)
		{
			if (points.Count == 0)
			{
				return default;
			}
			Vector2 sum = Vector2.zero;
			for (int i = 0; i < points.Count; i++)
			{
				sum += points[i];
			}
			return sum / points.Count;
		}

		// [recovered]
		public static Vector3 GetCenterPoint<T>(this IList<T> items) where T : MonoBehaviour
		{
			Vector3 sum = Vector3.zero;
			for (int i = 0; i < items.Count; i++)
			{
				sum += items[i].transform.position;
			}
			return sum / items.Count;
		}

		// [recovered] Sorts by ascending atan2 angle around the center point.
		public static void SortPolygonClockwise(ref List<Vector2> points)
		{
			Vector2 center = GetCenterPoint(points);
			points.Sort((Vector2 A, Vector2 B) =>
			{
				double angleA = Math.Atan2(A.y - center.y, A.x - center.x);
				double angleB = Math.Atan2(B.y - center.y, B.x - center.x);
				if (angleA < angleB)
				{
					return -1;
				}
				return angleA > angleB ? 1 : 0;
			});
		}

		// [recovered]
		public static bool IsPointBetweenTwoCircles(Vector2 circleCenter, float circleARadius, float circleBRadius, Vector2 point)
		{
			if (circleBRadius > circleARadius)
			{
				if (IsPointOutsideCircle(circleCenter, circleARadius, point))
				{
					return IsPointInsideCircle(circleCenter, circleBRadius, point);
				}
			}
			else if (IsPointOutsideCircle(circleCenter, circleBRadius, point))
			{
				return IsPointInsideCircle(circleCenter, circleARadius, point);
			}
			return false;
		}

		// [recovered] Points on the circle boundary (within 0.001 of r^2) count as inside.
		public static bool IsPointInsideCircle(Vector2 center, float radius, Vector2 point)
		{
			float sqrDistance = (point - center).sqrMagnitude;
			if (Mathf.Abs(sqrDistance - radius * radius) <= 0.001f)
			{
				return true;
			}
			return radius * radius > sqrDistance;
		}

		// [recovered] Points on the circle boundary (within 0.001 of r^2) count as outside.
		public static bool IsPointOutsideCircle(Vector2 center, float radius, Vector2 point)
		{
			float sqrDistance = (point - center).sqrMagnitude;
			if (Mathf.Abs(sqrDistance - radius * radius) <= 0.001f)
			{
				return true;
			}
			return sqrDistance > radius * radius;
		}

		// [recovered]
		public static bool IsPointInPolygon(Vector2 point, IReadOnlyList<Vector2> polygon)
		{
			int count = polygon.Count;
			int crossings = 0;
			for (int i = 0; i < count; i++)
			{
				Vector2 a = polygon[i];
				Vector2 b = polygon[(i + 1) % count];
				if ((a.y > point.y) != (b.y > point.y))
				{
					float x = (point.y - a.y) / (b.y - a.y) * (b.x - a.x) + a.x;
					if (x > point.x)
					{
						crossings++;
					}
				}
			}
			return crossings % 2 != 0;
		}

		// [recovered]
		public static bool IsPointInPolygon(Vector2 point, IReadOnlyList<Vector2Int> polygon)
		{
			int count = polygon.Count;
			int crossings = 0;
			for (int i = 0; i < count; i++)
			{
				Vector2Int a = polygon[i];
				Vector2Int b = polygon[(i + 1) % count];
				if (((float)a.y > point.y) != ((float)b.y > point.y))
				{
					float x = (point.y - (float)a.y) / (float)(b.y - a.y) * (float)(b.x - a.x) + (float)a.x;
					if (x > point.x)
					{
						crossings++;
					}
				}
			}
			return crossings % 2 != 0;
		}

		// [recovered]
		public static bool IsPathInPolygon(IReadOnlyList<Vector2> path, IReadOnlyList<Vector2> polygon)
		{
			for (int i = 0; i < path.Count; i++)
			{
				if (!IsPointInPolygon(path[i], polygon))
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		public static bool IsPointBetweenTwoParallelLines(Vector2 lineA1, Vector2 lineA2, Vector2 lineB1, Vector2 lineB2, Vector2 M)
		{
			float slopeA = (lineA2.y - lineA1.y) / (lineA2.x - lineA1.x);
			float yA = slopeA * (M.x - lineA1.x) + lineA1.y;
			float slopeB = (lineB2.y - lineB1.y) / (lineB2.x - lineB1.x);
			float yB = slopeB * (M.x - lineB1.x) + lineB1.y;
			if (Mathf.Abs(yA - M.y) <= 0.001f)
			{
				return true;
			}
			if (Mathf.Abs(yB - M.y) <= 0.001f)
			{
				return true;
			}
			if (M.y >= Mathf.Min(yA, yB))
			{
				return Mathf.Max(yA, yB) >= M.y;
			}
			return false;
		}

		// [recovered] Points on the line count as "left" (returns true) regardless of isLeft.
		public static bool IsLeftPointToLine(Vector2 lineA, Vector2 lineB, Vector2 c, bool isLeft)
		{
			if (Mathf.Abs(c.x - lineA.x) <= 0.001f && Mathf.Abs(c.x - lineB.x) <= 0.001f)
			{
				return true;
			}
			if (Mathf.Abs(c.y - lineA.y) <= 0.001f && Mathf.Abs(c.y - lineB.y) <= 0.001f)
			{
				return true;
			}
			float yOnLine = (c.x * lineA.y - c.x * lineB.y + lineB.y * lineA.x - lineA.y * lineB.x) / (lineA.x - lineB.x);
			if (Mathf.Abs(yOnLine - c.y) <= 0.001f)
			{
				return true;
			}
			float cross = (c.y - lineA.y) * (lineB.x - lineA.x) - (lineB.y - lineA.y) * (c.x - lineA.x);
			if (isLeft)
			{
				return cross > 0f;
			}
			return cross < 0f;
		}

		// [recovered]
		public static bool IsLeftPointToLineCheap(Vector2 lineA, Vector2 lineB, Vector2 c, bool isLeft)
		{
			float cross = (c.y - lineA.y) * (lineB.x - lineA.x) - (lineB.y - lineA.y) * (c.x - lineA.x);
			if (isLeft)
			{
				return cross > 0f;
			}
			return cross < 0f;
		}

		// [recovered]
		public static bool IsPointOnInfiniteLine(Vector2 lineA, Vector2 lineB, Vector2 c)
		{
			if (Mathf.Abs(c.x - lineA.x) <= 0.001f && Mathf.Abs(c.x - lineB.x) <= 0.001f)
			{
				return true;
			}
			if (Mathf.Abs(c.y - lineA.y) <= 0.001f && Mathf.Abs(c.y - lineB.y) <= 0.001f)
			{
				return true;
			}
			float yOnLine = (lineA.y * c.x - lineB.y * c.x + lineB.y * lineA.x - lineA.y * lineB.x) / (lineA.x - lineB.x);
			return Mathf.Abs(yOnLine - c.y) <= 0.001f;
		}

		// [recovered]
		public static Vector2 GetPerpendicular(Vector2 from, Vector2 to, float side = 1f)
		{
			Vector2 direction = from - to;
			return new Vector2(direction.y * side, -direction.x * side);
		}

		// [recovered] Faithful to the original: the same offset is added to both x and y (the y component
		// does not use its own rotation formula). Kept as-is.
		public static Vector2 GetThirdTrianglePoint(Vector2 A, Vector2 B, float AC, float BC)
		{
			float AB = Vector2.Distance(A, B);
			float cosA = (AB * AB + AC * AC - BC * BC) / (2f * AB * AC);
			float sinA = Mathf.Sqrt(1f - cosA * cosA);
			float offset = ((B.x - A.x) * cosA - sinA * (B.y - A.y)) * (AC / AB);
			return new Vector2(A.x + offset, A.y + offset);
		}

		// [recovered]
		public static int FindLineCircleIntersections(Vector2 circleCenter, float radius, Vector2 point1, Vector2 point2, out Vector2 intersection1, out Vector2 intersection2)
		{
			float dx = point2.x - point1.x;
			float dy = point2.y - point1.y;
			float A = dx * dx + dy * dy;
			float B = 2f * (dx * (point1.x - circleCenter.x) + dy * (point1.y - circleCenter.y));
			float C = (point1.x - circleCenter.x) * (point1.x - circleCenter.x) + (point1.y - circleCenter.y) * (point1.y - circleCenter.y) - radius * radius;
			float det = B * B - 4f * A * C;
			if ((double)A <= 1E-07 || det < 0f)
			{
				intersection1 = new Vector2(float.NaN, float.NaN);
				intersection2 = new Vector2(float.NaN, float.NaN);
				return 0;
			}
			if (det == 0f)
			{
				float t = -B / (2f * A);
				intersection1 = new Vector2(point1.x + t * dx, point1.y + t * dy);
				intersection2 = new Vector2(float.NaN, float.NaN);
				return 1;
			}
			float t1 = (float)(((double)(-B) + Math.Sqrt(det)) / (double)(2f * A));
			intersection1 = new Vector2(point1.x + t1 * dx, point1.y + t1 * dy);
			float t2 = (float)(((double)(-B) - Math.Sqrt(det)) / (double)(2f * A));
			intersection2 = new Vector2(point1.x + t2 * dx, point1.y + t2 * dy);
			return 2;
		}

		// [recovered]
		public static bool FindLinesIntersection(Vector2 startLineA, Vector2 endLineA, Vector2 startLineB, Vector2 endLineB, out Vector2 intersection, bool excludeSharedEndPoints = false)
		{
			intersection = Vector2.zero;
			if (excludeSharedEndPoints && (PointsEqual(startLineA, startLineB) || PointsEqual(startLineA, endLineB) || PointsEqual(endLineA, startLineB) || PointsEqual(endLineA, endLineB)))
			{
				return false;
			}
			float dAx = endLineA.x - startLineA.x;
			float dAy = endLineA.y - startLineA.y;
			float dBx = endLineB.x - startLineB.x;
			float dBy = endLineB.y - startLineB.y;
			float denominator = dBy * dAx - dBx * dAy;
			if (Mathf.Approximately(denominator, 0f))
			{
				return false;
			}
			float sx = startLineB.x - startLineA.x;
			float sy = startLineB.y - startLineA.y;
			float ua = (dBy * sx - dBx * sy) / denominator;
			float ub = (dAy * sx - dAx * sy) / denominator;
			if (ua < 0f || ua > 1f || ub < 0f || ub > 1f)
			{
				return false;
			}
			intersection = new Vector2(startLineA.x + dAx * ua, startLineA.y + dAy * ua);
			return true;

			static bool PointsEqual(Vector2 p1, Vector2 p2)
			{
				return (p1 - p2).sqrMagnitude <= 1.0000001E-06f;
			}
		}

		// [recovered]
		public static bool FindLinePolygonIntersections(List<Vector2> sortedPolygon, Vector2 lineStart, Vector2 lineEnd, out List<Vector2> intersections)
		{
			intersections = new List<Vector2>();
			for (int i = 0; i < sortedPolygon.Count; i++)
			{
				Vector2 a = sortedPolygon[i];
				Vector2 b = sortedPolygon[(i + 1) % sortedPolygon.Count];
				if (FindLinesIntersection(a, b, lineStart, lineEnd, out Vector2 intersection) && !intersections.ContainsApproximate(intersection, 0.001f))
				{
					intersections.Add(intersection);
				}
			}
			return intersections.Count > 0;
		}

		// [recovered]
		public static bool FindLinePolygonIntersection(List<Vector2> sortedPolygon, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, bool excludeSharedEndPoints = false)
		{
			for (int i = 0; i < sortedPolygon.Count; i++)
			{
				Vector2 a = sortedPolygon[i];
				Vector2 b = sortedPolygon[(i + 1) % sortedPolygon.Count];
				if (FindLinesIntersection(a, b, lineStart, lineEnd, out Vector2 found, excludeSharedEndPoints))
				{
					intersection = found;
					return true;
				}
			}
			intersection = Vector2.zero;
			return false;
		}

		// [recovered]
		public static bool FindLinePathIntersection(List<Vector2> path, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, bool excludeSharedEndPoints = false)
		{
			for (int i = 0; i < path.Count - 1; i++)
			{
				if (FindLinesIntersection(path[i], path[i + 1], lineStart, lineEnd, out Vector2 found, excludeSharedEndPoints))
				{
					intersection = found;
					return true;
				}
			}
			intersection = Vector2.zero;
			return false;
		}

		// [recovered]
		public static bool FindLinePathIntersection(List<Vector2> path, Vector2 lineStart, Vector2 lineEnd, out Vector2 intersection, out Vector2 segmentStart, out Vector2 segmentEnd, bool excludeSharedEndPoints = false)
		{
			for (int i = 0; i < path.Count - 1; i++)
			{
				segmentStart = path[i];
				segmentEnd = path[i + 1];
				if (FindLinesIntersection(segmentStart, segmentEnd, lineStart, lineEnd, out Vector2 found, excludeSharedEndPoints))
				{
					intersection = found;
					return true;
				}
			}
			intersection = Vector2.zero;
			segmentStart = Vector2.zero;
			segmentEnd = Vector2.zero;
			return false;
		}

		// [recovered] Projects the point onto each of the 4 vertical faces of the bounds (XZ) and returns the nearest.
		public static Vector3 ClosestPointOutsideBounds(Vector3 point, Bounds bounds)
		{
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			Vector3[] candidates = new Vector3[4]
			{
				new Vector3(min.x, point.y, Mathf.Clamp(point.z, min.z, max.z)),
				new Vector3(max.x, point.y, Mathf.Clamp(point.z, min.z, max.z)),
				new Vector3(Mathf.Clamp(point.x, min.x, max.x), point.y, min.z),
				new Vector3(Mathf.Clamp(point.x, min.x, max.x), point.y, max.z)
			};
			float minSqrDistance = -1f;
			int closestIndex = -1;
			for (int i = 0; i < 4; i++)
			{
				float sqrDistance = (candidates[i] - point).sqrMagnitude;
				if (i == 0 || sqrDistance < minSqrDistance)
				{
					minSqrDistance = sqrDistance;
					closestIndex = i;
				}
			}
			return candidates[closestIndex];
		}

		// [recovered]
		public static bool RaySphereIntersection(Vector3 ray_pos, Vector3 ray_dir, Vector3 spos, float r, out float tResult)
		{
			Vector3 m = ray_pos - spos;
			float b = Vector3.Dot(m, ray_dir);
			float c = Vector3.Dot(m, m) - r * r;
			float discriminant = b * b - c;
			if (!(discriminant >= 0f))
			{
				tResult = 0f;
				return false;
			}
			float sqrt = Mathf.Sqrt(discriminant);
			float t1 = -b + sqrt;
			float t2 = -b - sqrt;
			float t = Mathf.Min(t1, t2);
			if (t < 0f)
			{
				t = Mathf.Max(t1, t2);
			}
			tResult = t;
			return t > 0f;
		}

		// [recovered]
		private static bool AreRaysIntersect(Vector2 point1, Vector2 direction1, Vector2 point2, Vector2 direction2, out Vector2 intersection)
		{
			float cross = direction1.x * direction2.y - direction1.y * direction2.x;
			if (Mathf.Abs(cross) < 1E-06f)
			{
				intersection = Vector2.zero;
				return false;
			}
			float t = ((point2.x - point1.x) * direction2.y - (point2.y - point1.y) * direction2.x) / cross;
			intersection = point1 + direction1 * t;
			return true;
		}

		// [recovered]
		private static Vector2 PerpendicularCounterClockWise(this Vector2 vector)
		{
			return new Vector2(0f - vector.y, vector.x);
		}

		// [recovered]
		public static float CalculatePolygonArea(IReadOnlyList<Vector2> orderedPoints)
		{
			int count = orderedPoints.Count;
			if (count < 3)
			{
				Debug.LogWarning("A polygon must have at least 3 points.");
				return 0f;
			}
			float area = 0f;
			for (int i = 0; i < count; i++)
			{
				Vector2 a = orderedPoints[i];
				Vector2 b = orderedPoints[(i + 1) % count];
				area += a.x * b.y - b.x * a.y;
			}
			return Mathf.Abs(area) * 0.5f;
		}

		// [recovered] Area on the XZ plane.
		public static float CalculatePolygonArea(IReadOnlyList<Vector3> orderedPoints)
		{
			int count = orderedPoints.Count;
			if (count < 3)
			{
				Debug.LogWarning("A polygon must have at least 3 points.");
				return 0f;
			}
			float area = 0f;
			for (int i = 0; i < count; i++)
			{
				Vector3 a = orderedPoints[i];
				Vector3 b = orderedPoints[(i + 1) % count];
				area += a.x * b.z - b.x * a.z;
			}
			return Mathf.Abs(area) * 0.5f;
		}

		// [recovered]
		public static void SplitPathAtPoint(List<Vector2> path, Vector2 intersectionPoint, out List<Vector2> firstHalf, out List<Vector2> secondHalf)
		{
			firstHalf = new List<Vector2>();
			secondHalf = new List<Vector2>();
			for (int i = 0; i < path.Count - 1; i++)
			{
				Vector2 a = path[i];
				Vector2 b = path[i + 1];
				firstHalf.Add(a);
				if (IsPointOnLine(a, b, intersectionPoint))
				{
					firstHalf.Add(intersectionPoint);
					secondHalf.Add(intersectionPoint);
					for (int j = i + 1; j < path.Count; j++)
					{
						secondHalf.Add(path[j]);
					}
					return;
				}
			}
			firstHalf = new List<Vector2>(path);
			secondHalf = new List<Vector2>();
		}

		// [recovered]
		public static void SplitPathAtPoint(List<Vector2> path, Vector2 intersectionPoint, Vector2 origin, out List<Vector2> closerToOriginPathHalf, out List<Vector2> furtherFromOriginPathHalf)
		{
			List<Vector2> firstHalf = new List<Vector2>();
			List<Vector2> secondHalf = new List<Vector2>();
			float firstMinSqrDistance = float.MaxValue;
			float secondMinSqrDistance = float.MaxValue;
			for (int i = 0; i < path.Count - 1; i++)
			{
				Vector2 a = path[i];
				Vector2 b = path[i + 1];
				firstHalf.Add(a);
				firstMinSqrDistance = Mathf.Min(firstMinSqrDistance, (a - origin).sqrMagnitude);
				if (IsPointOnLine(a, b, intersectionPoint))
				{
					float intersectionSqrDistance = (intersectionPoint - origin).sqrMagnitude;
					firstHalf.Add(intersectionPoint);
					firstMinSqrDistance = Mathf.Min(firstMinSqrDistance, intersectionSqrDistance);
					secondHalf.Add(intersectionPoint);
					secondMinSqrDistance = Mathf.Min(secondMinSqrDistance, intersectionSqrDistance);
					for (int j = i + 1; j < path.Count; j++)
					{
						Vector2 p = path[j];
						secondHalf.Add(p);
						secondMinSqrDistance = Mathf.Min(secondMinSqrDistance, (p - origin).sqrMagnitude);
					}
					if (secondMinSqrDistance < firstMinSqrDistance)
					{
						closerToOriginPathHalf = secondHalf;
						furtherFromOriginPathHalf = firstHalf;
					}
					else
					{
						closerToOriginPathHalf = firstHalf;
						furtherFromOriginPathHalf = secondHalf;
					}
					return;
				}
			}
			closerToOriginPathHalf = new List<Vector2>(path);
			furtherFromOriginPathHalf = new List<Vector2>();
		}

		// [recovered]
		public static bool IsPointOnLine(Vector2 a, Vector2 b, Vector2 p)
		{
			Vector2 ap = p - a;
			Vector2 ab = b - a;
			float cross = ap.y * ab.x - ap.x * ab.y;
			if (Mathf.Abs(cross) > 0.0001f)
			{
				return false;
			}
			float dot = ap.y * ab.y + ap.x * ab.x;
			if (dot < 0f)
			{
				return false;
			}
			return dot <= ab.sqrMagnitude;
		}

		// [recovered] Closed length: includes the segment from the last point back to the first.
		public static float CalculateLength(this IList<Vector2> points)
		{
			if (points == null || points.Count < 2)
			{
				return 0f;
			}
			float length = 0f;
			for (int i = 0; i < points.Count; i++)
			{
				length += Vector2.Distance(points[i], points[(i + 1) % points.Count]);
			}
			return length;
		}

		// [recovered]
		public static bool ArePolygonsIntersect(List<Vector2> polygonA, List<Vector2> polygonB)
		{
			int countA = polygonA.Count;
			int countB = polygonB.Count;
			for (int i = 0; i < countA; i++)
			{
				Vector2 a1 = polygonA[i];
				Vector2 a2 = polygonA[(i + 1) % countA];
				for (int j = 0; j < countB; j++)
				{
					Vector2 b1 = polygonB[j];
					Vector2 b2 = polygonB[(j + 1) % countB];
					if (AreLinesIntersect(a1, a2, b1, b2))
					{
						return true;
					}
				}
			}
			if (IsPointInPolygon(polygonA[0], polygonB))
			{
				return true;
			}
			return IsPointInPolygon(polygonB[0], polygonA);
		}

		// [recovered]
		public static bool DoesPathIntersectPolygon(List<Vector2> path, List<Vector2> polygon)
		{
			int pathCount = path.Count;
			int polygonCount = polygon.Count;
			for (int i = 0; i < pathCount - 1; i++)
			{
				Vector2 p1 = path[i];
				Vector2 p2 = path[i + 1];
				for (int j = 0; j < polygonCount; j++)
				{
					Vector2 q1 = polygon[j];
					Vector2 q2 = polygon[(j + 1) % polygonCount];
					if (AreLinesIntersect(p1, p2, q1, q2))
					{
						return true;
					}
				}
			}
			for (int k = 0; k < pathCount; k++)
			{
				if (IsPointInPolygon(path[k], polygon))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public static bool AreLinesIntersectRaw(Vector2 lineAStart, Vector2 lineAEnd, Vector2 lineBStart, Vector2 lineBEnd)
		{
			if (CCW(lineAStart, lineBStart, lineBEnd) == CCW(lineAEnd, lineBStart, lineBEnd))
			{
				return false;
			}
			return CCW(lineAStart, lineAEnd, lineBStart) != CCW(lineAStart, lineAEnd, lineBEnd);

			static bool CCW(Vector2 a, Vector2 b, Vector2 c)
			{
				return (c.y - a.y) * (b.x - a.x) > (b.y - a.y) * (c.x - a.x);
			}
		}

		// [recovered] Orientations are compared via Mathf.Approximately on their int values, as in the original.
		public static bool AreLinesIntersect(Vector2 lineAStart, Vector2 lineAEnd, Vector2 lineBStart, Vector2 lineBEnd)
		{
			int o1 = Orientation(lineAStart, lineAEnd, lineBStart);
			int o2 = Orientation(lineAStart, lineAEnd, lineBEnd);
			if (Mathf.Approximately(o1, o2))
			{
				return false;
			}
			int o3 = Orientation(lineBStart, lineBEnd, lineAStart);
			int o4 = Orientation(lineBStart, lineBEnd, lineAEnd);
			return !Mathf.Approximately(o3, o4);
		}

		// [recovered] 0 = collinear, 1 = clockwise, 2 = counter-clockwise.
		private static int Orientation(Vector2 a, Vector2 b, Vector2 c)
		{
			float value = (c.x - b.x) * (b.y - a.y) - (b.x - a.x) * (c.y - b.y);
			if (Mathf.Approximately(value, 0f))
			{
				return 0;
			}
			return value > 0f ? 1 : 2;
		}
	}
}
