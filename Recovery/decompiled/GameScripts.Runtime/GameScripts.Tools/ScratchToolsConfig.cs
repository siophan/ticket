using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace GameScripts.Tools;

public class ScratchToolsConfig : ScriptableObject, IConfig
{
	[Serializable]
	public class BoughtToolConfig
	{
		public UpgradeRank Rank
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

		public LocalizedString GainLine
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

		public LocalizedString PocketLine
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

		public BoughtToolConfig()
		{
			LocalizedString localizedString = new LocalizedString();
			GainLine__BackingField = localizedString;
			LocalizedString localizedString2 = new LocalizedString();
			PocketLine__BackingField = localizedString2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	private AssetReferenceGameObject HerCoin__BackingField;

	private LocalizedString HerCoinPocketLine__BackingField;

	private List<BoughtToolConfig> BoughtTools__BackingField;

	public AssetReferenceGameObject HerCoin
	{
		get
		{
			return HerCoin__BackingField;
		}
		private set
		{
			HerCoin__BackingField = value;
		}
	}

	public LocalizedString HerCoinPocketLine
	{
		get
		{
			return HerCoinPocketLine__BackingField;
		}
		private set
		{
			HerCoinPocketLine__BackingField = value;
		}
	}

	public List<BoughtToolConfig> BoughtTools
	{
		get
		{
			return BoughtTools__BackingField;
		}
		private set
		{
			BoughtTools__BackingField = value;
		}
	}

	public float SwapMoveDuration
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

	public float OldToolShowDuration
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

	public float NewToolShowDuration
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

	public LocalizedString FindPocketLine(AssetReferenceGameObject tool)
	{
		//IL_004c: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0188: Expected Obj, but got I
		if (tool == HerCoin__BackingField)
		{
			return HerCoinPocketLine__BackingField;
		}
		List<BoughtToolConfig> list = BoughtTools__BackingField;
		bool flag = BoughtTools__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				if ((nint)obj2 < list._size)
				{
					if (BoughtTools__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = BoughtTools__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v7+18]");
					if (0 != (nint)tool)
					{
						obj++;
						if (BoughtTools__BackingField == null)
						{
							break;
						}
						obj2 = obj;
						continue;
					}
					if (BoughtTools__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj4 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rax_v8+28]");
						return (LocalizedString)0;
					}
				}
				return null;
			}
		}
		return (LocalizedString)(object)new NullReferenceException();
	}

	public BoughtToolConfig FindBoughtTool(AssetReferenceGameObject tool)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		List<BoughtToolConfig> list = BoughtTools__BackingField;
		bool flag = BoughtTools__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			BoughtToolConfig result = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (BoughtTools__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = BoughtTools__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v6+18]");
					if (0 != (nint)tool)
					{
						obj2++;
						if (BoughtTools__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (BoughtTools__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					return result;
				}
				return null;
			}
		}
		return (BoughtToolConfig)(object)new NullReferenceException();
	}

	public ScratchToolsConfig()
	{
		LocalizedString localizedString = new LocalizedString();
		HerCoinPocketLine__BackingField = localizedString;
		BoughtTools__BackingField = new List<BoughtToolConfig>();
		SwapMoveDuration__BackingField = 0.36f;
		OldToolShowDuration__BackingField = 0.35f;
		NewToolShowDuration__BackingField = 2f;
		base._002Ector();
	}
}
