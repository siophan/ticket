using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Croupiers;
using GameScripts.Currency.Common;
using GameScripts.Levels;
using GameScripts.Players;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketPiles;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Vaults;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.TicketRooms;

public class TicketRoom : MonoBehaviour, IInjectable
{
	private Level level;

	private PlayerHands playerHands;

	private Transform ticketScannersRoot;

	private CodeStand codeStand;

	private CroupierLobby croupierLobby;

	private float fallenOutHeight = -2f;

	private readonly List<TicketPile> piles;

	private readonly Dictionary<int, TicketPile> pilesById;

	private readonly Dictionary<int, TicketScanner> ticketScannersById;

	private readonly List<Ticket> ticketsInHand;

	private readonly List<Ticket> carriedTickets;

	private readonly List<Collider> riderColliders;

	private readonly List<PileTicket> openCards;

	private readonly List<PileTicket> cardsAround;

	private TicketScanner[] ticketScanners;

	private TicketPileCore pileCore;

	private IPlayerProgressService playerProgressService;

	private ILevelsService levelsService;

	private PlayerProgress restoredProgress;

	private bool IsRestored__BackingField;

	private Action m_OnRestored;

	private Action m_OnPaidTicketCountChanged;

	private int PaidTicketCount__BackingField;

	public float FallenOutHeight => fallenOutHeight;

	public IReadOnlyList<TicketPile> Piles => piles;

	public IReadOnlyList<TicketScanner> TicketScanners => ticketScanners;

	public PlayerHands PlayerHands => playerHands;

	public CodeStand CodeStand => codeStand;

	public IReadOnlyList<Collider> RiderColliders => riderColliders;

	public bool IsRestored
	{
		get
		{
			return IsRestored__BackingField;
		}
		private set
		{
			IsRestored__BackingField = value;
		}
	}

	public int TotalTicketCount
	{
		get
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected Obj, but got Unknown
			//IL_0184: Expected I4, but got Obj
			//IL_0132: Expected Obj, but got I
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Expected Obj, but got Unknown
			//IL_00e3: Expected Obj, but got I
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Expected Obj, but got Unknown
			TicketPile[] array2;
			if (Application.isPlaying)
			{
				TicketPile[] array = piles.ToArray();
				array2 = array;
			}
			else
			{
				array2 = GetComponentsInChildren<TicketPile>();
			}
			object obj = array2 + 32;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (true)
			{
				if (num2 < array2.Length)
				{
					if (num3 >= array2.Length)
					{
						break;
					}
					object obj2 = obj;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v12+98]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v12+98]");
						object obj3 = 0;
						num3++;
						int num4 = num;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rax_v15+18]");
						num = (int)((nint)num4 + (nint)0);
						obj += 8;
						num2 = num3;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v12+28]");
						int childCount = ((Transform)0).childCount;
						num += childCount;
						num3++;
						obj += 8;
						num2 = num3;
					}
					continue;
				}
				return num;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (int)ex;
		}
	}

	public int TicketsInPiles
	{
		get
		{
			int totalTicketCount = TotalTicketCount;
			int takenCardCount = TakenCardCount;
			return totalTicketCount - takenCardCount;
		}
	}

	public int PaidTicketCount
	{
		get
		{
			return PaidTicketCount__BackingField;
		}
		private set
		{
			PaidTicketCount__BackingField = value;
		}
	}

	public int TakenCardCount
	{
		get
		{
			//IL_014f: Expected I4, but got Obj
			//IL_00be: Expected Obj, but got I
			List<TicketPile> list = piles;
			bool flag = piles == null;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (!flag)
			{
				object obj = default;
				while (true)
				{
					if (num < list._size)
					{
						if (piles == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v6+40]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v6+40]");
						if ((nint)0 == 0)
						{
							break;
						}
						int num4 = num3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rax_v7+20]");
						num3 = (int)((nint)num4 + (nint)0);
						num2++;
						list = piles;
						if (piles == null)
						{
							break;
						}
						num = num2;
						continue;
					}
					return num3;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public event Action OnRestored
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnRestored;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnRestored;
				Delegate obj4;
				if ((object)obj == this.m_OnRestored)
				{
					this.m_OnRestored = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRestored;
				}
				object obj5 = this + 192;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnRestored;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnRestored;
				Delegate obj4;
				if ((object)obj == this.m_OnRestored)
				{
					this.m_OnRestored = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRestored;
				}
				object obj5 = this + 192;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnPaidTicketCountChanged
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPaidTicketCountChanged;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnPaidTicketCountChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnPaidTicketCountChanged)
				{
					this.m_OnPaidTicketCountChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPaidTicketCountChanged;
				}
				object obj5 = this + 200;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPaidTicketCountChanged;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnPaidTicketCountChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnPaidTicketCountChanged)
				{
					this.m_OnPaidTicketCountChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPaidTicketCountChanged;
				}
				object obj5 = this + 200;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, ILevelsService levelsService)
	{
		this.playerProgressService = playerProgressService;
		this.levelsService = levelsService;
	}

	private void Awake()
	{
		FindPiles();
		TicketPileCore componentInChildren = GetComponentInChildren<TicketPileCore>();
		pileCore = componentInChildren;
		FindTicketScanners();
	}

	private void Start()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_005f: Expected Obj, but got I
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		TicketScanner[] array = ticketScanners;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			TicketScanner[] array2 = ticketScanners;
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> value = CountPaidTicket;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rdi_v4+v77 @ rax_v14 (GameScripts.TicketScanners.Common.TicketScanner[])]");
			((TicketScanner)0).OnTicketPaidOut += value;
			array = ticketScanners;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
		Level level = this.level;
		if (!level.IsInitialized__BackingField)
		{
			Action value2 = RestoreFromSave;
			level.OnInitialized += value2;
		}
		else
		{
			RestoreFromSave();
		}
	}

	private void FixedUpdate()
	{
		Transform transform = base.transform;
		int num = 0;
		Ticket component = null;
		int num2 = 0;
		while (true)
		{
			int childCount = transform.childCount;
			if (num2 < childCount)
			{
				Transform transform2 = base.transform;
				Transform child = transform2.GetChild(num);
				Vector3 position = child.position;
				if (fallenOutHeight > position.y && child.TryGetComponent<Ticket>(out component))
				{
					playerHands.DropInFront(component);
				}
				num++;
				transform = base.transform;
				num2 = num;
				continue;
			}
			break;
		}
	}

	private void OnDestroy()
	{
		//IL_0037: Expected Obj, but got I4
		//IL_0040: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I4
		//IL_0088: Expected Obj, but got I
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		Action value = RestoreFromSave;
		level.OnInitialized -= value;
		StopWritingIntoProgress();
		TicketScanner[] array = ticketScanners;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			TicketScanner[] array2 = ticketScanners;
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> value2 = CountPaidTicket;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rsi_v5+v90 @ rax_v12 (GameScripts.TicketScanners.Common.TicketScanner[])]");
			((TicketScanner)0).OnTicketPaidOut -= value2;
			array = ticketScanners;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
	}

	private void FindPiles()
	{
		//IL_0154: Expected Obj, but got I4
		//IL_015d: Expected Obj, but got I4
		//IL_0166: Expected Obj, but got I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_0105: Expected Obj, but got I4
		GetComponentsInChildren(piles);
		List<TicketPile> list = piles;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		System.__Canon value = default;
		UnityEngine.Object obj4 = default;
		UnityEngine.Object context = default;
		while ((nint)obj3 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Dictionary<int, TicketPile> dictionary = pilesById;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v5+20]");
			if (!((Dictionary<int, System.__Canon>)(object)dictionary).TryAdd(0, value))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				string text = obj4.name;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Dictionary<int, TicketPile> dictionary2 = pilesById;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rax_v12+20]");
				TicketPile ticketPile = dictionary2.get_Item(0);
				string text2 = ticketPile.name;
				string message = text + " has the same id as " + text2 + "; the save would mix the two up.";
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (obj == null)
				{
					obj = 1;
				}
				Debug.LogError(message, context);
			}
			list = piles;
			obj2++;
			obj3 = obj2;
		}
	}

	private void FindTicketScanners()
	{
		//IL_0040: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I4
		//IL_0052: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I4
		//IL_007f: Expected Obj, but got I
		//IL_00a7: Expected Obj, but got I
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_00d9: Expected Obj, but got I
		//IL_00fc: Expected Obj, but got I
		//IL_01de: Expected Obj, but got I
		//IL_018b: Expected Obj, but got I4
		TicketScanner[] componentsInChildren = ticketScannersRoot.GetComponentsInChildren<TicketScanner>(includeInactive: true);
		ticketScanners = componentsInChildren;
		TicketScanner[] array = ticketScanners;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj4 < array.Length)
		{
			TicketScanner[] array2 = ticketScanners;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r14_v4+v106 @ rax_v10 (GameScripts.TicketScanners.Common.TicketScanner[])]");
			System.__Canon _Canon = (System.__Canon)0;
			Dictionary<int, TicketScanner> dictionary = ticketScannersById;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rdx_v6 (System.__Canon)+20]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r14_v4+v106 @ rax_v10 (GameScripts.TicketScanners.Common.TicketScanner[])]");
			if (!((Dictionary<int, System.__Canon>)(object)dictionary).TryAdd((int)num, (System.__Canon)0))
			{
				TicketScanner[] array3 = ticketScanners;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r14_v4+v107 @ rax_v14 (GameScripts.TicketScanners.Common.TicketScanner[])]");
				string text = ((UnityEngine.Object)0).name;
				TicketScanner[] array4 = ticketScanners;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r14_v4+v117 @ rcx_v12 (GameScripts.TicketScanners.Common.TicketScanner[])]");
				object obj5 = 0;
				Dictionary<int, TicketScanner> dictionary2 = ticketScannersById;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rdx_v10+20]");
				TicketScanner ticketScanner = dictionary2.get_Item(0);
				string text2 = ticketScanner.name;
				string message = text + " has the same id as " + text2 + "; the save would mix the two up.";
				TicketScanner[] array5 = ticketScanners;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r14_v4+v119 @ rcx_v16 (GameScripts.TicketScanners.Common.TicketScanner[])]");
				Debug.LogError(message, (UnityEngine.Object)0);
			}
			array = ticketScanners;
			obj3++;
			obj2 += 8;
			obj4 = obj3;
		}
	}

	private void FindRiders()
	{
	}

	public unsafe bool TryFindTicketScannerHoldingFewerThan(int ticketCount, Vector3 point, out TicketScanner nearest)
	{
		//IL_0322: Expected I4, but got Obj
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I
		//IL_009d: Expected Obj, but got I
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected Obj, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected Obj, but got Unknown
		//IL_00cb: Expected Obj, but got I
		//IL_00f8: Expected Obj, but got I
		//IL_012e: Expected Obj, but got I
		//IL_01b8: Expected Obj, but got I
		ref TicketScanner reference = ref *(TicketScanner*)null;
		TicketScanner[] array = ticketScanners;
		if (ticketScanners != null)
		{
			object obj = 0;
			object obj2 = 32;
			float num = 3.4028235E+38f;
			object obj3 = 0;
			object obj5 = default;
			object obj7 = default;
			while (true)
			{
				if ((nint)obj3 < array.Length)
				{
					TicketScanner[] array2 = ticketScanners;
					if (ticketScanners == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
					Behaviour behaviour = (Behaviour)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
					if (((Behaviour)0).isActiveAndEnabled)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
						if (((TicketScanner)0).IsBought)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rdi_v5 (UnityEngine.Behaviour)+60]");
							object obj4 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rdi_v5 (UnityEngine.Behaviour)+60]");
							if ((nint)0 == 0)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
							int queueCapacity = ((TicketScanner)0).QueueCapacity;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rbx_v6+18]");
							if ((nint)0 < (nint)queueCapacity)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rdi_v5 (UnityEngine.Behaviour)+60]");
								if ((nint)0 == 0)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
								if ((nint)obj5 < ticketCount)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
									Transform transform = ((Component)0).transform;
									if ((object)transform == null)
									{
										break;
									}
									Vector3 position = transform.position;
									float num2 = position.x - point.x;
									float num3 = position.z - point.z;
									object obj6 = obj7 - obj7;
									float num4 = num2 * num2;
									float num5 = num3 * num3;
									object obj8 = obj6 * obj6;
									float num6 = (float)obj8 + num4;
									float num7 = num6 + num5;
									bool flag = !(num7 < num);
									object obj9 = obj7;
									if (!flag)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r14_v3+v119 @ rdi_v4 (GameScripts.TicketScanners.Common.TicketScanner[])]");
										reference = ref *(TicketScanner*)null;
										obj9 = obj7;
										num = num7;
									}
								}
							}
						}
					}
					array = ticketScanners;
					obj++;
					obj2 += 8;
					if (ticketScanners == null)
					{
						break;
					}
					obj3 = obj;
					continue;
				}
				return nearest != null;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void CountPaidTicket(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
	{
		int num = PaidTicketCount__BackingField + 1;
		PaidTicketCount__BackingField = num;
		Action onPaidTicketCountChanged = this.m_OnPaidTicketCountChanged;
		if (this.m_OnPaidTicketCountChanged != null)
		{
			IntPtr invoke_impl = ((Delegate)onPaidTicketCountChanged).invoke_impl;
			IntPtr method = ((Delegate)onPaidTicketCountChanged).method;
			IntPtr method_code = ((Delegate)onPaidTicketCountChanged).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void CountPaidTickets(int count)
	{
		int num = PaidTicketCount__BackingField + count;
		PaidTicketCount__BackingField = num;
		Action onPaidTicketCountChanged = this.m_OnPaidTicketCountChanged;
		if (this.m_OnPaidTicketCountChanged != null)
		{
			IntPtr invoke_impl = ((Delegate)onPaidTicketCountChanged).invoke_impl;
			IntPtr method = ((Delegate)onPaidTicketCountChanged).method;
			IntPtr method_code = ((Delegate)onPaidTicketCountChanged).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private unsafe void RestoreFromSave()
	{
		//IL_0071: Expected Obj, but got I4
		//IL_007a: Expected Obj, but got I4
		//IL_0282: Expected Obj, but got I4
		//IL_041b: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I
		//IL_0121: Expected Obj, but got I4
		//IL_012a: Expected Obj, but got I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_014e: Expected Obj, but got I4
		//IL_054a: Expected Obj, but got I4
		//IL_0553: Expected Obj, but got I4
		//IL_0a18: Expected Obj, but got I
		//IL_0346: Expected Obj, but got I
		//IL_0174: Expected Obj, but got I4
		//IL_09c7: Expected Obj, but got I4
		//IL_09d0: Expected Obj, but got I4
		//IL_0996: Expected Obj, but got I
		//IL_05bc: Expected Obj, but got I4
		//IL_05c5: Expected Obj, but got I4
		//IL_05ce: Expected Obj, but got I4
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Expected VT, but got Unknown
		//IL_09ec: Expected Obj, but got I
		//IL_0a52: Expected Obj, but got I
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Expected Obj, but got Unknown
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected VT, but got Unknown
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Expected VT, but got Unknown
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Expected Ref, but got Unknown
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Expected Obj, but got Unknown
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Expected Ref, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected Obj, but got Unknown
		//IL_0212: Expected Obj, but got I
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_0755: Expected F4, but got I
		//IL_06e9: Expected Obj, but got I
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Expected Obj, but got Unknown
		//IL_03eb: Expected Obj, but got I
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected Obj, but got Unknown
		//IL_0677: Expected I4, but got Obj
		//IL_079f: Expected Obj, but got I4
		//IL_07a8: Expected Obj, but got I4
		//IL_07b1: Expected Obj, but got I4
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Expected Obj, but got Unknown
		//IL_06c0: Expected Obj, but got I4
		//IL_085d: Expected Obj, but got I4
		//IL_0866: Expected Obj, but got I4
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Expected Obj, but got Unknown
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Expected Obj, but got Unknown
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Expected Obj, but got Unknown
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		PlayerProgress playerProgress = default;
		restoredProgress = playerProgress;
		PlayerProgress playerProgress2 = restoredProgress;
		Level level = this.level;
		TicketRoomsData ticketRoomsData = playerProgress2.TicketRooms__BackingField;
		LevelConfig levelConfig = level.Config__BackingField;
		List<TicketRoomData> list = ticketRoomsData.Rooms__BackingField;
		object obj = 0;
		object obj2 = 0;
		object obj6;
		while (true)
		{
			if ((nint)obj2 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				list = ticketRoomsData.Rooms__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rax_v101+10]");
				if ((nint)0 != (nint)levelConfig.Id__BackingField)
				{
					obj++;
					obj2 = obj;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				List<TicketPile> list2 = piles;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+30]");
				object obj3 = 0;
				_ = 0;
				object obj4 = 0;
				object obj5 = 0;
				while (true)
				{
					bool flag = (nint)obj5 >= list2._size;
					obj6 = 1;
					if (flag)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					object obj7 = 0;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ r14_v28+18]");
						object obj8 = 0;
						object obj9 = obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rax_v108+18]");
						if ((nint)obj9 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ rax_v114+10]");
							nint num = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rax_v106+20]");
							if (num != 0)
							{
								obj7++;
								continue;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+38]");
							object obj10 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ rax_v117+30]");
							if ((nint)0 == 0)
							{
								break;
							}
						}
						else
						{
							_ = 0;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						_ = 1;
						break;
					}
					list2 = piles;
					obj4++;
					obj5 = obj4;
				}
				break;
			}
			_ = 0;
			obj6 = 0;
			break;
		}
		if (pileCore != null)
		{
			pileCore.FindCardsOnCone();
		}
		object obj12 = default;
		if (obj6 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+30]");
			object obj11 = 0;
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+39]");
			if ((nint)0 != 0)
			{
				Player component = playerHands.GetComponent<Player>();
				PlayerMovement movement = component.Movement;
				Transform transform = base.transform;
				Vector3 position = (Vector3)(obj12 - 80);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+44]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+3C]");
				_ = 0;
				Vector3 vector = transform.TransformPoint(position);
				_ = vector.z;
				Transform transform2 = component.transform;
				Quaternion rotation = transform2.rotation;
				Quaternion rotation2 = (Quaternion)(obj12 - 64);
				_ = vector.x;
				Vector3 position2 = (Vector3)(obj12 - 80);
				_ = rotation.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+20]");
				_ = 0;
				movement.TeleportTo(position2, rotation2);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+14]");
			PaidTicketCount__BackingField = 0;
			object obj13 = 0;
			object obj14 = 0;
			TicketData data = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+20]");
				object obj15 = 0;
				object obj16 = obj14;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v605 @ rax_v24+18]");
				if ((nint)obj16 >= 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				RestoreTicket(data);
				obj13++;
				obj14 = obj13;
			}
			object obj17 = 0;
			object obj18 = 0;
			object obj19 = 0;
			TicketPileData data2 = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+18]");
				object obj20 = 0;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v606 @ rax_v26+18]");
				if ((nint)obj21 >= 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				ref System.__Canon value = ref *(System.__Canon*)(obj12 + 56);
				Dictionary<int, TicketPile> dictionary = pilesById;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rax_v47+10]");
				if (!((Dictionary<int, System.__Canon>)(object)dictionary).TryGetValue(0, out value))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					object obj22 = obj12 + 32;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v499 @ rax_v51+10]");
					_ = 0;
					object arg = (int)obj22;
					string message = $"The save holds pile {arg}, which is no longer in the level.";
					if (obj17 == null)
					{
						obj17 = 1;
					}
					Debug.LogWarning(message, this);
					obj18++;
					obj19 = obj18;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+38]");
					((TicketPile)0).RestoreSaveData(data2);
					obj18++;
					obj19 = obj18;
				}
			}
			if (pileCore != null)
			{
				TicketPileCore ticketPileCore = pileCore;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+34]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+30]");
				ticketPileCore.RestoreSunkDepth(num2, 0);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r15_v10+38]");
			if ((nint)0 == 0)
			{
				Physics.SyncTransforms();
				List<TicketPile> list3 = piles;
				object obj23 = 0;
				object obj24 = 0;
				object obj25 = 0;
				TicketPile ticketPile = default;
				while ((nint)obj25 < list3._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					int num3 = ticketPile.ReturnBuriedMadeCards();
					obj24 += num3;
					obj23++;
					list3 = piles;
					obj25 = obj23;
				}
				if (obj24 != null)
				{
					List<TicketPile> list4 = piles;
					object obj26 = 0;
					object obj27 = 0;
					TicketPile ticketPile2 = default;
					while ((nint)obj27 < list4._size)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						ticketPile2.WakePouredCardsLeftHanging();
						list4 = piles;
						obj26++;
						bool flag2 = piles != null;
						obj27 = obj26;
						if (!flag2)
						{
							throw new NullReferenceException();
						}
					}
				}
			}
		}
		if (pileCore != null)
		{
			pileCore.ReturnCardsToCone();
		}
		if (obj6 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+30]");
			object obj28 = 0;
			_ = 0;
			object obj29 = 0;
			object obj30 = 0;
			TicketPileData data3 = default;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v905 @ rbx_v26+18]");
				object obj31 = 0;
				object obj32 = obj30;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v918 @ rax_v90+18]");
				if ((nint)obj32 >= 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				ref System.__Canon value2 = ref *(System.__Canon*)(obj12 + 32);
				Dictionary<int, TicketPile> dictionary2 = pilesById;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v919 @ rax_v91+10]");
				if (((Dictionary<int, System.__Canon>)(object)dictionary2).TryGetValue(0, out value2))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+20]");
					((TicketPile)0).WakeCardsFallingIn(data3);
				}
				obj29++;
				obj30 = obj29;
			}
		}
		Action action = WriteIntoProgress;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<Level> action2 = SaveAsLevelUnloads;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action onRestored = this.m_OnRestored;
		IsRestored__BackingField = true;
		if (this.m_OnRestored != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1540.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void FindPilesThatJoinedLate(TicketRoomData room)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_0039: Expected Obj, but got I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		List<TicketPile> list = piles;
		object obj = 0;
		object obj2 = 0;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = 0;
			while (true)
			{
				List<TicketPileData> list2 = room.Piles__BackingField;
				if ((nint)obj3 < list2._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ rax_v11+10]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ rax_v3+20]");
					if (num != 0)
					{
						obj3++;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ stack_8_v7+30]");
					if ((nint)0 == 0)
					{
						break;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				_ = 1;
				break;
			}
			list = piles;
			obj2++;
			obj = obj2;
		}
	}

	private unsafe static bool TryFindSavedPile(TicketRoomData room, int pileId, out TicketPileData savedPile)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_0154: Expected I4, but got Obj
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		bool flag = room == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				List<TicketPileData> list = room.Piles__BackingField;
				if (room.Piles__BackingField == null)
				{
					break;
				}
				ref TicketPileData reference;
				if ((nint)obj < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v8+10]");
					if ((nint)0 != pileId)
					{
						obj2++;
						obj = obj2;
						continue;
					}
					if (room.Piles__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					reference = ref *(TicketPileData*)obj4;
					return true;
				}
				reference = ref *(TicketPileData*)null;
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void WakeCardsFallingInSave(TicketRoomData room)
	{
		//IL_00b6: Expected Obj, but got I4
		//IL_00bf: Expected Obj, but got I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		TicketPileData data = default;
		while (true)
		{
			List<TicketPileData> list = room.Piles__BackingField;
			if ((nint)obj2 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Dictionary<int, TicketPile> dictionary = pilesById;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v4+10]");
				if (((Dictionary<int, System.__Canon>)(object)dictionary).TryGetValue(0, out System.__Canon value))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					((TicketPile)(object)value).WakeCardsFallingIn(data);
				}
				obj++;
				obj2 = obj;
				continue;
			}
			break;
		}
	}

	private unsafe void Restore(TicketRoomData room)
	{
		//IL_00bc: Expected Obj, but got I4
		//IL_00c5: Expected Obj, but got I4
		//IL_012b: Expected Obj, but got I4
		//IL_0134: Expected Obj, but got I4
		//IL_013d: Expected Obj, but got I4
		//IL_0065: Expected VT, but got Ref
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_009f: Expected VT, but got Ref
		//IL_009f: Expected VT, but got Ref
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_01ba: Expected I4, but got Obj
		//IL_02d1: Expected Obj, but got I4
		//IL_02da: Expected Obj, but got I4
		//IL_02e3: Expected Obj, but got I4
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected Obj, but got Unknown
		//IL_0462: Expected Obj, but got I
		//IL_0203: Expected Obj, but got I4
		//IL_03ac: Expected Obj, but got I4
		//IL_03b5: Expected Obj, but got I4
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected Obj, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected Obj, but got Unknown
		if (room.HasPlayerPosition__BackingField)
		{
			Player component = playerHands.GetComponent<Player>();
			PlayerMovement movement = component.Movement;
			Transform transform = base.transform;
			Vector3 vector2 = default;
			Vector3 vector = transform.TransformPoint((Vector3)(&vector2));
			Transform transform2 = component.transform;
			Quaternion rotation = transform2.rotation;
			object obj = default;
			movement.TeleportTo((Vector3)(&vector2), (Quaternion)(&obj));
		}
		PaidTicketCount__BackingField = room.PaidTicketCount__BackingField;
		object obj2 = 0;
		object obj3 = 0;
		TicketData data = default;
		while (true)
		{
			List<TicketData> list = room.Tickets__BackingField;
			if ((nint)obj3 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			RestoreTicket(data);
			obj2++;
			obj3 = obj2;
		}
		object obj4 = 0;
		object obj5 = 0;
		object obj6 = 0;
		object obj7 = default;
		TicketPileData data2 = default;
		while (true)
		{
			List<TicketPileData> list2 = room.Piles__BackingField;
			if ((nint)obj6 >= list2._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Dictionary<int, TicketPile> dictionary = pilesById;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rax_v31+10]");
			if (!((Dictionary<int, System.__Canon>)(object)dictionary).TryGetValue(0, out System.__Canon value))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object arg = (int)obj7;
				string message = $"The save holds pile {arg}, which is no longer in the level.";
				if (obj4 == null)
				{
					obj4 = 1;
				}
				Debug.LogWarning(message, this);
				obj5++;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v722 @ rax_v37+10]");
				obj7 = 0;
				obj6 = obj5;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				((TicketPile)(object)value).RestoreSaveData(data2);
				obj5++;
				obj6 = obj5;
			}
		}
		if (pileCore != null)
		{
			pileCore.RestoreSunkDepth(room.SunkCoreDepth__BackingField, room.SunkCoreSteps__BackingField);
		}
		if (room.BuriedHiddenCardsReturned__BackingField)
		{
			return;
		}
		Physics.SyncTransforms();
		List<TicketPile> list3 = piles;
		object obj8 = 0;
		object obj9 = 0;
		object obj10 = 0;
		TicketPile ticketPile = default;
		bool flag;
		TicketPile ticketPile2 = default;
		do
		{
			if ((nint)obj9 < list3._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				int num = ticketPile.ReturnBuriedMadeCards();
				obj10 += num;
				obj8++;
				list3 = piles;
				flag = piles != null;
				obj9 = obj8;
				continue;
			}
			if (obj10 != null)
			{
				List<TicketPile> list4 = piles;
				object obj11 = 0;
				object obj12 = 0;
				while ((nint)obj12 < list4._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					ticketPile2.WakePouredCardsLeftHanging();
					list4 = piles;
					obj11++;
					obj12 = obj11;
				}
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private void ReturnBuriedHiddenCards()
	{
		//IL_001d: Expected Obj, but got I4
		//IL_0026: Expected Obj, but got I4
		//IL_002f: Expected Obj, but got I4
		//IL_00f8: Expected Obj, but got I4
		//IL_0101: Expected Obj, but got I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		Physics.SyncTransforms();
		List<TicketPile> list = piles;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		TicketPile ticketPile = default;
		bool flag;
		TicketPile ticketPile2 = default;
		do
		{
			if ((nint)obj3 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				int num = ticketPile.ReturnBuriedMadeCards();
				obj2 += num;
				obj++;
				list = piles;
				flag = piles != null;
				obj3 = obj;
				continue;
			}
			if (obj2 != null)
			{
				List<TicketPile> list2 = piles;
				object obj4 = 0;
				object obj5 = 0;
				while ((nint)obj5 < list2._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					ticketPile2.WakePouredCardsLeftHanging();
					list2 = piles;
					obj4++;
					obj5 = obj4;
				}
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private void RestoreCroupiers(List<CroupierData> croupiers)
	{
	}

	private void RestoreTicket(TicketData data)
	{
		//IL_0294: Expected I4, but got Obj
		//IL_00b2: Expected Obj, but got I
		//IL_00e5: Expected Obj, but got I4
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0088: Expected Obj, but got I
		//IL_015c: Expected Obj, but got I
		//IL_009d: Expected Obj, but got I
		//IL_0171: Expected Obj, but got I
		if (((Dictionary<int, System.__Canon>)(object)pilesById).TryGetValue(data.PileId__BackingField, out System.__Canon _))
		{
			int num = data.CardIndex__BackingField;
			int num2 = data.CardIndex__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ stack_10_v4 (System.__Canon)+A8]");
			Ticket original;
			if ((nint)num2 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ stack_10_v4 (System.__Canon)+A0]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r8_v16+20+v107 @ rcx_v9 (System.Int32)*8]");
				original = (Ticket)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ stack_10_v4 (System.__Canon)+38]");
				object obj2 = 0;
				int num3 = data.CardIndex__BackingField >> 16;
				int num4 = num3 ^ data.CardIndex__BackingField;
				object obj3 = num4 * 2146121005;
				object obj4 = obj3 >> 15;
				object obj5 = obj4 ^ obj3;
				object obj6 = obj5 * 2221713035L;
				object obj7 = obj6 >> 16;
				object obj8 = obj7 ^ obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r8_v15+18]");
				object obj9 = obj8 % 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r8_v15+20+v78 @ rdx_v21*8]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rcx_v23+20]");
				original = (Ticket)0;
			}
			Transform parent = transform;
			Ticket ticket = AssetsProvider.Instantiate(original, parent);
			ticket.Initialize(data.Tier__BackingField, data.PileId__BackingField, data.CardIndex__BackingField);
			if (data.IsCodeTicket__BackingField)
			{
				ticket.CarryCodeFragment(data.CodeFragmentIndex__BackingField);
			}
			ticket.Print__BackingField.RestoreSymbols(data.Symbols__BackingField);
			if (!data.IsRevealed__BackingField)
			{
				byte[] array = data.Scratches__BackingField;
				if (array.Length != 0)
				{
					byte[] texels = ES3.DecompressBytes(array);
					ticket.ScratchSurface__BackingField.RestoreScratches(texels);
				}
			}
			else
			{
				ticket.ScratchSurface__BackingField.RestoreRevealed();
			}
			PutBack(ticket, data);
		}
		else
		{
			object obj11 = default;
			object arg = (int)obj11;
			string message = $"A ticket from pile {arg} can't be put back: the pile is no longer in the level.";
			Debug.LogWarning(message, this);
		}
	}

	private unsafe void PutBack(Ticket ticket, TicketData data)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0084: Expected VT, but got Ref
		//IL_0042: Expected Obj, but got I8
		//IL_005c: Expected Obj, but got I8
		//IL_00c7: Expected VT, but got Ref
		//IL_00c7: Expected VT, but got Ref
		object obj = data.Place__BackingField - 1;
		if ((nint)obj <= 5)
		{
			object obj2 = 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rdx_v7+66E4FC+v53 @ rax_v5*4]");
			object obj3 = 0 + 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v212 @ rcx_v10 (should have been resolved before IL gen)");
		}
		else
		{
			Transform transform = base.transform;
			Vector3 vector2 = default;
			Vector3 vector = transform.TransformPoint((Vector3)(&vector2));
			Transform transform2 = base.transform;
			Quaternion rotation = transform2.rotation;
			float num = default;
			playerHands.RestoreDroppedTicket(ticket, (Vector3)(&vector2), (Quaternion)(&num));
		}
	}

	private void WriteIntoProgress()
	{
		//IL_0068: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_008d: Expected I4, but got Obj
		//IL_0247: Expected Obj, but got I
		//IL_009f: Expected I4, but got Obj
		//IL_00ac: Expected I4, but got Obj
		//IL_026e: Expected Obj, but got I
		//IL_011c: Expected Obj, but got I
		//IL_017e: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != restoredProgress)
		{
			return;
		}
		TicketRoomData ticketRoomData = CaptureRoom();
		int takenCardCount = TakenCardCount;
		List<TicketData> list = ticketRoomData.Tickets__BackingField;
		object obj2 = list._size + ticketRoomData.PaidTicketCount__BackingField;
		if (takenCardCount != (nint)obj2)
		{
			object obj3 = default;
			object arg = (int)obj3;
			object obj4 = default;
			object arg2 = (int)obj4;
			object obj5 = default;
			object arg3 = (int)obj5;
			string message = $"The piles gave out {arg} tickets, but {arg2} are in the room and {arg3} were paid.";
			Debug.LogError(message, this);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rax_v8+38]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rbx_v7+10]");
		List<System.__Canon> list2 = (List<System.__Canon>)0;
		int num = 0;
		int num2 = 0;
		List<System.__Canon> list3;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rbx_v7+10]");
			list3 = (List<System.__Canon>)0;
			if (num2 >= list2._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rbx_v7+10]");
			list2 = (List<System.__Canon>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v21+10]");
			if ((nint)0 != (nint)ticketRoomData.LevelId__BackingField)
			{
				num++;
				num2 = num;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rbx_v7+10]");
			((List<System.__Canon>)0).set_Item(num, (System.__Canon)(object)ticketRoomData);
			return;
		}
		int version = list3._version + 1;
		list3._version = version;
		System.__Canon[] items = list3._items;
		if (list3._size >= items.Length)
		{
			list3.AddWithResize((System.__Canon)(object)ticketRoomData);
			return;
		}
		int size = list3._size + 1;
		list3._size = size;
		int num3 = default;
		items[num3] = (System.__Canon)(object)ticketRoomData;
	}

	private void SaveAsLevelUnloads(Level unloadingLevel)
	{
		if (unloadingLevel == level)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			StopWritingIntoProgress();
		}
	}

	private void StopWritingIntoProgress()
	{
		Action action = WriteIntoProgress;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<Level> action2 = SaveAsLevelUnloads;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private unsafe TicketRoomData CaptureRoom()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0043: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I4
		//IL_022d: Expected Obj, but got I4
		//IL_10d9: Expected I, but got Obj
		//IL_0284: Expected VT, but got Ref
		//IL_0294: Expected Obj, but got I
		//IL_02a2: Expected VT, but got Ref
		//IL_02d7: Expected I4, but got Obj
		//IL_02d7: Expected I4, but got Obj
		//IL_00e9: Expected Obj, but got I
		//IL_041e: Expected Obj, but got I
		//IL_0739: Expected I, but got Obj
		//IL_0747: Expected Obj, but got I4
		//IL_049a: Expected I, but got Obj
		//IL_0643: Expected Obj, but got I
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Expected Obj, but got Unknown
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected Obj, but got Unknown
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected Obj, but got Unknown
		//IL_0541: Expected VT, but got Ref
		//IL_0551: Expected Obj, but got I
		//IL_055f: Expected VT, but got Ref
		//IL_0594: Expected I4, but got Obj
		//IL_0594: Expected I4, but got Obj
		//IL_04d2: Expected Obj, but got I
		//IL_01d3: Expected Obj, but got I
		//IL_11c1: Expected I, but got Obj
		//IL_0686: Expected Obj, but got I
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Expected Obj, but got Unknown
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected Obj, but got Unknown
		//IL_0912: Expected Obj, but got I
		//IL_0791: Expected Obj, but got I
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Expected Obj, but got Unknown
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Expected Obj, but got Unknown
		//IL_098e: Expected I, but got Obj
		//IL_0b26: Expected Obj, but got I
		//IL_0b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Expected Obj, but got Unknown
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Expected Obj, but got Unknown
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Expected Obj, but got Unknown
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Expected Obj, but got Unknown
		//IL_125f: Expected I, but got Obj
		//IL_09c6: Expected Obj, but got I
		//IL_0bdb: Expected Obj, but got I
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Expected Obj, but got Unknown
		//IL_0b69: Expected Obj, but got I
		//IL_0b7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Expected Obj, but got Unknown
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Expected Obj, but got Unknown
		//IL_0c57: Expected I, but got Obj
		//IL_0dfc: Expected Obj, but got I
		//IL_0e12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e17: Expected Obj, but got Unknown
		//IL_0a6f: Expected VT, but got Ref
		//IL_0a7f: Expected Obj, but got I
		//IL_0a8d: Expected VT, but got Ref
		//IL_0aca: Expected I4, but got Obj
		//IL_0aca: Expected I4, but got Obj
		//IL_0aca: Expected Obj, but got I
		//IL_07ef: Expected VT, but got Ref
		//IL_0809: Expected VT, but got Ref
		//IL_0819: Expected Obj, but got I
		//IL_084e: Expected I4, but got Obj
		//IL_084e: Expected I4, but got Obj
		//IL_084e: Expected Obj, but got I
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Expected Obj, but got Unknown
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Expected Obj, but got Unknown
		//IL_087c: Expected I, but got VT
		//IL_0cfe: Expected VT, but got Ref
		//IL_0d0e: Expected Obj, but got I
		//IL_0d1c: Expected VT, but got Ref
		//IL_0d51: Expected I4, but got Obj
		//IL_0d51: Expected I4, but got Obj
		//IL_0c8f: Expected Obj, but got I
		//IL_0f0a: Expected VT, but got Ref
		//IL_0e3f: Expected Obj, but got I
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Expected Obj, but got Unknown
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca7: Expected Obj, but got Unknown
		//IL_0dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Expected Obj, but got Unknown
		//IL_0fa8: Expected F4, but got I4
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec4: Expected Obj, but got Unknown
		//IL_12e5: Expected Obj, but got I
		//IL_0fde: Expected VT, but got F4
		object obj2 = default;
		object obj = (object)(&obj2);
		List<TicketPile> list = piles;
		_ = 0;
		_ = 0;
		_ = 0;
		List<TicketPileData> list2 = new List<TicketPileData>(list._size);
		List<TicketPile> list3 = piles;
		_ = 0;
		object obj3 = 0;
		object obj4 = 0;
		TicketPile ticketPile = default;
		byte[] array2 = default;
		List<int> list4 = default;
		bool flag = default;
		int num = default;
		Ticket ticket = default;
		int num2 = default;
		object obj12 = default;
		Ticket ticket2 = default;
		int num5 = default;
		object obj21 = default;
		IntPtr intPtr = default;
		object obj28 = default;
		CodeStandSlot codeStandSlot = default;
		object obj41 = default;
		Ticket ticket3 = default;
		int num12 = default;
		while (true)
		{
			if ((nint)obj3 < list3._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				List<int> fallingCards = new List<int>();
				byte[] array = ticketPile.PackMovedCardPoses(fallingCards);
				List<int> takenCards = new List<int>(ticketPile.takenCards);
				TicketPileData ticketPileData = new TicketPileData(ticketPile.Id__BackingField, ticketPile.pourFingerprint, takenCards, array2, list4, flag);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+77]");
				List<System.__Canon> list5 = (List<System.__Canon>)0;
				int version = list5._version + 1;
				list5._version = version;
				System.__Canon[] items = list5._items;
				if (list5._size >= items.Length)
				{
					list5.AddWithResize((System.__Canon)(object)ticketPileData);
				}
				else
				{
					int size = list5._size + 1;
					list5._size = size;
					if (list5._size >= items.Length)
					{
						break;
					}
					items[num] = (System.__Canon)(object)ticketPileData;
				}
				list3 = piles;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+67]");
				obj4 = (nint)0 + (nint)1;
				obj3 = obj4;
				continue;
			}
			List<TicketData> list6 = new List<TicketData>();
			CaptureLooseTickets(list6);
			playerHands.CollectTicketsInHand(ticketsInHand);
			List<Ticket> list7 = ticketsInHand;
			object obj5 = 0;
			List<int> list8 = null;
			List<int> list9 = null;
			while (true)
			{
				if ((nint)list9 < list7._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					_ = 0;
					_ = 0;
					Quaternion rotation = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
					obj5 = 0;
					Vector3 position = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
					_ = 0;
					TicketData ticketData = CaptureTicket(ticket, TicketPlace.Held, position, rotation, (int)array2, (int)list4, flag ? 1 : 0);
					int version2 = list6._version + 1;
					list6._version = version2;
					TicketData[] items2 = list6._items;
					if (list6._size >= items2.Length)
					{
						((List<System.__Canon>)(object)list6).AddWithResize((System.__Canon)(object)ticketData);
					}
					else
					{
						int size2 = list6._size + 1;
						list6._size = size2;
						if (list6._size >= items2.Length)
						{
							break;
						}
						items2[num2] = ticketData;
					}
					list7 = ticketsInHand;
					list8 = (List<int>)(list8 + 1);
					bool flag2 = ticketsInHand != null;
					list9 = list8;
					if (flag2)
					{
						continue;
					}
					goto IL_1008;
				}
				IReadOnlyList<Ticket> stackedTickets = playerHands.StackedTickets;
				List<int> list10 = null;
				List<int> list11 = null;
				while (true)
				{
					nint num3 = (nint)stackedTickets;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v12 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_045a;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v12 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+90]");
					object obj6 = 0;
					List<int> list12 = null;
					while (true)
					{
						object obj7 = (object)list12 + (object)list12;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1117 @ r8_v61+v1120 @ rax_v134*8]");
						if (0 == (nint)typeof(IReadOnlyCollection<Ticket>))
						{
							break;
						}
						list12 = (List<int>)(list12 + 1);
						List<int> list13 = list12;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v12 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
						if ((nint)list13 < 0)
						{
							continue;
						}
						goto IL_045a;
					}
					object obj8 = (object)list12 + (object)list12;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1117 @ r8_v61+8+v1190 @ rcx_v113*8]");
					object obj9 = (nint)0 + (nint)19;
					object obj10 = obj9 << 4;
					object obj11 = obj10 + num3;
					goto IL_0469;
					IL_0469:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1187 @ rax_v19] (should have been resolved before IL gen)");
					if (System.Runtime.CompilerServices.Unsafe.As<List<int>, UIntPtr>(ref list10) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12))
					{
						break;
					}
					nint num4 = (nint)stackedTickets;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v14 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_050e;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v14 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+90]");
					object obj13 = 0;
					List<int> list14 = null;
					while (true)
					{
						object obj14 = (object)list14 + (object)list14;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1257 @ r8_v58+v1260 @ rax_v125*8]");
						if (0 == (nint)typeof(IReadOnlyList<Ticket>))
						{
							break;
						}
						list14 = (List<int>)(list14 + 1);
						List<int> list15 = list14;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v14 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
						if ((nint)list15 < 0)
						{
							continue;
						}
						goto IL_050e;
					}
					object obj15 = (object)list14 + (object)list14;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1257 @ r8_v58+8+v1338 @ rcx_v107*8]");
					object obj16 = (nint)0 + (nint)19;
					object obj17 = obj16 << 4;
					object obj18 = obj17 + num4;
					goto IL_051d;
					IL_050e:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_051d;
					IL_051d:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1335 @ rax_v114] (should have been resolved before IL gen)");
					_ = 0;
					_ = 0;
					Quaternion rotation2 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
					obj5 = 0;
					Vector3 position2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
					_ = 0;
					TicketData ticketData2 = CaptureTicket(ticket2, TicketPlace.Stacked, position2, rotation2, (int)array2, (int)list4, flag ? 1 : 0);
					int version3 = list6._version + 1;
					list6._version = version3;
					TicketData[] items3 = list6._items;
					if (list6._size >= items3.Length)
					{
						((List<System.__Canon>)(object)list6).AddWithResize((System.__Canon)(object)ticketData2);
						list11 = (List<int>)(list11 + 1);
						list10 = list11;
						continue;
					}
					int size3 = list6._size + 1;
					list6._size = size3;
					if (list6._size >= items3.Length)
					{
						goto end_IL_0051;
					}
					items3[num5] = ticketData2;
					list11 = (List<int>)(list11 + 1);
					list10 = list11;
					continue;
					IL_045a:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0469;
				}
				TicketScanner[] array3 = ticketScanners;
				nint num6 = (nint)typeof(IReadOnlyCollection<Ticket>);
				List<int> list16 = null;
				object obj19 = 32;
				List<int> list17 = null;
				while (true)
				{
					if ((nint)list17 < array3.Length)
					{
						TicketScanner[] array4 = ticketScanners;
						if ((nint)list16 >= array4.Length)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r15_v5+v305 @ rax_v105 (GameScripts.TicketScanners.Common.TicketScanner[])]");
						object obj20 = 0;
						List<int> list18 = null;
						while (true)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							if (System.Runtime.CompilerServices.Unsafe.As<List<int>, UIntPtr>(ref list18) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21))
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							TicketScanner[] array5 = ticketScanners;
							if ((nint)list16 >= array5.Length)
							{
								goto end_IL_0051;
							}
							Quaternion quaternion = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
							_ = 0;
							_ = 0;
							Vector3 position3 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
							obj5 = 0;
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
							_ = 0;
							TicketData item = CaptureTicket((Ticket)(nint)intPtr, TicketPlace.Queued, position3, quaternion, (int)array2, (int)list4, flag ? 1 : 0);
							list6.Add(item);
							list18 = (List<int>)(list18 + 1);
							num6 = (nint)quaternion;
						}
						array3 = ticketScanners;
						list16 = (List<int>)(list16 + 1);
						obj19 += 8;
						bool flag3 = ticketScanners != null;
						list17 = list16;
						if (flag3)
						{
							continue;
						}
						goto IL_1008;
					}
					CodeStand codeStand = this.codeStand;
					CodeStandSlot[] slots = codeStand.slots;
					List<int> list19 = null;
					List<int> list20 = null;
					while (true)
					{
						nint num7 = (nint)slots;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r10_v7 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_094e;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r10_v7 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+90]");
						object obj22 = 0;
						List<int> list21 = null;
						while (true)
						{
							object obj23 = (object)list21 + (object)list21;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1453 @ r8_v44+v1456 @ rax_v100*8]");
							if (0 == (nint)typeof(IReadOnlyCollection<CodeStandSlot>))
							{
								break;
							}
							list21 = (List<int>)(list21 + 1);
							List<int> list22 = list21;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r10_v7 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+126]");
							if ((nint)list22 < 0)
							{
								continue;
							}
							goto IL_094e;
						}
						object obj24 = (object)list21 + (object)list21;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1453 @ r8_v44+8+v1537 @ rcx_v85*8]");
						object obj25 = (nint)0 + (nint)19;
						object obj26 = obj25 << 4;
						object obj27 = obj26 + num7;
						goto IL_095d;
						IL_095d:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1534 @ rax_v24] (should have been resolved before IL gen)");
						if (System.Runtime.CompilerServices.Unsafe.As<List<int>, UIntPtr>(ref list19) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28))
						{
							break;
						}
						nint num8 = (nint)slots;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r10_v11 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_0a02;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r10_v11 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+90]");
						object obj29 = 0;
						List<int> list23 = null;
						while (true)
						{
							object obj30 = (object)list23 + (object)list23;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1590 @ r8_v41+v1593 @ rax_v91*8]");
							if (0 == (nint)typeof(IReadOnlyList<CodeStandSlot>))
							{
								break;
							}
							list23 = (List<int>)(list23 + 1);
							List<int> list24 = list23;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r10_v11 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+126]");
							if ((nint)list24 < 0)
							{
								continue;
							}
							goto IL_0a02;
						}
						object obj31 = (object)list23 + (object)list23;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1590 @ r8_v41+8+v1651 @ rcx_v79*8]");
						object obj32 = (nint)0 + (nint)19;
						object obj33 = obj32 << 4;
						object obj34 = obj33 + num8;
						goto IL_0a11;
						IL_0a02:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						goto IL_0a11;
						IL_0a11:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1648 @ rax_v80] (should have been resolved before IL gen)");
						if (codeStandSlot.IsTaken)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							_ = 0;
							_ = 0;
							Quaternion rotation3 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
							obj5 = 0;
							Vector3 position4 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ rax_v84+40]");
							TicketData item2 = CaptureTicket((Ticket)0, TicketPlace.OnCodeStand, position4, rotation3, (int)array2, (int)list4, flag ? 1 : 0);
							list6.Add(item2);
						}
						list20 = (List<int>)(list20 + 1);
						list19 = list20;
						continue;
						IL_094e:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						goto IL_095d;
					}
					CroupierLobby croupierLobby = this.croupierLobby;
					TicketStack stack = croupierLobby.ScannerStack__BackingField.Stack;
					List<Ticket> tickets = stack.tickets;
					List<int> list25 = null;
					List<int> list26 = null;
					while (true)
					{
						nint num9 = (nint)tickets;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v9 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Tickets.Ticket>>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_0c17;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v9 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Tickets.Ticket>>)+90]");
						object obj35 = 0;
						List<int> list27 = null;
						while (true)
						{
							object obj36 = (object)list27 + (object)list27;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1740 @ r8_v32+v1743 @ rax_v75*8]");
							if (0 == (nint)typeof(IReadOnlyCollection<Ticket>))
							{
								break;
							}
							list27 = (List<int>)(list27 + 1);
							List<int> list28 = list27;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v9 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Tickets.Ticket>>)+126]");
							if ((nint)list28 < 0)
							{
								continue;
							}
							goto IL_0c17;
						}
						object obj37 = (object)list27 + (object)list27;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1740 @ r8_v32+8+v1803 @ rcx_v64*8]");
						object obj38 = (nint)0 + (nint)19;
						object obj39 = obj38 << 4;
						object obj40 = obj39 + num9;
						goto IL_0c26;
						IL_0c26:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1800 @ rax_v29] (should have been resolved before IL gen)");
						if (System.Runtime.CompilerServices.Unsafe.As<List<int>, UIntPtr>(ref list25) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj41))
						{
							nint num10 = (nint)tickets;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v10 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Tickets.Ticket>>)+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_0ccb;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v10 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Tickets.Ticket>>)+90]");
							object obj42 = 0;
							List<int> list29 = null;
							while (true)
							{
								object obj43 = (object)list29 + (object)list29;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1858 @ r8_v29+v1861 @ rax_v66*8]");
								if (0 == (nint)typeof(IReadOnlyList<Ticket>))
								{
									break;
								}
								list29 = (List<int>)(list29 + 1);
								List<int> list30 = list29;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v10 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Tickets.Ticket>>)+126]");
								if ((nint)list30 < 0)
								{
									continue;
								}
								goto IL_0ccb;
							}
							object obj44 = (object)list29 + (object)list29;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1858 @ r8_v29+8+v1927 @ rcx_v58*8]");
							object obj45 = (nint)0 + (nint)19;
							object obj46 = obj45 << 4;
							object obj47 = obj46 + num10;
							goto IL_0cda;
						}
						List<CroupierData> list31 = new List<CroupierData>();
						Transform transform = base.transform;
						Transform transform2 = playerHands.transform;
						Vector3 position5 = transform2.position;
						Vector3 position6 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
						_ = position5.x;
						_ = position5.z;
						Vector3 vector = transform.InverseTransformPoint(position6);
						Level level = this.level;
						LevelConfig levelConfig = level.Config__BackingField;
						float num11;
						if (pileCore != null)
						{
							TicketPileCore ticketPileCore = pileCore;
							num11 = ticketPileCore.SunkDepth__BackingField;
						}
						else
						{
							num11 = 0f;
						}
						TicketRoomData ticketRoomData = null;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						ticketRoomData.LevelId__BackingField = levelConfig.Id__BackingField;
						ticketRoomData.PaidTicketCount__BackingField = PaidTicketCount__BackingField;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+77]");
						ticketRoomData.Piles__BackingField = (List<TicketPileData>)0;
						ticketRoomData.Tickets__BackingField = list6;
						ticketRoomData.Croupiers__BackingField = list31;
						ticketRoomData.PlayerPosition__BackingField = (Vector3)vector.x;
						_ = vector.z;
						ticketRoomData.SunkCoreDepth__BackingField = num11;
						ticketRoomData.BuriedHiddenCardsReturned__BackingField = true;
						return ticketRoomData;
						IL_0cda:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1924 @ rax_v55] (should have been resolved before IL gen)");
						_ = 0;
						_ = 0;
						Quaternion rotation4 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
						obj5 = 0;
						Vector3 position7 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
						_ = 0;
						TicketData ticketData3 = CaptureTicket(ticket3, TicketPlace.OnScannerStack, position7, rotation4, (int)array2, (int)list4, flag ? 1 : 0);
						int version4 = list6._version + 1;
						list6._version = version4;
						TicketData[] items4 = list6._items;
						if (list6._size >= items4.Length)
						{
							((List<System.__Canon>)(object)list6).AddWithResize((System.__Canon)(object)ticketData3);
							list26 = (List<int>)(list26 + 1);
							list25 = list26;
							continue;
						}
						int size4 = list6._size + 1;
						list6._size = size4;
						if (list6._size >= items4.Length)
						{
							break;
						}
						items4[num12] = ticketData3;
						list26 = (List<int>)(list26 + 1);
						list25 = list26;
						continue;
						IL_0ccb:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						goto IL_0cda;
						IL_0c17:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						goto IL_0c26;
					}
					break;
				}
				break;
				IL_1008:
				throw new NullReferenceException();
			}
			break;
			continue;
			end_IL_0051:
			break;
		}
		return (TicketRoomData)(object)new IndexOutOfRangeException();
	}

	private List<CroupierData> CaptureCroupiers(List<TicketData> tickets)
	{
		return new List<CroupierData>();
	}

	private void CaptureLooseTickets(List<TicketData> tickets)
	{
		//IL_01f4: Expected VT, but got F4
		//IL_0259: Expected VT, but got F4
		Transform transform = base.transform;
		int num = 0;
		int num2 = 0;
		TicketRoom ticketRoom = this;
		while (true)
		{
			int childCount = transform.childCount;
			if (num2 >= childCount)
			{
				break;
			}
			Transform transform2 = ticketRoom.transform;
			Transform child = transform2.GetChild(num);
			if (!child.TryGetComponent<Ticket>(out var component))
			{
				goto IL_02aa;
			}
			Vector3 localPosition = child.localPosition;
			Quaternion localRotation = child.localRotation;
			ScratchSurface scratchSurface = component.ScratchSurface__BackingField;
			byte[] array3;
			if (!scratchSurface.IsRevealed__BackingField)
			{
				byte[] array = scratchSurface.CopyScratches();
				if (array != null)
				{
					byte[] array2 = ES3.CompressBytes(array);
					array3 = array2;
					goto IL_0130;
				}
			}
			array3 = Array.Empty<byte>();
			goto IL_0130;
			IL_0130:
			TicketPrint ticketPrint = component.Print__BackingField;
			List<TicketTierId> list = (List<TicketTierId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)ticketPrint.symbols);
			bool isCodeTicket = component.IsCodeTicket;
			TicketData ticketData = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			ticketData.PileId__BackingField = component.OriginPileId__BackingField;
			ticketData.CardIndex__BackingField = component.OriginCardIndex__BackingField;
			ticketData.Tier__BackingField = component.Tier__BackingField;
			ticketData.Symbols__BackingField = list;
			ticketData.IsRevealed__BackingField = scratchSurface.IsRevealed__BackingField;
			ticketData.Scratches__BackingField = array3;
			ticketData.Position__BackingField = (Vector3)localPosition.x;
			ticketData.Place__BackingField = TicketPlace.Loose;
			_ = localPosition.z;
			ticketData.TicketScannerId__BackingField = 0;
			ticketData.IsCodeTicket__BackingField = isCodeTicket;
			ticketData.CodeFragmentIndex__BackingField = component.CodeFragmentIndex__BackingField;
			ticketData.CodeStandSlot__BackingField = 0;
			ticketData.Rotation__BackingField = (Quaternion)localRotation.x;
			tickets.Add(ticketData);
			ticketRoom = this;
			goto IL_02aa;
			IL_02aa:
			num++;
			transform = ticketRoom.transform;
			num2 = num;
		}
	}

	private static TicketData CaptureTicket(Ticket ticket, TicketPlace place, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), int ticketScannerId = 0, int codeStandSlot = 0, int croupierNumber = 0)
	{
		//IL_00c2: Expected Obj, but got I
		//IL_01ad: Expected VT, but got F4
		//IL_01f0: Expected VT, but got F4
		ScratchSurface scratchSurface;
		byte[] array3;
		if ((object)ticket != null)
		{
			scratchSurface = ticket.ScratchSurface__BackingField;
			if ((object)ticket.ScratchSurface__BackingField != null)
			{
				if (!scratchSurface.IsRevealed__BackingField)
				{
					byte[] array = ticket.ScratchSurface__BackingField.CopyScratches();
					if (array != null)
					{
						byte[] array2 = ES3.CompressBytes(array);
						array3 = array2;
						goto IL_0220;
					}
				}
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rcx_v14 (Il2CppClass<System.EmptyArray`1<System.Byte>>)+98]");
				object obj = 0;
				array3 = (byte[])obj;
				goto IL_0220;
			}
		}
		goto IL_01f5;
		IL_0220:
		TicketPrint ticketPrint = ticket.Print__BackingField;
		if ((object)ticket.Print__BackingField != null)
		{
			List<TicketTierId> list = (List<TicketTierId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)ticketPrint.symbols);
			bool isCodeTicket = ticket.IsCodeTicket;
			TicketData ticketData = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			ticketData.PileId__BackingField = ticket.OriginPileId__BackingField;
			ticketData.CardIndex__BackingField = ticket.OriginCardIndex__BackingField;
			ticketData.Tier__BackingField = ticket.Tier__BackingField;
			ticketData.Symbols__BackingField = list;
			ticketData.IsRevealed__BackingField = scratchSurface.IsRevealed__BackingField;
			ticketData.Scratches__BackingField = array3;
			ticketData.Place__BackingField = place;
			ticketData.IsCodeTicket__BackingField = isCodeTicket;
			ticketData.CodeFragmentIndex__BackingField = ticket.CodeFragmentIndex__BackingField;
			ticketData.Position__BackingField = (Vector3)position.x;
			_ = position.z;
			int num2 = default;
			ticketData.TicketScannerId__BackingField = num2;
			int num3 = default;
			ticketData.CodeStandSlot__BackingField = num3;
			int num4 = default;
			ticketData.CroupierNumber__BackingField = num4;
			ticketData.Rotation__BackingField = (Quaternion)rotation.x;
			return ticketData;
		}
		goto IL_01f5;
		IL_01f5:
		return (TicketData)(object)new NullReferenceException();
	}

	private void CheckEveryTicketIsAccountedFor(TicketRoomData room)
	{
		//IL_002e: Expected Obj, but got I4
		//IL_0053: Expected I4, but got Obj
		//IL_0065: Expected I4, but got Obj
		//IL_0072: Expected I4, but got Obj
		int takenCardCount = TakenCardCount;
		List<TicketData> list = room.Tickets__BackingField;
		object obj = list._size + room.PaidTicketCount__BackingField;
		if (takenCardCount != (nint)obj)
		{
			object obj2 = default;
			object arg = (int)obj2;
			object obj3 = default;
			object arg2 = (int)obj3;
			object obj4 = default;
			object arg3 = (int)obj4;
			string message = $"The piles gave out {arg} tickets, but {arg2} are in the room and {arg3} were paid.";
			Debug.LogError(message, this);
		}
	}

	private void DropInFrontTicketsFallenOutOfRoom()
	{
		Transform transform = base.transform;
		int num = 0;
		Ticket component = null;
		int num2 = 0;
		while (true)
		{
			int childCount = transform.childCount;
			if (num2 < childCount)
			{
				Transform transform2 = base.transform;
				Transform child = transform2.GetChild(num);
				Vector3 position = child.position;
				if (fallenOutHeight > position.y && child.TryGetComponent<Ticket>(out component))
				{
					playerHands.DropInFront(component);
				}
				num++;
				transform = base.transform;
				num2 = num;
				continue;
			}
			break;
		}
	}

	public void RemoveTicketsInHand()
	{
		//IL_001d: Expected Obj, but got I4
		//IL_0026: Expected Obj, but got I4
		//IL_002f: Expected Obj, but got I4
		//IL_0038: Expected Obj, but got I4
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0135: Expected Obj, but got I4
		//IL_00ab: Expected Obj, but got I4
		List<Ticket> list = new List<Ticket>();
		playerHands.LetGoOfPrizeTickets(list);
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		Component component = default;
		while ((nint)obj4 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameObject obj5 = component.gameObject;
			if (obj == null)
			{
				obj = 1;
			}
			UnityEngine.Object.Destroy(obj5);
			obj2++;
			obj3 = 0;
			obj4 = obj2;
		}
		int num = PaidTicketCount__BackingField + list._size;
		Action onPaidTicketCountChanged = this.m_OnPaidTicketCountChanged;
		PaidTicketCount__BackingField = num;
		if (this.m_OnPaidTicketCountChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v190.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public void PayTicketsFromPiles(int count)
	{
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected I4, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected I4, but got Unknown
		//IL_004f: Expected Obj, but got I4
		//IL_01be: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_0121: Expected Obj, but got I4
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		bool flag = count <= 0;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			PileTicket pileTicket = default;
			PileTicket card = default;
			bool flag3;
			do
			{
				int count2 = count - obj2;
				FindOpenCards(count2, openCards);
				List<PileTicket> list = openCards;
				bool flag2 = list._size == 0;
				object obj3 = 0;
				obj = obj2;
				if (flag2)
				{
					break;
				}
				object obj4 = 0;
				while (true)
				{
					List<PileTicket> list2 = openCards;
					if ((nint)obj4 >= list2._size)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (!pileTicket.IsAwake)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (TryPayCard(card))
						{
							obj2++;
						}
					}
					obj4++;
				}
				flag3 = (nint)obj2 < count;
				obj3 = 0;
				obj = obj2;
			}
			while (flag3);
		}
		List<PileTicket> list3 = openCards;
		int version = list3._version + 1;
		list3._version = version;
		list3._size = 0;
		if (list3._size > 0)
		{
			Array.Clear(list3._items, 0, list3._size);
			object obj3 = 0;
		}
		int num = PaidTicketCount__BackingField + obj;
		PaidTicketCount__BackingField = num;
		Action onPaidTicketCountChanged = this.m_OnPaidTicketCountChanged;
		if (this.m_OnPaidTicketCountChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v204.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public void PayTicketsAround(PileTicket card, int count, float reach)
	{
		//IL_004e: Expected Obj, but got I4
		//IL_0057: Expected Obj, but got I4
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		int count2 = count - 1;
		List<PileTicket> cards = default;
		card.FindCardsBeside(count2, reach, false, cards);
		bool flag = TryClearCard(card);
		List<PileTicket> list = cardsAround;
		object obj = 0;
		object obj2 = 0;
		bool flag2 = flag;
		List<PileTicket> list2;
		PileTicket card2 = default;
		while (true)
		{
			list2 = cardsAround;
			if ((nint)obj2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			bool flag3 = TryClearCard(card2);
			bool flag4 = (byte)((flag2 ? 1u : 0u) + 1u) != 0;
			list = cardsAround;
			if (!flag3)
			{
				flag4 = flag2;
			}
			obj++;
			obj2 = obj;
			flag2 = flag4;
		}
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		bool flag5 = list2._size <= 0;
		bool flag6 = false;
		if (!flag5)
		{
			Array.Clear(list2._items, 0, list2._size);
			flag6 = false;
		}
		if ((flag2 ? 1 : 0) > (false ? 1 : 0))
		{
			int num = PaidTicketCount__BackingField + (flag2 ? 1 : 0);
			PaidTicketCount__BackingField = num;
			Action onPaidTicketCountChanged = this.m_OnPaidTicketCountChanged;
			if (this.m_OnPaidTicketCountChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v235.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private bool TryClearCard(PileTicket card)
	{
		//IL_0228: Expected I4, but got Obj
		if ((object)card != null)
		{
			TicketPile pile = card.Pile;
			PlayerHands playerHands = this.playerHands;
			if ((object)this.playerHands != null && (object)pile != null)
			{
				pile.ForgetInCone(card.Index__BackingField);
				if (pile.takenCards != null)
				{
					bool flag = pile.takenCards.Add(card.Index__BackingField);
					if (pile.movingCards != null)
					{
						bool flag2 = pile.movingCards.Remove(card.Index__BackingField);
						Action<PileTicket, Ticket> onCardTaken = pile.OnCardTaken;
						if (pile.OnCardTaken != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v225 @ rcx_v8 (System.Action`2<GameScripts.TicketPiles.PileTicket, GameScripts.Tickets.Ticket>)+18] (should have been resolved before IL gen)");
						}
						TicketPileCascade takeCascade = TicketPileCascade.OfTake(playerHands.characterController, pile.maxWakesPerTake);
						card.Remove(takeCascade);
						CodeTicketDealer codeTicketDealer = pile.CodeTicketDealer;
						if ((object)codeTicketDealer != null)
						{
							Ticket ticket2;
							if (codeTicketDealer.IsFragmentDue)
							{
								TicketTierId tier = pile.DealTier(card, TicketTierId.Common);
								Ticket ticket = pile.MakeTicket(card, tier);
								CodeTicketDealer codeTicketDealer2 = pile.CodeTicketDealer;
								if ((object)codeTicketDealer2 == null)
								{
									goto IL_021a;
								}
								codeTicketDealer2.DealCodeFragmentIfDue(ticket);
								ticket2 = ticket;
							}
							else
							{
								ticket2 = null;
							}
							if (!(ticket2 != null))
							{
								return true;
							}
							if ((object)this.playerHands != null)
							{
								this.playerHands.DropInFront(ticket2);
								return false;
							}
						}
					}
				}
			}
		}
		goto IL_021a;
		IL_021a:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool TryPayCard(PileTicket card)
	{
		//IL_0112: Expected I4, but got Obj
		if ((object)card != null)
		{
			TicketPile pile = card.Pile;
			PlayerHands playerHands = this.playerHands;
			if ((object)this.playerHands != null && (object)pile != null)
			{
				Ticket ticket = pile.TakeTicket(card, playerHands.characterController);
				if ((object)ticket != null)
				{
					if (!ticket.IsCodeTicket)
					{
						GameObject obj = ticket.gameObject;
						UnityEngine.Object.Destroy(obj);
						return true;
					}
					if ((object)this.playerHands != null)
					{
						this.playerHands.DropInFront(ticket);
						return false;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void FillPlayerPocket()
	{
		//IL_006c: Expected Obj, but got I
		int freeCarryRoom = this.playerHands.FreeCarryRoom;
		FindOpenCards(freeCarryRoom, openCards);
		List<PileTicket> list = openCards;
		int num = 0;
		int num2 = 0;
		List<PileTicket> list2;
		PileTicket pileTicket = default;
		PileTicket card = default;
		while (true)
		{
			list2 = openCards;
			if (num2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v9+60]");
			if ((UnityEngine.Object)0 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				TicketPile pile = pileTicket.Pile;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				PlayerHands playerHands = this.playerHands;
				Ticket ticket = pile.TakeTicket(card, playerHands.characterController);
				if (!ticket.IsCodeTicket)
				{
					ticket.ScratchSurface__BackingField.RestoreRevealed();
					this.playerHands.StackTicket(ticket);
				}
				else
				{
					this.playerHands.DropInFront(ticket);
				}
			}
			list = openCards;
			num++;
			num2 = num;
		}
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
	}

	private void FindOpenCards(int count, List<PileTicket> cards)
	{
		//IL_008c: Expected Obj, but got I4
		//IL_023a: Expected Obj, but got I4
		//IL_01a5: Expected Obj, but got I4
		int version = cards._version + 1;
		cards._version = version;
		cards._size = 0;
		if (cards._size > 0)
		{
			Array.Clear(cards._items, 0, cards._size);
		}
		List<TicketPile> list = piles;
		object obj = 0;
		int num = 0;
		int num2 = 0;
		TicketPile ticketPile = default;
		PileTicket pileTicket2 = default;
		while (num2 < list._size && cards._size < count)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			int num3;
			if (ticketPile.cards != null)
			{
				PileTicket[] cards2 = ticketPile.cards;
				num3 = cards2.Length;
			}
			else
			{
				num3 = ticketPile.cardsRoot.childCount;
			}
			int num4 = num3 - 1;
			bool flag = num4 < 0;
			object obj2 = obj;
			PileTicket pileTicket = pileTicket2;
			if (!flag)
			{
				object obj3;
				do
				{
					bool flag2 = cards._size >= count;
					obj = obj2;
					pileTicket2 = pileTicket;
					if (flag2)
					{
						break;
					}
					PileTicket card = ticketPile.GetCard(num4);
					if (obj2 == null)
					{
						obj2 = 1;
					}
					bool flag3 = card != null;
					bool flag4 = (flag3 ? 1 : 0) < (false ? 1 : 0);
					if (flag3)
					{
						bool flag5 = croupierLobby.IsReserved(card);
						flag4 = (flag5 ? 1 : 0) < (false ? 1 : 0);
						if (!flag5)
						{
							bool flag6 = card.IsOpen();
							flag4 = (flag6 ? 1 : 0) < (false ? 1 : 0);
							if (flag6)
							{
								cards.Add(card);
							}
						}
					}
					num4--;
					obj3 = !flag4;
					obj = obj2;
					pileTicket2 = card;
					pileTicket = card;
				}
				while (obj3 != null);
			}
			list = piles;
			num++;
			num2 = num;
		}
	}

	public TicketRoom()
	{
		List<TicketPile> list = new List<TicketPile>();
		piles = list;
		pilesById = new Dictionary<int, TicketPile>();
		ticketScannersById = new Dictionary<int, TicketScanner>();
		ticketsInHand = new List<Ticket>();
		carriedTickets = new List<Ticket>();
		riderColliders = new List<Collider>();
		openCards = new List<PileTicket>();
		cardsAround = new List<PileTicket>();
		base._002Ector();
	}
}
