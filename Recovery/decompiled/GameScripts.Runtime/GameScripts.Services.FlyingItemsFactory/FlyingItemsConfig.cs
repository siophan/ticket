using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;

namespace GameScripts.Services.FlyingItemsFactory;

public class FlyingItemsConfig : ConfigsContainerDictionary<FlyingItemsConfig.FlyingItemConfig, FlyingItemId>
{
	[Serializable]
	public class FlyingItemConfig
	{
		public FlyingItemId Id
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

		public FlyingItem Prefab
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

	public int MaxFlyingItemsCount
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1024;

	public FlyingItemsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
