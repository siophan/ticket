using System;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class LevelsRange
	{
		[field: SerializeField]
		public Vector2Int Range { get; private set; } = new Vector2Int(1, 10);

		// [recovered]
		public int LastLevel => Range.y;

		// [recovered]
		public bool IsLastLevel(int level)
		{
			return level >= Range.y;
		}

		// [recovered] inclusive on both ends
		public bool Contains(int level)
		{
			if (level < Range.x)
			{
				return false;
			}
			return level <= Range.y;
		}

		// [recovered]
		public int LevelUp(int level)
		{
			int next = level + 1;
			if (next >= Range.y)
			{
				return Range.y;
			}
			return next;
		}

		// [recovered]
		public float GetNormalizedLevel(int level)
		{
			return ((float)level - (float)Range.x) / ((float)Range.y - (float)Range.x);
		}
	}
}
