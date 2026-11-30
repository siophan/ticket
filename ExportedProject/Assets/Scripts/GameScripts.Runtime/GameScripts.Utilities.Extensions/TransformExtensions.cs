using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class TransformExtensions
	{
		// [recovered] first direct child that has a T (Unity-null aware check so editor fake-nulls are skipped)
		public static T GetComponentInTopChildren<T>(this UnityEngine.Transform transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				T component = transform.GetChild(i).GetComponent<T>();
				if (component is UnityEngine.Object unityObject ? unityObject != null : component != null)
				{
					return component;
				}
			}
			return default(T);
		}

		// [recovered] faithful to the original: the loop runs until the transform itself is null, so this
		// always returns null (no callers in the game)
		public static UnityEngine.Transform GetRootTransform(UnityEngine.Transform transform)
		{
			while (transform != null)
			{
				transform = transform.parent;
			}
			return transform;
		}

		// [recovered]
		public static List<UnityEngine.Transform> FindChildren(this UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
		{
			List<UnityEngine.Transform> list = new List<UnityEngine.Transform>();
			for (int i = 0; i < parent.childCount; i++)
			{
				UnityEngine.Transform child = parent.GetChild(i);
				if (match(child))
				{
					list.Add(child);
				}
			}
			return list;
		}

		// [recovered]
		public static UnityEngine.Transform FindChild(this UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				UnityEngine.Transform child = parent.GetChild(i);
				if (match(child))
				{
					return child;
				}
			}
			return null;
		}

		// [recovered] reverseOrder only applies to the first level (the recursive call passes false, as in the original)
		public static void ForEachChildRecursively(this UnityEngine.Transform transform, Action<UnityEngine.Transform> action, bool reverseOrder = false)
		{
			foreach (UnityEngine.Transform child in transform)
			{
				if (!reverseOrder)
				{
					action(child);
				}
				child.ForEachChildRecursively(action);
				if (reverseOrder)
				{
					action(child);
				}
			}
		}

		// [recovered] checks parent itself first, then depth-first over children
		public static UnityEngine.Transform FindChildRecursive(this UnityEngine.Transform parent, Predicate<UnityEngine.Transform> match)
		{
			if (match(parent))
			{
				return parent;
			}
			for (int i = 0; i < parent.childCount; i++)
			{
				UnityEngine.Transform child = parent.GetChild(i);
				if (match(child))
				{
					return child;
				}
				UnityEngine.Transform found = child.FindChildRecursive(match);
				if (found != null)
				{
					return found;
				}
			}
			return null;
		}

		// [recovered]
		public static Vector3[] GetPositionsArray(this IList<UnityEngine.Transform> transforms)
		{
			Vector3[] array = new Vector3[transforms.Count];
			for (int i = 0; i < transforms.Count; i++)
			{
				array[i] = transforms[i].position;
			}
			return array;
		}
	}
}
