using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketPrint : MonoBehaviour, IInjectable
{
	private TicketPrintSpot[] spots;

	private int matchCount = 4;

	private TicketTierStamp stamp;

	private readonly List<TicketTierId> symbols;

	private readonly List<TicketTierId> fillerCandidates;

	private readonly List<int> remainingSpots;

	private readonly HashSet<object> printHiders;

	private TicketTiersConfig tiersConfig;

	private ScratchConfig scratchConfig;

	private Ticket ticket;

	private Rect[] spotFoilRects;

	private bool[] foundSpots;

	private readonly List<Renderer> printRenderers;

	private Action<TicketPrintSpot, int> m_OnSymbolFound;

	public IReadOnlyList<TicketTierId> Symbols => symbols;

	public int MatchCount => matchCount;

	public bool IsPrintHidden
	{
		get
		{
			//IL_00c2: Expected I4, but got Obj
			HashSet<object> hashSet = printHiders;
			if (printHiders != null)
			{
				int num = hashSet._count ^ hashSet._count;
				int num2 = hashSet._count & num;
				bool flag = num2 < 0;
				bool flag2 = hashSet._count < 0;
				bool flag3 = hashSet._count == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsEverySymbolFound
	{
		get
		{
			//IL_0032: Expected Obj, but got I4
			//IL_003b: Expected Obj, but got I4
			//IL_00c1: Expected I4, but got Obj
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			if (foundSpots != null)
			{
				bool[] array = foundSpots;
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					if ((nint)obj2 < array.Length)
					{
						if ((nint)obj2 < array.Length)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ r8_v3+20+v11 @ rdx_v2 (System.Boolean[])]");
							if ((nint)0 == 0)
							{
								break;
							}
							obj2++;
							obj++;
							continue;
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
						return (byte)(int)ex != 0;
					}
					return true;
				}
			}
			return false;
		}
	}

	private Ticket Ticket
	{
		get
		{
			if ((bool)ticket)
			{
				return ticket;
			}
			return ticket = GetComponentInParent<Ticket>();
		}
	}

	private ScratchSurface Surface
	{
		get
		{
			Ticket ticket = Ticket;
			if ((object)ticket != null)
			{
				return ticket.ScratchSurface__BackingField;
			}
			return (ScratchSurface)(object)new NullReferenceException();
		}
	}

	public event Action<TicketPrintSpot, int> OnSymbolFound
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSymbolFound;
			Action<TicketPrintSpot, int> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<TicketPrintSpot, int> onSymbolFound;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSymbolFound = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketPrintSpot, int>);
					onSymbolFound = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSymbolFound;
				Delegate obj3;
				if ((object)obj == this.m_OnSymbolFound)
				{
					this.m_OnSymbolFound = onSymbolFound;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSymbolFound;
				}
				object obj4 = this + 136;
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
			Delegate obj = this.m_OnSymbolFound;
			Action<TicketPrintSpot, int> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<TicketPrintSpot, int> onSymbolFound;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSymbolFound = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketPrintSpot, int>);
					onSymbolFound = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSymbolFound;
				Delegate obj3;
				if ((object)obj == this.m_OnSymbolFound)
				{
					this.m_OnSymbolFound = onSymbolFound;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSymbolFound;
				}
				object obj4 = this + 136;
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

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ScratchConfig scratchConfig = default;
		this.scratchConfig = scratchConfig;
	}

	private void OnEnable()
	{
		Ticket ticket = Ticket;
		ScratchSurface.ScratchedHandler value = FindUncoveredSymbols;
		ticket.ScratchSurface__BackingField.OnScratched += value;
		Ticket ticket2 = Ticket;
		Action value2 = ShowResult;
		ticket2.ScratchSurface__BackingField.OnRevealed += value2;
		Action value3 = RefreshPrintRenderers;
		stamp.OnLetteringChanged += value3;
		RefreshPrintRenderers();
	}

	private void OnDisable()
	{
		Ticket ticket = Ticket;
		ScratchSurface.ScratchedHandler value = FindUncoveredSymbols;
		ticket.ScratchSurface__BackingField.OnScratched -= value;
		Ticket ticket2 = Ticket;
		Action value2 = ShowResult;
		ticket2.ScratchSurface__BackingField.OnRevealed -= value2;
		Action value3 = RefreshPrintRenderers;
		stamp.OnLetteringChanged -= value3;
	}

	private void RefreshPrintRenderers()
	{
		//IL_0124: Expected Obj, but got I4
		//IL_012d: Expected Obj, but got I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		GetComponentsInChildren(includeInactive: true, printRenderers);
		List<Renderer> list = printRenderers;
		object obj = 0;
		object obj2 = 0;
		Renderer renderer = default;
		while ((nint)obj2 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			HashSet<object> hashSet = printHiders;
			int num = hashSet._count ^ hashSet._count;
			int num2 = hashSet._count & num;
			bool flag = num2 < 0;
			bool flag2 = hashSet._count < 0;
			bool flag3 = hashSet._count == 0;
			bool flag4 = flag2 == flag;
			bool flag5 = !flag3;
			bool forceRenderingOff = flag5 & flag4;
			renderer.forceRenderingOff = forceRenderingOff;
			list = printRenderers;
			obj++;
			obj2 = obj;
		}
	}

	private void Start()
	{
		//IL_0075: Expected Obj, but got I4
		//IL_00ef: Expected Obj, but got I
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		List<TicketTierId> list = symbols;
		TicketPrintSpot[] array = spots;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rcx_v2 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
		if ((nint)0 != array.Length)
		{
			Ticket ticket = Ticket;
			ComposeSymbols(ticket.Tier__BackingField);
		}
		TicketPrintSpot[] array2 = spots;
		object obj = 32;
		int num = 0;
		TicketTierId configId = default;
		TicketTierId symbol = default;
		for (int num2 = 0; num2 < array2.Length; num2 = num)
		{
			TicketPrintSpot[] array3 = spots;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(configId);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r15_v4+v108 @ rax_v20 (GameScripts.Tickets.TicketPrintSpot[])]");
			((TicketPrintSpot)0).Print(symbol, config.Symbol__BackingField);
			array2 = spots;
			num++;
			obj += 8;
		}
		MeasureSpots();
		Ticket ticket2 = Ticket;
		ScratchSurface scratchSurface = ticket2.ScratchSurface__BackingField;
		if (!scratchSurface.IsRevealed__BackingField)
		{
			TicketPrintSpot[] array4 = spots;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			bool flag2;
			do
			{
				if (num5 < array4.Length)
				{
					bool[] array5 = foundSpots;
					bool flag = IsSpotUncovered(num4);
					array5[num3] = flag;
					num4++;
					array4 = spots;
					num3++;
					flag2 = spots != null;
					num5 = num4;
					continue;
				}
				return;
			}
			while (flag2);
			throw new NullReferenceException();
		}
		ShowResult();
	}

	public void HidePrint(object source)
	{
		bool flag = printHiders.Add(source);
		RefreshPrintRenderers();
	}

	public void ShowPrint(object source)
	{
		if (((HashSet<System.__Canon>)(object)printHiders).Remove((System.__Canon)source))
		{
			HashSet<object> hashSet = printHiders;
			if (hashSet._count <= 0)
			{
				RefreshPrintRenderers();
			}
		}
	}

	public void Remove()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	public void RestoreSymbols(IReadOnlyList<TicketTierId> savedSymbols)
	{
		//IL_0027: Expected Obj, but got I4
		//IL_0030: Expected Obj, but got I4
		//IL_032f: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00c5: Expected I, but got Obj
		//IL_0206: Expected Obj, but got I
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0107: Expected Obj, but got I
		//IL_0110: Expected Obj, but got I4
		//IL_0189: Expected Obj, but got I
		//IL_0249: Expected Obj, but got I
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected Obj, but got Unknown
		//IL_027f: Expected Obj, but got I
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		List<TicketTierId> list = symbols;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rdx_v1 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum item = default;
		while (true)
		{
			nint num = (nint)savedSymbols;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketTiers.TicketTierId>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketTiers.TicketTierId>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r8_v15+v186 @ rax_v26*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketTierId>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketTiers.TicketTierId>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r8_v15+8+v286 @ rcx_v21*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0094;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v283 @ rax_v5] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			nint num2 = (nint)savedSymbols;
			List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list2 = (List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)symbols;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketTiers.TicketTierId>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0147;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketTiers.TicketTierId>>)+90]");
			object obj12 = 0;
			object obj13 = 0;
			while (true)
			{
				object obj14 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r8_v12+v322 @ rcx_v14*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketTierId>))
				{
					break;
				}
				obj13++;
				object obj15 = obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketTiers.TicketTierId>>)+126]");
				if ((nint)obj15 < 0)
				{
					continue;
				}
				goto IL_0147;
			}
			object obj16 = obj13 + obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r8_v12+8+v378 @ rcx_v16*8]");
			object obj17 = (nint)0 + (nint)19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num2;
			goto IL_0156;
			IL_0147:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0156;
			IL_0156:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v375 @ rax_v8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v5 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v5 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
			object obj20 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v5 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r8_v7+18]");
			if (num3 >= 0)
			{
				list2.AddWithResize(item);
				obj2++;
				obj = obj2;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v5 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
				object obj21 = (nint)0 + (nint)1;
				obj2++;
				obj = obj2;
			}
			continue;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
		}
	}

	public int GetFoundCount(TicketTierId symbol)
	{
		//IL_01a1: Expected I4, but got Obj
		//IL_0065: Expected Obj, but got I4
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_00c3: Expected Obj, but got I
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		if (foundSpots != null)
		{
			TicketPrintSpot[] array = spots;
			if (spots != null)
			{
				bool[] array2 = foundSpots;
				TicketPrintSpot[] array3 = spots;
				object obj = 32;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				while (true)
				{
					if (num2 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3 (System.Int32)+20+v36 @ r11_v3 (System.Boolean[])]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v3 (GameScripts.Tickets.TicketPrintSpot[])+v44 @ rdx_v3]");
							TicketPrintSpot ticketPrintSpot = (TicketPrintSpot)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v3 (GameScripts.Tickets.TicketPrintSpot[])+v44 @ rdx_v3]");
							if ((nint)0 == 0)
							{
								break;
							}
							if (ticketPrintSpot.Symbol__BackingField == symbol)
							{
								num4++;
								num3++;
								num++;
								obj += 8;
								num2 = num3;
								continue;
							}
						}
						num3++;
						num++;
						obj += 8;
						num2 = num3;
						continue;
					}
					return num4;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		return 0;
	}

	private void PrintSymbols()
	{
		//IL_0075: Expected Obj, but got I4
		//IL_007e: Expected Obj, but got I4
		//IL_0087: Expected Obj, but got I4
		//IL_00ef: Expected Obj, but got I
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		List<TicketTierId> list = symbols;
		TicketPrintSpot[] array = spots;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rcx_v2 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
		if ((nint)0 != array.Length)
		{
			Ticket ticket = Ticket;
			ComposeSymbols(ticket.Tier__BackingField);
		}
		TicketPrintSpot[] array2 = spots;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		TicketTierId configId = default;
		TicketTierId symbol = default;
		while ((nint)obj3 < array2.Length)
		{
			TicketPrintSpot[] array3 = spots;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(configId);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r14_v4+v96 @ rax_v11 (GameScripts.Tickets.TicketPrintSpot[])]");
			((TicketPrintSpot)0).Print(symbol, config.Symbol__BackingField);
			array2 = spots;
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	private void ComposeSymbols(TicketTierId tier)
	{
		//IL_003b: Expected Obj, but got I4
		//IL_006d: Expected Obj, but got I
		//IL_00c7: Expected Obj, but got I
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected Obj, but got Unknown
		//IL_01ae: Expected Obj, but got I
		//IL_0208: Expected Obj, but got I
		List<TicketTierId> list = symbols;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v2 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		bool flag = matchCount <= 0;
		object obj = 0;
		if (!flag)
		{
			do
			{
				List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list2 = (List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)symbols;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r8_v4+18]");
				if (num >= 0)
				{
					list2.AddWithResize((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)tier);
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
					object obj3 = (nint)0 + (nint)1;
				}
				obj++;
			}
			while ((nint)obj < matchCount);
		}
		float value = UnityEngine.Random.value;
		TicketTiersConfig ticketTiersConfig = tiersConfig;
		if (ticketTiersConfig.NearMissChance__BackingField > value)
		{
			AddNearMiss(tier);
		}
		List<TicketTierId> list3 = symbols;
		List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list4;
		while (true)
		{
			TicketPrintSpot[] array = spots;
			list4 = (List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)symbols;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v11 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
			if ((nint)0 >= (nint)array.Length)
			{
				break;
			}
			TicketTierId item = PickFiller(tier);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rbp_v4 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rbp_v4 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rbp_v4 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rdx_v18+18]");
			if (num2 >= 0)
			{
				list4.AddWithResize((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)item);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rbp_v4 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
				object obj5 = (nint)0 + (nint)1;
			}
			list3 = symbols;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rbp_v4 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
		int num3 = (int)(-1);
		if (num3 > 0)
		{
			do
			{
				int maxExclusive = num3 + 1;
				int index = UnityEngine.Random.Range(0, maxExclusive);
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum value2 = list4.get_Item(index);
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum value3 = list4.get_Item(num3);
				list4.set_Item(num3, value2);
				list4.set_Item(index, value3);
				num3--;
			}
			while (num3 > 0);
		}
	}

	private unsafe void AddNearMiss(TicketTierId tier)
	{
		//IL_007d: Expected Obj, but got I
		//IL_00ad: Expected I, but got Obj
		//IL_0324: Expected Obj, but got Ref
		//IL_0177: Expected Obj, but got I4
		//IL_0192: Expected Obj, but got I4
		//IL_01ed: Expected Obj, but got I
		//IL_01fd: Expected Obj, but got I
		//IL_0279: Expected Obj, but got I
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected Obj, but got Unknown
		//IL_035d: Expected Obj, but got I4
		Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig> dictionary = (Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>)(object)fillerCandidates;
		if (fillerCandidates != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v5 (System.Collections.Generic.Dictionary`2<GameScripts.TicketTiers.TicketTierId, GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig>)+1C]");
			_ = (nint)0 + (nint)1;
			_ = 0;
			TicketTiersConfig ticketTiersConfig = tiersConfig;
			if ((object)tiersConfig != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v11 (GameScripts.TicketTiers.TicketTiersConfig)+18]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v11 (GameScripts.TicketTiers.TicketTiersConfig)+18]");
					Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>.KeyCollection keys = ((Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>)0).Keys;
					if (keys != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BB4C60");
						nint num = unchecked((nint)null);
						object obj = default;
						TicketTierId ticketTierId = default;
						while (true)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1817384C0");
							if (obj == null)
							{
								break;
							}
							if (ticketTierId > tier)
							{
								if (fillerCandidates == null)
								{
									throw new NullReferenceException();
								}
								fillerCandidates.Add(ticketTierId);
								num = 0;
							}
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						List<TicketTierId> list = fillerCandidates;
						bool flag = fillerCandidates == null;
						object obj2 = default;
						dictionary = (Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>)(&obj2);
						if (!flag)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v17 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
							if ((nint)0 == 0)
							{
								return;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v17 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
							int num2 = UnityEngine.Random.Range(0, 0);
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
							object obj3 = matchCount - 1;
							bool flag2 = (nint)obj3 <= 0;
							object obj4 = 0;
							if (flag2)
							{
								return;
							}
							Unity.IL2CPP.Metadata.__Il2CppInt32Enum item = default;
							while (true)
							{
								List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list2 = (List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)symbols;
								if (symbols == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v17 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]");
								_ = (nint)0 + (nint)1;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v17 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
								object obj5 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v17 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
								object obj6 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v17 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
								if ((nint)0 == 0)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v17 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
								nint num3 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r8_v10+18]");
								if (num3 >= 0)
								{
									((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)symbols).AddWithResize(item);
								}
								else
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v17 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
									object obj7 = (nint)0 + (nint)1;
								}
								obj4++;
								object obj8 = matchCount - 1;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
								{
									return;
								}
							}
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private unsafe TicketTierId PickFiller(TicketTierId tier)
	{
		//IL_007d: Expected Obj, but got I
		//IL_00ad: Expected I, but got Obj
		//IL_02b0: Expected Obj, but got Ref
		//IL_00db: Expected Obj, but got I4
		//IL_00e8: Expected Obj, but got I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_0155: Expected Obj, but got I4
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_0196: Expected I, but got Obj
		Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig> dictionary = (Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>)(object)fillerCandidates;
		if (fillerCandidates != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.TicketTiers.TicketTierId, GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig>)+1C]");
			_ = (nint)0 + (nint)1;
			_ = 0;
			TicketTiersConfig ticketTiersConfig = tiersConfig;
			if ((object)tiersConfig != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rax_v9 (GameScripts.TicketTiers.TicketTiersConfig)+18]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rax_v9 (GameScripts.TicketTiers.TicketTiersConfig)+18]");
					Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>.KeyCollection keys = ((Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>)0).Keys;
					if (keys != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BB4C60");
						nint num = unchecked((nint)null);
						object obj = default;
						TicketTierId ticketTierId = default;
						while (true)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1817384C0");
							if (obj == null)
							{
								break;
							}
							if (ticketTierId == tier)
							{
								continue;
							}
							object obj2 = ticketTierId - tier;
							object obj3 = ticketTierId ^ tier;
							object obj4 = ticketTierId ^ obj2;
							object obj5 = obj3 & obj4;
							bool flag = (nint)obj5 < 0;
							bool flag2 = (nint)obj2 < 0;
							bool flag3 = obj2 == null;
							bool flag4 = flag2 == flag;
							bool flag5 = !flag3;
							object obj6 = flag5 & flag4;
							object obj7 = obj6 + 1;
							object obj8 = matchCount - obj7;
							int num2 = CountPrinted(ticketTierId);
							bool flag6 = num2 >= (nint)obj8;
							num = unchecked((nint)null);
							if (!flag6)
							{
								if (fillerCandidates == null)
								{
									throw new NullReferenceException();
								}
								fillerCandidates.Add(ticketTierId);
								num = 0;
							}
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						List<TicketTierId> list = fillerCandidates;
						bool flag7 = fillerCandidates == null;
						object obj9 = default;
						dictionary = (Dictionary<TicketTierId, TicketTiersConfig.TicketTierConfig>)(&obj9);
						if (!flag7)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v4 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
							int num3 = UnityEngine.Random.Range(0, 0);
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
							TicketTierId result = default;
							return result;
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private int CountPrinted(TicketTierId symbol)
	{
		//IL_00e3: Expected I4, but got Obj
		List<TicketTierId> list = symbols;
		if (symbols != null)
		{
			List<TicketTierId> list2 = symbols;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			object obj = default;
			while (true)
			{
				int num4 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v4 (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
				if ((nint)num4 < (nint)0)
				{
					if (list2 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
					bool flag = (nint)obj == (nint)symbol;
					int num5 = num3 + 1;
					if (!flag)
					{
						num5 = num3;
					}
					num2++;
					list2 = symbols;
					if (symbols == null)
					{
						break;
					}
					num = num2;
					num3 = num5;
					list = symbols;
					continue;
				}
				return num3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private static void Shuffle(List<TicketTierId> list)
	{
		//IL_0016: Expected Obj, but got I
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [list @ rcx (System.Collections.Generic.List`1<GameScripts.TicketTiers.TicketTierId>)+18]");
		object obj = -1;
		if ((nint)obj > 0)
		{
			do
			{
				int maxExclusive = obj + 1;
				int num = UnityEngine.Random.Range(0, maxExclusive);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C78240");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C78240");
				obj--;
			}
			while ((nint)obj > 0);
		}
	}

	private unsafe void MeasureSpots()
	{
		//IL_0068: Expected Obj, but got I4
		//IL_0071: Expected Obj, but got I4
		//IL_007a: Expected Obj, but got I4
		//IL_0083: Expected Obj, but got I4
		//IL_025b: Expected Obj, but got I
		//IL_00f9: Expected VT, but got Ref
		//IL_0133: Expected Obj, but got I
		//IL_016e: Expected VT, but got Ref
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected Obj, but got Unknown
		TicketPrintSpot[] array = spots;
		Rect[] array2 = new Rect[array.Length];
		spotFoilRects = array2;
		TicketPrintSpot[] array3 = spots;
		bool[] array4 = new bool[array3.Length];
		foundSpots = array4;
		TicketPrintSpot[] array5 = spots;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		float z = default;
		float x = default;
		object obj5 = default;
		float x2 = default;
		while ((nint)obj4 < array5.Length)
		{
			TicketPrintSpot[] array6 = spots;
			Rect[] array7 = spotFoilRects;
			Ticket ticket = Ticket;
			ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r12_v4+v211 @ rax_v12 (GameScripts.Tickets.TicketPrintSpot[])]");
			Transform transform = ((Component)0).transform;
			Vector3 vector = transform.TransformPoint(-0.5f, -0.5f, z);
			float num = scratchSurface.foilArea.InverseTransformPoint((Vector3)(&x)).x + 0.5f;
			float num2 = (float)obj5 + 0.5f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r12_v4+v211 @ rax_v12 (GameScripts.Tickets.TicketPrintSpot[])]");
			Transform transform2 = ((Component)0).transform;
			Vector3 vector2 = transform2.TransformPoint(0.5f, 0.5f, z);
			float num3 = scratchSurface.foilArea.InverseTransformPoint((Vector3)(&x2)).x + 0.5f;
			float num4 = (float)obj5 + 0.5f;
			if (num3 > num)
			{
				float num5 = num;
			}
			else
			{
				float num5 = num3;
			}
			if (num4 > num2)
			{
			}
			if (num > num3 && !(num2 > num4))
			{
				/*Error: End of method reached without returning.*/;
			}
			obj3++;
			obj += 8;
			array5 = spots;
			obj2 += 16;
			x2 = vector2.x;
			x = vector.x;
			obj4 = obj3;
		}
	}

	private void ShowWhatIsAlreadyUncovered()
	{
		Ticket ticket = Ticket;
		ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
		if (!scratchSurface.IsRevealed__BackingField)
		{
			TicketPrintSpot[] array = spots;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (num2 < array.Length)
			{
				bool[] array2 = foundSpots;
				bool flag = IsSpotUncovered(num3);
				array2[num] = flag;
				num3++;
				array = spots;
				num++;
				num2 = num3;
			}
		}
		else
		{
			ShowResult();
		}
	}

	private bool IsSpotUncovered(int spotIndex)
	{
		//IL_00d3: Expected I4, but got Obj
		Ticket ticket = Ticket;
		Rect[] array = spotFoilRects;
		if (spotIndex < array.Length)
		{
			Rect[] array2 = spotFoilRects;
			if (spotIndex < array2.Length)
			{
				Vector2 vector = default;
				float uncoveredShare = ticket.ScratchSurface__BackingField.GetUncoveredShare(vector, vector);
				ScratchConfig scratchConfig = this.scratchConfig;
				bool flag = uncoveredShare < scratchConfig.SpotRevealThreshold__BackingField;
				return !flag;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	private void FindUncoveredSymbols(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
	{
		TicketPrintSpot[] array = spots;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (num2 < array.Length)
		{
			Ticket ticket = Ticket;
			ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
			if (!scratchSurface.IsRevealed__BackingField)
			{
				bool[] array2 = foundSpots;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rsi_v4 (System.Int32)+20+v91 @ rax_v10 (System.Boolean[])]");
				if ((nint)0 == 0 && IsSpotUncovered(num3))
				{
					FindSymbol(num3);
				}
				array = spots;
				num3++;
				num++;
				num2 = num3;
				continue;
			}
			break;
		}
	}

	private void FindRemainingSymbols()
	{
		List<int> list = remainingSpots;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rcx_v2 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		bool[] array = foundSpots;
		int num = 0;
		int num2 = 0;
		for (int num3 = 0; num3 < array.Length; num3 = num2)
		{
			bool[] array2 = foundSpots;
			if (!array2[num])
			{
				array2[num] = true;
				remainingSpots.Add(num2);
			}
			array = foundSpots;
			num2++;
			num++;
		}
		List<int> list2 = remainingSpots;
		int num4 = 0;
		int num5 = 0;
		bool flag;
		do
		{
			int num6 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num6 < (nint)0)
			{
				TicketPrintSpot[] array3 = spots;
				int num7 = remainingSpots.get_Item(num4);
				Action<TicketPrintSpot, int> onSymbolFound = this.m_OnSymbolFound;
				if (this.m_OnSymbolFound != null)
				{
					TicketPrintSpot ticketPrintSpot = array3[num7];
					int foundCount = GetFoundCount(ticketPrintSpot.Symbol__BackingField);
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v81 @ rbp_v7 (System.Action`2<GameScripts.Tickets.TicketPrintSpot, System.Int32>)+18] (should have been resolved before IL gen)");
				}
				list2 = remainingSpots;
				num4++;
				flag = remainingSpots != null;
				num5 = num4;
				continue;
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private void FindSymbol(int spotIndex)
	{
		//IL_0098: Expected Obj, but got I4
		//IL_00a1: Expected Obj, but got I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		bool[] array = foundSpots;
		_ = 1;
		TicketPrintSpot[] array2 = spots;
		Action<TicketPrintSpot, int> onSymbolFound = this.m_OnSymbolFound;
		if (this.m_OnSymbolFound != null)
		{
			TicketPrintSpot ticketPrintSpot = array2[spotIndex];
			int foundCount = GetFoundCount(ticketPrintSpot.Symbol__BackingField);
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v43 @ rdi_v3 (System.Action`2<GameScripts.Tickets.TicketPrintSpot, System.Int32>)+18] (should have been resolved before IL gen)");
		}
		if (foundSpots == null)
		{
			return;
		}
		bool[] array3 = foundSpots;
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			if ((nint)obj2 < array3.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rdx_v6+20+v123 @ rax_v8 (System.Boolean[])]");
				if ((nint)0 != 0)
				{
					obj2++;
					obj++;
					continue;
				}
				break;
			}
			Ticket ticket = Ticket;
			ticket.ScratchSurface__BackingField.Reveal();
			break;
		}
	}

	private unsafe void ShowResult()
	{
		//IL_01d6: Expected Obj, but got I4
		//IL_020d: Expected Obj, but got I
		//IL_02da: Expected VT, but got Ref
		//IL_02da: Expected Obj, but got I
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected Obj, but got Unknown
		//IL_02b3: Expected Obj, but got I
		List<int> list = remainingSpots;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rcx_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		bool[] array = foundSpots;
		int num = 0;
		int num2 = 0;
		for (int num3 = 0; num3 < array.Length; num3 = num2)
		{
			bool[] array2 = foundSpots;
			if (!array2[num])
			{
				array2[num] = true;
				remainingSpots.Add(num2);
			}
			array = foundSpots;
			num2++;
			num++;
		}
		List<int> list2 = remainingSpots;
		int num4 = 0;
		int num5 = 0;
		bool flag;
		Color color2 = default;
		do
		{
			int num6 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num6 < (nint)0)
			{
				TicketPrintSpot[] array3 = spots;
				int num7 = remainingSpots.get_Item(num4);
				Action<TicketPrintSpot, int> onSymbolFound = this.m_OnSymbolFound;
				if (this.m_OnSymbolFound != null)
				{
					TicketPrintSpot ticketPrintSpot = array3[num7];
					int foundCount = GetFoundCount(ticketPrintSpot.Symbol__BackingField);
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v95 @ r14_v8 (System.Action`2<GameScripts.Tickets.TicketPrintSpot, System.Int32>)+18] (should have been resolved before IL gen)");
				}
				list2 = remainingSpots;
				num4++;
				flag = remainingSpots != null;
				num5 = num4;
				continue;
			}
			Ticket ticket = Ticket;
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(ticket.Tier__BackingField);
			TicketPrintSpot[] array4 = spots;
			object obj = 32;
			int num8 = 0;
			int num9 = 0;
			bool flag2;
			do
			{
				if (num8 < array4.Length)
				{
					TicketPrintSpot[] array5 = spots;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r14_v5+v149 @ rax_v15 (GameScripts.Tickets.TicketPrintSpot[])]");
					object obj2 = 0;
					Ticket ticket2 = ((!this.ticket) ? (this.ticket = GetComponentInParent<Ticket>()) : this.ticket);
					TicketPrintSpot[] array6 = spots;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rcx_v15+98]");
					if ((nint)0 != (nint)ticket2.Tier__BackingField)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r14_v5+v165 @ rcx_v20 (GameScripts.Tickets.TicketPrintSpot[])]");
						((TicketPrintSpot)0).Fade();
					}
					else
					{
						Color color = config.Color__BackingField;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r14_v5+v165 @ rcx_v20 (GameScripts.Tickets.TicketPrintSpot[])]");
						((TicketPrintSpot)0).Highlight((Color)(&color2));
					}
					array4 = spots;
					num9++;
					obj += 8;
					flag2 = spots != null;
					num8 = num9;
					continue;
				}
				stamp.Show(config);
				return;
			}
			while (flag2);
			break;
		}
		while (flag);
		throw new NullReferenceException();
	}

	public TicketPrint()
	{
		List<TicketTierId> list = new List<TicketTierId>();
		symbols = list;
		fillerCandidates = new List<TicketTierId>();
		remainingSpots = new List<int>();
		printHiders = (HashSet<object>)(object)new HashSet<System.__Canon>();
		printRenderers = new List<Renderer>();
		base._002Ector();
	}
}
