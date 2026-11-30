using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public abstract class ConfigsContainerList<TConfig> : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public List<TConfig> Configs { get; private set; }

		public bool Contains(TConfig config)
		{
			return false;
		}

		public TConfig GetRandomConfig()
		{
			return default;
		}
	}
}
