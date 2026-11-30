using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine.AddressableAssets;

namespace GameScripts.Effects;

public class EffectsConfig : ConfigsContainerDictionary<EffectsConfig.EffectConfig, EffectId>
{
	[Serializable]
	public class EffectConfig
	{
		public AssetReferenceGameObject Prefab
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool Prewarm
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool IsFullGameOnly
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}
	}

	public EffectsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
