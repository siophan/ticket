using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class GradientTools
	{
		// [recovered] initialized in static ctor
		private static Dictionary<Component, Coroutine> coroutines = new Dictionary<Component, Coroutine>();

		// [recovered] note: the time == 0 branch never assigns trail.colorGradient back (unlike the
		// LineRenderer overload), so an instant change has no visible effect. Faithful to the original.
		public static void SetAlphaForAllKeys(this TrailRenderer trail, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
			Gradient gradient = trail.colorGradient;
			if (time == 0f)
			{
				GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
				for (int i = 0; i < alphaKeys.Length; i++)
				{
					alphaKeys[i].alpha = alpha;
				}
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(trail))
				{
					coroutineRunner.StopCoroutine(coroutines[trail]);
				}
				coroutines[trail] = coroutineRunner.StartCoroutine(DoAlphaAllKeysCor(trail, alpha, time));
			}
		}

		// [recovered]
		private static IEnumerator DoAlphaAllKeysCor(TrailRenderer trail, float alpha, float time)
		{
			Gradient gradient = trail.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			List<GradientAlphaKey> fromAlphaKeys = new List<GradientAlphaKey>(alphaKeys);
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				for (int i = 0; i < alphaKeys.Length; i++)
				{
					alphaKeys[i].alpha = Mathf.Lerp(fromAlphaKeys[i].alpha, alpha, t);
				}
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				trail.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(trail);
		}

		// [recovered] only acts on 3-key alpha gradients (0 / alpha / 0)
		public static void SetAlpha(this TrailRenderer trail, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
			Gradient gradient = trail.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			if (alphaKeys.Length != 3)
			{
				return;
			}
			if (time == 0f)
			{
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = alpha;
				alphaKeys[2].alpha = 0f;
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				trail.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(trail))
				{
					coroutineRunner.StopCoroutine(coroutines[trail]);
				}
				coroutines[trail] = coroutineRunner.StartCoroutine(DoAlphaFor3PointGradientCor(trail, alpha, time));
			}
		}

		// [recovered]
		public static void SetAlpha(this TrailRenderer trail, float alpha)
		{
			Gradient gradient = trail.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			if (alphaKeys.Length == 3)
			{
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = alpha;
				alphaKeys[2].alpha = 0f;
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				trail.colorGradient = gradient;
			}
		}

		// [recovered]
		private static IEnumerator DoAlphaFor3PointGradientCor(TrailRenderer trail, float alpha, float time)
		{
			Gradient gradient = trail.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			float fromAlpha = alphaKeys[1].alpha;
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = Mathf.Lerp(fromAlpha, alpha, t);
				alphaKeys[2].alpha = 0f;
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				trail.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(trail);
		}

		// [recovered]
		public static void SetColor(this TrailRenderer trail, MonoBehaviour coroutineRunner, Color color, float time = 0f)
		{
			Gradient gradient = trail.colorGradient;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			if (time == 0f)
			{
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = color;
				}
				gradient.SetKeys(colorKeys, gradient.alphaKeys);
				trail.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(trail))
				{
					coroutineRunner.StopCoroutine(coroutines[trail]);
				}
				coroutines[trail] = coroutineRunner.StartCoroutine(DoColorCor(trail, color, time));
			}
		}

		// [recovered]
		private static IEnumerator DoColorCor(TrailRenderer trail, Color color, float time)
		{
			Gradient gradient = trail.colorGradient;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			List<GradientColorKey> fromColorKeys = new List<GradientColorKey>(gradient.colorKeys);
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = Color.Lerp(fromColorKeys[i].color, color, t);
				}
				gradient.SetKeys(colorKeys, gradient.alphaKeys);
				trail.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(trail);
		}

		// [recovered] only acts on 3-key alpha gradients
		public static void SetColorAndAlpha(this TrailRenderer trail, MonoBehaviour coroutineRunner, Color color, float alpha, float time = 0f)
		{
			Gradient gradient = trail.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			if (alphaKeys.Length != 3)
			{
				return;
			}
			if (time == 0f)
			{
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = alpha;
				alphaKeys[2].alpha = 0f;
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = color;
				}
				gradient.SetKeys(colorKeys, alphaKeys);
				trail.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(trail))
				{
					coroutineRunner.StopCoroutine(coroutines[trail]);
				}
				coroutines[trail] = coroutineRunner.StartCoroutine(DoColorAndAlphaCor(trail, color, alpha, time));
			}
		}

		// [recovered]
		private static IEnumerator DoColorAndAlphaCor(TrailRenderer trail, Color color, float alpha, float time)
		{
			Gradient gradient = trail.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			float fromAlpha = alphaKeys[1].alpha;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			List<GradientColorKey> fromColorKeys = new List<GradientColorKey>(colorKeys);
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = Mathf.Lerp(fromAlpha, alpha, t);
				alphaKeys[2].alpha = 0f;
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = Color.Lerp(fromColorKeys[i].color, color, t);
				}
				gradient.SetKeys(colorKeys, alphaKeys);
				trail.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(trail);
		}

		// [recovered]
		public static void StopAllColorAlphaCoroutines(this TrailRenderer trail, MonoBehaviour coroutineRunner)
		{
			if (coroutines.ContainsKey(trail))
			{
				coroutineRunner.StopCoroutine(coroutines[trail]);
				coroutines.Remove(trail);
			}
		}

		// [recovered]
		public static void SetAlphaForAllKeys(this LineRenderer line, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
			Gradient gradient = line.colorGradient;
			if (time == 0f)
			{
				GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
				for (int i = 0; i < alphaKeys.Length; i++)
				{
					alphaKeys[i].alpha = alpha;
				}
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				line.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(line))
				{
					coroutineRunner.StopCoroutine(coroutines[line]);
				}
				coroutines[line] = coroutineRunner.StartCoroutine(DoAlphaAllKeysCor(line, alpha, time));
			}
		}

		// [recovered]
		private static IEnumerator DoAlphaAllKeysCor(LineRenderer line, float alpha, float time)
		{
			Gradient gradient = line.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			List<GradientAlphaKey> fromAlphaKeys = new List<GradientAlphaKey>(alphaKeys);
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				for (int i = 0; i < alphaKeys.Length; i++)
				{
					alphaKeys[i].alpha = Mathf.Lerp(fromAlphaKeys[i].alpha, alpha, t);
				}
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				line.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(line);
		}

		// [recovered] only acts on 3-key alpha gradients (0 / alpha / 0)
		public static void SetAlpha(this LineRenderer line, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
			Gradient gradient = line.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			if (alphaKeys.Length != 3)
			{
				return;
			}
			if (time == 0f)
			{
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = alpha;
				alphaKeys[2].alpha = 0f;
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				line.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(line))
				{
					coroutineRunner.StopCoroutine(coroutines[line]);
				}
				coroutines[line] = coroutineRunner.StartCoroutine(DoAlphaFor3PointGradientCor(line, alpha, time));
			}
		}

		// [recovered]
		private static IEnumerator DoAlphaFor3PointGradientCor(LineRenderer line, float alpha, float time)
		{
			Gradient gradient = line.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			float fromAlpha = alphaKeys[1].alpha;
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = Mathf.Lerp(fromAlpha, alpha, t);
				alphaKeys[2].alpha = 0f;
				gradient.SetKeys(gradient.colorKeys, alphaKeys);
				line.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(line);
		}

		// [recovered]
		public static void SetColor(this LineRenderer line, MonoBehaviour coroutineRunner, Color color, float time = 0f)
		{
			Gradient gradient = line.colorGradient;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			if (time == 0f)
			{
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = color;
				}
				gradient.SetKeys(colorKeys, gradient.alphaKeys);
				line.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(line))
				{
					coroutineRunner.StopCoroutine(coroutines[line]);
				}
				coroutines[line] = coroutineRunner.StartCoroutine(DoColorCor(line, color, time));
			}
		}

		// [recovered]
		private static IEnumerator DoColorCor(LineRenderer line, Color color, float time)
		{
			Gradient gradient = line.colorGradient;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			List<GradientColorKey> fromColorKeys = new List<GradientColorKey>(gradient.colorKeys);
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = Color.Lerp(fromColorKeys[i].color, color, t);
				}
				gradient.SetKeys(colorKeys, gradient.alphaKeys);
				line.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(line);
		}

		// [recovered] only acts on 3-key alpha gradients
		public static void SetColorAndAlpha(this LineRenderer line, MonoBehaviour coroutineRunner, Color color, float alpha, float time = 0f)
		{
			Gradient gradient = line.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			if (alphaKeys.Length != 3)
			{
				return;
			}
			if (time == 0f)
			{
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = alpha;
				alphaKeys[2].alpha = 0f;
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = color;
				}
				gradient.SetKeys(colorKeys, alphaKeys);
				line.colorGradient = gradient;
			}
			else if (time > 0f)
			{
				if (coroutines.ContainsKey(line))
				{
					coroutineRunner.StopCoroutine(coroutines[line]);
				}
				coroutines[line] = coroutineRunner.StartCoroutine(DoColorAndAlphaCor(line, color, alpha, time));
			}
		}

		// [recovered]
		private static IEnumerator DoColorAndAlphaCor(LineRenderer line, Color color, float alpha, float time)
		{
			Gradient gradient = line.colorGradient;
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			float fromAlpha = alphaKeys[1].alpha;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			List<GradientColorKey> fromColorKeys = new List<GradientColorKey>(colorKeys);
			float currentTime = 0f;
			while (currentTime <= time)
			{
				currentTime += Time.deltaTime;
				float t = Mathf.Clamp01(currentTime / time);
				alphaKeys[0].alpha = 0f;
				alphaKeys[1].alpha = Mathf.Lerp(fromAlpha, alpha, t);
				alphaKeys[2].alpha = 0f;
				for (int i = 0; i < colorKeys.Length; i++)
				{
					colorKeys[i].color = Color.Lerp(fromColorKeys[i].color, color, t);
				}
				gradient.SetKeys(colorKeys, alphaKeys);
				line.colorGradient = gradient;
				yield return null;
			}
			coroutines.Remove(line);
		}

		// [recovered]
		public static void StopAllColorAlphaCoroutines(this LineRenderer trail, MonoBehaviour coroutineRunner)
		{
			if (coroutines.ContainsKey(trail))
			{
				coroutineRunner.StopCoroutine(coroutines[trail]);
				coroutines.Remove(trail);
			}
		}

		// [recovered] solid color; alpha 0 at both ends, 1 at extremeAlphaPos01
		public static void Make3PointSolidColorStartEndFade(this Gradient g, Color color, float extremeAlphaPos01)
		{
			GradientColorKey[] colorKeys = new GradientColorKey[2];
			colorKeys[0] = new GradientColorKey(color, 0f);
			colorKeys[1] = new GradientColorKey(color, 1f);
			GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3];
			alphaKeys[0] = new GradientAlphaKey(0f, 0f);
			alphaKeys[1] = new GradientAlphaKey(1f, extremeAlphaPos01);
			alphaKeys[2] = new GradientAlphaKey(0f, 1f);
			g.SetKeys(colorKeys, alphaKeys);
		}

		// [recovered]
		public static Gradient Lerp(Gradient a, Gradient b, float t)
		{
			return Lerp(a, b, t, false, false);
		}

		// [recovered]
		public static Gradient LerpNoAlpha(Gradient a, Gradient b, float t)
		{
			return Lerp(a, b, t, true, false);
		}

		// [recovered]
		public static Gradient LerpNoColor(Gradient a, Gradient b, float t)
		{
			return Lerp(a, b, t, false, true);
		}

		// [recovered]
		private static Gradient Lerp(Gradient a, Gradient b, float t, bool noAlpha, bool noColor)
		{
			List<float> keysTimes = new List<float>();
			if (!noColor)
			{
				for (int i = 0; i < a.colorKeys.Length; i++)
				{
					float k = a.colorKeys[i].time;
					if (!keysTimes.Contains(k))
					{
						keysTimes.Add(k);
					}
				}
				for (int i = 0; i < b.colorKeys.Length; i++)
				{
					float k = b.colorKeys[i].time;
					if (!keysTimes.Contains(k))
					{
						keysTimes.Add(k);
					}
				}
			}
			if (!noAlpha)
			{
				for (int i = 0; i < a.alphaKeys.Length; i++)
				{
					float k = a.alphaKeys[i].time;
					if (!keysTimes.Contains(k))
					{
						keysTimes.Add(k);
					}
				}
				for (int i = 0; i < b.alphaKeys.Length; i++)
				{
					float k = b.alphaKeys[i].time;
					if (!keysTimes.Contains(k))
					{
						keysTimes.Add(k);
					}
				}
			}
			GradientColorKey[] clrs = new GradientColorKey[keysTimes.Count];
			GradientAlphaKey[] alphas = new GradientAlphaKey[keysTimes.Count];
			for (int i = 0; i < keysTimes.Count; i++)
			{
				float key = keysTimes[i];
				Color clr = Color.Lerp(a.Evaluate(key), b.Evaluate(key), t);
				clrs[i] = new GradientColorKey(clr, key);
				alphas[i] = new GradientAlphaKey(clr.a, key);
			}
			Gradient g = new Gradient();
			g.SetKeys(clrs, alphas);
			return g;
		}
	}
}
