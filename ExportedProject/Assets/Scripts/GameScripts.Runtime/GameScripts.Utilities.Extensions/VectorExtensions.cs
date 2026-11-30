using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class VectorExtensions
	{
		// [recovered]
		public static Vector3 SetX(this Vector3 thisVector, float newX)
		{
			thisVector.x = newX;
			return thisVector;
		}

		// [recovered]
		public static Vector3 SetY(this Vector3 thisVector, float newY)
		{
			thisVector.y = newY;
			return thisVector;
		}

		// [recovered]
		public static Vector3 SetZ(this Vector3 thisVector, float newZ)
		{
			thisVector.z = newZ;
			return thisVector;
		}

		// [recovered]
		public static Vector3 AddX(this Vector3 thisVector, float x)
		{
			thisVector.x += x;
			return thisVector;
		}

		// [recovered]
		public static Vector2 AddX(this Vector2 thisVector, float x)
		{
			thisVector.x += x;
			return thisVector;
		}

		// [recovered]
		public static Vector3 AddY(this Vector3 thisVector, float y)
		{
			thisVector.y += y;
			return thisVector;
		}

		// [recovered]
		public static Vector2 AddY(this Vector2 thisVector, float y)
		{
			thisVector.y += y;
			return thisVector;
		}

		// [recovered]
		public static Vector3 AddZ(this Vector3 thisVector, float z)
		{
			thisVector.z += z;
			return thisVector;
		}

		// [recovered]
		public static Vector2 ToVector2XY(this Vector3 vector)
		{
			return new Vector2(vector.x, vector.y);
		}

		// [recovered]
		public static Vector2 ToVector2XZ(this Vector3 vector)
		{
			return new Vector2(vector.x, vector.z);
		}

		// [recovered]
		public static Vector2 ToVector2YZ(this Vector3 vector)
		{
			return new Vector2(vector.y, vector.z);
		}

		// [recovered]
		public static Vector3 ToVector3XZ(this Vector2 vector)
		{
			return new Vector3(vector.x, 0f, vector.y);
		}

		// [recovered]
		public static Vector3 ToVector3(this Vector2 vector, float z = 0f)
		{
			return new Vector3(vector.x, vector.y, z);
		}

		// [recovered]
		public static Vector3 To0YZ(this Vector3 v)
		{
			v.x = 0f;
			return v;
		}

		// [recovered] angle measured against Vector3.forward (disassembly), snapped by rotating around Cross(forward, v3)
		public static Vector3 SnapDirectionOnXZ(this Vector3 v3, float snapAngle)
		{
			float angle = Vector3.Angle(v3, Vector3.forward);
			if (angle < snapAngle * 0.5f)
			{
				return Vector3.forward * v3.magnitude;
			}
			if (angle > 180f - snapAngle * 0.5f)
			{
				return Vector3.back * v3.magnitude;
			}
			float t = Mathf.Round(angle / snapAngle);
			float deltaAngle = t * snapAngle - angle;
			Vector3 axis = Vector3.Cross(Vector3.forward, v3);
			Quaternion q = Quaternion.AngleAxis(deltaAngle, axis);
			return q * v3;
		}

		// [recovered]
		public static Vector3 Divide(this Vector3 vector, Vector3 by)
		{
			return new Vector3(vector.x / by.x, vector.y / by.y, vector.z / by.z);
		}

		// [recovered]
		public static Vector3 Invert(this Vector3 vector)
		{
			return new Vector3(1f / vector.x, 1f / vector.y, 1f / vector.z);
		}

		// [recovered]
		public static float FindInWhichSideVectorIs(Vector3 baseVector, Vector3 targetVector)
		{
			return -baseVector.x * targetVector.z + baseVector.z * targetVector.x;
		}

		// [recovered]
		public static Vector3 GetCentroid(this IReadOnlyList<Vector3> points)
		{
			Vector3 sum = Vector3.zero;
			for (int i = 0; i < points.Count; i++)
			{
				sum += points[i];
			}
			return sum / points.Count;
		}

		// [recovered]
		public static Vector2 GetCentroid(this IReadOnlyList<Vector2> points)
		{
			Vector2 sum = Vector2.zero;
			for (int i = 0; i < points.Count; i++)
			{
				sum += points[i];
			}
			return sum / points.Count;
		}

		// [recovered]
		public static bool ApproximatelyContains(this IReadOnlyList<Vector2> list, Vector2 point, float tolerance = 0.0001f)
		{
			float sqrTolerance = tolerance * tolerance;
			for (int i = 0; i < list.Count; i++)
			{
				if ((list[i] - point).sqrMagnitude <= sqrTolerance)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public static bool ApproximatelyContains(this IReadOnlyList<Vector3> list, Vector3 point, float tolerance = 0.0001f)
		{
			float sqrTolerance = tolerance * tolerance;
			for (int i = 0; i < list.Count; i++)
			{
				if ((list[i] - point).sqrMagnitude <= sqrTolerance)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public static bool ContainsApproximateDuplicate(this IReadOnlyList<Vector2> list, float tolerance = 0.0001f)
		{
			float sqrTolerance = tolerance * tolerance;
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = i + 1; j < list.Count; j++)
				{
					if ((list[i] - list[j]).sqrMagnitude <= sqrTolerance)
					{
						return true;
					}
				}
			}
			return false;
		}

		// [recovered]
		public static bool ContainsApproximateDuplicate(this IReadOnlyList<Vector3> list, float tolerance = 0.0001f)
		{
			float sqrTolerance = tolerance * tolerance;
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = i + 1; j < list.Count; j++)
				{
					if ((list[i] - list[j]).sqrMagnitude <= sqrTolerance)
					{
						return true;
					}
				}
			}
			return false;
		}

		// [recovered] empty in the original build (disassembly is a bare `ret`)
		public static void RemoveApproximateDuplicates(this List<Vector3> list, float tolerance = 0.0001f)
		{
		}

		// [recovered] empty in the original build (disassembly is a bare `ret`)
		public static void RemoveApproximateDuplicates(this List<Vector2> list, float tolerance = 0.0001f)
		{
		}

		// [recovered]
		public static bool TryAddPoint(this List<Vector2> list, Vector2 point)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Vector2 existing = list[i];
				if (Mathf.Approximately(point.x, existing.x) && Mathf.Approximately(point.y, existing.y))
				{
					return false;
				}
			}
			list.Add(point);
			return true;
		}

		// [recovered]
		public static int GetPointSide(Vector2 rayOrigin, Vector2 rayDirection, Vector2 point)
		{
			float cross = (point.y - rayOrigin.y) * rayDirection.x - (point.x - rayOrigin.x) * rayDirection.y;
			if (Mathf.Abs(cross) < 1E-06f)
			{
				return 0;
			}
			return (cross > 0f) ? 1 : -1;
		}

		// [recovered]
		public static bool ApproximatelyEquals(this Vector2 a, Vector2 b)
		{
			return Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y);
		}

		// [recovered]
		public static Vector3 MirrorPoint(Vector3 point, Vector3 planePoint, Vector3 planeNormal)
		{
			planeNormal.Normalize();
			float distance = Vector3.Dot(point - planePoint, planeNormal);
			return point - 2f * distance * planeNormal;
		}
	}
}
