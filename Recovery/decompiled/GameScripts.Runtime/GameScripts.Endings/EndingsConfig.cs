using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using Unity.IL2CPP.Metadata;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings;

public class EndingsConfig : ConfigsContainerDictionary<EndingsConfig.EndingConfig, EndingId>
{
	[Serializable]
	public class EndingConfig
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

		public bool ReplacesBackWall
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

	public List<EndingId> Endings
	{
		get
		{
			//IL_0016: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.EndingsConfig)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.EndingsConfig)+18]");
				Dictionary<EndingId, EndingConfig>.KeyCollection keys = ((Dictionary<EndingId, EndingConfig>)0).Keys;
				return (List<EndingId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)keys);
			}
			return (List<EndingId>)(object)new NullReferenceException();
		}
	}

	public EndingsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
