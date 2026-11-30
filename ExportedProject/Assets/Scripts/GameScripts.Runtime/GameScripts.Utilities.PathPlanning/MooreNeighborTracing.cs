using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.PathPlanning
{
	public static class MooreNeighborTracing
	{
		// [recovered] from .cctor
		private static readonly Vector2Int[] directions = new Vector2Int[8]
		{
			new Vector2Int(-1, 0),
			new Vector2Int(-1, -1),
			new Vector2Int(0, -1),
			new Vector2Int(1, -1),
			new Vector2Int(1, 0),
			new Vector2Int(1, 1),
			new Vector2Int(0, 1),
			new Vector2Int(-1, 1)
		};

		// [recovered] contour walk over pixels matching targetColor (per-channel |diff| <= threshold),
		// marking visited; stops when no unvisited matching neighbour exists or the start is reached again
		public static List<Vector2Int> Trace(Color[] pixels, int width, int height, int startX, int startY, Color targetColor, bool[,] visited, float threshold)
		{
			List<Vector2Int> contour = new List<Vector2Int>();
			Vector2Int start = new Vector2Int(startX, startY);
			Vector2Int current = start;
			int direction = 0;
			bool isFirstStep = true;
			while (true)
			{
				contour.Add(current);
				visited[current.x, current.y] = true;
				bool found = false;
				Vector2Int next = default(Vector2Int);
				for (int i = 0; i < 8; i++)
				{
					int d = (direction + i) % 8;
					next = current + directions[d];
					if (next.x < 0 || next.x >= width || next.y < 0 || next.y >= height)
					{
						continue;
					}
					Color color = pixels[next.y * width + next.x];
					if (Mathf.Abs(color.r - targetColor.r) <= threshold && Mathf.Abs(color.g - targetColor.g) <= threshold && Mathf.Abs(color.b - targetColor.b) <= threshold && Mathf.Abs(color.a - targetColor.a) <= threshold && !visited[next.x, next.y])
					{
						direction = (d + 6) % 8;
						found = true;
						break;
					}
				}
				if (!found)
				{
					return contour;
				}
				if (!isFirstStep && next == start)
				{
					return contour;
				}
				current = next;
				isFirstStep = false;
			}
		}
	}
}
