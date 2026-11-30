using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Services.AssetsProvider;

[Serializable]
public class AssetReferenceScene : AssetReference
{
	public AssetReferenceScene(string guid)
		: base(guid)
	{
	}

	public override bool ValidateAsset(UnityEngine.Object obj)
	{
		return false;
	}

	public override bool ValidateAsset(string path)
	{
		//IL_005d: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298D2]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (path != null)
		{
			return path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
