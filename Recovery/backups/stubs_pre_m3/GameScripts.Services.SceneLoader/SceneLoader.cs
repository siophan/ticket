using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.CoroutineRunner;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.SceneLoader
{
	public class SceneLoader : ISceneLoader, IService, IInjectable
	{
		[CompilerGenerated]
		private sealed class _003CLoadingSceneAsync_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string sceneName;

			public Action onLoaded;

			public Action<float> onLoading;

			public SceneLoader _003C_003E4__this;

			private AsyncOperation _003Coperation_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CLoadingSceneAsync_003Ed__10(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private ICoroutineRunner coroutineRunner;

		public bool IsInitialSceneLoaded => false;

		public bool IsMainSceneLoaded => false;

		public Scene GetActiveScene()
		{
			return default;
		}

		[Inject]
		private void Construct(ICoroutineRunner coroutineRunner)
		{
		}

		public void LoadSceneAsync(string sceneName, Action<float> onLoading, Action onLoaded)
		{
		}

		public void LoadInitialSceneAsync(Action<float> onLoading = null, Action onLoaded = null)
		{
		}

		public void LoadMainSceneAsync(Action<float> onLoading = null, Action onLoaded = null)
		{
		}

		[IteratorStateMachine(typeof(_003CLoadingSceneAsync_003Ed__10))]
		private IEnumerator LoadingSceneAsync(string sceneName, Action<float> onLoading = null, Action onLoaded = null)
		{
			return null;
		}

		private void InjectAllObjectsInCurrentScene(string sceneName)
		{
		}
	}
}
