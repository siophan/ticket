using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Services.AssetsProvider
{
	[Serializable]
	public class AssetReferenceScene : AssetReference
	{
		// [recovered]
		public AssetReferenceScene(string guid)
			: base(guid)
		{
		}

		// [recovered]
		public override bool ValidateAsset(UnityEngine.Object obj)
		{
			return false;
		}

		// [recovered]
		public override bool ValidateAsset(string path)
		{
			return path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase);
		}
	}
}
