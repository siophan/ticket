using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class PixelExtensions
	{
		private static readonly Vector2Int[] Directions;

		public static List<Vector2Int> FindOutlinePixelsInOrder(HashSet<Vector2Int> pixels, float simplifyTolerance)
		{
			return null;
		}

		public static Dictionary<Vector2Int, Color32> FindPixels(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, Color32 targetPixelColor, int textureWidth)
		{
			return null;
		}

		public static void FindPixelsNonAlloc(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, Dictionary<Vector2Int, Color32> foundPixels, Color32 targetPixelColor, int textureWidth)
		{
		}

		public static void FindPixelsPositionsNonAlloc(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, HashSet<Vector2Int> foundPixels, Color32 targetPixelColor, int textureWidth)
		{
		}

		public static void FindPixelsPositionsNonAlloc(Color32[] texture, Vector2Int[] pixelsPositionsMask, HashSet<Vector2Int> foundPixels, Color32 targetPixelColor, int textureWidth)
		{
		}

		public static HashSet<Vector2Int> FindPixelsPositions(Color32[] texture, Vector3[] worldSpacePolygon, Color32 targetPixelColor, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static HashSet<Vector2Int> FindPixelsPositions(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2Int[] FindPixelsPositionsArray(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2Int[] FindPixelsPositionsArray(List<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2Int[] ConvertPolygonToTextureSpace(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2Int[] ConvertPolygonToTextureSpace(List<Vector3> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		private static Vector2Int[] ConvertPolygonToTextureSpaceInternal(IReadOnlyList<Vector3> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2Int[] ConvertPolygonToTextureSpace(Vector2[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2Int[] ConvertPolygonToTextureSpace(List<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		private static Vector2Int[] ConvertPolygonToTextureSpaceInternal(IReadOnlyList<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return null;
		}

		public static Vector2[] ConvertPolygonToUVSpace(List<Vector2> worldSpacePolygon, Renderer renderer)
		{
			return null;
		}

		public static Vector2[] ConvertPolygonToUVSpace(Vector2[] worldSpacePolygon, Renderer renderer)
		{
			return null;
		}

		private static Vector2[] ConvertPolygonToUVSpaceInternal(IReadOnlyList<Vector2> worldSpacePolygon, Renderer renderer)
		{
			return null;
		}
	}
}
