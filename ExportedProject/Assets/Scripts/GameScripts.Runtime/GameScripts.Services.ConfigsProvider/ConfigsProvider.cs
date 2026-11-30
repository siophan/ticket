using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public class ConfigsProvider : IConfigsProvider, IService, IInjectable
	{
		private IAssetsProvider assetsProvider;

		private Dictionary<Type, ScriptableObject> configs;

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider)
		{
			this.assetsProvider = assetsProvider;
		}

		// [recovered]
		public void LoadConfigs(Action onComplete)
		{
			configs = new Dictionary<Type, ScriptableObject>();
			assetsProvider.Load<ScriptableObject>("configs", delegate(List<ScriptableObject> assets)
			{
				AddConfigs(assets);
				onComplete?.Invoke();
			});
		}

		// [recovered]
		public async Task LoadConfigs()
		{
			configs = new Dictionary<Type, ScriptableObject>();
			List<ScriptableObject> assets = await assetsProvider.Load<ScriptableObject>("configs");
			AddConfigs(assets);
		}

		// [recovered]
		public void LoadConfigsNow()
		{
			configs = new Dictionary<Type, ScriptableObject>();
			List<ScriptableObject> assets = assetsProvider.LoadSync<ScriptableObject>("configs");
			AddConfigs(assets);
		}

		// [recovered] loop inlined three times in the original (every asset that is an IConfig, keyed by its runtime type)
		private void AddConfigs(List<ScriptableObject> assets)
		{
			for (int i = 0; i < assets.Count; i++)
			{
				if (assets[i] is IConfig)
				{
					configs.Add(assets[i].GetType(), assets[i]);
				}
			}
		}

		// [recovered]
		public TConfig GetConfig<TConfig>() where TConfig : ScriptableObject
		{
			return (TConfig)configs[typeof(TConfig)];
		}

		// [recovered]
		public ScriptableObject GetConfig(Type configType)
		{
			return configs[configType];
		}
	}
}
