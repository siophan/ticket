using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Effects;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Services.EffectsFactory
{
	public class EffectsFactory : MonoBehaviour, IEffectsFactory, IService, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public EffectsFactory _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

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
		private struct _003CPrewarm_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public EffectsFactory _003C_003E4__this;

			private UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter _003C_003Eu__1;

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
		private struct _003CSpawnEffect_003Ed__13<T> : IAsyncStateMachine where T : MonoBehaviour
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public EffectsFactory _003C_003E4__this;

			public AssetReference effectAssetReference;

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

		private Transform container;

		private readonly Dictionary<EffectId, ParticlesEffectPool> effectPools;

		private IAssetsProvider assetsProvider;

		private IConfigsProvider configsProvider;

		public bool IsReady { get; private set; }

		public void GetEffect(EffectId id, Action<ParticlesEffect> onComplete)
		{
		}

		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__10))]
		public UniTask Initialize()
		{
			return default;
		}

		private void CreateContainer()
		{
		}

		[AsyncStateMachine(typeof(_003CPrewarm_003Ed__12))]
		private UniTask Prewarm()
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CSpawnEffect_003Ed__13<>))]
		private Task<T> SpawnEffect<T>(AssetReference effectAssetReference) where T : MonoBehaviour
		{
			return null;
		}

		private void SpawnEffect<T>(AssetReference effectAssetReference, Action<T> onComplete) where T : MonoBehaviour
		{
		}

		private void AddToPool(EffectId id, ParticlesEffect effect)
		{
		}

		private void SpawnNewEffectAndAddToPool(EffectId id, Action<ParticlesEffect> onComplete)
		{
		}
	}
}
