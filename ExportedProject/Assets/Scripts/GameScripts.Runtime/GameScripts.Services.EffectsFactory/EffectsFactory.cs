using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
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
		private Transform container;

		// [recovered]
		private readonly Dictionary<EffectId, ParticlesEffectPool> effectPools = new Dictionary<EffectId, ParticlesEffectPool>();

		private IAssetsProvider assetsProvider;

		private IConfigsProvider configsProvider;

		public bool IsReady { get; private set; }

		// [recovered]
		public void GetEffect(EffectId id, Action<ParticlesEffect> onComplete)
		{
			bool DequeueEffectFromPool()
			{
				if (effectPools.TryGetValue(id, out ParticlesEffectPool pool) && pool.TryGet(out ParticlesEffect effect))
				{
					onComplete?.Invoke(effect);
					return true;
				}
				return false;
			}

			if (DequeueEffectFromPool())
			{
				return;
			}
			SpawnNewEffectAndAddToPool(id, (ParticlesEffect clone) => DequeueEffectFromPool());
		}

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
		{
			this.configsProvider = configsProvider;
			this.assetsProvider = assetsProvider;
		}

		// [recovered]
		public async UniTask Initialize()
		{
			CreateContainer();
			await Prewarm();
		}

		// [recovered]
		private void CreateContainer()
		{
			container = new GameObject("Effects").transform;
			DontDestroyOnLoad(container);
		}

		// [recovered]
		private async UniTask Prewarm()
		{
			async UniTask<KeyValuePair<EffectId, ParticlesEffect>> SpawnAndReturn(EffectId id, AssetReferenceGameObject prefab)
			{
				ParticlesEffect effect = await SpawnEffect<ParticlesEffect>(prefab);
				return new KeyValuePair<EffectId, ParticlesEffect>(id, effect);
			}

			EffectsConfig config = configsProvider.GetConfig<EffectsConfig>();
			List<UniTask<KeyValuePair<EffectId, ParticlesEffect>>> tasks = new List<UniTask<KeyValuePair<EffectId, ParticlesEffect>>>();
			foreach (KeyValuePair<EffectId, EffectsConfig.EffectConfig> pair in config.Configs)
			{
				if (pair.Value.Prewarm)
				{
					tasks.Add(SpawnAndReturn(pair.Key, pair.Value.Prefab));
				}
			}
			KeyValuePair<EffectId, ParticlesEffect>[] results = await UniTask.WhenAll(tasks);
			for (int i = 0; i < results.Length; i++)
			{
				AddToPool(results[i].Key, results[i].Value);
			}
			IsReady = true;
		}

		// [recovered] (the position value assigned after parenting was not readable: zero inferred)
		private async Task<T> SpawnEffect<T>(AssetReference effectAssetReference) where T : MonoBehaviour
		{
			T effect = await assetsProvider.InstantiateAsync<T>(effectAssetReference);
			effect.transform.SetParent(container, false);
			effect.transform.position = Vector3.zero;
			effect.gameObject.SetActive(false);
			return effect;
		}

		// [recovered:inferred] callback body lives in a generic display class Cpp2IL did not emit; mirrors the async overload
		private void SpawnEffect<T>(AssetReference effectAssetReference, Action<T> onComplete) where T : MonoBehaviour
		{
			assetsProvider.InstantiateAsync<T>(effectAssetReference, (T effect) =>
			{
				effect.transform.SetParent(container, false);
				effect.transform.position = Vector3.zero;
				effect.gameObject.SetActive(false);
				onComplete?.Invoke(effect);
			});
		}

		// [recovered]
		private void AddToPool(EffectId id, ParticlesEffect effect)
		{
			if (!effectPools.ContainsKey(id))
			{
				effectPools.Add(id, new ParticlesEffectPool());
			}
			effectPools[id].Add(effect);
		}

		// [recovered]
		private void SpawnNewEffectAndAddToPool(EffectId id, Action<ParticlesEffect> onComplete)
		{
			EffectsConfig.EffectConfig config = configsProvider.GetConfig<EffectsConfig>().GetConfig(id);
			SpawnEffect(config.Prefab, (ParticlesEffect clone) =>
			{
				AddToPool(id, clone);
				onComplete?.Invoke(clone);
			});
		}
	}
}
