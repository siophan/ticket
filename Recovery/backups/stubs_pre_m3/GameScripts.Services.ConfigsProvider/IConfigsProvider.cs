using System;
using System.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public interface IConfigsProvider : IService, IInjectable
	{
		void LoadConfigs(Action onComplete);

		TConfig GetConfig<TConfig>() where TConfig : ScriptableObject;

		ScriptableObject GetConfig(Type configType);

		Task LoadConfigs();

		void LoadConfigsNow();
	}
}
