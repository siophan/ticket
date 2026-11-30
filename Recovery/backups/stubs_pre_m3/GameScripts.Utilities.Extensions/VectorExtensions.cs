using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class VectorExtensions
	{
		public static Vector3 SetX(this Vector3 thisVector, float newX)
		{
			return default;
		}

		public static Vector3 SetY(this Vector3 thisVector, float newY)
		{
			return default;
		}

		public static Vector3 SetZ(this Vector3 thisVector, float newZ)
		{
			return default;
		}

		public static Vector3 AddX(this Vector3 thisVector, float x)
		{
			return default;
		}

		public static Vector2 AddX(this Vector2 thisVector, float x)
		{
			return default;
		}

		public static Vector3 AddY(this Vector3 thisVector, float y)
		{
			return default;
		}

		public static Vector2 AddY(this Vector2 thisVector, float y)
		{
			return default;
		}

		public static Vector3 AddZ(this Vector3 thisVector, float z)
		{
			return default;
		}

		public static Vector2 ToVector2XY(this Vector3 vector)
		{
			return default;
		}

		public static Vector2 ToVector2XZ(this Vector3 vector)
		{
			return default;
		}

		public static Vector2 ToVector2YZ(this Vector3 vector)
		{
			return default;
		}

		public static Vector3 ToVector3XZ(this Vector2 vector)
		{
			return default;
		}

		public static Vector3 ToVector3(this Vector2 vector, float z = 0f)
		{
			return default;
		}

		public static Vector3 To0YZ(this Vector3 v)
		{
			return default;
		}

		public static Vector3 SnapDirectionOnXZ(this Vector3 v3, float snapAngle)
		{
			return default;
		}

		public static Vector3 Divide(this Vector3 vector, Vector3 by)
		{
			return default;
		}

		public static Vector3 Invert(this Vector3 vector)
		{
			return default;
		}

		public static float FindInWhichSideVectorIs(Vector3 baseVector, Vector3 targetVector)
		{
			return 0f;
		}

		public static Vector3 GetCentroid(this IReadOnlyList<Vector3> points)
		{
			return default;
		}

		public static Vector2 GetCentroid(this IReadOnlyList<Vector2> points)
		{
			return default;
		}

		public static bool ApproximatelyContains(this IReadOnlyList<Vector2> list, Vector2 point, float tolerance = 0.0001f)
		{
			return false;
		}

		public static bool ApproximatelyContains(this IReadOnlyList<Vector3> list, Vector3 point, float tolerance = 0.0001f)
		{
			return false;
		}

		public static bool ContainsApproximateDuplicate(this IReadOnlyList<Vector2> list, float tolerance = 0.0001f)
		{
			return false;
		}

		public static bool ContainsApproximateDuplicate(this IReadOnlyList<Vector3> list, float tolerance = 0.0001f)
		{
			return false;
		}

		public static void RemoveApproximateDuplicates(this List<Vector3> list, float tolerance = 0.0001f)
		{
		}

		public static void RemoveApproximateDuplicates(this List<Vector2> list, float tolerance = 0.0001f)
		{
		}

		public static bool TryAddPoint(this List<Vector2> list, Vector2 point)
		{
			return false;
		}

		public static int GetPointSide(Vector2 rayOrigin, Vector2 rayDirection, Vector2 point)
		{
			return 0;
		}

		public static bool ApproximatelyEquals(this Vector2 a, Vector2 b)
		{
			return false;
		}

		public static Vector3 MirrorPoint(Vector3 point, Vector3 planePoint, Vector3 planeNormal)
		{
			return default;
		}
	}
}
