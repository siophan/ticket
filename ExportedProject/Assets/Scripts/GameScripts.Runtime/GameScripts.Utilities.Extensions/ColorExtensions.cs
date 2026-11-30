using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class ColorExtensions
	{
		// [recovered] values read from the original binary's constant data
		public static readonly Color Gold = new Color(1f, 0.843137f, 0f, 1f);

		public static readonly Color Orange = new Color(1f, 0.647059f, 0f, 1f);

		public static readonly Color Crimson = new Color(0.862745f, 0.078431f, 0.235294f, 1f);

		// [recovered]
		public static Color SetA(this Color color, float alpha)
		{
			return new Color(color.r, color.g, color.b, alpha);
		}

		// [recovered]
		public static bool AreColorsMatch(Color a, Color b, float tolerance)
		{
			return Mathf.Abs(a.r - b.r) <= tolerance && Mathf.Abs(a.g - b.g) <= tolerance && Mathf.Abs(a.b - b.b) <= tolerance && Mathf.Abs(a.a - b.a) <= tolerance;
		}

		// [recovered]
		public static bool AreColorsMatch(Color32 a, Color32 b)
		{
			return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
		}

		// [recovered]
		public static Color MultiplyBrightnessValue(Color color, float vMultiplier = 0.5f)
		{
			Color.RGBToHSV(color, out float h, out float s, out float v);
			return Color.HSVToRGB(h, s, v * vMultiplier);
		}

		// [recovered]
		public static string ToHex(this Color color)
		{
			Color32 color32 = color;
			return string.Format("#{0:X2}{1:X2}{2:X2}", color32.r, color32.g, color32.b);
		}

		// [recovered] keeps hue/saturation, forces value (brightness) to 1
		public static Color SaturateToMaxValue(Color color)
		{
			Color.RGBToHSV(color, out float h, out float s, out float _);
			return Color.HSVToRGB(h, s, 1f);
		}
	}
}
