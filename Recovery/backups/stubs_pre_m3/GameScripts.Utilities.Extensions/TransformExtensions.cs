using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class TransformExtensions
	{
		public static T GetComponentInTopChildren<T>(this UnityEngine.Transform transform)
		{
			return default;
		}

		public static UnityEngine.Transform GetRootTransform(UnityEngine.Transform transform)
		{
			return null;
		}

		public static List<UnityEngine.Transform> FindChildren(this UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
		{
			return null;
		}

		public static UnityEngine.Transform FindChild(this UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
		{
			return null;
		}

		public static void ForEachChildRecursively(this UnityEngine.Transform transform, Action<UnityEngine.Transform> action, bool reverseOrder = false)
		{
		}

		public static UnityEngine.Transform FindChildRecursive(this UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
		{
			return null;
		}

		public static Vector3[] GetPositionsArray(this IList<UnityEngine.Transform> transforms)
		{
			return null;
		}
	}
}
