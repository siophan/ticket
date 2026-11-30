using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class MathParabola
	{
		// [recovered] height vector gives both the apex height (magnitude) and the direction
		public static Vector3 Parabola(Vector3 start, Vector3 end, Vector3 height, float t)
		{
			float heightLength = height.magnitude;
			Vector3 heightDirection = height.normalized;
			Vector3 mid = Vector3.Lerp(start, end, t);
			return mid + heightDirection * (-4f * heightLength * t * t + 4f * heightLength * t);
		}

		// [recovered]
		public static Vector3 Parabola(Vector3 start, Vector3 end, float height, float t)
		{
			Vector3 mid = Vector3.Lerp(start, end, t);
			float f = -4f * height * t * t + 4f * height * t;
			return new Vector3(mid.x, f + Mathf.Lerp(start.y, end.y, t), mid.z);
		}

		// [recovered:inferred] Cpp2IL body empty; same formula as the Vector3 overload
		public static Vector2 Parabola(Vector2 start, Vector2 end, float height, float t)
		{
			Vector2 mid = Vector2.Lerp(start, end, t);
			float f = -4f * height * t * t + 4f * height * t;
			return new Vector2(mid.x, f + Mathf.Lerp(start.y, end.y, t));
		}

		// [recovered] distance = |end.x - start.x|
		public static float ParabolaLength(Vector2 start, Vector2 end, float height, float t)
		{
			return ParabolaLength(Mathf.Abs((end - start).x), height, t);
		}

		// [recovered] closed-form arc length of the parabola, scaled by t
		public static float ParabolaLength(float distance, float height, float t)
		{
			float root = Mathf.Sqrt(16f * height * height + distance * distance);
			float log = Mathf.Log((4f * height + root) / distance);
			return (log * (distance * distance / (8f * height)) + root * 0.5f) * t;
		}
	}
}
