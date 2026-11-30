using System;
using GameScripts.Services.AssetsProvider;
using UnityEngine;

namespace GameScripts.Levels
{
	[Serializable]
	public class LevelConfig
	{
		[field: SerializeField]
		public LevelId Id { get; private set; }

		[field: SerializeField]
		public AssetReferenceScene Scene { get; private set; }

		[field: SerializeField]
		public string LevelTitle { get; private set; }
	}
}
