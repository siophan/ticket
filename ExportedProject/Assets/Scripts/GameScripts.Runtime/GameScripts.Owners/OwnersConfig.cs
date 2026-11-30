using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Owners
{
	[CreateAssetMenu(fileName = "OwnersConfig", menuName = "Configs/OwnersConfig")]
	public class OwnersConfig : ConfigsContainerDictionary<OwnersConfig.OwnerConfig, OwnerId>
	{
		[Serializable]
		public class OwnerConfig
		{
			[field: SerializeField]
			public Texture2D Mask { get; private set; }
		}
	}
}
