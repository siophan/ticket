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

			public Vector2 Start => default;

			public Move(Vector2[] points, int row, Vector2 foilSize)
			{
			}

			public Vector2 GetPointAlong(float share, Vector2 from)
			{
				return default;
			}

			private float GetLength(Vector2 from, Vector2 to)
			{
				return 0f;
			}
		}

		private const float OpenRowShare = 0.95f;

		private const float RowMiddleHalfHeightPerBand = 0.35f;

		private const float RowMiddleEdgeMargin = 0.15f;

		private readonly List<Move> moves;

		private Vector2 foilSize;

		private float bandWidth;

		private int rowCount;

		public int MoveCount => 0;

		public Move GetMove(int index)
		{
			return null;
		}

		public void Build(Vector2 foilSize, float bandWidth, int passes, float edgeOvershoot, float turnShare)
		{
		}

		public int FindFirstMoveOfCoveredRow(ScratchSurface surface)
		{
			return 0;
		}

		private bool IsRowOpen(ScratchSurface surface, int row)
		{
			return false;
		}

		private float GetRowY(int row)
		{
			return 0f;
		}

		private Vector2 AddMove(int row, params Vector2[] points)
		{
			return default;
		}
	}
}
