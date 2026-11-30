using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class MonoBehaviourExtensions
	{
		// [recovered] circle on XZ around origin; y is a constant 0.5 in the original
		public static void InstantiateAroundPoint(GameObject gameObject, Vector3 origin, float radius, int quantity)
		{
			float step = 360f / quantity;
			for (float angle = step; angle <= 360f; angle += step)
			{
				float x = Mathf.Cos(angle * Mathf.Deg2Rad) * radius + origin.x;
				float z = Mathf.Sin(angle * Mathf.Deg2Rad) * radius + origin.z;
				Object.Instantiate(gameObject, new Vector3(x, 0.5f, z), Quaternion.identity);
			}
		}

		// [recovered] direct children only
		public static T[] GetComponentsInTopChildren<T>(this MonoBehaviour mono) where T : Component
		{
			List<T> list = new List<T>();
			foreach (UnityEngine.Transform child in mono.transform)
			{
				T component = child.GetComponent<T>();
				if (component != null)
				{
					list.Add(component);
				}
			}
			return list.ToArray();
		}
	}
}
