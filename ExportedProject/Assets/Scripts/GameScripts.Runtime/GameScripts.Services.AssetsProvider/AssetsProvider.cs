using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.AssetsProvider
{
	public class AssetsProvider : IAssetsProvider, IService, IInjectable
	{
		private readonly Dictionary<string, AsyncOperationHandle> loadedAssets = new Dictionary<string, AsyncOperationHandle>();

		private readonly Dictionary<string, AsyncOperationHandle> currentlyLoadingAssets = new Dictionary<string, AsyncOperationHandle>();

		private readonly Dictionary<string, AsyncOperationHandle<SceneInstance>> loadedScenes = new Dictionary<string, AsyncOperationHandle<SceneInstance>>();

		// [recovered]
		public AssetsProvider()
		{
			Addressables.InitializeAsync();
			TaskScheduler.UnobservedTaskException -= TaskSchedulerOnUnobservedTaskException;
			TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;

			static void TaskSchedulerOnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
			{
				Debug.LogException(e.Exception);
			}
		}

		// [recovered]
		public async UniTask<T> Load<T>(AssetReference assetReference) where T : class
		{
			if (loadedAssets.TryGetValue(assetReference.AssetGUID, out AsyncOperationHandle loadedHandle))
			{
				return loadedHandle.Result as T;
			}
			if (currentlyLoadingAssets.TryGetValue(assetReference.AssetGUID, out AsyncOperationHandle loadingHandle))
			{
				return await loadingHandle.Convert<T>().ToUniTask(null, PlayerLoopTiming.Update, Application.exitCancellationToken, cancelImmediately: true);
			}
			AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(assetReference);
			currentlyLoadingAssets.Add(assetReference.AssetGUID, handle);
			handle.Completed += delegate(AsyncOperationHandle<T> completedHandle)
			{
				loadedAssets.Add(assetReference.AssetGUID, completedHandle);
				currentlyLoadingAssets.Remove(assetReference.AssetGUID);
			};
			return await handle.ToUniTask(null, PlayerLoopTiming.Update, Application.exitCancellationToken, cancelImmediately: true);
		}

		// [recovered]
		public void Load<T>(AssetReference assetReference, Action<T> onComplete) where T : class
		{
			if (loadedAssets.TryGetValue(assetReference.AssetGUID, out AsyncOperationHandle loadedHandle))
			{
				onComplete?.Invoke(loadedHandle.Result as T);
				return;
			}
			if (currentlyLoadingAssets.TryGetValue(assetReference.AssetGUID, out AsyncOperationHandle loadingHandle))
			{
				loadingHandle.Completed += delegate(AsyncOperationHandle completedHandle)
				{
					onComplete?.Invoke(completedHandle.Result as T);
				};
				return;
			}
			AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(assetReference);
			currentlyLoadingAssets.Add(assetReference.AssetGUID, handle);
			handle.Completed += delegate(AsyncOperationHandle<T> completedHandle)
			{
				loadedAssets.Add(assetReference.AssetGUID, completedHandle);
				currentlyLoadingAssets.Remove(assetReference.AssetGUID);
				onComplete?.Invoke(handle.Result);
			};
		}

		// [recovered]
		public void Load<T>(string label, Action<List<T>> onComplete) where T : class
		{
			List<T> assets = new List<T>();
			Addressables.LoadAssetsAsync<T>(label, delegate(T asset)
			{
				assets.Add(asset);
			}).Completed += delegate(AsyncOperationHandle<IList<T>> handle)
			{
				if (handle.Status == AsyncOperationStatus.Succeeded)
				{
					onComplete?.Invoke(assets);
				}
				else
				{
					Debug.LogError("Failed to load assets with label: " + label);
					onComplete?.Invoke(null);
				}
			};
		}

		// [recovered]
		public List<T> LoadSync<T>(string label) where T : class
		{
			List<T> result = new List<T>();
			IList<IResourceLocation> locations = Addressables.LoadResourceLocationsAsync(label, null).WaitForCompletion();
			if (locations == null)
			{
				Debug.LogError("Failed to load assets with label: " + label);
				return result;
			}
			foreach (IResourceLocation location in locations)
			{
				AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(location);
				handle.WaitForCompletion();
				if (handle.Status == AsyncOperationStatus.Succeeded)
				{
					result.Add(handle.Result);
				}
			}
			return result;
		}

		// [recovered]
		public async UniTask<List<T>> Load<T>(string label) where T : class
		{
			AsyncOperationHandle<IList<T>> handle = Addressables.LoadAssetsAsync<T>(label, (Action<T>)null);
			await handle.ToUniTask(null, PlayerLoopTiming.Update, Application.exitCancellationToken, cancelImmediately: true);
			if (handle.Status != AsyncOperationStatus.Succeeded)
			{
				Debug.LogError("Failed to load assets with label: " + label);
				return new List<T>();
			}
			return new List<T>(handle.Result);
		}

		// [recovered]
		public async UniTask<T> InstantiateAsync<T>(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			GameObject prefab = await Load<GameObject>(assetReference);
			bool activeSelf = prefab.activeSelf;
			prefab.SetActive(false);
			T component = UnityEngine.Object.Instantiate(prefab).GetComponent<T>();
			ServicesInjector.Inject(component, injectionMethod);
			Activate(component);
			prefab.SetActive(activeSelf);
			return component;
		}

		// [recovered]
		public async UniTask<GameObject> InstantiateAsync(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy)
		{
			GameObject prefab = await Load<GameObject>(assetReference);
			bool activeSelf = prefab.activeSelf;
			prefab.SetActive(false);
			GameObject instance = UnityEngine.Object.Instantiate(prefab);
			ServicesInjector.Inject(instance, injectionMethod);
			Activate(instance);
			prefab.SetActive(activeSelf);
			return instance;
		}

		// [recovered]
		public void InstantiateAsync<T>(AssetReference assetReference, Action<T> onComplete, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			Load<GameObject>(assetReference, delegate(GameObject prefab)
			{
				bool activeSelf = prefab.activeSelf;
				prefab.SetActive(false);
				T component = UnityEngine.Object.Instantiate(prefab).GetComponent<T>();
				ServicesInjector.Inject(component, injectionMethod);
				Activate(component);
				prefab.SetActive(activeSelf);
				onComplete?.Invoke(component);
			});
		}

		// [recovered]
		public static T Instantiate<T>(T original, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			return Instantiate(original, null, false, injectionMethod);
		}

		// [recovered]
		public static T Instantiate<T>(T original, Transform parent, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			return Instantiate(original, parent, false, injectionMethod);
		}

		// [recovered] the original is deactivated while cloning so Awake/OnEnable of the clone run after injection
		public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			bool activeSelf = true;
			GameObject gameObject = original as GameObject;
			MonoBehaviour monoBehaviour = original as MonoBehaviour;
			if (gameObject != null)
			{
				activeSelf = gameObject.activeSelf;
				gameObject.SetActive(false);
			}
			else if (monoBehaviour != null)
			{
				activeSelf = monoBehaviour.gameObject.activeSelf;
				monoBehaviour.gameObject.SetActive(false);
			}
			T clone = UnityEngine.Object.Instantiate(original, parent, worldPositionStays);
			ServicesInjector.Inject(clone, injectionMethod);
			Activate(clone);
			if ((object)gameObject != null)
			{
				gameObject.SetActive(activeSelf);
			}
			if ((object)monoBehaviour != null)
			{
				monoBehaviour.gameObject.SetActive(activeSelf);
			}
			return clone;
		}

		// [recovered]
		private static void Activate(UnityEngine.Object clone)
		{
			if (clone is GameObject gameObject)
			{
				gameObject.SetActive(true);
			}
			else if (clone is Component component)
			{
				component.gameObject.SetActive(true);
			}
		}

		// [recovered]
		public async UniTask<Scene> LoadAdditiveSceneAsync(AssetReferenceScene sceneReference)
		{
			SceneManager.sceneLoaded += InjectAdditiveScene;
			try
			{
				AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync(sceneReference, LoadSceneMode.Additive, true, 100, SceneReleaseMode.ReleaseSceneWhenSceneUnloaded);
				loadedScenes[sceneReference.AssetGUID] = handle;
				SceneInstance sceneInstance = await handle.ToUniTask(null, PlayerLoopTiming.Update, Application.exitCancellationToken, cancelImmediately: true);
				LightProbes.Tetrahedralize();
				return sceneInstance.Scene;
			}
			finally
			{
				SceneManager.sceneLoaded -= InjectAdditiveScene;
			}
		}

		// [recovered]
		public async UniTask UnloadSceneAsync(AssetReferenceScene sceneReference)
		{
			if (loadedScenes.Remove(sceneReference.AssetGUID, out AsyncOperationHandle<SceneInstance> handle) && handle.IsValid())
			{
				await Addressables.UnloadSceneAsync(handle, true).ToUniTask(null, PlayerLoopTiming.Update, Application.exitCancellationToken, cancelImmediately: true);
				LightProbes.Tetrahedralize();
			}
		}

		// [recovered]
		private static void InjectAdditiveScene(Scene scene, LoadSceneMode loadSceneMode)
		{
			if (loadSceneMode == LoadSceneMode.Additive)
			{
				ServicesInjector.InjectAllGameObjectsInScene(scene);
			}
		}

		// [recovered]
		public bool Release(AssetReference assetReference)
		{
			if (loadedAssets.TryGetValue(assetReference.AssetGUID, out AsyncOperationHandle handle))
			{
				Addressables.Release(handle);
				loadedAssets.Remove(assetReference.AssetGUID);
				return true;
			}
			return false;
		}

		// [recovered]
		public void ReleaseAll()
		{
			foreach (AsyncOperationHandle handle in loadedAssets.Values)
			{
				Addressables.Release(handle);
			}
			loadedAssets.Clear();
		}
	}
}
