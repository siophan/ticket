using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.SceneLoader
{
	public interface ISceneLoader : IService, IInjectable
	{
		bool IsInitialSceneLoaded { get; }

		bool IsMainSceneLoaded { get; }

		Scene GetActiveScene();

		void LoadSceneAsync(string sceneName, Action<float> onLoading = null, Action onLoaded = null);

		void LoadInitialSceneAsync(Action<float> onLoading = null, Action onLoaded = null);

		void LoadMainSceneAsync(Action<float> onLoading = null, Action onLoaded = null);
	}
}
