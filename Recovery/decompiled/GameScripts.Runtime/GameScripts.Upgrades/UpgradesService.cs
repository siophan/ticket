using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Stats;

namespace GameScripts.Upgrades;

public class UpgradesService : IUpgradesService, IService, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private ICurrencyService currencyService;

	private UpgradesConfig config;

	private bool isDemo;

	private Action<UpgradeRank> m_OnPurchased;

	private bool ArePurchasesFree__BackingField;

	public bool ArePurchasesFree
	{
		get
		{
			return ArePurchasesFree__BackingField;
		}
		private set
		{
			ArePurchasesFree__BackingField = value;
		}
	}

	public event Action<UpgradeRank> OnPurchased
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPurchased;
			Action<UpgradeRank> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<UpgradeRank> onPurchased;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPurchased = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeRank>);
					onPurchased = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPurchased;
				Delegate obj3;
				if ((object)obj == this.m_OnPurchased)
				{
					this.m_OnPurchased = onPurchased;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPurchased;
				}
				object obj4 = this + 48;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPurchased;
			Action<UpgradeRank> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<UpgradeRank> onPurchased;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPurchased = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeRank>);
					onPurchased = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPurchased;
				Delegate obj3;
				if ((object)obj == this.m_OnPurchased)
				{
					this.m_OnPurchased = onPurchased;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPurchased;
				}
				object obj4 = this + 48;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, ICurrencyService currencyService)
	{
		//IL_002c: Expected I, but got Obj
		//IL_00c4: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I
		//IL_006d: Expected Obj, but got I4
		//IL_0116: Expected Obj, but got I
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		this.currencyService = currencyService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		config = upgradesConfig;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00a4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ r8_v6+v144 @ rax_v16*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00a4;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ r8_v6+8+v199 @ rdx_v12*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rdi_v3 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00b3;
		IL_00a4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00b3;
		IL_00b3:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ rax_v8+8]");
		GameConfig gameConfig = ((IConfigsProvider)0).GetConfig<GameConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v215 @ rax_v9 (GameScripts.Configs.GameConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
	}

	public int GetLevel(UpgradeId id)
	{
		//IL_02db: Expected I4, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		//IL_012b: Expected Obj, but got I
		if (playerProgressService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v4+30]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v4+30]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rdi_v2+10]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rdi_v2+10]");
					bool flag = (nint)0 == 0;
					int num = 0;
					int num2 = 0;
					if (!flag)
					{
						object obj4 = default;
						object obj5 = default;
						while (true)
						{
							int num3 = num2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rcx_v5+18]");
							int num4;
							if ((nint)num3 < (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rdi_v2+10]");
								if ((nint)0 == 0)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj4 == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rdi_v2+10]");
								obj3 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v15+10]");
								if ((nint)0 != (nint)id)
								{
									num++;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rdi_v2+10]");
									if ((nint)0 == 0)
									{
										break;
									}
									num2 = num;
									continue;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rdi_v2+10]");
								if ((nint)0 == 0)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj5 == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rax_v16+14]");
								num4 = 0;
							}
							else
							{
								num4 = 0;
							}
							if ((object)config == null)
							{
								break;
							}
							bool flag2 = config.Contains(id);
							bool flag3 = !flag2;
							int num5 = 0;
							if (!flag3)
							{
								if ((object)config == null)
								{
									break;
								}
								UpgradeConfig upgradeConfig = config.GetConfig(id);
								if (upgradeConfig == null)
								{
									break;
								}
								UpgradeRankConfig[] array = upgradeConfig.Ranks__BackingField;
								if (upgradeConfig.Ranks__BackingField == null)
								{
									break;
								}
								num5 = array.Length;
							}
							if (num4 >= num5)
							{
								num4 = num5;
							}
							return num4;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public float GetValue(UpgradeId id, float baseValue)
	{
		//IL_003d: Expected Obj, but got I4
		int level = GetLevel(id);
		if (level > 0)
		{
			UpgradeConfig upgradeConfig = config.GetConfig(id);
			UpgradeRankConfig[] array = upgradeConfig.Ranks__BackingField;
			object obj = level - 1;
			UpgradeRankConfig upgradeRankConfig = array[obj];
			return upgradeRankConfig.Value__BackingField;
		}
		return baseValue;
	}

	public UpgradeRankState GetState(UpgradeRank rank)
	{
		//IL_000a: Expected I4, but got VT
		//IL_01f1: Expected I4, but got Obj
		//IL_00fa: Expected I4, but got VT
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0131: Expected Obj, but got I4
		//IL_013a: Expected Obj, but got I4
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		int level = GetLevel((UpgradeId)rank);
		object obj = default;
		if (level < (nint)obj)
		{
			if ((object)config != null)
			{
				UpgradeRankConfig rank2 = config.GetRank(rank);
				if (rank2 != null)
				{
					if (isDemo && !rank2.IsInDemo__BackingField)
					{
						return UpgradeRankState.FullGame;
					}
					if (!rank2.IsForSale__BackingField)
					{
						return UpgradeRankState.NotForSale;
					}
					int level2 = GetLevel((UpgradeId)rank);
					object obj2 = obj - 1;
					if (level2 < (nint)obj2)
					{
						goto IL_01c1;
					}
					object obj3 = 32;
					object obj4 = 0;
					while (true)
					{
						UpgradeRank[] array = rank2.Requires__BackingField;
						if (rank2.Requires__BackingField == null)
						{
							break;
						}
						if ((nint)obj4 < array.Length)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rdi_v8+v99 @ rax_v12 (GameScripts.Upgrades.UpgradeRank[])]");
							int level3 = GetLevel(UpgradeId.None);
							if (level3 >= (nint)obj)
							{
								obj4++;
								obj3 += 8;
								continue;
							}
							goto IL_01c1;
						}
						return UpgradeRankState.OnSale;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (UpgradeRankState)ex;
		}
		return UpgradeRankState.Owned;
		IL_01c1:
		return UpgradeRankState.Locked;
	}

	public bool IsAffordable(UpgradeRank rank)
	{
		//IL_0307: Expected I4, but got Obj
		//IL_007e: Expected Obj, but got I4
		//IL_0087: Expected Obj, but got I4
		//IL_014a: Expected I, but got Obj
		//IL_0182: Expected Obj, but got I
		//IL_018b: Expected Obj, but got I4
		//IL_02af: Expected Obj, but got I
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected Obj, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected Obj, but got Unknown
		if (!ArePurchasesFree__BackingField)
		{
			if ((object)config != null)
			{
				UpgradeRankConfig rank2 = config.GetRank(rank);
				if (rank2 != null)
				{
					Price price = rank2.Price__BackingField;
					bool flag = (object)rank2.Price__BackingField == null;
					object obj = 0;
					object obj2 = 0;
					if (!flag)
					{
						object obj3 = default;
						object obj13 = default;
						object obj14 = default;
						object obj15 = default;
						object obj16 = default;
						while (true)
						{
							List<GameScripts.Currency.Common.Currency> list = price.Currencies__BackingField;
							if (price.Currencies__BackingField == null)
							{
								break;
							}
							if ((nint)obj < list._size)
							{
								ICurrencyService currencyService = this.currencyService;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj3 == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D9A00");
								if (this.currencyService == null)
								{
									break;
								}
								nint num = (nint)currencyService;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v5 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
								if ((nint)0 >= (nint)0)
								{
									goto IL_01c2;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v5 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
								object obj4 = 0;
								object obj5 = 0;
								while (true)
								{
									object obj6 = obj5 + obj5;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ r8_v12+v334 @ rax_v22*8]");
									if (0 == (nint)typeof(ICurrencyService))
									{
										break;
									}
									obj5++;
									object obj7 = obj5;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v5 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
									if ((nint)obj7 < 0)
									{
										continue;
									}
									goto IL_01c2;
								}
								object obj8 = obj5 + obj5;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ r8_v12+8+v392 @ rcx_v21*8]");
								object obj9 = (nint)0 + (nint)2;
								object obj10 = obj9 + 19;
								object obj11 = obj10 << 4;
								object obj12 = obj11 + num;
								goto IL_01d1;
							}
							goto IL_02eb;
							IL_01d1:
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v389 @ rax_v12] (should have been resolved before IL gen)");
							if (obj13 == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
							if (price.Currencies__BackingField == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj14 == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16))
							{
								obj2++;
								obj = obj2;
								continue;
							}
							return false;
							IL_01c2:
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
							goto IL_01d1;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_02eb;
		IL_02eb:
		return true;
	}

	public bool CanPurchase(UpgradeRank rank)
	{
		//IL_000a: Expected I4, but got VT
		//IL_01d1: Expected I4, but got Obj
		//IL_00e9: Expected I4, but got VT
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_0120: Expected Obj, but got I4
		//IL_0129: Expected Obj, but got I4
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		int level = GetLevel((UpgradeId)rank);
		object obj = default;
		if (level >= (nint)obj)
		{
			goto IL_01b5;
		}
		if ((object)config != null)
		{
			UpgradeRankConfig rank2 = config.GetRank(rank);
			if (rank2 != null)
			{
				if ((!isDemo || rank2.IsInDemo__BackingField) && rank2.IsForSale__BackingField)
				{
					int level2 = GetLevel((UpgradeId)rank);
					object obj2 = obj - 1;
					if (level2 >= (nint)obj2)
					{
						object obj3 = 32;
						object obj4 = 0;
						while (true)
						{
							UpgradeRank[] array = rank2.Requires__BackingField;
							if (rank2.Requires__BackingField == null)
							{
								break;
							}
							if ((nint)obj4 < array.Length)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rsi_v6+v170 @ rax_v10 (GameScripts.Upgrades.UpgradeRank[])]");
								int level3 = GetLevel(UpgradeId.None);
								if (level3 >= (nint)obj)
								{
									obj4++;
									obj3 += 8;
									continue;
								}
								goto IL_01b5;
							}
							return IsAffordable(rank);
						}
						goto IL_01c3;
					}
				}
				goto IL_01b5;
			}
		}
		goto IL_01c3;
		IL_01b5:
		return false;
		IL_01c3:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe int CountPurchasable()
	{
		//IL_0022: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got Ref
		//IL_017c: Invalid comparison between VT and I4
		//IL_0061: Expected Obj, but got I
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_0157: Expected Obj, but got I4
		UpgradesConfig upgradesConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
		object obj = 0;
		int num = 0;
		object obj2 = default;
		object obj4 = default;
		UpgradeRank upgradeRank = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181738600");
			if (obj2 == null)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			object obj3 = 1;
			UpgradesService upgradesService = (UpgradesService)(&obj4);
			while (true)
			{
				if (upgradeRank != (UpgradeRank)(object)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ stack_-70 (GameScripts.Upgrades.UpgradeRank)+18]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ stack_-70 (GameScripts.Upgrades.UpgradeRank)+18]");
					if ((nint)0 != 0)
					{
						object obj6 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rax_v15+18]");
						if ((nint)obj6 > 0)
						{
							break;
						}
						bool flag = CanPurchase(upgradeRank);
						object obj7 = obj3 + 1;
						int num2 = num + 1;
						if (!flag)
						{
							num2 = num;
						}
						obj3 = obj7;
						obj = 0;
						num = num2;
						continue;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		return num;
	}

	public void Purchase(UpgradeRank rank)
	{
		//IL_0124: Expected I4, but got Obj
		//IL_0148: Expected Obj, but got I
		//IL_0056: Expected I, but got Obj
		//IL_03f3: Expected Obj, but got I
		//IL_03fc: Expected Obj, but got I4
		//IL_0405: Expected Obj, but got I4
		//IL_0162: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I
		//IL_0097: Expected Obj, but got I4
		//IL_0291: Expected I4, but got VT
		//IL_0115: Expected Obj, but got I
		//IL_0218: Expected Obj, but got I
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		//IL_01a8: Expected Obj, but got I
		//IL_01b8: Invalid comparison between I and VT
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_0302: Expected Obj, but got I
		if (!CanPurchase(rank))
		{
			return;
		}
		UpgradeRankConfig rank2;
		if (!ArePurchasesFree__BackingField)
		{
			rank2 = config.GetRank(rank);
			ICurrencyService currencyService = this.currencyService;
			nint num = (nint)currencyService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v5 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00ce;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v5 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v473 @ r8_v24+v476 @ rax_v38*8]");
				if (0 == (nint)typeof(ICurrencyService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v5 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_00ce;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v473 @ r8_v24+8+v540 @ rcx_v37*8]");
			object obj6 = (nint)0 + (nint)12;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_00dd;
		}
		goto IL_011a;
		IL_00ce:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00dd;
		IL_00dd:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v537 @ rax_v30] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ rax_v32+58]");
		((StatsData)0).CountSpent(rank2.Price__BackingField);
		goto IL_011a;
		IL_011a:
		int level = (int)playerProgressService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ rax_v9+30]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rbp_v5+10]");
		object obj11 = 0;
		object obj12 = 0;
		object obj13 = 0;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rbp_v5+10]");
			List<System.__Canon> list = (List<System.__Canon>)0;
			object obj14 = obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ rcx_v10+18]");
			if ((nint)obj14 < 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rbp_v5+10]");
				obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ rax_v24+10]");
				if ((object)0 != (object)rank)
				{
					obj12++;
					level = 0;
					obj13 = obj12;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				break;
			}
			UpgradesData.UpgradeData upgradeData = new UpgradesData.UpgradeData(UpgradeId.None, level);
			upgradeData.Level__BackingField = num2;
			upgradeData.Id__BackingField = (UpgradeId)rank;
			int version = list._version + 1;
			list._version = version;
			System.__Canon[] items = list._items;
			if (list._size >= items.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rbp_v5+10]");
				((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)upgradeData);
			}
			else
			{
				int size = list._size + 1;
				list._size = size;
				items[num3] = (System.__Canon)(object)upgradeData;
			}
			break;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Action<UpgradeRank> onPurchased = this.m_OnPurchased;
		if (this.m_OnPurchased != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v633 @ rcx_v13 (System.Action`1<GameScripts.Upgrades.UpgradeRank>)+18] (should have been resolved before IL gen)");
		}
	}

	public void GetMissingRequirements(UpgradeRank rank, List<UpgradeRank> missing)
	{
		//IL_0048: Expected I4, but got VT
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_016f: Expected Obj, but got I4
		//IL_0178: Expected Obj, but got I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00ab: Expected Obj, but got I
		//IL_0187: Expected I4, but got Obj
		//IL_010d: Expected Obj, but got I
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_01b7: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [missing @ r8 (System.Collections.Generic.List`1<GameScripts.Upgrades.UpgradeRank>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		object obj = default;
		object obj5 = default;
		if ((nint)obj > 1)
		{
			int level = GetLevel((UpgradeId)rank);
			object obj2 = obj - 1;
			if (level < (nint)obj2)
			{
				object obj3 = obj - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [missing @ r8 (System.Collections.Generic.List`1<GameScripts.Upgrades.UpgradeRank>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [missing @ r8 (System.Collections.Generic.List`1<GameScripts.Upgrades.UpgradeRank>)+10]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [missing @ r8 (System.Collections.Generic.List`1<GameScripts.Upgrades.UpgradeRank>)+18]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rdx_v10+18]");
				if (num >= 0)
				{
					missing.AddWithResize(rank);
					obj5 = obj3;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [missing @ r8 (System.Collections.Generic.List`1<GameScripts.Upgrades.UpgradeRank>)+18]");
					object obj6 = (nint)0 + (nint)1;
					obj5 = obj3;
				}
			}
		}
		UpgradeRankConfig rank2 = config.GetRank(rank);
		UpgradeRank[] array = rank2.Requires__BackingField;
		object obj7 = rank2.Requires__BackingField + 32;
		object obj8 = 0;
		object obj9 = 0;
		while ((nint)obj9 < array.Length)
		{
			int level2 = GetLevel((UpgradeId)obj7);
			if (level2 < (nint)obj5)
			{
				missing.Add((UpgradeRank)obj7);
			}
			obj8++;
			obj7 += 8;
			obj9 = obj8;
		}
	}

	public void EnableFreePurchases()
	{
		ArePurchasesFree__BackingField = true;
	}

	public void DisableFreePurchases()
	{
		ArePurchasesFree__BackingField = false;
	}

	private bool AreRequirementsOwned(UpgradeRank rank, UpgradeRankConfig rankConfig)
	{
		//IL_000a: Expected I4, but got VT
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_011b: Expected I4, but got Obj
		//IL_005e: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I4
		//IL_0070: Expected Obj, but got I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		int level = GetLevel((UpgradeId)rank);
		object obj2 = default;
		object obj = obj2 - 1;
		if (level >= (nint)obj)
		{
			if (rankConfig != null)
			{
				object obj3 = 32;
				object obj4 = 0;
				object obj5 = 0;
				while (true)
				{
					UpgradeRank[] array = rankConfig.Requires__BackingField;
					if (rankConfig.Requires__BackingField == null)
					{
						break;
					}
					if ((nint)obj4 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdi_v6+v122 @ rax_v8 (GameScripts.Upgrades.UpgradeRank[])]");
						int level2 = GetLevel(UpgradeId.None);
						if (level2 >= (nint)obj2)
						{
							obj5++;
							obj3 += 8;
							obj4 = obj5;
							continue;
						}
						goto IL_00ff;
					}
					return true;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00ff;
		IL_00ff:
		return false;
	}

	private bool IsOwned(UpgradeRank rank)
	{
		//IL_000a: Expected I4, but got VT
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		int level = GetLevel((UpgradeId)rank);
		object obj2 = default;
		object obj = level - obj2;
		int num = level ^ obj2;
		int num2 = level ^ obj;
		int num3 = num & num2;
		bool flag = num3 < 0;
		bool flag2 = (nint)obj < 0;
		return flag2 == flag;
	}

	private int GetMaxLevel(UpgradeId id)
	{
		//IL_00ca: Expected I4, but got Obj
		if ((object)config != null)
		{
			if (!config.Contains(id))
			{
				return 0;
			}
			if ((object)config != null)
			{
				UpgradeConfig upgradeConfig = config.GetConfig(id);
				if (upgradeConfig != null)
				{
					UpgradeRankConfig[] array = upgradeConfig.Ranks__BackingField;
					if (upgradeConfig.Ranks__BackingField != null)
					{
						return array.Length;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}
}
