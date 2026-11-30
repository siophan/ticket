using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Vaults;

public class CodeTicketDealer : MonoBehaviour, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private VaultCodeConfig config;

	private bool isDemo;

	private TicketRoom room;

	private bool isNextTakeForced;

	private VaultData Vault
	{
		get
		{
			//IL_0039: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					return (VaultData)0;
				}
			}
			return (VaultData)(object)new NullReferenceException();
		}
	}

	public int CodeTicketCount
	{
		get
		{
			//IL_020c: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			//IL_0071: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v2+10]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v2+10]");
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
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rsi_v3+18]");
								if ((nint)num3 < (nint)0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
									if (obj4 == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v9+28]");
									if ((nint)0 != 0 || !isDemo)
									{
										goto IL_01de;
									}
									VaultCodeConfig vaultCodeConfig = config;
									if ((object)config == null)
									{
										break;
									}
									List<VaultCodeConfig.FragmentHandOut> list = vaultCodeConfig.HandOuts__BackingField;
									if (vaultCodeConfig.HandOuts__BackingField == null)
									{
										break;
									}
									if (num < list._size)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
										if (obj5 == null)
										{
											break;
										}
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v13+15]");
										if ((nint)0 != 0)
										{
											goto IL_01de;
										}
									}
								}
								return num;
								IL_01de:
								num++;
								num2 = num;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool IsFragmentDue
	{
		get
		{
			bool flag = TryFindNextFragment(out var fragmentIndex);
			if (!flag)
			{
				return flag;
			}
			return IsDue(fragmentIndex);
		}
	}

	public int PrizeTicketCount
	{
		get
		{
			//IL_0247: Expected I4, but got Obj
			//IL_006a: Expected Obj, but got I
			//IL_009f: Expected Obj, but got I
			//IL_00bf: Expected Obj, but got I4
			//IL_00c8: Expected Obj, but got I4
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Expected I4, but got Unknown
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Expected Obj, but got Unknown
			if ((object)room != null)
			{
				int totalTicketCount = room.TotalTicketCount;
				if (playerProgressService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v5+48]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v5+48]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v2+10]");
							object obj3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v2+10]");
							bool flag = (nint)0 == 0;
							object obj4 = 0;
							object obj5 = 0;
							if (!flag)
							{
								object obj7 = default;
								object obj8 = default;
								while (true)
								{
									object obj6 = obj5;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rsi_v3+18]");
									if ((nint)obj6 < 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
										if (obj7 == null)
										{
											break;
										}
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v10+28]");
										if ((nint)0 != 0 || !isDemo)
										{
											goto IL_020c;
										}
										VaultCodeConfig vaultCodeConfig = config;
										if ((object)config == null)
										{
											break;
										}
										List<VaultCodeConfig.FragmentHandOut> list = vaultCodeConfig.HandOuts__BackingField;
										if (vaultCodeConfig.HandOuts__BackingField == null)
										{
											break;
										}
										if ((nint)obj4 < list._size)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
											if (obj8 == null)
											{
												break;
											}
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v14+15]");
											if ((nint)0 != 0)
											{
												goto IL_020c;
											}
										}
									}
									return totalTicketCount - obj4;
									IL_020c:
									obj4++;
									obj5 = obj4;
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00d6: Expected I, but got Obj
		//IL_01c0: Expected Obj, but got I
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_016e: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		//IL_0117: Expected Obj, but got I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0218: Expected Obj, but got I
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r8_v10+v115 @ rax_v28*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r8_v10+8+v170 @ rdx_v17*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rbp_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rax_v5+8]");
		VaultCodeConfig vaultCodeConfig = ((IConfigsProvider)0).GetConfig<VaultCodeConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v187 @ rax_v6 (GameScripts.Vaults.VaultCodeConfig)+8] (should have been resolved before IL gen)");
		VaultCodeConfig vaultCodeConfig2 = default;
		config = vaultCodeConfig2;
		nint num4 = 0;
		nint num5 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_014e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rcx_v15+v246 @ rax_v17*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_014e;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rcx_v15+8+v302 @ rdx_v14*8]");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rbp_v3 (Il2CppMethodInfo)+50]");
		object obj15 = num6 + 0;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num5;
		goto IL_015d;
		IL_015d:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ rax_v9+8]");
		GameConfig gameConfig = ((IConfigsProvider)0).GetConfig<GameConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v318 @ rax_v10 (GameScripts.Configs.GameConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
		return;
		IL_014e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_015d;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
	}

	public void DealCodeFragmentIfDue(Ticket ticket)
	{
		//IL_005b: Expected Obj, but got I
		if (TryFindNextFragment(out var fragmentIndex) && IsDue(fragmentIndex))
		{
			isNextTakeForced = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v8+48]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			_ = 1;
			ticket.CarryCodeFragment(fragmentIndex);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private unsafe bool TryFindNextFragment(out int fragmentIndex)
	{
		//IL_0231: Expected I4, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I4
		//IL_013b: Expected Obj, but got I4
		if (playerProgressService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v4+48]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v4+48]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2+10]");
					object obj3 = 0;
					ref int reference = ref *(int*)null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2+10]");
					bool flag = (nint)0 == 0;
					object obj4 = 0;
					if (!flag)
					{
						object obj6 = default;
						object obj7 = default;
						while (true)
						{
							object obj5 = obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rdi_v3+18]");
							if ((nint)obj5 < 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj6 == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v9+28]");
								if ((nint)0 != 0)
								{
									reference = ref *(int*)(fragmentIndex + 1);
									obj4 = fragmentIndex;
									continue;
								}
								if (!isDemo)
								{
									return true;
								}
								VaultCodeConfig vaultCodeConfig = config;
								if ((object)config == null)
								{
									break;
								}
								List<VaultCodeConfig.FragmentHandOut> list = vaultCodeConfig.HandOuts__BackingField;
								if (vaultCodeConfig.HandOuts__BackingField == null)
								{
									break;
								}
								if (fragmentIndex < list._size)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
									if (obj7 == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v11+15]");
									return false;
								}
							}
							return false;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsDue(int fragmentIndex)
	{
		//IL_05d1: Expected I4, but got Obj
		//IL_04d6: Expected Obj, but got I
		//IL_0561: Expected Obj, but got I
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Expected I4, but got Unknown
		//IL_0176: Expected Obj, but got I
		//IL_01ab: Expected Obj, but got I
		//IL_01cb: Expected Obj, but got I4
		//IL_01d4: Expected Obj, but got I4
		//IL_01dd: Expected Obj, but got I4
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected Obj, but got Unknown
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected Obj, but got Unknown
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected Obj, but got Unknown
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected I4, but got Unknown
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Expected I4, but got Unknown
		//IL_0265: Expected Obj, but got I
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected Obj, but got Unknown
		//IL_0299: Expected Obj, but got I
		bool flag6;
		bool flag7;
		if (!isNextTakeForced)
		{
			if (!isDemo)
			{
				VaultCodeConfig vaultCodeConfig = config;
				if ((object)config != null && vaultCodeConfig.HandOuts__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					object obj = default;
					if (obj != null && (object)room != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ rax_v14+14]");
						if ((nint)0 != 0)
						{
							int ticketsInPiles = room.TicketsInPiles;
							return ticketsInPiles == 0;
						}
						int takenCardCount = room.TakenCardCount;
						if ((object)room != null)
						{
							int totalTicketCount = room.TotalTicketCount;
							IPlayerProgressService playerProgressService = this.playerProgressService;
							if (this.playerProgressService != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
								object obj2 = default;
								if (obj2 != null)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v20+48]");
									object obj3 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v20+48]");
									if ((nint)0 != 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v21+10]");
										VaultCodeConfig vaultCodeConfig2 = (VaultCodeConfig)0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v21+10]");
										bool flag = (nint)0 == 0;
										VaultCodeConfig vaultCodeConfig3 = (VaultCodeConfig)2;
										object obj4 = 0;
										object obj5 = 0;
										if (!flag)
										{
											IPlayerProgressService playerProgressService2;
											VaultCodeConfig vaultCodeConfig4;
											object obj6 = default;
											object obj7 = default;
											for (; (nint)obj4 < vaultCodeConfig2.DigitsPerFragment__BackingField; obj5++, playerProgressService = playerProgressService2, vaultCodeConfig3 = vaultCodeConfig4, obj4 = obj5)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
												if (obj6 != null)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rax_v26+28]");
													bool flag2 = (nint)0 != 0;
													playerProgressService2 = null;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v21+10]");
													vaultCodeConfig4 = (VaultCodeConfig)0;
													if (flag2)
													{
														continue;
													}
													bool flag3 = !isDemo;
													playerProgressService2 = null;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v21+10]");
													vaultCodeConfig4 = (VaultCodeConfig)0;
													if (flag3)
													{
														continue;
													}
													vaultCodeConfig3 = config;
													if ((object)config != null)
													{
														List<VaultCodeConfig.FragmentHandOut> list = vaultCodeConfig3.HandOuts__BackingField;
														if (vaultCodeConfig3.HandOuts__BackingField != null)
														{
															bool flag4 = (nint)obj5 >= list._size;
															playerProgressService = null;
															if (flag4)
															{
																break;
															}
															Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
															if (obj7 != null)
															{
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ rax_v30+15]");
																bool flag5 = (nint)0 == 0;
																playerProgressService2 = null;
																vaultCodeConfig4 = (VaultCodeConfig)(object)vaultCodeConfig3.HandOuts__BackingField;
																playerProgressService = null;
																vaultCodeConfig3 = (VaultCodeConfig)(object)vaultCodeConfig3.HandOuts__BackingField;
																if (flag5)
																{
																	break;
																}
																continue;
															}
														}
													}
												}
												goto IL_05c3;
											}
											object obj8 = totalTicketCount - obj5;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ rax_v14+10]");
											object obj9 = obj8 * 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F1510");
											object obj11 = default;
											object obj10 = takenCardCount - obj11;
											int num = takenCardCount ^ obj11;
											int num2 = takenCardCount ^ obj10;
											int num3 = num & num2;
											flag6 = num3 < 0;
											flag7 = (nint)obj10 < 0;
											goto IL_061e;
										}
									}
								}
							}
						}
					}
				}
			}
			else
			{
				TicketRoom ticketRoom = room;
				if ((object)room != null && this.playerProgressService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj12 = default;
					if (obj12 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v9+48]");
						object obj13 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v9+48]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rax_v10+10]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								object obj14 = default;
								if (obj14 != null)
								{
									int num4 = ticketRoom.PaidTicketCount__BackingField;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rax_v11+24]");
									object obj15 = (nint)num4 - (nint)0;
									int num5 = ticketRoom.PaidTicketCount__BackingField;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rax_v11+24]");
									int num6 = (int)((nint)num5 ^ (nint)0);
									int num7 = ticketRoom.PaidTicketCount__BackingField ^ obj15;
									int num8 = num6 & num7;
									flag6 = num8 < 0;
									flag7 = (nint)obj15 < 0;
									goto IL_061e;
								}
							}
						}
					}
				}
			}
			goto IL_05c3;
		}
		return true;
		IL_061e:
		return flag7 == flag6;
		IL_05c3:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void HandOutNextCodeTicketOnNextTake()
	{
		isNextTakeForced = true;
	}
}
