using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class MathExtensions
	{
		public static bool Approximately(this float a, float b, float precision = 0.001f)
		{
			return false;
		}

		public static float Normalize(float currentValue, float min, float max)
		{
			return 0f;
		}

		public static float Normalize(float currentValue, float min, float max, bool inverse = false, bool clamp = false)
		{
			return 0f;
		}

		public static float Denormalize(float currentValue, float max, float min)
		{
			return 0f;
		}

		public static float InverseLerp01(this float input, float from, float to)
		{
			return 0f;
		}

		public static float InverseLerp01(this ulong input, float from, float to)
		{
			return 0f;
		}

		public static float Remap(this float inputValue, float rangeInputMin, float rangeInputMax, float rangeOutputMin, float rangeOutputMax)
		{
			return 0f;
		}

		public static float Remap(this int inputValue, int rangeInputMin, int rangeInputMax, float rangeOutputMin, float rangeOutputMax)
		{
			return 0f;
		}

		public static float Clamp(this float input, float min, float max)
		{
			return 0f;
		}

		public static int Summation(int baseValue)
		{
			return 0;
		}

		public static Vector2 GetBezierPoint(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
		{
			return default;
		}

		public static Vector2 GetPerpendicular(Vector2 from, Vector2 to, float side = 1f)
		{
			return default;
		}

		public static float GetPseudoAngle(Vector2 position)
		{
			return 0f;
		}

		public static float RoundToOne(float data)
		{
			return 0f;
		}

		public static float RoundToDecimalPlaces(float value, int digits)
		{
			return 0f;
		}

		public static float Snap(float value, float cellSize, float originOffset)
		{
			return 0f;
		}

		public static Vector3 Snap(this Vector3 point, float cellSize, float originOffset = 0f)
		{
			return default;
		}

		public static float GetAngleCorrect(Vector3 direction, float correction)
		{
			return 0f;
		}

		public static float GetAngle(Vector3 direction, float correction)
		{
			return 0f;
		}

		public static float GetAngleYPlane(Vector3 direction, float correction)
		{
			return 0f;
		}

		public static float GetAngleXPlane(Vector3 direction, float correction)
		{
			return 0f;
		}

		public static Vector3 ClampToWorldBounds(this Vector3 worldPoint, Bounds worldBounds, UnityEngine.Transform transform)
		{
			return default;
		}

		public static float InverseWeightedAverageNormalized(params float[] normalizedValues)
		{
			return 0f;
		}

		public static float InverseWeightedAverage(params float[] values)
		{
			return 0f;
		}
	}
}
