using System;
using System.Collections.Generic;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Tools
{
	public class ScratchSwipePlan
	{
		public class Move
		{
			private readonly Vector2[] points;

			private readonly Vector2 foilSize;

			public int Row { get; }

			// [recovered]
			public Vector2 Start => points[0];

			// [recovered]
			public Move(Vector2[] points, int row, Vector2 foilSize)
			{
				this.points = points;
				this.foilSize = foilSize;
				Row = row;
			}

			// [recovered] distance-parametrised point on the polyline; the first segment starts at `from`
			public Vector2 GetPointAlong(float share, Vector2 from)
			{
				float total = 0f;
				for (int i = 1; i < points.Length; i++)
				{
					Vector2 a = (i == 1) ? from : points[i - 1];
					total += GetLength(a, points[i]);
				}
				float distance = Mathf.Clamp01(share) * total;
				for (int i = 1; i < points.Length; i++)
				{
					Vector2 a = (i == 1) ? from : points[i - 1];
					Vector2 b = points[i];
					float length = GetLength(a, b);
					if (length < distance && i != points.Length - 1)
					{
						distance -= length;
						continue;
					}
					if (length > 0f)
					{
						return Vector2.Lerp(a, b, distance / length);
					}
					return b;
				}
				return points[points.Length - 1];
			}

			// [recovered]
			private float GetLength(Vector2 from, Vector2 to)
			{
				return Vector2.Scale(to - from, foilSize).magnitude;
			}
		}

		private const float OpenRowShare = 0.95f;

		private const float RowMiddleHalfHeightPerBand = 0.35f;

		private const float RowMiddleEdgeMargin = 0.15f;

		private readonly List<Move> moves = new List<Move>(); // [recovered]

		private Vector2 foilSize;

		private float bandWidth;

		private int rowCount;

		// [recovered]
		public int MoveCount => moves.Count;

		// [recovered]
		public Move GetMove(int index)
		{
			return moves[index];
		}

		// [recovered] from x86 (Cpp2IL body was garbage): boustrophedon rows across the foil in normalised
		// coordinates, x overshooting both edges by edgeOvershoot*bandWidth/2, optional turn point
		public void Build(Vector2 foilSize, float bandWidth, int passes, float edgeOvershoot, float turnShare)
		{
			this.bandWidth = bandWidth;
			this.foilSize = foilSize;
			moves.Clear();
			rowCount = Math.Max((int)Math.Ceiling(foilSize.y / bandWidth), 1);
			float overshoot = edgeOvershoot * 0.5f * bandWidth / foilSize.x;
			float left = -overshoot;
			float right = overshoot + 1f;
			float turn = foilSize.y / rowCount * turnShare / foilSize.x;
			Vector2 current = new Vector2(left, GetRowY(0));
			for (int row = 0; row < rowCount; row++)
			{
				float rowY = GetRowY(row);
				for (int pass = 0; pass < passes; pass++)
				{
					if (pass == 0 && row > 0 && current.x > 0.5f)
					{
						current = AddMove(row, current, new Vector2(left, rowY));
					}
					float targetX = (current.x < 0.5f) ? right : left;
					if (Mathf.Approximately(current.y, rowY))
					{
						current = AddMove(row, current, new Vector2(targetX, rowY));
					}
					else
					{
						current = AddMove(row, current, new Vector2(current.x + turn, rowY), new Vector2(targetX, rowY));
					}
				}
			}
		}

		// [recovered]
		public int FindFirstMoveOfCoveredRow(ScratchSurface surface)
		{
			for (int i = 0; i < moves.Count; i++)
			{
				if (!IsRowOpen(surface, moves[i].Row))
				{
					return i;
				}
			}
			return moves.Count;
		}

		// [recovered]
		private bool IsRowOpen(ScratchSurface surface, int row)
		{
			float halfHeight = bandWidth * RowMiddleHalfHeightPerBand / foilSize.y;
			float y = GetRowY(row);
			float uncoveredShare = surface.GetUncoveredShare(new Vector2(RowMiddleEdgeMargin, y - halfHeight), new Vector2(1f - RowMiddleEdgeMargin, y + halfHeight));
			return uncoveredShare >= OpenRowShare;
		}

		// [recovered]
		private float GetRowY(int row)
		{
			return 1f - ((float)row + 0.5f) / (float)rowCount;
		}

		// [recovered]
		private Vector2 AddMove(int row, params Vector2[] points)
		{
			moves.Add(new Move(points, row, foilSize));
			return points[points.Length - 1];
		}
	}
}
