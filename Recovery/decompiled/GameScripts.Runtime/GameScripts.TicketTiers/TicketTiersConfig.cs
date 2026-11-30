using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Currency.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace GameScripts.TicketTiers;

public class TicketTiersConfig : ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>
{
	[Serializable]
	public class TicketTierConfig
	{
		private float Weight__BackingField;

		private float WeightPerLuck__BackingField;

		public LocalizedString DisplayName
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

		public AssetReferenceGameObject StampLetteringPrefab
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

		public unsafe Color Color
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)field;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				field = (Color)value.r;
			}
		}

		public Texture2D Symbol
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

		public float Weight
		{
			get
			{
				return Weight__BackingField;
			}
			private set
			{
				Weight__BackingField = value;
			}
		}

		public float WeightPerLuck
		{
			get
			{
				return WeightPerLuck__BackingField;
			}
			private set
			{
				WeightPerLuck__BackingField = value;
			}
		}

		public Price Payout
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

		public SoundId RevealSound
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

		public int RevealSparkles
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

		public EffectId RevealEffect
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

		public EffectId ScanStartedEffect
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

		public SoundId PaidOutSound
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

		public EffectId PaidOutEffect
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

		public TicketTierConfig()
		{
			//IL_0035: Expected VT, but got I
			LocalizedString localizedString = new LocalizedString();
			DisplayName__BackingField = localizedString;
			AssetReferenceGameObject assetReferenceGameObject = new AssetReferenceGameObject("");
			StampLetteringPrefab__BackingField = assetReferenceGameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Color__BackingField = (Color)0;
			Weight__BackingField = 1f;
			Price price = new Price();
			Payout__BackingField = price;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	private readonly List<ItemWithProbability<TicketTierId>> rollCandidates;

	public float NearMissChance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.3f;

	public unsafe TicketTierId RollTier(float luck, TicketTierId lowestTier)
	{
		//IL_0099: Expected I, but got Obj
		//IL_00df: Expected I, but got Obj
		//IL_0117: Expected Obj, but got Ref
		//IL_015c: Invalid comparison between I4 and F4
		//IL_017c: Expected F4, but got I4
		//IL_0195: Expected I, but got Obj
		List<ItemWithProbability<TicketTierId>> list = rollCandidates;
		if (rollCandidates != null)
		{
			int version = list._version + 1;
			list._version = version;
			list._size = 0;
			if (list._size > 0)
			{
				Array.Clear(list._items, 0, list._size);
				nint num = unchecked((nint)null);
				list = (List<ItemWithProbability<TicketTierId>>)(object)list._items;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.TicketTiers.TicketTiersConfig)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
				nint num2 = unchecked((nint)null);
				object obj = default;
				TicketTierId ticketTierId = default;
				object obj2 = default;
				object obj3 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181738600");
					if (obj == null)
					{
						break;
					}
					if (ticketTierId >= lowestTier)
					{
						bool flag = obj2 == null;
						ItemWithProbability<TicketTierId> itemWithProbability = (ItemWithProbability<TicketTierId>)(&obj3);
						if (flag)
						{
							throw new NullReferenceException();
						}
						float num3 = luck;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ stack_-60+3C]");
						float num4 = num3 * 0f;
						float num5 = num4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ stack_-60+38]");
						float num6 = num5 + 0f;
						if (0f > num6)
						{
							num6 = 0f;
						}
						ItemWithProbability<TicketTierId> item = new ItemWithProbability<TicketTierId>(ticketTierId, num6);
						if (rollCandidates == null)
						{
							throw new NullReferenceException();
						}
						rollCandidates.Add(item);
						nint num = unchecked((nint)null);
						num2 = 0;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				ItemWithProbability<TicketTierId> itemWithProbability2 = RandomExtensions.ReturnRandom(rollCandidates);
				if (itemWithProbability2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v17 (GameScripts.Utilities.Extensions.ItemWithProbability`1<GameScripts.TicketTiers.TicketTierId>)+10]");
					return TicketTierId.Common;
				}
			}
		}
		throw new NullReferenceException();
	}

	public unsafe float GetChance(TicketTierId tierId, float luck, TicketTierId lowestTier)
	{
		//IL_019d: Expected F4, but got I4
		//IL_0040: Expected F4, but got I4
		//IL_0069: Expected F4, but got I4
		//IL_014b: Invalid comparison between I4 and F4
		//IL_015a: Expected F4, but got I4
		//IL_00a1: Expected Obj, but got Ref
		//IL_00e6: Invalid comparison between I4 and F4
		//IL_0106: Expected F4, but got I4
		bool flag = tierId < lowestTier;
		float result = 0f;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v1 (GameScripts.TicketTiers.TicketTiersConfig)+18]");
			bool flag2 = (nint)0 == 0;
			float num = 0f;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
				float num2 = default;
				num = num2;
				float num3 = 0f;
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				object obj4 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181738600");
					if (obj == null)
					{
						break;
					}
					if ((nint)obj2 >= (nint)lowestTier)
					{
						bool flag3 = obj3 == null;
						TicketTiersConfig ticketTiersConfig = (TicketTiersConfig)(&obj4);
						if (flag3)
						{
							throw new NullReferenceException();
						}
						float num4 = luck;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v318 @ stack_-70+3C]");
						float num5 = num4 * 0f;
						float num6 = num5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v318 @ stack_-70+38]");
						num = num6 + 0f;
						if (0f > num)
						{
							num = 0f;
						}
						num3 += num;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				TicketTierConfig config = GetConfig(tierId);
				if (config != null)
				{
					float num7 = luck * config.WeightPerLuck__BackingField;
					float num8 = num7 + config.Weight__BackingField;
					bool flag4 = 0f > num8;
					float num9 = 0f;
					if (!flag4)
					{
						num9 = num8;
					}
					float num10 = num9 / num3;
					result = num10;
					goto IL_0247;
				}
			}
			throw new NullReferenceException();
		}
		goto IL_0247;
		IL_0247:
		return result;
	}

	private static float GetWeight(TicketTierConfig tier, float luck)
	{
		//IL_0031: Invalid comparison between I4 and F4
		//IL_0043: Expected F4, but got I4
		float num = luck * tier.WeightPerLuck__BackingField;
		float num2 = num + tier.Weight__BackingField;
		bool flag = !(0f < num2);
		float result = 0f;
		if (!flag)
		{
			result = num2;
		}
		return result;
	}

	public TicketTiersConfig()
	{
		List<ItemWithProbability<TicketTierId>> list = new List<ItemWithProbability<TicketTierId>>();
		rollCandidates = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
