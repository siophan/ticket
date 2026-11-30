using System;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class LevelsRange
	{
		[field: SerializeField]
		public Vector2Int Range { get; private set; }

		public int LastLevel => 0;

		public bool IsLastLevel(int level)
		{
			return false;
		}

		public bool Contains(int level)
		{
			return false;
		}

		public int LevelUp(int level)
		{
			return 0;
		}

		public float GetNormalizedLevel(int level)
		{
			return 0f;
		}
	}
}
