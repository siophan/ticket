using System;
using System.Collections;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.CoroutineRunner;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.SceneLoader
{
	public class SceneLoader : ISceneLoader, IService, IInjectable
	{
		private ICoroutineRunner coroutineRunner;

		// [recovered]
		public bool IsInitialSceneLoaded => SceneManager.GetActiveScene().name == GameKeys.InitialSceneName;

		// [recovered]
		public bool IsMainSceneLoaded => SceneManager.GetActiveScene().name == GameKeys.MainSceneName;

		// [recovered]
		public Scene GetActiveScene()
		{
			return SceneManager.GetActiveScene();
		}

		// [recovered]
		[Inject]
		private void Construct(ICoroutineRunner coroutineRunner)
		{
			this.coroutineRunner = coroutineRunner;
		}

		// [recovered]
		public void LoadSceneAsync(string sceneName, Action<float> onLoading, Action onLoaded)
		{
			coroutineRunner.StartCoroutine(LoadingSceneAsync(sceneName, onLoading, onLoaded));
		}

		// [recovered]
		public void LoadInitialSceneAsync(Action<float> onLoading = null, Action onLoaded = null)
		{
			LoadSceneAsync(GameKeys.InitialSceneName, onLoading, () => onLoaded?.Invoke());
		}

		// [recovered]
		public void LoadMainSceneAsync(Action<float> onLoading = null, Action onLoaded = null)
		{
			LoadSceneAsync(GameKeys.MainSceneName, onLoading, () => onLoaded?.Invoke());
		}

		// [recovered] single-mode load (replaces the active scene) unless it is already active; then injects the new scene.
		private IEnumerator LoadingSceneAsync(string sceneName, Action<float> onLoading = null, Action onLoaded = null)
		{
			if (SceneManager.GetActiveScene().name != sceneName)
			{
				AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
				while (!operation.isDone)
				{
					yield return null;
					onLoading?.Invoke(operation.progress);
				}
				InjectAllObjectsInCurrentScene(sceneName);
			}
			onLoaded?.Invoke();
		}

		// [recovered]
		private void InjectAllObjectsInCurrentScene(string sceneName)
		{
			GameObject[] rootGameObjects = SceneManager.GetSceneByName(sceneName).GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				ServicesInjector.Inject(rootGameObjects[i], InjectionMethod.GameObjectHierarchy);
			}
		}
	}
}
