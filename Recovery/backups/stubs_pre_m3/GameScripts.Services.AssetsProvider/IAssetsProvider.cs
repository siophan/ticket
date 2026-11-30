using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.AssetsProvider
{
	public interface IAssetsProvider : IService, IInjectable
	{
		UniTask<T> InstantiateAsync<T>(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object;

		void InstantiateAsync<T>(AssetReference assetReference, Action<T> onComplete, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object;

		UniTask<T> Load<T>(AssetReference assetReference) where T : class;

		bool Release(AssetReference assetReference);

		void ReleaseAll();

		void Load<T>(AssetReference assetReference, Action<T> onComplete) where T : class;

		void Load<T>(string label, Action<List<T>> onComplete) where T : class;

		UniTask<List<T>> Load<T>(string label) where T : class;

		List<T> LoadSync<T>(string label) where T : class;

		UniTask<GameObject> InstantiateAsync(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy);

		UniTask<Scene> LoadAdditiveSceneAsync(AssetReferenceScene sceneReference);

		UniTask UnloadSceneAsync(AssetReferenceScene sceneReference);
	}
}
