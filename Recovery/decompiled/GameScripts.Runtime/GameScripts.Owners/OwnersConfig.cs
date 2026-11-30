using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Owners;

public class OwnersConfig : ConfigsContainerDictionary<OwnersConfig.OwnerConfig, OwnerId>
{
	[Serializable]
	public class OwnerConfig
	{
		public Texture2D Mask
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

	public OwnersConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
