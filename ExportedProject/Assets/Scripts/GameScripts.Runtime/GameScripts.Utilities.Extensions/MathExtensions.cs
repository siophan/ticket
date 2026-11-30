using System;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class MathExtensions
	{
		// [recovered]
		public static bool Approximately(this float a, float b, float precision = 0.001f)
		{
			return Mathf.Abs(a - b) <= precision;
		}

		// [recovered]
		public static float Normalize(float currentValue, float min, float max)
		{
			return (currentValue - min) / (max - min);
		}

		// [recovered]
		public static float Normalize(float currentValue, float min, float max, bool inverse = false, bool clamp = false)
		{
			if (clamp)
			{
				if (currentValue > max)
				{
					currentValue = max;
				}
				else if (min > currentValue)
				{
					currentValue = min;
				}
			}
			float normalized = (currentValue - min) / (max - min);
			if (!inverse)
			{
				return normalized;
			}
			return 1f - normalized;
		}

		// [recovered]
		public static float Denormalize(float currentValue, float max, float min)
		{
			return (max - min) * currentValue + min;
		}

		// [recovered]
		public static float InverseLerp01(this float input, float from, float to)
		{
			if (from == to)
			{
				return 0f;
			}
			return Mathf.Clamp01((input - from) / (to - from));
		}

		// [recovered]
		public static float InverseLerp01(this ulong input, float from, float to)
		{
			if (from == to)
			{
				return 0f;
			}
			float value = (float)(double)input;
			return Mathf.Clamp01((value - from) / (to - from));
		}

		// [recovered]
		public static float Remap(this float inputValue, float rangeInputMin, float rangeInputMax, float rangeOutputMin, float rangeOutputMax)
		{
			return (inputValue - rangeInputMin) / (rangeInputMax - rangeInputMin) * (rangeOutputMax - rangeOutputMin) + rangeOutputMin;
		}

		// [recovered]
		public static float Remap(this int inputValue, int rangeInputMin, int rangeInputMax, float rangeOutputMin, float rangeOutputMax)
		{
			return ((float)inputValue - (float)rangeInputMin) / ((float)rangeInputMax - (float)rangeInputMin) * (rangeOutputMax - rangeOutputMin) + rangeOutputMin;
		}

		// [recovered]
		public static float Clamp(this float input, float min, float max)
		{
			if (min > input)
			{
				return min;
			}
			return Mathf.Min(max, input);
		}

		// [recovered] 1 + 2 + ... + baseValue
		public static int Summation(int baseValue)
		{
			return (baseValue + 1) * baseValue / 2;
		}

		// [recovered] cubic bezier
		public static Vector2 GetBezierPoint(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
		{
			float u = 1f - t;
			float tt = t * t;
			float uu = u * u;
			return uu * u * p0 + 3f * uu * t * p1 + 3f * u * tt * p2 + tt * t * p3;
		}

		// [recovered]
		public static Vector2 GetPerpendicular(Vector2 from, Vector2 to, float side = 1f)
		{
			Vector2 direction = from - to;
			return new Vector2(direction.y * side, -direction.x * side);
		}

		// [recovered] monotonic angle substitute in [-1, 3)
		public static float GetPseudoAngle(Vector2 position)
		{
			float p = position.y / (Mathf.Abs(position.x) + Mathf.Abs(position.y));
			if (position.x < 0f)
			{
				return 2f - p;
			}
			return p;
		}

		// [recovered]
		public static float RoundToOne(float data)
		{
			if (data > 0f)
			{
				return 1f;
			}
			if (data < 0f)
			{
				return -1f;
			}
			return 0f;
		}

		// [recovered]
		public static float RoundToDecimalPlaces(float value, int digits)
		{
			float multiplier = Mathf.Pow(10f, digits);
			return Mathf.Round(multiplier * value) / multiplier;
		}

		// [recovered]
		public static float Snap(float value, float cellSize, float originOffset)
		{
			return Mathf.Round((value + originOffset) / cellSize) * cellSize - originOffset;
		}

		// [recovered]
		public static Vector3 Snap(this Vector3 point, float cellSize, float originOffset = 0f)
		{
			return new Vector3(Snap(point.x, cellSize, originOffset), Snap(point.y, cellSize, originOffset), Snap(point.z, cellSize, originOffset));
		}

		// [recovered]
		public static float GetAngleCorrect(Vector3 direction, float correction)
		{
			return ClampAngle0360(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f + correction);
			static float ClampAngle0360(float angleInDegrees)
			{
				float result = angleInDegrees - (int)Math.Ceiling(angleInDegrees / 360f) * 360f;
				if (result < 0f)
				{
					result += 360f;
				}
				return result;
			}
		}

		// [recovered]
		public static float GetAngle(Vector3 direction, float correction)
		{
			return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + correction;
		}

		// [recovered]
		public static float GetAngleYPlane(Vector3 direction, float correction)
		{
			return Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg + correction;
		}

		// [recovered]
		public static float GetAngleXPlane(Vector3 direction, float correction)
		{
			return Mathf.Atan2(direction.y, direction.z) * Mathf.Rad2Deg + correction;
		}

		// [recovered] faithful: the local bounds keep the world-space center (only the size is converted)
		public static Vector3 ClampToWorldBounds(this Vector3 worldPoint, Bounds worldBounds, UnityEngine.Transform transform)
		{
			Vector3 localPoint = transform.InverseTransformPoint(worldPoint);
			Vector3 localSize = transform.InverseTransformVector(worldBounds.size);
			Bounds localBounds = new Bounds(worldBounds.center, localSize);
			return localBounds.ClosestPoint(localPoint);
		}

		// [recovered]
		public static float InverseWeightedAverageNormalized(params float[] normalizedValues)
		{
			float weightedSum = 0f;
			float weightSum = 0f;
			for (int i = 0; i < normalizedValues.Length; i++)
			{
				float value = Mathf.Clamp01(normalizedValues[i]);
				float weight = 1f - value;
				weightSum += weight;
				weightedSum += weight * value;
			}
			if (weightSum > 0f)
			{
				return weightedSum / weightSum;
			}
			return 0f;
		}

		// [recovered] min starts at 0 and max at 1, as in the original
		public static float InverseWeightedAverage(params float[] values)
		{
			float min = 0f;
			float max = 1f;
			for (int i = 0; i < values.Length; i++)
			{
				if (min > values[i])
				{
					min = values[i];
				}
				if (values[i] > max)
				{
					max = values[i];
				}
			}
			if (Mathf.Approximately(min, max))
			{
				return min;
			}
			float range = max - min;
			float weightedSum = 0f;
			float weightSum = 0f;
			for (int j = 0; j < values.Length; j++)
			{
				float normalized = (values[j] - min) / range;
				float weight = 1f - normalized;
				weightSum += weight;
				weightedSum += normalized * weight;
			}
			if (weightSum > 0f)
			{
				return weightedSum / weightSum;
			}
			return 0f;
		}
	}
}
