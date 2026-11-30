using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Services.AssetsProvider
{
	[Serializable]
	public class AssetReferenceScene : AssetReference
	{
		public AssetReferenceScene(string guid)
		{
		}

		public override bool ValidateAsset(UnityEngine.Object obj)
		{
			return false;
		}

		public override bool ValidateAsset(string path)
		{
			return false;
		}
	}
}
