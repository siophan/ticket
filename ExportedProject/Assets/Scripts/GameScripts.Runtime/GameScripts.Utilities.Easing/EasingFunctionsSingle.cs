using UnityEngine;

namespace GameScripts.Utilities.Easing
{
	// [recovered] whole class: formulas taken from the Cpp2IL reference
	public static class EasingFunctionsSingle
	{
		public static float Linear(float t)
		{
			return t;
		}

		public static float EaseInSine(float t)
		{
			return -1f * Mathf.Cos(t * (Mathf.PI / 2f)) + 1f;
		}

		public static float EaseOutSine(float t)
		{
			return Mathf.Sin(t * (Mathf.PI / 2f));
		}

		public static float EaseInOutSine(float t)
		{
			return -0.5f * (Mathf.Cos(Mathf.PI * t) - 1f);
		}

		public static float EaseInQuad(float t)
		{
			return t * t;
		}

		public static float EaseOutQuad(float t)
		{
			return t * (2f - t);
		}

		public static float EaseInOutQuad(float t)
		{
			if (t < 0.5f)
			{
				return 2f * t * t;
			}
			return (4f - 2f * t) * t - 1f;
		}

		public static float EaseInCubic(float t)
		{
			return t * t * t;
		}

		public static float EaseOutCubic(float t)
		{
			float t1 = t - 1f;
			return t1 * t1 * t1 + 1f;
		}

		public static float EaseInOutCubic(float t)
		{
			if (t < 0.5f)
			{
				return 4f * t * t * t;
			}
			return (t - 1f) * (2f * t - 2f) * (2f * t - 2f) + 1f;
		}

		public static float EaseInQuart(float t)
		{
			return t * t * t * t;
		}

		public static float EaseOutQuart(float t)
		{
			float t1 = t - 1f;
			return 1f - t1 * t1 * t1 * t1;
		}

		public static float EaseInOutQuart(float t)
		{
			float t1 = t - 1f;
			if (t < 0.5f)
			{
				return 8f * t * t * t * t;
			}
			return 1f - 8f * t1 * t1 * t1 * t1;
		}

		public static float EaseInQuint(float t)
		{
			return t * t * t * t * t;
		}

		public static float EaseOutQuint(float t)
		{
			float t1 = t - 1f;
			return 1f + t1 * t1 * t1 * t1 * t1;
		}

		public static float EaseInOutQuint(float t)
		{
			float t1 = t - 1f;
			if (t < 0.5f)
			{
				return 16f * t * t * t * t * t;
			}
			return 1f + 16f * t1 * t1 * t1 * t1 * t1;
		}

		public static float EaseInExpo(float t)
		{
			if (t == 0f)
			{
				return 0f;
			}
			return Mathf.Pow(2f, 10f * (t - 1f));
		}

		public static float EaseOutExpo(float t)
		{
			if (t == 1f)
			{
				return 1f;
			}
			return -Mathf.Pow(2f, -10f * t) + 1f;
		}

		public static float EaseInOutExpo(float t)
		{
			if (t == 0f || t == 1f)
			{
				return t;
			}
			float scaledTime = t * 2f;
			float scaledTime1 = scaledTime - 1f;
			if (scaledTime < 1f)
			{
				return 0.5f * Mathf.Pow(2f, 10f * scaledTime1);
			}
			return 0.5f * (-Mathf.Pow(2f, -10f * scaledTime1) + 2f);
		}

		public static float EaseInCirc(float t)
		{
			return -1f * (Mathf.Sqrt(1f - t * t) - 1f);
		}

		public static float EaseOutCirc(float t)
		{
			float t1 = t - 1f;
			return Mathf.Sqrt(1f - t1 * t1);
		}

		public static float EaseInOutCirc(float t)
		{
			float scaledTime = t * 2f;
			float scaledTime1 = scaledTime - 2f;
			if (scaledTime < 1f)
			{
				return -0.5f * (Mathf.Sqrt(1f - scaledTime * scaledTime) - 1f);
			}
			return 0.5f * (Mathf.Sqrt(1f - scaledTime1 * scaledTime1) + 1f);
		}

		public static float EaseInBack(float t, float magnitude = 1.70158f)
		{
			return t * t * ((magnitude + 1f) * t - magnitude);
		}

		public static float EaseOutBack(float t, float magnitude = 1.70158f)
		{
			float scaledTime = t - 1f;
			return scaledTime * scaledTime * ((magnitude + 1f) * scaledTime + magnitude) + 1f;
		}

		public static float EaseInOutBack(float t, float magnitude = 1.70158f)
		{
			float scaledTime = t * 2f;
			float scaledTime2 = scaledTime - 2f;
			float s = magnitude * 1.525f;
			if (scaledTime < 1f)
			{
				return 0.5f * scaledTime * scaledTime * ((s + 1f) * scaledTime - s);
			}
			return 0.5f * (scaledTime2 * scaledTime2 * ((s + 1f) * scaledTime2 + s) + 2f);
		}

		public static float EaseInElastic(float t, float magnitude = 0.7f)
		{
			if (t == 0f || t == 1f)
			{
				return t;
			}
			float scaledTime1 = t - 1f;
			float p = 1f - magnitude;
			float s = p / (2f * Mathf.PI) * Mathf.Asin(1f);
			return -(Mathf.Pow(2f, 10f * scaledTime1) * Mathf.Sin((scaledTime1 - s) * (2f * Mathf.PI) / p));
		}

		public static float EaseOutElastic(float t, float magnitude = 0.7f)
		{
			float p = 1f - magnitude;
			float scaledTime = t * 2f;
			if (t == 0f || t == 1f)
			{
				return t;
			}
			float s = p / (2f * Mathf.PI) * Mathf.Asin(1f);
			return Mathf.Pow(2f, -10f * scaledTime) * Mathf.Sin((scaledTime - s) * (2f * Mathf.PI) / p) + 1f;
		}

		public static float EaseInOutElastic(float t, float magnitude = 0.65f)
		{
			float p = 1f - magnitude;
			if (t == 0f || t == 1f)
			{
				return t;
			}
			float scaledTime = t * 2f;
			float scaledTime1 = scaledTime - 1f;
			float s = p / (2f * Mathf.PI) * Mathf.Asin(1f);
			if (scaledTime < 1f)
			{
				return -0.5f * (Mathf.Pow(2f, 10f * scaledTime1) * Mathf.Sin((scaledTime1 - s) * (2f * Mathf.PI) / p));
			}
			return Mathf.Pow(2f, -10f * scaledTime1) * Mathf.Sin((scaledTime1 - s) * (2f * Mathf.PI) / p) * 0.5f + 1f;
		}

		public static float EaseOutBounce(float t)
		{
			if (t < 1f / 2.75f)
			{
				return 7.5625f * t * t;
			}
			if (t < 2f / 2.75f)
			{
				float scaledTime2 = t - 1.5f / 2.75f;
				return 7.5625f * scaledTime2 * scaledTime2 + 0.75f;
			}
			if (t < 2.5 / 2.75)
			{
				float scaledTime2 = t - 2.25f / 2.75f;
				return 7.5625f * scaledTime2 * scaledTime2 + 0.9375f;
			}
			float scaledTime3 = t - 2.625f / 2.75f;
			return 7.5625f * scaledTime3 * scaledTime3 + 0.984375f;
		}

		public static float EaseInBounce(float t)
		{
			return 1f - EaseOutBounce(1f - t);
		}

		public static float EaseInOutBounce(float t)
		{
			if (t < 0.5f)
			{
				return EaseInBounce(t * 2f) * 0.5f;
			}
			return EaseOutBounce(t * 2f - 1f) * 0.5f + 0.5f;
		}

		public static float SmoothStep(float t)
		{
			return t * t * (3f - 2f * t);
		}

		public static float SmootherStep(float t)
		{
			return t * t * t * (t * (t * 6f - 15f) + 10f);
		}
	}
}
