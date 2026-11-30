using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.LuckyGlints;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPile : MonoBehaviour, IInjectable
{
	private const float BuriedDepth = 0.005f;

	private int Id__BackingField;

	private Transform cardsRoot;

	private int maxWakesPerTake = 60;

	private int grippingCardCount;

	private PileTicket[] hiddenCardVariants;

	private readonly HashSet<int> takenCards;

	private readonly HashSet<int> movedCards;

	private readonly HashSet<int> movingCards;

	private readonly List<int> placesBackInCone;

	private readonly HashSet<int> cardsInCone;

	private readonly List<int> cardsInConeInOrder;

	private TicketTiersConfig tiersConfig;

	private BeginnersLuckConfig beginnersLuckConfig;

	private LadyLuckConfig ladyLuckConfig;

	private HeightLuckConfig heightLuckConfig;

	private IUpgradesService upgradesService;

	private PileTicket[] cards;

	private Ticket[] cardTicketPrefabs;

	private int pouredCardCount;

	private int madeCardCount;

	private int pourFingerprint;

	private TicketRoom room;

	private CodeTicketDealer codeTicketDealer;

	private LuckyGlint luckyGlint;

	private Action<PileTicket> m_OnCardWoken;

	private Action<PileTicket> m_OnCardFrozen;

	private Action<PileTicket, Ticket> m_OnCardTaken;

	private Action<IReadOnlyList<PileTicket>, Vector3> m_OnCardsShifted;

	private Action<PileTicket> m_OnCardMade;

	private Action<PileTicket> m_OnCardReturnedToCone;

	private bool JoinedLate__BackingField;

	public int Id
	{
		get
		{
			return Id__BackingField;
		}
		private set
		{
			Id__BackingField = value;
		}
	}

	internal Transform CardsRoot => cardsRoot;

	internal int PourFingerprint => pourFingerprint;

	public int CardCount
	{
		get
		{
			//IL_0071: Expected I4, but got Obj
			if (cards != null)
			{
				PileTicket[] array = cards;
				return array.Length;
			}
			if ((object)cardsRoot != null)
			{
				return cardsRoot.childCount;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public int PouredCardCount
	{
		get
		{
			//IL_0067: Expected I4, but got Obj
			if (cards != null)
			{
				return pouredCardCount;
			}
			if ((object)cardsRoot != null)
			{
				return cardsRoot.childCount;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public int PlacedCardCount
	{
		get
		{
			//IL_0085: Expected I4, but got Obj
			if (cards != null)
			{
				return pouredCardCount + madeCardCount;
			}
			if ((object)cardsRoot != null)
			{
				int childCount = cardsRoot.childCount;
				return childCount + madeCardCount;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public int HiddenCardCount
	{
		get
		{
			//IL_013f: Expected I4, but got Obj
			//IL_00fd: Expected Obj, but got I
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Expected Obj, but got Unknown
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Expected Obj, but got Unknown
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Expected I4, but got Unknown
			int num;
			if (cards != null)
			{
				PileTicket[] array = cards;
				num = array.Length;
			}
			else
			{
				if ((object)cardsRoot == null)
				{
					goto IL_0131;
				}
				int childCount = cardsRoot.childCount;
				num = childCount;
			}
			int num2;
			if (cards != null)
			{
				num2 = pouredCardCount;
			}
			else
			{
				if ((object)cardsRoot == null)
				{
					goto IL_0131;
				}
				int childCount2 = cardsRoot.childCount;
				num2 = childCount2;
			}
			List<int> list = placesBackInCone;
			if (placesBackInCone != null)
			{
				HashSet<int> hashSet = cardsInCone;
				if (cardsInCone != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rax_v3 (System.Collections.Generic.HashSet`1<System.Int32>)+20]");
					object obj = -madeCardCount;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
					object obj2 = obj + 0;
					object obj3 = obj2 - num2;
					return obj3 + num;
				}
			}
			goto IL_0131;
			IL_0131:
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool HoldsHiddenCards
	{
		get
		{
			if (hiddenCardVariants == null)
			{
				return false;
			}
			PileTicket[] array = hiddenCardVariants;
			bool flag = array.Length < 0;
			bool flag2 = array.Length == 0;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	public PileTicket NextHiddenCard
	{
		get
		{
			//IL_01f7: Expected Obj, but got I4
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Expected Obj, but got Unknown
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Expected Obj, but got Unknown
			List<int> list = cardsInConeInOrder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)0 > (nint)0)
			{
				PileTicket[] array = cards;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
				int index = (int)(-1);
				int num = list.get_Item(index);
				if (num < array.Length)
				{
					return array[num];
				}
			}
			else
			{
				List<int> list2 = placesBackInCone;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
				int num3;
				if ((nint)0 > (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
					int index2 = (int)(-1);
					int num2 = list2.get_Item(index2);
					num3 = num2;
				}
				else
				{
					int num4 = ((cards == null) ? cardsRoot.childCount : pouredCardCount);
					num3 = madeCardCount + num4;
				}
				PileTicket[] array2 = hiddenCardVariants;
				int num5 = num3 >> 16;
				int num6 = num5 ^ num3;
				object obj = num6 * 2146121005;
				object obj2 = obj >> 15;
				object obj3 = obj2 ^ obj;
				object obj4 = obj3 * 2221713035L;
				object obj5 = obj4 >> 16;
				object obj6 = obj5 ^ obj4;
				object obj7 = obj6 % array2.Length;
				if ((nint)obj7 < array2.Length)
				{
					return array2[obj7];
				}
			}
			return (PileTicket)(object)new IndexOutOfRangeException();
		}
	}

	public unsafe Vector3 NextHiddenCardScale
	{
		get
		{
			//IL_01aa: Expected VT, but got Obj
			//IL_00bc: Expected native int or pointer, but got VT
			//IL_00ce: Expected native int or pointer, but got VT
			//IL_0185: Expected native int or pointer, but got VT
			//IL_0192: Expected native int or pointer, but got VT
			List<int> list = cardsInConeInOrder;
			if (cardsInConeInOrder != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
				Vector3 vector = default;
				if ((nint)0 > (nint)0)
				{
					PileTicket nextHiddenCard = NextHiddenCard;
					if ((object)nextHiddenCard != null)
					{
						Transform transform = nextHiddenCard.transform;
						if ((object)transform != null)
						{
							Vector3 lossyScale = transform.lossyScale;
							((Vector3*)(nint)vector)->x = lossyScale.x;
							((Vector3*)(nint)vector)->z = lossyScale.z;
							return vector;
						}
					}
				}
				else
				{
					PileTicket nextHiddenCard2 = NextHiddenCard;
					if ((object)nextHiddenCard2 != null)
					{
						Transform transform2 = nextHiddenCard2.transform;
						if ((object)transform2 != null)
						{
							Vector3 localScale = transform2.localScale;
							if ((object)cardsRoot != null)
							{
								Vector3 lossyScale2 = cardsRoot.lossyScale;
								float z = localScale.z * lossyScale2.z;
								float x = default;
								((Vector3*)(nint)vector)->x = x;
								((Vector3*)(nint)vector)->z = z;
								return vector;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	public int TakenCardCount
	{
		get
		{
			//IL_0044: Expected I4, but got Obj
			HashSet<int> hashSet = takenCards;
			if (takenCards != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.HashSet`1<System.Int32>)+20]");
				return 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool JoinedLate
	{
		get
		{
			return JoinedLate__BackingField;
		}
		private set
		{
			JoinedLate__BackingField = value;
		}
	}

	public int MovingCardCount
	{
		get
		{
			//IL_0044: Expected I4, but got Obj
			HashSet<int> hashSet = movingCards;
			if (movingCards != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.HashSet`1<System.Int32>)+20]");
				return 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public TicketRoom Room
	{
		get
		{
			if ((bool)room)
			{
				return room;
			}
			return room = GetComponentInParent<TicketRoom>();
		}
	}

	private CodeTicketDealer CodeTicketDealer
	{
		get
		{
			if ((bool)codeTicketDealer)
			{
				return codeTicketDealer;
			}
			return codeTicketDealer = GetComponentInParent<CodeTicketDealer>();
		}
	}

	private LuckyGlint LuckyGlint
	{
		get
		{
			if ((bool)luckyGlint)
			{
				return luckyGlint;
			}
			return luckyGlint = GetComponentInParent<LuckyGlint>();
		}
	}

	private TicketTierId LadyLuckLowestTier
	{
		get
		{
			//IL_0076: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj = default;
				if ((nint)obj <= 0)
				{
					return TicketTierId.Common;
				}
				LadyLuckConfig ladyLuckConfig = this.ladyLuckConfig;
				if ((object)this.ladyLuckConfig != null)
				{
					return ladyLuckConfig.LowestTier__BackingField;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (TicketTierId)ex;
		}
	}

	private int NextHiddenPlace
	{
		get
		{
			//IL_0104: Expected I4, but got Obj
			List<int> list = placesBackInCone;
			if (placesBackInCone != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
				if ((nint)0 > (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
					int index = (int)(-1);
					return placesBackInCone.get_Item(index);
				}
				if (cards != null)
				{
					return pouredCardCount + madeCardCount;
				}
				if ((object)cardsRoot != null)
				{
					int childCount = cardsRoot.childCount;
					return childCount + madeCardCount;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public event Action<PileTicket> OnCardWoken
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCardWoken;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<PileTicket> onCardWoken;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardWoken = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardWoken = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardWoken;
				Delegate obj3;
				if ((object)obj == this.m_OnCardWoken)
				{
					this.m_OnCardWoken = onCardWoken;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardWoken;
				}
				object obj4 = this + 208;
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
			Delegate obj = this.m_OnCardWoken;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<PileTicket> onCardWoken;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardWoken = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardWoken = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardWoken;
				Delegate obj3;
				if ((object)obj == this.m_OnCardWoken)
				{
					this.m_OnCardWoken = onCardWoken;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardWoken;
				}
				object obj4 = this + 208;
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

	public event Action<PileTicket> OnCardFrozen
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCardFrozen;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<PileTicket> onCardFrozen;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardFrozen = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardFrozen = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardFrozen;
				Delegate obj3;
				if ((object)obj == this.m_OnCardFrozen)
				{
					this.m_OnCardFrozen = onCardFrozen;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardFrozen;
				}
				object obj4 = this + 216;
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
			Delegate obj = this.m_OnCardFrozen;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<PileTicket> onCardFrozen;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardFrozen = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardFrozen = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardFrozen;
				Delegate obj3;
				if ((object)obj == this.m_OnCardFrozen)
				{
					this.m_OnCardFrozen = onCardFrozen;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardFrozen;
				}
				object obj4 = this + 216;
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

	public event Action<PileTicket, Ticket> OnCardTaken
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCardTaken;
			Action<PileTicket, Ticket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<PileTicket, Ticket> onCardTaken;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardTaken = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket, Ticket>);
					onCardTaken = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardTaken;
				Delegate obj3;
				if ((object)obj == this.m_OnCardTaken)
				{
					this.m_OnCardTaken = onCardTaken;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardTaken;
				}
				object obj4 = this + 224;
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
			Delegate obj = this.m_OnCardTaken;
			Action<PileTicket, Ticket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<PileTicket, Ticket> onCardTaken;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardTaken = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket, Ticket>);
					onCardTaken = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardTaken;
				Delegate obj3;
				if ((object)obj == this.m_OnCardTaken)
				{
					this.m_OnCardTaken = onCardTaken;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardTaken;
				}
				object obj4 = this + 224;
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

	public event Action<IReadOnlyList<PileTicket>, Vector3> OnCardsShifted
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCardsShifted;
			Action<IReadOnlyList<PileTicket>, Vector3> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<IReadOnlyList<PileTicket>, Vector3> onCardsShifted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardsShifted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<IReadOnlyList<PileTicket>, Vector3>);
					onCardsShifted = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardsShifted;
				Delegate obj3;
				if ((object)obj == this.m_OnCardsShifted)
				{
					this.m_OnCardsShifted = onCardsShifted;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardsShifted;
				}
				object obj4 = this + 232;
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
			Delegate obj = this.m_OnCardsShifted;
			Action<IReadOnlyList<PileTicket>, Vector3> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<IReadOnlyList<PileTicket>, Vector3> onCardsShifted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardsShifted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<IReadOnlyList<PileTicket>, Vector3>);
					onCardsShifted = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardsShifted;
				Delegate obj3;
				if ((object)obj == this.m_OnCardsShifted)
				{
					this.m_OnCardsShifted = onCardsShifted;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardsShifted;
				}
				object obj4 = this + 232;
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

	public event Action<PileTicket> OnCardMade
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCardMade;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<PileTicket> onCardMade;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardMade = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardMade = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardMade;
				Delegate obj3;
				if ((object)obj == this.m_OnCardMade)
				{
					this.m_OnCardMade = onCardMade;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardMade;
				}
				object obj4 = this + 240;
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
			Delegate obj = this.m_OnCardMade;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<PileTicket> onCardMade;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardMade = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardMade = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardMade;
				Delegate obj3;
				if ((object)obj == this.m_OnCardMade)
				{
					this.m_OnCardMade = onCardMade;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardMade;
				}
				object obj4 = this + 240;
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

	public event Action<PileTicket> OnCardReturnedToCone
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCardReturnedToCone;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<PileTicket> onCardReturnedToCone;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardReturnedToCone = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardReturnedToCone = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardReturnedToCone;
				Delegate obj3;
				if ((object)obj == this.m_OnCardReturnedToCone)
				{
					this.m_OnCardReturnedToCone = onCardReturnedToCone;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardReturnedToCone;
				}
				object obj4 = this + 248;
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
			Delegate obj = this.m_OnCardReturnedToCone;
			Action<PileTicket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<PileTicket> onCardReturnedToCone;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onCardReturnedToCone = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<PileTicket>);
					onCardReturnedToCone = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnCardReturnedToCone;
				Delegate obj3;
				if ((object)obj == this.m_OnCardReturnedToCone)
				{
					this.m_OnCardReturnedToCone = onCardReturnedToCone;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnCardReturnedToCone;
				}
				object obj4 = this + 248;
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

	private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
	{
		//IL_002c: Expected I, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_00c6: Expected Obj, but got I
		//IL_007d: Expected Obj, but got I4
		//IL_00fc: Expected I, but got Obj
		//IL_02a9: Expected Obj, but got I
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected Obj, but got Unknown
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected Obj, but got Unknown
		//IL_0194: Expected Obj, but got I
		//IL_0134: Expected Obj, but got I
		//IL_013d: Expected Obj, but got I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_01bf: Expected I, but got Obj
		//IL_0301: Expected Obj, but got I
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Expected Obj, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected Obj, but got Unknown
		//IL_0257: Expected Obj, but got I
		//IL_01f7: Expected Obj, but got I
		//IL_0200: Expected Obj, but got I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0359: Expected Obj, but got I
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected Obj, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Expected Obj, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ac;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		nint num3 = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r9_v1 (Il2CppMethodInfo)+v132 @ rax_v44*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				continue;
			}
			goto IL_00ac;
		}
		object obj4 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r9_v1 (Il2CppMethodInfo)+8+v188 @ rdx_v24*8]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rbp_v1 (Il2CppMethodInfo)+50]");
		object obj5 = num4 + 0;
		object obj6 = obj5 + 19;
		object obj7 = obj6 << 4;
		object obj8 = obj7 + num2;
		goto IL_00cb;
		IL_0237:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0246;
		IL_0174:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0183;
		IL_0183:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rax_v9+8]");
		LadyLuckConfig config = ((IConfigsProvider)0).GetConfig<LadyLuckConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ rax_v10 (GameScripts.TicketTiers.LadyLuckConfig)+8] (should have been resolved before IL gen)");
		LadyLuckConfig ladyLuckConfig = default;
		this.ladyLuckConfig = ladyLuckConfig;
		nint num5 = 0;
		nint num6 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0237;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj9 = 0;
		object obj10 = 0;
		while (true)
		{
			object obj11 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ rcx_v21+v342 @ rax_v22*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj10++;
			object obj12 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj12 < 0)
			{
				continue;
			}
			goto IL_0237;
		}
		object obj13 = obj10 + obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ rcx_v21+8+v397 @ rdx_v20*8]");
		nint num7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ rbp_v3 (Il2CppMethodInfo)+50]");
		object obj14 = num7 + 0;
		object obj15 = obj14 + 19;
		object obj16 = obj15 << 4;
		object obj17 = obj16 + num6;
		goto IL_0246;
		IL_0246:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v398 @ rax_v13+8]");
		HeightLuckConfig config2 = ((IConfigsProvider)0).GetConfig<HeightLuckConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v403 @ rax_v14 (GameScripts.TicketTiers.HeightLuckConfig)+8] (should have been resolved before IL gen)");
		HeightLuckConfig heightLuckConfig = default;
		this.heightLuckConfig = heightLuckConfig;
		this.upgradesService = upgradesService;
		return;
		IL_00ac:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rbp_v1 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00cb;
		IL_00cb:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v6+8] (should have been resolved before IL gen)");
		BeginnersLuckConfig beginnersLuckConfig = default;
		this.beginnersLuckConfig = beginnersLuckConfig;
		nint num8 = 0;
		nint num9 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0174;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj18 = 0;
		object obj19 = 0;
		while (true)
		{
			object obj20 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r8_v12+v238 @ rax_v33*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj19++;
			object obj21 = obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj21 < 0)
			{
				continue;
			}
			goto IL_0174;
		}
		object obj22 = obj19 + obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r8_v12+8+v293 @ rdx_v22*8]");
		nint num10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ rbp_v2 (Il2CppMethodInfo)+50]");
		object obj23 = num10 + 0;
		object obj24 = obj23 + 19;
		object obj25 = obj24 << 4;
		object obj26 = obj25 + num9;
		goto IL_0183;
	}

	private void Awake()
	{
		IndexCards();
	}

	public Ticket TakeTicket(PileTicket card, Collider taker, TicketTierId lowestTier = TicketTierId.Common)
	{
		TicketTierId tier = DealTier(card, lowestTier);
		Ticket ticket = MakeTicket(card, tier);
		if ((object)card != null)
		{
			ForgetInCone(card.Index__BackingField);
			if (takenCards != null)
			{
				bool flag = takenCards.Add(card.Index__BackingField);
				if (movingCards != null)
				{
					bool flag2 = movingCards.Remove(card.Index__BackingField);
					Action<PileTicket, Ticket> onCardTaken = this.m_OnCardTaken;
					if (this.m_OnCardTaken != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v147 @ rcx_v7 (System.Action`2<GameScripts.TicketPiles.PileTicket, GameScripts.Tickets.Ticket>)+18] (should have been resolved before IL gen)");
					}
					TicketPileCascade takeCascade = TicketPileCascade.OfTake(taker, maxWakesPerTake);
					card.Remove(takeCascade);
					CodeTicketDealer codeTicketDealer = CodeTicketDealer;
					if ((object)codeTicketDealer != null)
					{
						codeTicketDealer.DealCodeFragmentIfDue(ticket);
						return ticket;
					}
				}
			}
		}
		return (Ticket)(object)new NullReferenceException();
	}

	public Ticket TakeTicketOfTier(PileTicket card, Collider taker, TicketTierId tier)
	{
		Ticket ticket = MakeTicket(card, tier);
		if ((object)card != null)
		{
			ForgetInCone(card.Index__BackingField);
			if (takenCards != null)
			{
				bool flag = takenCards.Add(card.Index__BackingField);
				if (movingCards != null)
				{
					bool flag2 = movingCards.Remove(card.Index__BackingField);
					Action<PileTicket, Ticket> onCardTaken = this.m_OnCardTaken;
					if (this.m_OnCardTaken != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rcx_v7 (System.Action`2<GameScripts.TicketPiles.PileTicket, GameScripts.Tickets.Ticket>)+18] (should have been resolved before IL gen)");
					}
					TicketPileCascade takeCascade = TicketPileCascade.OfTake(taker, maxWakesPerTake);
					card.Remove(takeCascade);
					CodeTicketDealer codeTicketDealer = CodeTicketDealer;
					if ((object)codeTicketDealer != null)
					{
						codeTicketDealer.DealCodeFragmentIfDue(ticket);
						return ticket;
					}
				}
			}
		}
		return (Ticket)(object)new NullReferenceException();
	}

	public Ticket ClearCard(PileTicket card, Collider taker)
	{
		if ((object)card != null)
		{
			ForgetInCone(card.Index__BackingField);
			if (takenCards != null)
			{
				bool flag = takenCards.Add(card.Index__BackingField);
				if (movingCards != null)
				{
					bool flag2 = movingCards.Remove(card.Index__BackingField);
					Action<PileTicket, Ticket> onCardTaken = this.m_OnCardTaken;
					if (this.m_OnCardTaken != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v166 @ rcx_v6 (System.Action`2<GameScripts.TicketPiles.PileTicket, GameScripts.Tickets.Ticket>)+18] (should have been resolved before IL gen)");
					}
					TicketPileCascade takeCascade = TicketPileCascade.OfTake(taker, maxWakesPerTake);
					card.Remove(takeCascade);
					CodeTicketDealer codeTicketDealer = CodeTicketDealer;
					if ((object)codeTicketDealer != null)
					{
						if (!codeTicketDealer.IsFragmentDue)
						{
							return null;
						}
						TicketTierId tier = DealTier(card, TicketTierId.Common);
						Ticket ticket = MakeTicket(card, tier);
						CodeTicketDealer codeTicketDealer2 = CodeTicketDealer;
						if ((object)codeTicketDealer2 != null)
						{
							codeTicketDealer2.DealCodeFragmentIfDue(ticket);
							return ticket;
						}
					}
				}
			}
		}
		return (Ticket)(object)new NullReferenceException();
	}

	private unsafe Ticket MakeTicket(PileTicket card, TicketTierId tier)
	{
		//IL_00ef: Expected VT, but got Ref
		//IL_00ef: Expected VT, but got Ref
		if ((object)card != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Transform parent = transform.parent;
				Ticket ticket = AssetsProvider.Instantiate(card.TicketPrefab__BackingField, parent);
				if ((object)card.Model__BackingField != null)
				{
					Vector3 position = card.Model__BackingField.position;
					if ((object)card.Model__BackingField != null)
					{
						Quaternion rotation = card.Model__BackingField.rotation;
						if ((object)ticket != null)
						{
							object obj = default;
							object obj2 = default;
							ticket.PlaceAt((Vector3)(&obj), (Quaternion)(&obj2));
							ticket.Initialize(tier, Id__BackingField, card.Index__BackingField);
							return ticket;
						}
					}
				}
			}
		}
		return (Ticket)(object)new NullReferenceException();
	}

	private unsafe TicketTierId DealTier(PileTicket card, TicketTierId lowestTier)
	{
		//IL_03df: Expected I4, but got Obj
		//IL_021d: Expected VT, but got Ref
		//IL_02a4: Expected F4, but got I4
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected Obj, but got Unknown
		//IL_0309: Invalid comparison between I4 and F4
		//IL_0318: Expected F4, but got I4
		TicketRoom ticketRoom = Room;
		if ((object)ticketRoom != null)
		{
			int takenCardCount = ticketRoom.TakenCardCount;
			BeginnersLuckConfig beginnersLuckConfig = this.beginnersLuckConfig;
			if ((object)this.beginnersLuckConfig != null)
			{
				if (takenCardCount >= beginnersLuckConfig.TicketCount__BackingField)
				{
					LuckyGlint luckyGlint = ((!this.luckyGlint) ? (this.luckyGlint = GetComponentInParent<LuckyGlint>()) : this.luckyGlint);
					if ((object)luckyGlint != null)
					{
						TicketTierId lowestTier2 = luckyGlint.GetLowestTier(card);
						if (upgradesService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							object obj = default;
							TicketTierId ticketTierId;
							if ((nint)obj > 0)
							{
								LadyLuckConfig ladyLuckConfig = this.ladyLuckConfig;
								if ((object)this.ladyLuckConfig == null)
								{
									goto IL_03d1;
								}
								ticketTierId = ladyLuckConfig.LowestTier__BackingField;
							}
							else
							{
								ticketTierId = TicketTierId.Common;
							}
							if (lowestTier2 > ticketTierId)
							{
								ticketTierId = lowestTier2;
							}
							if (lowestTier > ticketTierId)
							{
								ticketTierId = lowestTier;
							}
							if (upgradesService != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
								HeightLuckConfig heightLuckConfig = this.heightLuckConfig;
								if ((object)card != null)
								{
									Transform transform = card.transform;
									BoxCollider box = card.Box;
									if ((object)box != null)
									{
										Vector3 center = box.center;
										if ((object)transform != null)
										{
											object obj2 = default;
											Vector3 vector = transform.TransformPoint((Vector3)(&obj2));
											Transform transform2 = base.transform;
											if ((object)transform2 != null)
											{
												Vector3 position = transform2.position;
												if ((object)this.heightLuckConfig != null)
												{
													bool flag = heightLuckConfig.StartHeight__BackingField == heightLuckConfig.TopHeight__BackingField;
													Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180664EF0h\"");
													float num = 0f;
													if (!flag)
													{
														float num2 = heightLuckConfig.TopHeight__BackingField - heightLuckConfig.StartHeight__BackingField;
														object obj4 = default;
														object obj3 = obj4 - position.y;
														float num3 = (float)obj3 - heightLuckConfig.StartHeight__BackingField;
														float num4 = num3 / num2;
														bool flag2 = 0f > num4;
														num = 0f;
														if (!flag2)
														{
															bool flag3 = !(1f > num4);
															num = 1f;
															if (!flag3)
															{
																num = num4;
															}
														}
													}
													if ((object)tiersConfig != null)
													{
														float num5 = num * heightLuckConfig.LuckAtTop__BackingField;
														object obj5 = default;
														float luck = num5 + (float)obj5;
														return tiersConfig.RollTier(luck, ticketTierId);
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				else if ((object)this.beginnersLuckConfig != null)
				{
					return beginnersLuckConfig.Tier__BackingField;
				}
			}
		}
		goto IL_03d1;
		IL_03d1:
		NullReferenceException ex = new NullReferenceException();
		return (TicketTierId)ex;
	}

	private unsafe float GetHeightLuck(PileTicket card)
	{
		//IL_009a: Expected VT, but got Ref
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_018e: Invalid comparison between I4 and F4
		//IL_019d: Expected F4, but got I4
		//IL_0132: Expected F4, but got I4
		HeightLuckConfig heightLuckConfig = this.heightLuckConfig;
		if ((object)card != null)
		{
			Transform transform = card.transform;
			BoxCollider box = card.Box;
			if ((object)box != null)
			{
				Vector3 center = box.center;
				if ((object)transform != null)
				{
					object obj = default;
					Vector3 vector = transform.TransformPoint((Vector3)(&obj));
					Transform transform2 = base.transform;
					if ((object)transform2 != null)
					{
						Vector3 position = transform2.position;
						if ((object)this.heightLuckConfig != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018066544Dh\"");
							float num;
							if (heightLuckConfig.StartHeight__BackingField == heightLuckConfig.TopHeight__BackingField)
							{
								num = 0f;
							}
							else
							{
								float num2 = heightLuckConfig.TopHeight__BackingField - heightLuckConfig.StartHeight__BackingField;
								object obj3 = default;
								object obj2 = obj3 - position.y;
								float num3 = (float)obj2 - heightLuckConfig.StartHeight__BackingField;
								float num4 = num3 / num2;
								bool flag = 0f > num4;
								num = 0f;
								if (!flag)
								{
									bool flag2 = !(1f > num4);
									num = 1f;
									if (!flag2)
									{
										num = num4;
									}
								}
							}
							return num * heightLuckConfig.LuckAtTop__BackingField;
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private static TicketTierId Highest(TicketTierId tier, TicketTierId other)
	{
		TicketTierId ticketTierId = default;
		if (tier > ticketTierId)
		{
		}
		return tier;
	}

	public Ticket GetTicketPrefab(int cardIndex)
	{
		//IL_0092: Expected Obj, but got I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		if (cardIndex < pouredCardCount)
		{
			Ticket[] array = cardTicketPrefabs;
			if (cardIndex < array.Length)
			{
				return array[cardIndex];
			}
		}
		else
		{
			PileTicket[] array2 = hiddenCardVariants;
			int num = cardIndex >> 16;
			int num2 = num ^ cardIndex;
			object obj = num2 * 2146121005;
			object obj2 = obj >> 15;
			object obj3 = obj2 ^ obj;
			object obj4 = obj3 * 2221713035L;
			object obj5 = obj4 >> 16;
			object obj6 = obj5 ^ obj4;
			object obj7 = obj6 % array2.Length;
			if ((nint)obj7 < array2.Length)
			{
				PileTicket pileTicket = array2[obj7];
				return pileTicket.TicketPrefab__BackingField;
			}
		}
		return (Ticket)(object)new IndexOutOfRangeException();
	}

	public unsafe void HoldHiddenCards(int count)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Ref, but got Unknown
		if (hiddenCardVariants != null)
		{
			PileTicket[] array = hiddenCardVariants;
			if (array.Length > 0)
			{
				ref PileTicket[] array2 = ref *(PileTicket[]*)(this + 152);
				bool flag = count < 0;
				int num = 0;
				if (!flag)
				{
					num = count;
				}
				int newSize = num + pouredCardCount;
				Array.Resize(ref array2, newSize);
				return;
			}
		}
		string text = name;
		string message = text + " has no card prefabs to make hidden cards from.";
		Debug.LogError(message, this);
	}

	public unsafe PileTicket MakeHiddenCard(Vector3 position, Quaternion rotation)
	{
		//IL_02bd: Expected VT, but got Ref
		//IL_02bd: Expected VT, but got Ref
		//IL_011d: Expected VT, but got Ref
		//IL_011d: Expected VT, but got Ref
		List<int> list = cardsInConeInOrder;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj = default;
		object obj2 = default;
		PileTicket pileTicket;
		if ((nint)0 > (nint)0)
		{
			List<int> list2 = cardsInConeInOrder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rdx_v18 (System.Collections.Generic.List`1<System.Int32>)+18]");
			int index = (int)(-1);
			int num = cardsInConeInOrder.get_Item(index);
			List<int> list3 = cardsInConeInOrder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rdx_v21 (System.Collections.Generic.List`1<System.Int32>)+18]");
			int index2 = (int)(-1);
			cardsInConeInOrder.RemoveAt(index2);
			bool flag = cardsInCone.Remove(num);
			PileTicket[] array = cards;
			if (num >= array.Length)
			{
				return (PileTicket)(object)new IndexOutOfRangeException();
			}
			Transform transform = array[num].transform;
			float x = rotation.x;
			float x2 = position.x;
			transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
			GameObject gameObject = array[num].gameObject;
			gameObject.SetActive(value: true);
			pileTicket = array[num];
		}
		else
		{
			List<int> list4 = placesBackInCone;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v12 (System.Collections.Generic.List`1<System.Int32>)+18]");
			int index4;
			if ((nint)0 > (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v12 (System.Collections.Generic.List`1<System.Int32>)+18]");
				int index3 = (int)(-1);
				int num2 = list4.get_Item(index3);
				index4 = num2;
			}
			else
			{
				int num3 = ((cards == null) ? cardsRoot.childCount : pouredCardCount);
				index4 = madeCardCount + num3;
			}
			List<int> list5 = placesBackInCone;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rax_v14 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)0 > (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rax_v14 (System.Collections.Generic.List`1<System.Int32>)+18]");
				int index5 = (int)(-1);
				list5.RemoveAt(index5);
			}
			PileTicket pileTicket2 = PlaceHiddenCard(index4);
			Transform transform2 = pileTicket2.transform;
			float x = rotation.x;
			float x2 = position.x;
			transform2.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
			pileTicket = pileTicket2;
		}
		bool flag2 = movedCards.Add(pileTicket.Index__BackingField);
		Action<PileTicket> onCardMade = this.m_OnCardMade;
		if (this.m_OnCardMade != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v486 @ rcx_v6 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
		}
		return pileTicket;
	}

	private unsafe PileTicket TakeOutOfCone(Vector3 position, Quaternion rotation)
	{
		//IL_00d6: Expected VT, but got Ref
		//IL_00d6: Expected VT, but got Ref
		List<int> list = cardsInConeInOrder;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rdx_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
		int index = (int)(-1);
		int num = cardsInConeInOrder.get_Item(index);
		List<int> list2 = cardsInConeInOrder;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rdx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
		int index2 = (int)(-1);
		cardsInConeInOrder.RemoveAt(index2);
		bool flag = cardsInCone.Remove(num);
		PileTicket[] array = cards;
		if (num < array.Length)
		{
			Transform transform = array[num].transform;
			object obj = default;
			object obj2 = default;
			transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
			GameObject gameObject = array[num].gameObject;
			gameObject.SetActive(value: true);
			return array[num];
		}
		return (PileTicket)(object)new IndexOutOfRangeException();
	}

	private unsafe PileTicket MakeNextHiddenCard(Vector3 position, Quaternion rotation)
	{
		//IL_01b4: Expected VT, but got Ref
		//IL_01b4: Expected VT, but got Ref
		List<int> list = placesBackInCone;
		if (placesBackInCone != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
			int index2;
			if ((nint)0 > (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rax_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
				int index = (int)(-1);
				int num = placesBackInCone.get_Item(index);
				index2 = num;
			}
			else
			{
				int childCount;
				if (cards != null)
				{
					childCount = pouredCardCount;
				}
				else
				{
					if ((object)cardsRoot == null)
					{
						goto IL_01b9;
					}
					childCount = cardsRoot.childCount;
				}
				index2 = madeCardCount + childCount;
			}
			List<int> list2 = placesBackInCone;
			if (placesBackInCone != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v5 (System.Collections.Generic.List`1<System.Int32>)+18]");
				if ((nint)0 > (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v5 (System.Collections.Generic.List`1<System.Int32>)+18]");
					int index3 = (int)(-1);
					placesBackInCone.RemoveAt(index3);
				}
				PileTicket pileTicket = PlaceHiddenCard(index2);
				if ((object)pileTicket != null)
				{
					Transform transform = pileTicket.transform;
					if ((object)transform != null)
					{
						object obj = default;
						object obj2 = default;
						transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
						return pileTicket;
					}
				}
			}
		}
		goto IL_01b9;
		IL_01b9:
		return (PileTicket)(object)new NullReferenceException();
	}

	internal void ReturnToCone(PileTicket card)
	{
		//IL_0069: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I
		//IL_00d8: Expected Obj, but got I
		if (cardsInCone.Add(card.Index__BackingField))
		{
			List<int> list = cardsInConeInOrder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r9_v4+18]");
			if (num >= 0)
			{
				list.AddWithResize(card.Index__BackingField);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj3 = (nint)0 + (nint)1;
				_ = card.Index__BackingField;
			}
			bool flag = movingCards.Remove(card.Index__BackingField);
			GameObject gameObject = card.gameObject;
			gameObject.SetActive(value: false);
			Action<PileTicket> onCardReturnedToCone = this.m_OnCardReturnedToCone;
			if (this.m_OnCardReturnedToCone != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v183 @ rcx_v10 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	private void ForgetInCone(int cardIndex)
	{
		if (cardsInCone.Remove(cardIndex))
		{
			bool flag = cardsInConeInOrder.Remove(cardIndex);
		}
	}

	private PileTicket PlaceHiddenCard(int index)
	{
		//IL_01fc: Expected I4, but got Obj
		//IL_0225: Expected Obj, but got I4
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0076: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I
		//IL_0105: Expected I, but got Obj
		//IL_0115: Expected Obj, but got I
		//IL_012f: Expected Obj, but got I
		//IL_01a3: Expected Obj, but got I4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected I4, but got Unknown
		InjectionMethod injectionMethod = (InjectionMethod)hiddenCardVariants;
		int num = index >> 16;
		int num2 = num ^ index;
		object obj = num2 * 2146121005;
		object obj2 = obj >> 15;
		object obj3 = obj2 ^ obj;
		Transform transform = (Transform)(obj3 * 2221713035L);
		bool flag = hiddenCardVariants == null;
		PileTicket pileTicket = (PileTicket)(object)this;
		if (!flag)
		{
			object obj4 = (object)transform >> 16;
			object obj5 = obj4 ^ (object)transform;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+18]");
			object obj6 = obj5 % 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+18]");
			if ((nint)obj6 >= 0)
			{
				goto IL_0276;
			}
			transform = cardsRoot;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+20+v61 @ rdx_v8*8]");
			pileTicket = (PileTicket)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+20+v61 @ rdx_v8*8]");
			PileTicket pileTicket2 = AssetsProvider.Instantiate((PileTicket)0, cardsRoot);
			bool flag2 = (object)pileTicket2 == null;
			injectionMethod = InjectionMethod.GameObjectHierarchy;
			if (!flag2)
			{
				pileTicket2.Index__BackingField = index;
				PileTicket[] array = cards;
				bool flag3 = cards == null;
				injectionMethod = InjectionMethod.GameObjectHierarchy;
				if (!flag3)
				{
					nint num3 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rdx_v10 (Il2CppClass<GameScripts.TicketPiles.PileTicket[]>)+40]");
					transform = (Transform)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rdx_v10 (Il2CppClass<GameScripts.TicketPiles.PileTicket[]>)+40]");
					PileTicket pileTicket3 = AssetsProvider.Instantiate(pileTicket2, (Transform)0);
					bool flag4 = (object)pileTicket3 == null;
					injectionMethod = InjectionMethod.GameObjectHierarchy;
					pileTicket = pileTicket2;
					if (!flag4)
					{
						if (index < array.Length)
						{
							array[index] = pileTicket2;
							object obj7 = index - pouredCardCount;
							int num4 = madeCardCount;
							int num5 = obj7 + 1;
							if (madeCardCount <= num5)
							{
								num4 = num5;
							}
							madeCardCount = num4;
							return pileTicket2;
						}
						goto IL_0276;
					}
					PileTicket pileTicket4 = AssetsProvider.Instantiate(pileTicket, transform, injectionMethod);
					throw pileTicket4;
				}
			}
		}
		throw new NullReferenceException();
		IL_0276:
		return (PileTicket)(object)new IndexOutOfRangeException();
	}

	private PileTicket HiddenCardVariant(int cardIndex)
	{
		//IL_0033: Expected Obj, but got I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		PileTicket[] array = hiddenCardVariants;
		int num = cardIndex >> 16;
		int num2 = num ^ cardIndex;
		object obj = num2 * 2146121005;
		object obj2 = obj >> 15;
		object obj3 = obj2 ^ obj;
		object obj4 = obj3 * 2221713035L;
		object obj5 = obj4 >> 16;
		object obj6 = obj5 ^ obj4;
		object obj7 = obj6 % array.Length;
		if ((nint)obj7 < array.Length)
		{
			return array[obj7];
		}
		return (PileTicket)(object)new IndexOutOfRangeException();
	}

	public PileTicket GetCard(int cardIndex)
	{
		if (!takenCards.Contains(cardIndex) && !cardsInCone.Contains(cardIndex))
		{
			PileTicket[] array = cards;
			if (cardIndex < array.Length)
			{
				if (!array[cardIndex])
				{
					goto IL_00e9;
				}
				PileTicket[] array2 = cards;
				if (cardIndex < array2.Length)
				{
					return array2[cardIndex];
				}
			}
			return (PileTicket)(object)new IndexOutOfRangeException();
		}
		goto IL_00e9;
		IL_00e9:
		return null;
	}

	public bool HasMoved(int cardIndex)
	{
		//IL_002b: Expected I4, but got Obj
		if (movedCards != null)
		{
			return movedCards.Contains(cardIndex);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool WasPouredGripping(int cardIndex)
	{
		//IL_000f: Expected Obj, but got I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		object obj = cardIndex - grippingCardCount;
		int num = cardIndex ^ grippingCardCount;
		int num2 = cardIndex ^ obj;
		int num3 = num & num2;
		bool flag = num3 < 0;
		bool flag2 = (nint)obj < 0;
		return flag2 != flag;
	}

	internal void JoinLate()
	{
		JoinedLate__BackingField = true;
	}

	internal void RememberMoved(PileTicket card)
	{
		bool flag = movedCards.Add(card.Index__BackingField);
		bool flag2 = movingCards.Add(card.Index__BackingField);
		Action<PileTicket> onCardWoken = this.m_OnCardWoken;
		if (this.m_OnCardWoken != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v115 @ rcx_v5 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
		}
	}

	internal void ReportFrozen(PileTicket card)
	{
		bool flag = movingCards.Remove(card.Index__BackingField);
		Action<PileTicket> onCardFrozen = this.m_OnCardFrozen;
		if (this.m_OnCardFrozen != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v66 @ rcx_v4 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
		}
	}

	internal void ReportShifted(IReadOnlyList<PileTicket> shiftedCards, Vector3 shift)
	{
		Action<IReadOnlyList<PileTicket>, Vector3> onCardsShifted = this.m_OnCardsShifted;
		if (this.m_OnCardsShifted != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v0 @ rcx_v1 (System.Action`2<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>, UnityEngine.Vector3>)+18] (should have been resolved before IL gen)");
		}
	}

	public TicketPileData CaptureSaveData()
	{
		List<int> fallingCards = new List<int>();
		byte[] array = PackMovedCardPoses(fallingCards);
		List<int> list = new List<int>(takenCards);
		byte[] movedCardPoses = default;
		List<int> fallingCards2 = default;
		bool joinedLate = default;
		return new TicketPileData(Id__BackingField, pourFingerprint, list, movedCardPoses, fallingCards2, joinedLate);
	}

	public void RestoreSaveData(TicketPileData data)
	{
		//IL_0231: Expected Obj, but got I4
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected I4, but got Unknown
		//IL_026a: Expected Obj, but got I4
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected Obj, but got Unknown
		//IL_0281: Expected Obj, but got I4
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected I4, but got Unknown
		//IL_02ce: Expected Obj, but got I
		//IL_02fc: Expected Obj, but got I4
		if (data.PourFingerprint__BackingField == pourFingerprint)
		{
			int num = 0;
			int num2 = 0;
			while (true)
			{
				List<int> list = data.TakenCards__BackingField;
				int num3 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v14 (System.Collections.Generic.List`1<System.Int32>)+18]");
				if ((nint)num3 >= (nint)0)
				{
					break;
				}
				int num4 = list.get_Item(num);
				if (IsPlaceInPile(num4) && takenCards.Add(num4))
				{
					if (num4 >= pouredCardCount)
					{
						int num5 = madeCardCount;
						object obj = num4 - pouredCardCount;
						int num6 = obj + 1;
						if (madeCardCount <= num6)
						{
							num5 = num6;
						}
						madeCardCount = num5;
					}
					PileTicket[] array = cards;
					if (array[num4] != null)
					{
						GameObject gameObject = array[num4].gameObject;
						gameObject.SetActive(value: false);
						GameObject obj2 = array[num4].gameObject;
						UnityEngine.Object.Destroy(obj2);
					}
				}
				num++;
				num2 = num;
			}
			RestoreMovedCardPoses(data.MovedCardPoses__BackingField);
			List<int> list2 = placesBackInCone;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rcx_v13 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			_ = 0;
			int num7 = ((cards == null) ? cardsRoot.childCount : pouredCardCount);
			object obj3 = madeCardCount - 1;
			int num8 = obj3 + num7;
			if (num8 < pouredCardCount)
			{
				return;
			}
			object obj4 = num8 * 8;
			object obj5 = obj4 + 32;
			object obj6 = 0;
			TicketPileData ticketPileData = data;
			do
			{
				if (!takenCards.Contains(num8))
				{
					PileTicket[] array2 = cards;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r14_v7+v98 @ rax_v22 (GameScripts.TicketPiles.PileTicket[])]");
					ticketPileData = (TicketPileData)0;
					if (obj6 == null)
					{
						obj6 = 1;
					}
					if ((UnityEngine.Object)(object)ticketPileData == null)
					{
						placesBackInCone.Add(num8);
					}
				}
				num8--;
				obj5 -= 8;
			}
			while (num8 >= pouredCardCount);
		}
		else
		{
			string text = name;
			string message = text + " has been poured anew since the save, so it starts full again.";
			Debug.LogWarning(message, this);
		}
	}

	public void WakeCardsFallingIn(TicketPileData data)
	{
		//IL_007c: Expected Obj, but got I4
		//IL_011d: Expected Obj, but got I4
		if (data.PourFingerprint__BackingField != pourFingerprint)
		{
			return;
		}
		List<int> list = data.FallingCards__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rbp_v4 (System.Collections.Generic.List`1<System.Int32>)+18]");
		if ((nint)0 == 0)
		{
			return;
		}
		TicketPileCascade takeCascade = new TicketPileCascade(null, maxWakesPerTake);
		object obj = 0;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rbp_v4 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num3 < (nint)0)
			{
				int num4 = list.get_Item(num);
				PileTicket[] array = cards;
				PileTicket pileTicket;
				if (num4 < array.Length)
				{
					int cardIndex = list.get_Item(num);
					PileTicket card = GetCard(cardIndex);
					pileTicket = card;
				}
				else
				{
					pileTicket = null;
				}
				if (obj == null)
				{
					obj = 1;
				}
				if (pileTicket != null)
				{
					pileTicket.Wake(takeCascade);
				}
				num++;
				num2 = num;
				continue;
			}
			break;
		}
	}

	public int ReturnBuriedMadeCards()
	{
		//IL_0259: Expected I4, but got Obj
		//IL_0288: Expected Obj, but got I4
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected I4, but got Unknown
		//IL_0061: Expected Obj, but got I4
		//IL_0074: Expected Obj, but got I4
		//IL_037b: Expected Obj, but got I4
		//IL_0318: Expected Obj, but got I4
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I4, but got Unknown
		//IL_019a: Expected Obj, but got I4
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected Obj, but got Unknown
		int num;
		if (cards != null)
		{
			num = pouredCardCount;
		}
		else
		{
			if ((object)cardsRoot == null)
			{
				goto IL_024b;
			}
			int childCount = cardsRoot.childCount;
			num = childCount;
		}
		object obj = madeCardCount - 1;
		int num2 = obj + num;
		bool flag = num2 < pouredCardCount;
		int num3 = 0;
		if (flag)
		{
			goto IL_0246;
		}
		num3 = 0;
		object obj2 = 0;
		bool flag3 = default;
		while (true)
		{
			PileTicket card = GetCard(num2);
			if (obj2 == null)
			{
				obj2 = 1;
			}
			if (!(card == null))
			{
				if ((object)card == null)
				{
					break;
				}
				if (card.CutsIntoAnotherCard(0.005f))
				{
					Unmake(card);
					num3++;
					bool flag2 = flag3;
				}
			}
			num2--;
			if (num2 >= pouredCardCount)
			{
				continue;
			}
			goto IL_00eb;
		}
		goto IL_024b;
		IL_00eb:
		if (num3 <= 0)
		{
			goto IL_0246;
		}
		bool flag4 = default;
		while (true)
		{
			int num4 = pouredCardCount;
			object obj3 = 0;
			while (true)
			{
				int num5;
				if (cards != null)
				{
					num5 = pouredCardCount;
				}
				else
				{
					if ((object)cardsRoot == null)
					{
						break;
					}
					int childCount2 = cardsRoot.childCount;
					bool flag2 = (byte)childCount2 != 0;
					num5 = childCount2;
				}
				object obj4 = num5 + madeCardCount;
				if (num4 < (nint)obj4)
				{
					PileTicket card2 = GetCard(num4);
					if (obj2 == null)
					{
						obj2 = 1;
					}
					if (!(card2 == null))
					{
						if ((object)card2 == null)
						{
							break;
						}
						if (!card2.IsAwake && !card2.IsSupported())
						{
							Unmake(card2);
							obj3++;
							bool flag2 = flag4;
						}
					}
					num4++;
					continue;
				}
				goto IL_021c;
			}
			break;
			IL_021c:
			num3 += obj3;
			if ((nint)obj3 > 0)
			{
				continue;
			}
			goto IL_0246;
		}
		goto IL_024b;
		IL_0246:
		return num3;
		IL_024b:
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public void WakePouredCardsLeftHanging()
	{
		//IL_0019: Expected Obj, but got I4
		//IL_001e: Expected I, but got Obj
		//IL_0227: Expected I, but got Obj
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0087: Expected Obj, but got I4
		//IL_00bb: Expected I, but got Obj
		//IL_00db: Expected I, but got Obj
		List<PileTicket> list = new List<PileTicket>();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E9740");
		object obj = 0;
		nint num = unchecked((nint)null);
		HashSet<int>.Enumerator enumerator = default;
		PileTicket pileTicket4 = default;
		while (true)
		{
			if (enumerator.MoveNext())
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rax_v7+10]");
				PileTicket pileTicket;
				if ((nint)0 < (nint)pouredCardCount)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rax_v7+10]");
					PileTicket card = GetCard(0);
					pileTicket = card;
				}
				else
				{
					pileTicket = null;
				}
				if (obj == null)
				{
					obj = 1;
				}
				bool flag = pileTicket != null;
				bool flag2 = !flag;
				num = unchecked((nint)null);
				if (flag2)
				{
					continue;
				}
				if ((object)pileTicket == null)
				{
					break;
				}
				bool isAwake = pileTicket.IsAwake;
				num = unchecked((nint)null);
				if (!isAwake)
				{
					bool flag3 = pileTicket.IsSupported();
					num = unchecked((nint)null);
					if (!flag3)
					{
						list.Add(pileTicket);
						num = 0;
					}
				}
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			TicketPileCascade takeCascade = new TicketPileCascade(null, maxWakesPerTake);
			PileTicket pileTicket2 = null;
			PileTicket pileTicket3 = null;
			while ((nint)pileTicket3 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				pileTicket4.Wake(takeCascade);
				pileTicket2 = (PileTicket)(pileTicket2 + 1);
				pileTicket3 = pileTicket2;
			}
			return;
		}
		throw new NullReferenceException();
	}

	private void Unmake(PileTicket card)
	{
		//IL_00a1: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I
		//IL_0110: Expected Obj, but got I
		PileTicket[] array = cards;
		int num = card.Index__BackingField;
		array[num] = null;
		bool flag = movedCards.Remove(card.Index__BackingField);
		bool flag2 = movingCards.Remove(card.Index__BackingField);
		List<int> list = placesBackInCone;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rcx_v9 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rcx_v9 (System.Collections.Generic.List`1<System.Int32>)+10]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rcx_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rcx_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r9_v3+18]");
		if (num2 >= 0)
		{
			list.AddWithResize(card.Index__BackingField);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rcx_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
			object obj3 = (nint)0 + (nint)1;
			_ = card.Index__BackingField;
		}
		GameObject gameObject = card.gameObject;
		gameObject.SetActive(value: false);
		GameObject obj4 = card.gameObject;
		UnityEngine.Object.Destroy(obj4);
	}

	private void FindPlacesBackInCone()
	{
		//IL_0070: Expected Obj, but got I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected I4, but got Unknown
		//IL_00a9: Expected Obj, but got I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00c0: Expected Obj, but got I4
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_019b: Expected Obj, but got I
		//IL_0123: Expected Obj, but got I4
		List<int> list = placesBackInCone;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v2 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		int num = ((cards == null) ? cardsRoot.childCount : pouredCardCount);
		object obj = madeCardCount - 1;
		int num2 = obj + num;
		if (num2 < pouredCardCount)
		{
			return;
		}
		object obj2 = num2 * 8;
		object obj3 = obj2 + 32;
		object obj4 = 0;
		do
		{
			if (!takenCards.Contains(num2))
			{
				PileTicket[] array = cards;
				if (obj4 == null)
				{
					obj4 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r14_v7+v81 @ rax_v12 (GameScripts.TicketPiles.PileTicket[])]");
				if ((UnityEngine.Object)0 == null)
				{
					placesBackInCone.Add(num2);
				}
			}
			num2--;
			obj3 -= 8;
		}
		while (num2 >= pouredCardCount);
	}

	private unsafe void IndexCards()
	{
		//IL_049a: Expected Obj, but got I
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_00f9: Expected Obj, but got I4
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Expected Obj, but got Unknown
		//IL_019f: Expected Obj, but got I
		//IL_03ad: Expected Obj, but got Ref
		//IL_03c4: Expected Obj, but got Ref
		//IL_03d6: Expected Obj, but got Ref
		//IL_03ed: Expected Obj, but got I4
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected Obj, but got Unknown
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Expected Obj, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Expected Obj, but got Unknown
		//IL_044c: Expected I4, but got Obj
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Expected Obj, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected Obj, but got Unknown
		//IL_02c5: Expected Obj, but got I
		//IL_0212: Expected I, but got Obj
		//IL_022f: Expected Obj, but got I
		//IL_0252: Expected Obj, but got I
		//IL_0263: Expected Obj, but got I
		//IL_02ec: Expected Obj, but got I
		//IL_04bc: Expected I4, but got Obj
		Component component = cardsRoot;
		bool flag = (object)cardsRoot == null;
		IntPtr intPtr = default;
		PileTicket[] array = (PileTicket[])(nint)intPtr;
		if (!flag)
		{
			PileTicket[] componentsInChildren = cardsRoot.GetComponentsInChildren<PileTicket>(includeInactive: true);
			component = (Component)(this + 152);
			cards = componentsInChildren;
			PileTicket[] array2 = cards;
			bool flag2 = cards == null;
			array = componentsInChildren;
			if (!flag2)
			{
				array = cards;
				pouredCardCount = array2.Length;
				if (cards != null)
				{
					PileTicket[] array3 = (PileTicket[])(object)(cardTicketPrefabs = new Ticket[array.Length]);
					PileTicket[] array4 = cards;
					bool flag3 = cards == null;
					array = array3;
					component = null;
					if (!flag3)
					{
						object obj = 32;
						Component component2 = null;
						array = array3;
						component = null;
						object obj4 = default;
						while (true)
						{
							PileTicket[] array5 = cards;
							if ((nint)component < array4.Length)
							{
								if (cards == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r14_v5+v86 @ rsi_v5 (GameScripts.TicketPiles.PileTicket[])]");
								if ((nint)0 == 0)
								{
									break;
								}
								PileTicket[] array6 = cards;
								Ticket[] array7 = cardTicketPrefabs;
								if (cards == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r14_v5+v121 @ rax_v25 (GameScripts.TicketPiles.PileTicket[])]");
								object obj2 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r14_v5+v121 @ rax_v25 (GameScripts.TicketPiles.PileTicket[])]");
								if ((nint)0 == 0 || cardTicketPrefabs == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rsi_v7+20]");
								if ((nint)0 != 0)
								{
									nint num = (nint)array7;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rsi_v7+20]");
									nint num2 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v514 @ rdx_v21 (Il2CppClass<GameScripts.Tickets.Ticket[]>)+40]");
									PileTicket[] componentsInChildren2 = ((Component)num2).GetComponentsInChildren<PileTicket>(includeInactive: false);
									bool flag4 = componentsInChildren2 == null;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v514 @ rdx_v21 (Il2CppClass<GameScripts.Tickets.Ticket[]>)+40]");
									array = (PileTicket[])0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rsi_v7+20]");
									component = (Component)0;
									if (flag4)
									{
										PileTicket[] componentsInChildren3 = component.GetComponentsInChildren<PileTicket>((byte)(int)array != 0);
										throw componentsInChildren3;
									}
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rsi_v7+20]");
								_ = 0;
								array4 = cards;
								component2 = (Component)(component2 + 1);
								obj += 8;
								bool flag5 = cards == null;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rsi_v7+20]");
								array = (PileTicket[])0;
								component = component2;
								if (flag5)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rsi_v7+20]");
								array = (PileTicket[])0;
								component = component2;
								continue;
							}
							if (cards == null)
							{
								break;
							}
							int num3 = array5.Length;
							object obj3 = cards + 32;
							Component component3 = null;
							while (true)
							{
								if ((nint)component3 < array5.Length)
								{
									component = (Component)obj3;
									if (obj3 == null)
									{
										break;
									}
									Transform transform = ((Component)obj3).transform;
									bool flag6 = (object)transform == null;
									array = null;
									if (flag6)
									{
										break;
									}
									Vector3 localPosition = transform.localPosition;
									PileTicket[] componentsInChildren4 = ((Component)(&obj4)).GetComponentsInChildren<PileTicket>(includeInactive: false);
									PileTicket[] componentsInChildren5 = ((Component)(&obj4)).GetComponentsInChildren<PileTicket>(includeInactive: false);
									PileTicket[] componentsInChildren6 = ((Component)(&obj4)).GetComponentsInChildren<PileTicket>(includeInactive: false);
									object obj5 = num3 * 31;
									component3 = (Component)(component3 + 1);
									object obj6 = obj5 + (object)componentsInChildren4;
									object obj7 = obj6 * 31;
									object obj8 = (object)componentsInChildren4 >> 32;
									array = (PileTicket[])(object)(obj7 + obj8);
									object obj9 = array * 31;
									num3 = (int)(obj9 + (object)componentsInChildren6);
									obj3 += 8;
									continue;
								}
								pourFingerprint = num3;
								return;
							}
							break;
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	internal static int FindPourFingerprint(PileTicket[] pouredCards)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0021: Expected Obj, but got I4
		//IL_015b: Expected I4, but got Obj
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00e4: Expected Obj, but got I4
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_0135: Expected I4, but got Obj
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		int num = pouredCards.Length;
		object obj = pouredCards + 32;
		object obj2 = 0;
		object obj3 = default;
		object obj6 = default;
		object obj11 = default;
		while (true)
		{
			if ((nint)obj2 < pouredCards.Length)
			{
				if ((nint)obj2 >= pouredCards.Length)
				{
					break;
				}
				Transform transform = ((Component)obj).transform;
				Vector3 localPosition = transform.localPosition;
				float num2 = localPosition.x * 1000f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
				float num3 = (float)obj3 * 1000f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
				float num4 = localPosition.z * 1000f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
				obj2++;
				object obj4 = num * 31;
				object obj5 = obj4 + obj6;
				object obj7 = obj5 * 31;
				object obj8 = obj6 >> 32;
				object obj9 = obj7 + obj8;
				object obj10 = obj9 * 31;
				num = (int)(obj10 + obj11);
				obj += 8;
				continue;
			}
			return num;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}

	private void TakeAwayCard(int index)
	{
		//IL_0068: Expected Obj, but got I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected I4, but got Unknown
		if (!IsPlaceInPile(index) || !takenCards.Add(index))
		{
			return;
		}
		if (index >= pouredCardCount)
		{
			int num = madeCardCount;
			object obj = index - pouredCardCount;
			int num2 = obj + 1;
			if (madeCardCount <= num2)
			{
				num = num2;
			}
			madeCardCount = num;
		}
		PileTicket[] array = cards;
		if (array[index] != null)
		{
			GameObject gameObject = array[index].gameObject;
			gameObject.SetActive(value: false);
			GameObject obj2 = array[index].gameObject;
			UnityEngine.Object.Destroy(obj2);
		}
	}

	private bool IsPlaceInPile(int index)
	{
		//IL_002c: Expected I4, but got Obj
		//IL_00c2: Expected I4, but got Obj
		//IL_0067: Expected I4, but got Obj
		PileTicket[] array = cards;
		if (index >= array.Length)
		{
			object obj = default;
			object arg = (int)obj;
			string arg2 = name;
			if (cards != null)
			{
				object obj2 = default;
				object arg3 = (int)obj2;
				string message = $"The save names card {arg} of {arg2}, which holds only {arg3}.";
				Debug.LogWarning(message, this);
				return false;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return true;
	}

	private unsafe byte[] PackMovedCardPoses(List<int> fallingCards)
	{
		//IL_053b: Expected Obj, but got Ref
		//IL_001a: Expected Obj, but got Ref
		//IL_0068: Expected I, but got Obj
		//IL_03e2: Expected I, but got Obj
		//IL_0411: Expected I, but got Obj
		//IL_0124: Expected Obj, but got I
		//IL_0147: Expected Obj, but got I
		//IL_0193: Expected I, but got Obj
		//IL_01ca: Expected I, but got Obj
		//IL_0201: Expected I, but got Obj
		//IL_0238: Expected I, but got Obj
		//IL_026f: Expected I, but got Obj
		//IL_02a6: Expected I, but got Obj
		//IL_02dd: Expected I, but got Obj
		//IL_0314: Expected I, but got Obj
		//IL_033f: Expected Obj, but got I
		//IL_0357: Expected Obj, but got I4
		//IL_038c: Expected Obj, but got I
		//IL_03b8: Expected Obj, but got I4
		MemoryStream memoryStream = new MemoryStream();
		Stream stream = default;
		object obj = (object)(&stream);
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		binaryWriter._002Ector(stream);
		BinaryWriter binaryWriter2 = default;
		object obj2 = (object)(&binaryWriter2);
		if (movedCards != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E9740");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v13+10]");
			int num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v13+10]");
			int num2 = 0;
			nint num3 = unchecked((nint)null);
			HashSet<int>.Enumerator enumerator = default;
			int num12 = default;
			byte[] result = default;
			while (true)
			{
				if (enumerator.MoveNext())
				{
					HashSet<int> hashSet = takenCards;
					if (takenCards != null)
					{
						HashSet<int> hashSet2 = takenCards;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v13+10]");
						bool flag = hashSet2.Contains(0);
						num3 = 0;
						if (flag)
						{
							continue;
						}
						hashSet = (HashSet<int>)(object)cards;
						if (cards != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rcx_v24 (System.Collections.Generic.HashSet`1<System.Int32>)+20+v160 @ xmm1_v2 (System.Int32)*8]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rcx_v24 (System.Collections.Generic.HashSet`1<System.Int32>)+20+v160 @ xmm1_v2 (System.Int32)*8]");
								Transform transform = ((Component)0).transform;
								bool flag2 = (object)transform == null;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rcx_v24 (System.Collections.Generic.HashSet`1<System.Int32>)+20+v160 @ xmm1_v2 (System.Int32)*8]");
								hashSet = (HashSet<int>)0;
								if (!flag2)
								{
									transform.GetLocalPositionAndRotation(out var _, out var _);
									bool flag3 = binaryWriter2 == null;
									hashSet = (HashSet<int>)(object)binaryWriter2;
									if (!flag3)
									{
										nint num4 = (nint)binaryWriter2;
										Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v689 @ r8_v26 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
										bool flag4 = binaryWriter2 == null;
										hashSet = (HashSet<int>)(object)binaryWriter2;
										if (!flag4)
										{
											nint num5 = (nint)binaryWriter2;
											Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v759 @ r8_v28 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
											bool flag5 = binaryWriter2 == null;
											hashSet = (HashSet<int>)(object)binaryWriter2;
											if (!flag5)
											{
												nint num6 = (nint)binaryWriter2;
												Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v829 @ r8_v30 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
												bool flag6 = binaryWriter2 == null;
												hashSet = (HashSet<int>)(object)binaryWriter2;
												if (!flag6)
												{
													nint num7 = (nint)binaryWriter2;
													Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v833 @ r8_v32 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
													bool flag7 = binaryWriter2 == null;
													hashSet = (HashSet<int>)(object)binaryWriter2;
													if (!flag7)
													{
														nint num8 = (nint)binaryWriter2;
														Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v835 @ r8_v34 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
														bool flag8 = binaryWriter2 == null;
														hashSet = (HashSet<int>)(object)binaryWriter2;
														if (!flag8)
														{
															nint num9 = (nint)binaryWriter2;
															Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v837 @ r8_v36 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
															bool flag9 = binaryWriter2 == null;
															hashSet = (HashSet<int>)(object)binaryWriter2;
															if (!flag9)
															{
																nint num10 = (nint)binaryWriter2;
																Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v840 @ r8_v38 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
																bool flag10 = binaryWriter2 == null;
																hashSet = (HashSet<int>)(object)binaryWriter2;
																if (!flag10)
																{
																	nint num11 = (nint)binaryWriter2;
																	Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v843 @ r8_v40 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A8]");
																	num3 = 0;
																	Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v843 @ r8_v40 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+2A0] (should have been resolved before IL gen)");
																	Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ stack_20_v3 (System.IO.BinaryWriter)+20+v160 @ xmm1_v2 (System.Int32)*8]");
																	bool isAwake = ((PileTicket)0).IsAwake;
																	bool flag11 = !isAwake;
																	object obj3 = 0;
																	num2 = num12;
																	if (!flag11)
																	{
																		bool flag12 = fallingCards == null;
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rcx_v24 (System.Collections.Generic.HashSet`1<System.Int32>)+20+v160 @ xmm1_v2 (System.Int32)*8]");
																		hashSet = (HashSet<int>)0;
																		if (flag12)
																		{
																			break;
																		}
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v13+10]");
																		fallingCards.Add(0);
																		obj3 = 0;
																		num2 = num12;
																		num3 = 0;
																	}
																	continue;
																}
																throw new NullReferenceException();
															}
															throw new NullReferenceException();
														}
														throw new NullReferenceException();
													}
													throw new NullReferenceException();
												}
												throw new NullReferenceException();
											}
											throw new NullReferenceException();
										}
										throw new NullReferenceException();
									}
									throw new NullReferenceException();
								}
								throw new NullReferenceException();
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				if (binaryWriter2 != null)
				{
					nint num13 = (nint)binaryWriter2;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v327 @ rdx_v10 (Il2CppClass<System.IO.BinaryWriter>)+1B0] (should have been resolved before IL gen)");
					if (stream != null)
					{
						nint num14 = (nint)stream;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v457 @ rdx_v12 (Il2CppClass<System.IO.BinaryWriter>)+3D0] (should have been resolved before IL gen)");
						if (obj2 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						}
						if (obj != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						}
						return result;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private unsafe void RestoreMovedCardPoses(byte[] movedCardPoses)
	{
		//IL_0047: Expected Obj, but got Ref
		//IL_004c: Expected I, but got Obj
		//IL_0059: Expected I, but got Obj
		//IL_00b7: Expected I, but got Obj
		//IL_0134: Expected I, but got Obj
		//IL_0163: Expected I, but got Obj
		//IL_0192: Expected I, but got Obj
		//IL_01c1: Expected I, but got Obj
		//IL_01f0: Expected I, but got Obj
		//IL_021f: Expected I, but got Obj
		//IL_024e: Expected I, but got Obj
		//IL_027d: Expected I, but got Obj
		//IL_02eb: Expected I, but got Obj
		//IL_0339: Expected Obj, but got I
		//IL_03ab: Expected VT, but got Ref
		//IL_03ab: Expected VT, but got Ref
		MemoryStream input = new MemoryStream(movedCardPoses);
		BinaryReader binaryReader = new BinaryReader(input);
		binaryReader._002Ector(input);
		HashSet<int> hashSet = default;
		object obj = (object)(&hashSet);
		nint num = unchecked((nint)null);
		object obj2 = default;
		object obj4 = default;
		object obj6 = default;
		object obj7 = default;
		int num12 = default;
		object obj8 = default;
		object obj9 = default;
		while (hashSet != null)
		{
			nint num2 = (nint)hashSet;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v191 @ rdx_v5 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+180] (should have been resolved before IL gen)");
			if (obj2 != null)
			{
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rdx_v8+1F0] (should have been resolved before IL gen)");
				if (hashSet != null)
				{
					nint num3 = (nint)hashSet;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v336 @ rdx_v11 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+180] (should have been resolved before IL gen)");
					if (obj4 != null)
					{
						object obj5 = obj4;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v388 @ rdx_v14+1E0] (should have been resolved before IL gen)");
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
						{
							if (hashSet != null)
							{
								nint num4 = (nint)hashSet;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v464 @ rdx_v19 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+220] (should have been resolved before IL gen)");
								if (hashSet != null)
								{
									nint num5 = (nint)hashSet;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v578 @ rdx_v22 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
									if (hashSet != null)
									{
										nint num6 = (nint)hashSet;
										Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v630 @ rdx_v25 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
										if (hashSet != null)
										{
											nint num7 = (nint)hashSet;
											Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v680 @ rdx_v28 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
											if (hashSet != null)
											{
												nint num8 = (nint)hashSet;
												Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v729 @ rdx_v31 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
												if (hashSet != null)
												{
													nint num9 = (nint)hashSet;
													Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v777 @ rdx_v34 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
													if (hashSet != null)
													{
														nint num10 = (nint)hashSet;
														Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v824 @ rdx_v37 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
														if (hashSet != null)
														{
															nint num11 = (nint)hashSet;
															Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v870 @ rdx_v40 (Il2CppClass<System.Collections.Generic.HashSet`1<System.Int32>>)+260] (should have been resolved before IL gen)");
															if (takenCards != null)
															{
																bool flag = takenCards.Contains(num12);
																num = 0;
																if (flag)
																{
																	continue;
																}
																bool flag2 = IsPlaceInPile(num12);
																bool flag3 = !flag2;
																num = unchecked((nint)null);
																if (!flag3)
																{
																	PileTicket pileTicket;
																	if (num12 < pouredCardCount)
																	{
																		TicketPile ticketPile = (TicketPile)(object)cards;
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v955 @ rcx_v44 (GameScripts.TicketPiles.TicketPile)+20+v467 @ rax_v28 (System.Int32)*8]");
																		pileTicket = (PileTicket)0;
																	}
																	else
																	{
																		pileTicket = PlaceHiddenCard(num12);
																	}
																	if ((object)pileTicket == null)
																	{
																		throw new NullReferenceException();
																	}
																	Transform transform = pileTicket.transform;
																	if ((object)transform == null)
																	{
																		throw new NullReferenceException();
																	}
																	transform.SetLocalPositionAndRotation((Vector3)(&obj8), (Quaternion)(&obj9));
																	if (movedCards == null)
																	{
																		throw new NullReferenceException();
																	}
																	bool flag4 = movedCards.Add(num12);
																	num = 0;
																}
																continue;
															}
															throw new NullReferenceException();
														}
														throw new NullReferenceException();
													}
													throw new NullReferenceException();
												}
												throw new NullReferenceException();
											}
											throw new NullReferenceException();
										}
										throw new NullReferenceException();
									}
									throw new NullReferenceException();
								}
								throw new NullReferenceException();
							}
							throw new NullReferenceException();
						}
						if (obj != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						}
						return;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private void WakeFallingCards(List<int> fallingCards)
	{
		//IL_0049: Expected Obj, but got I4
		//IL_00ea: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [fallingCards @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		if ((nint)0 == 0)
		{
			return;
		}
		TicketPileCascade takeCascade = new TicketPileCascade(null, maxWakesPerTake);
		object obj = 0;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [fallingCards @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num3 < (nint)0)
			{
				int num4 = fallingCards.get_Item(num);
				PileTicket[] array = cards;
				PileTicket pileTicket;
				if (num4 < array.Length)
				{
					int cardIndex = fallingCards.get_Item(num);
					PileTicket card = GetCard(cardIndex);
					pileTicket = card;
				}
				else
				{
					pileTicket = null;
				}
				if (obj == null)
				{
					obj = 1;
				}
				if (pileTicket != null)
				{
					pileTicket.Wake(takeCascade);
				}
				num++;
				num2 = num;
				continue;
			}
			break;
		}
	}

	public TicketPile()
	{
		HashSet<int> hashSet = new HashSet<int>();
		takenCards = hashSet;
		movedCards = new HashSet<int>();
		movingCards = new HashSet<int>();
		placesBackInCone = new List<int>();
		cardsInCone = new HashSet<int>();
		cardsInConeInOrder = new List<int>();
		base._002Ector();
	}
}
