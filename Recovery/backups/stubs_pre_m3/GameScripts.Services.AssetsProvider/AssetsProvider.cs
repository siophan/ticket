using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.AssetsProvider
{
	public class AssetsProvider : IAssetsProvider, IService, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInstantiateAsync_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

			public AssetsProvider _003C_003E4__this;

			public AssetReference assetReference;

			public InjectionMethod injectionMethod;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInstantiateAsync_003Ed__9<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

			public AssetsProvider _003C_003E4__this;

			public AssetReference assetReference;

			public InjectionMethod injectionMethod;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__4<T> : IAsyncStateMachine where T : class
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

			public AssetsProvider _003C_003E4__this;

			public AssetReference assetReference;

			private UniTask<T>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__8<T> : IAsyncStateMachine where T : class
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<List<T>> _003C_003Et__builder;

			public string label;

			private AsyncOperationHandle<IList<T>> _003Chandle_003E5__2;

			private UniTask<IList<T>>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAdditiveSceneAsync_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Scene> _003C_003Et__builder;

			public AssetReferenceScene sceneReference;

			public AssetsProvider _003C_003E4__this;

			private UniTask<SceneInstance>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnloadSceneAsync_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public AssetsProvider _003C_003E4__this;

			public AssetReferenceScene sceneReference;

			private UniTask<SceneInstance>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Dictionary<string, AsyncOperationHandle> loadedAssets;

		private readonly Dictionary<string, AsyncOperationHandle> currentlyLoadingAssets;

		private readonly Dictionary<string, AsyncOperationHandle<SceneInstance>> loadedScenes;

		[AsyncStateMachine(typeof(_003CLoad_003Ed__4<>))]
		public UniTask<T> Load<T>(AssetReference assetReference) where T : class
		{
			return default;
		}

		public void Load<T>(AssetReference assetReference, Action<T> onComplete) where T : class
		{
		}

		public void Load<T>(string label, Action<List<T>> onComplete) where T : class
		{
		}

		public List<T> LoadSync<T>(string label) where T : class
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__8<>))]
		public UniTask<List<T>> Load<T>(string label) where T : class
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CInstantiateAsync_003Ed__9<>))]
		public UniTask<T> InstantiateAsync<T>(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CInstantiateAsync_003Ed__10))]
		public UniTask<GameObject> InstantiateAsync(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy)
		{
			return default;
		}

		public void InstantiateAsync<T>(AssetReference assetReference, Action<T> onComplete, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
		}

		public static T Instantiate<T>(T original, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			return null;
		}

		public static T Instantiate<T>(T original, Transform parent, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			return null;
		}

		public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
		{
			return null;
		}

		private static void Activate(UnityEngine.Object clone)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadAdditiveSceneAsync_003Ed__16))]
		public UniTask<Scene> LoadAdditiveSceneAsync(AssetReferenceScene sceneReference)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CUnloadSceneAsync_003Ed__17))]
		public UniTask UnloadSceneAsync(AssetReferenceScene sceneReference)
		{
			return default;
		}

		private static void InjectAdditiveScene(Scene scene, LoadSceneMode loadSceneMode)
		{
		}

		public bool Release(AssetReference assetReference)
		{
			return false;
		}

		public void ReleaseAll()
		{
		}
	}
}
