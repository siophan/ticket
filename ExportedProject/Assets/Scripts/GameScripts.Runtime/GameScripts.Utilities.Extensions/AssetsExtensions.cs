using System.Collections.Generic;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.SceneManagement;

namespace GameScripts.Utilities.Extensions
{
	public static class AssetsExtensions
	{
		// [recovered]
		public static bool IsAssetReferenceExists(this AssetReferenceGameObject assetReference)
		{
			return TryGetResourceLocator<GameObject>(assetReference.RuntimeKey, out IResourceLocator _);
		}

		// [recovered]
		public static bool TryGetResourceLocator<T>(object key, out IResourceLocator result)
		{
			if (key != null)
			{
				foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
				{
					if (resourceLocator.Locate(key, typeof(T), out IList<IResourceLocation> _))
					{
						result = resourceLocator;
						return true;
					}
				}
			}
			result = null;
			return false;
		}

		// [recovered]
		public static T GetComponentInTopChildren<T>(this Scene scene)
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				if (rootGameObjects[i].TryGetComponent(out T component))
				{
					return component;
				}
			}
			return default(T);
		}

		// [recovered]
		public static T GetComponentInScene<T>(this Scene scene) where T : Component
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				T componentInChildren = rootGameObjects[i].GetComponentInChildren<T>();
				if ((bool)componentInChildren)
				{
					return componentInChildren;
				}
			}
			return null;
		}

		// [recovered]
		public static T[] GetComponentsInScene<T>(this Scene scene) where T : Component
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			List<T> list = new List<T>();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				list.AddRange(rootGameObjects[i].GetComponentsInChildren<T>());
			}
			return list.ToArray();
		}

		// [recovered]
		public static GameObject GetGameObjectInTopChildren(this Scene scene, string name)
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				if (rootGameObjects[i].name == name)
				{
					return rootGameObjects[i];
				}
			}
			return null;
		}

		// [recovered] forwards to AssetsProvider (inlined to its 4-arg overload in the original)
		public static T Instantiate<T>(this T original, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : Object
		{
			return AssetsProvider.Instantiate(original, injectionMethod);
		}

		// [recovered]
		public static T Instantiate<T>(this T original, UnityEngine.Transform parent, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : Object
		{
			return AssetsProvider.Instantiate(original, parent, injectionMethod);
		}

		// [recovered]
		public static T Instantiate<T>(this T original, UnityEngine.Transform parent, bool worldPositionStays, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : Object
		{
			return AssetsProvider.Instantiate(original, parent, worldPositionStays, injectionMethod);
		}
	}
}
