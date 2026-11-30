using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class PixelExtensions
	{
		// [recovered] from .cctor: 8 neighbours, clockwise starting from up.
		private static readonly Vector2Int[] Directions = new Vector2Int[8]
		{
			new Vector2Int(0, 1),
			new Vector2Int(1, 1),
			new Vector2Int(1, 0),
			new Vector2Int(1, -1),
			new Vector2Int(0, -1),
			new Vector2Int(-1, -1),
			new Vector2Int(-1, 0),
			new Vector2Int(-1, 1)
		};

		// [recovered] Moore-neighbour outline tracing; collinear-ish steps (angle <= simplifyTolerance) replace the last point.
		public static List<Vector2Int> FindOutlinePixelsInOrder(HashSet<Vector2Int> pixels, float simplifyTolerance)
		{
			if (pixels == null || pixels.Count == 0)
			{
				return new List<Vector2Int>();
			}
			List<Vector2Int> outline = new List<Vector2Int>();
			Vector2Int start = FindStartPixel(pixels);
			Vector2Int current = start;
			int direction = 2;
			outline.Add(start);
			do
			{
				int searchStart = (direction + 6) % 8;
				bool found = false;
				Vector2Int next = default;
				for (int i = 0; i < 8; i++)
				{
					direction = (searchStart + i) % 8;
					next = current + Directions[direction];
					if (pixels.Contains(next))
					{
						found = true;
						break;
					}
				}
				if (!found)
				{
					break;
				}
				current = next;
				if (outline.Count < 2)
				{
					outline.Add(next);
				}
				else
				{
					Vector2Int beforeLast = outline[outline.Count - 2];
					Vector2Int last = outline[outline.Count - 1];
					Vector2 newDirection = ((Vector2)next - (Vector2)last).normalized;
					Vector2 lastDirection = ((Vector2)last - (Vector2)beforeLast).normalized;
					if (Vector2.Angle(newDirection, lastDirection) > simplifyTolerance)
					{
						outline.Add(next);
					}
					else
					{
						outline[outline.Count - 1] = next;
					}
				}
			}
			while (current != start || outline.Count < 3);
			return outline;

			static Vector2Int FindStartPixel(HashSet<Vector2Int> pixelSet)
			{
				Vector2Int startPixel = new Vector2Int(int.MaxValue, int.MaxValue);
				foreach (Vector2Int pixel in pixelSet)
				{
					if (pixel.y < startPixel.y || (pixel.y == startPixel.y && pixel.x < startPixel.x))
					{
						startPixel = pixel;
					}
				}
				return startPixel;
			}
		}

		// [recovered]
		public static Dictionary<Vector2Int, Color32> FindPixels(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, Color32 targetPixelColor, int textureWidth)
		{
			Dictionary<Vector2Int, Color32> foundPixels = new Dictionary<Vector2Int, Color32>();
			foreach (Vector2Int position in pixelsPositionsMask)
			{
				Color32 color = texture[position.y * textureWidth + position.x];
				if (ColorExtensions.AreColorsMatch(color, targetPixelColor))
				{
					foundPixels.Add(position, color);
				}
			}
			return foundPixels;
		}

		// [recovered]
		public static void FindPixelsNonAlloc(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, Dictionary<Vector2Int, Color32> foundPixels, Color32 targetPixelColor, int textureWidth)
		{
			foundPixels.Clear();
			foreach (Vector2Int position in pixelsPositionsMask)
			{
				Color32 color = texture[position.y * textureWidth + position.x];
				if (ColorExtensions.AreColorsMatch(color, targetPixelColor))
				{
					foundPixels.Add(position, color);
				}
			}
		}

		// [recovered]
		public static void FindPixelsPositionsNonAlloc(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, HashSet<Vector2Int> foundPixels, Color32 targetPixelColor, int textureWidth)
		{
			foundPixels.Clear();
			foreach (Vector2Int position in pixelsPositionsMask)
			{
				Color32 color = texture[position.y * textureWidth + position.x];
				if (ColorExtensions.AreColorsMatch(color, targetPixelColor))
				{
					foundPixels.Add(position);
				}
			}
		}

		// [recovered]
		public static void FindPixelsPositionsNonAlloc(Color32[] texture, Vector2Int[] pixelsPositionsMask, HashSet<Vector2Int> foundPixels, Color32 targetPixelColor, int textureWidth)
		{
			foundPixels.Clear();
			for (int i = 0; i < pixelsPositionsMask.Length; i++)
			{
				Vector2Int position = pixelsPositionsMask[i];
				Color32 color = texture[position.y * textureWidth + position.x];
				if (ColorExtensions.AreColorsMatch(color, targetPixelColor))
				{
					foundPixels.Add(position);
				}
			}
		}

		// [recovered]
		public static HashSet<Vector2Int> FindPixelsPositions(Color32[] texture, Vector3[] worldSpacePolygon, Color32 targetPixelColor, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2Int[] texturePolygon = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, textureWidth, textureHeight);
			HashSet<Vector2Int> foundPixels = new HashSet<Vector2Int>();
			for (int y = 0; y < textureHeight; y++)
			{
				for (int x = 0; x < textureWidth; x++)
				{
					Vector2Int position = new Vector2Int(x, y);
					if (GeometryExtensions.IsPointInPolygon(position, texturePolygon) && ColorExtensions.AreColorsMatch(texture[y * textureWidth + x], targetPixelColor))
					{
						foundPixels.Add(position);
					}
				}
			}
			return foundPixels;
		}

		// [recovered]
		public static HashSet<Vector2Int> FindPixelsPositions(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2Int[] texturePolygon = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, textureWidth, textureHeight);
			HashSet<Vector2Int> foundPixels = new HashSet<Vector2Int>();
			for (int y = 0; y < textureHeight; y++)
			{
				for (int x = 0; x < textureWidth; x++)
				{
					Vector2Int position = new Vector2Int(x, y);
					if (GeometryExtensions.IsPointInPolygon(position, texturePolygon))
					{
						foundPixels.Add(position);
					}
				}
			}
			return foundPixels;
		}

		// [recovered]
		public static Vector2Int[] FindPixelsPositionsArray(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2Int[] texturePolygon = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, textureWidth, textureHeight);
			HashSet<Vector2Int> foundPixels = new HashSet<Vector2Int>();
			for (int y = 0; y < textureHeight; y++)
			{
				for (int x = 0; x < textureWidth; x++)
				{
					Vector2Int position = new Vector2Int(x, y);
					if (GeometryExtensions.IsPointInPolygon(position, texturePolygon))
					{
						foundPixels.Add(position);
					}
				}
			}
			return foundPixels.ToArray();
		}

		// [recovered]
		public static Vector2Int[] FindPixelsPositionsArray(List<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2Int[] texturePolygon = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, textureWidth, textureHeight);
			HashSet<Vector2Int> foundPixels = new HashSet<Vector2Int>();
			for (int y = 0; y < textureHeight; y++)
			{
				for (int x = 0; x < textureWidth; x++)
				{
					Vector2Int position = new Vector2Int(x, y);
					if (GeometryExtensions.IsPointInPolygon(position, texturePolygon))
					{
						foundPixels.Add(position);
					}
				}
			}
			return foundPixels.ToArray();
		}

		// [recovered]
		public static Vector2Int[] ConvertPolygonToTextureSpace(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
		}

		// [recovered]
		public static Vector2Int[] ConvertPolygonToTextureSpace(List<Vector3> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
		}

		// [recovered] Maps world XZ onto the renderer bounds' XZ extent.
		private static Vector2Int[] ConvertPolygonToTextureSpaceInternal(IReadOnlyList<Vector3> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2Int[] result = new Vector2Int[worldSpacePolygon.Count];
			for (int i = 0; i < result.Length; i++)
			{
				Vector3 worldPoint = worldSpacePolygon[i];
				Bounds bounds = renderer.bounds;
				float u = Mathf.InverseLerp(bounds.min.x, bounds.max.x, worldPoint.x);
				float v = Mathf.InverseLerp(bounds.min.z, bounds.max.z, worldPoint.z);
				int x = Mathf.FloorToInt((float)textureWidth * u);
				int y = Mathf.FloorToInt((float)textureHeight * v);
				result[i] = new Vector2Int(x, y);
			}
			return result;
		}

		// [recovered]
		public static Vector2Int[] ConvertPolygonToTextureSpace(Vector2[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
		}

		// [recovered]
		public static Vector2Int[] ConvertPolygonToTextureSpace(List<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
		}

		// [recovered]
		private static Vector2Int[] ConvertPolygonToTextureSpaceInternal(IReadOnlyList<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2Int[] result = new Vector2Int[worldSpacePolygon.Count];
			for (int i = 0; i < result.Length; i++)
			{
				Vector2 uv = DrawExtensions.World2ToUV(worldSpacePolygon[i], renderer);
				int x = Mathf.FloorToInt((float)textureWidth * uv.x);
				int y = Mathf.FloorToInt((float)textureHeight * uv.y);
				result[i] = new Vector2Int(x, y);
			}
			return result;
		}

		// [recovered]
		public static Vector2[] ConvertPolygonToUVSpace(List<Vector2> worldSpacePolygon, Renderer renderer)
		{
			return ConvertPolygonToUVSpaceInternal(worldSpacePolygon, renderer);
		}

		// [recovered]
		public static Vector2[] ConvertPolygonToUVSpace(Vector2[] worldSpacePolygon, Renderer renderer)
		{
			return ConvertPolygonToUVSpaceInternal(worldSpacePolygon, renderer);
		}

		// [recovered] Polygon (x, y) is mapped onto the renderer bounds' (x, z) extent.
		private static Vector2[] ConvertPolygonToUVSpaceInternal(IReadOnlyList<Vector2> worldSpacePolygon, Renderer renderer)
		{
			Vector2[] result = new Vector2[worldSpacePolygon.Count];
			for (int i = 0; i < result.Length; i++)
			{
				Vector2 worldPoint = worldSpacePolygon[i];
				Bounds bounds = renderer.bounds;
				float u = Mathf.InverseLerp(bounds.min.x, bounds.max.x, worldPoint.x);
				float v = Mathf.InverseLerp(bounds.min.z, bounds.max.z, worldPoint.y);
				result[i] = new Vector2(u, v);
			}
			return result;
		}
	}
}
