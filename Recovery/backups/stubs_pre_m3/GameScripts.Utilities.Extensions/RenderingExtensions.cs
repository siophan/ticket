using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions
{
	public static class RenderingExtensions
	{
		public static int hashMainTex;

		public static void CustomGraphicsBlit(RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr)
		{
		}

		public static void ChangeAlpha(this SpriteRenderer spriteRenderer, float targetAlpha)
		{
		}

		public static void ChangeAlpha(this SpriteRenderer spriteRenderer, float targetAlpha, float t)
		{
		}

		public static void ChangeAlpha(this Graphic image, float targetAlpha)
		{
		}

		public static void ChangeAlpha(this Graphic image, float targetAlpha, float t)
		{
		}

		public static void ParticleSystemSetupAndPlay(ref ParticleSystem particleSystem, Vector3 position, (short min, short max) emission = default((short min, short max)), (float min, float max) size = default((float min, float max)), (float min, float max) speed = default((float min, float max)))
		{
		}

		public static void ParticleSystemSetupAndPlayWithColor(ref ParticleSystem particleSystem, Vector3 position, (Color a, Color b) color = default((Color a, Color b)), (short min, short max) emission = default((short min, short max)), (float min, float max) size = default((float min, float max)), (float min, float max) speed = default((float min, float max)))
		{
		}
	}
}
