using GameScripts.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.SceneManagement;

namespace GameScripts.Utilities.Extensions
{
	public static class AssetsExtensions
	{
		public static bool IsAssetReferenceExists(this AssetReferenceGameObject assetReference)
		{
			return false;
		}

		public static bool TryGetResourceLocator<T>(object key, out IResourceLocator result)
		{
			result = null;
			return false;
		}

		public static T GetComponentInTopChildren<T>(this Scene scene)
		{
			return default;
		}

		public static T GetComponentInScene<T>(this Scene scene) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInScene<T>(this Scene scene) where T : Component
		{
			return null;
		}

		public static GameObject GetGameObjectInTopChildren(this Scene scene, string name)
		{
			return null;
		}

		public static T Instantiate<T>(this T original, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : Object
		{
			return null;
		}

		public static T Instantiate<T>(this T original, UnityEngine.Transform parent, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : Object
		{
			return null;
		}

		public static T Instantiate<T>(this T original, UnityEngine.Transform parent, bool worldPositionStays, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : Object
		{
			return null;
		}
	}
}
