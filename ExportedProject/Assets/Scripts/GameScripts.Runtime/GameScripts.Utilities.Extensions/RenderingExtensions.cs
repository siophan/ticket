using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions
{
	public static class RenderingExtensions
	{
		public static int hashMainTex = Shader.PropertyToID("_MainTex");

		// [recovered]
		public static void CustomGraphicsBlit(RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr)
		{
			RenderTexture.active = dest;
			fxMaterial.SetTexture(hashMainTex, source);
			GL.PushMatrix();
			GL.LoadOrtho();
			fxMaterial.SetPass(passNr);
			GL.Begin(GL.QUADS);
			GL.MultiTexCoord2(0, 0f, 0f);
			GL.Vertex3(0f, 0f, 0f);
			GL.MultiTexCoord2(0, 1f, 0f);
			GL.Vertex3(1f, 0f, 0f);
			GL.MultiTexCoord2(0, 1f, 1f);
			GL.Vertex3(1f, 1f, 0f);
			GL.MultiTexCoord2(0, 0f, 1f);
			GL.Vertex3(0f, 1f, 0f);
			GL.End();
			GL.PopMatrix();
		}

		// [recovered]
		public static void ChangeAlpha(this SpriteRenderer spriteRenderer, float targetAlpha)
		{
			Color color = spriteRenderer.color;
			spriteRenderer.color = new Color(color.r, color.g, color.b, targetAlpha);
		}

		// [recovered]
		public static void ChangeAlpha(this SpriteRenderer spriteRenderer, float targetAlpha, float t)
		{
			Color color = spriteRenderer.color;
			spriteRenderer.color = new Color(color.r, color.g, color.b, Mathf.Lerp(color.a, targetAlpha, t));
		}

		// [recovered]
		public static void ChangeAlpha(this Graphic image, float targetAlpha)
		{
			Color color = image.color;
			image.color = new Color(color.r, color.g, color.b, targetAlpha);
		}

		// [recovered]
		public static void ChangeAlpha(this Graphic image, float targetAlpha, float t)
		{
			Color color = image.color;
			image.color = new Color(color.r, color.g, color.b, Mathf.Lerp(color.a, targetAlpha, t));
		}

		// [recovered] zero tuples mean "leave as configured"
		public static void ParticleSystemSetupAndPlay(ref ParticleSystem particleSystem, Vector3 position, (short min, short max) emission = default((short min, short max)), (float min, float max) size = default((float min, float max)), (float min, float max) speed = default((float min, float max)))
		{
			particleSystem.transform.position = position;
			ParticleSystem.MainModule main = particleSystem.main;
			if (emission.min != 0 || emission.max != 0)
			{
				ParticleSystem.EmissionModule emissionModule = particleSystem.emission;
				emissionModule.SetBurst(0, new ParticleSystem.Burst(0f, emission.min, emission.max));
			}
			if (size.min != 0f || size.max != 0f)
			{
				main.startSize = new ParticleSystem.MinMaxCurve(size.min, size.max);
			}
			if (speed.min != 0f || speed.max != 0f)
			{
				main.startSpeed = new ParticleSystem.MinMaxCurve(speed.min, speed.max);
			}
			particleSystem.Play();
		}

		// [recovered] picks randomly between the two colours (fixed gradient + RandomColor mode)
		public static void ParticleSystemSetupAndPlayWithColor(ref ParticleSystem particleSystem, Vector3 position, (Color a, Color b) color = default((Color a, Color b)), (short min, short max) emission = default((short min, short max)), (float min, float max) size = default((float min, float max)), (float min, float max) speed = default((float min, float max)))
		{
			if (color.a != default(Color) || color.b != default(Color))
			{
				ParticleSystem.MainModule main = particleSystem.main;
				Gradient gradient = new Gradient();
				gradient.mode = GradientMode.Fixed;
				GradientColorKey[] colorKeys = new GradientColorKey[2]
				{
					new GradientColorKey(color.a, 0.5f),
					new GradientColorKey(color.b, 1f)
				};
				GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2]
				{
					new GradientAlphaKey(color.a.a, 0.5f),
					new GradientAlphaKey(color.b.a, 1f)
				};
				gradient.SetKeys(colorKeys, alphaKeys);
				ParticleSystem.MinMaxGradient startColor = new ParticleSystem.MinMaxGradient(gradient);
				startColor.mode = ParticleSystemGradientMode.RandomColor;
				main.startColor = startColor;
			}
			ParticleSystemSetupAndPlay(ref particleSystem, position, emission, size, speed);
		}
	}
}
