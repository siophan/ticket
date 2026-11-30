using System;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class DrawExtensions
	{
		public static bool IsColorsEqual(Color32 a, Color32 b)
		{
			return false;
		}

		public static bool IsColorsApproximatelyEqual(Color32 a, Color32 b, byte approx)
		{
			return false;
		}

		public static Vector2 WorldToUV(Vector3 worldPoint, Renderer renderer)
		{
			return default;
		}

		public static Vector2 World2ToUV(Vector2 worldPoint, Renderer renderer)
		{
			return default;
		}

		public static Vector3 UVToWorld(Vector2 uv, Renderer renderer)
		{
			return default;
		}

		public static Vector2 UVToWorld2D(Vector2 uv, Renderer renderer)
		{
			return default;
		}

		public static Vector3 PixelToWorld(Vector2Int pixel, Renderer renderer, int textureWidth, int textureHeight)
		{
			return default;
		}

		public static Vector2 PixelToWorld2D(Vector2Int pixel, Renderer renderer, int textureWidth, int textureHeight)
		{
			return default;
		}

		public static Vector2Int WorldToPixel(Vector3 worldPoint, Renderer renderer, int textureWidth, int textureHeight)
		{
			return default;
		}

		public static Vector2Int World2ToPixel(Vector2 worldPoint, Renderer renderer, int textureWidth, int textureHeight)
		{
			return default;
		}

		public static void ToTexture2D(this RenderTexture renderTexture, Action<Texture2D> onComplete)
		{
		}
	}
}
