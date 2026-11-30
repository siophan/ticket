using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPileCoreRefill : MonoBehaviour, IInjectable
{
	private enum LookKind
	{
		Early,
		Late
	}

	private struct BusyCell(float until, int repeats)
	{
		public readonly float Until = until;

		public readonly int Repeats = repeats;
	}

	private struct Look
	{
		public readonly Vector3 LocalSpot;

		public readonly float Due;

		public readonly Vector2Int Cell;

		public readonly LookKind Kind;

		public Look(Vector3 localSpot, float due, Vector2Int cell, LookKind kind)
		{
			//IL_000f: Expected VT, but got F4
			LocalSpot = (Vector3)localSpot.x;
			_ = localSpot.z;
			LookKind kind2 = default;
			Kind = kind2;
			Due = due;
			Cell = cell;
		}
	}

	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public TicketPileCoreRefill _003C_003E4__this;

		public PileTicket card;

		public TicketPileCascade settling;

		internal void _003CSlideIn_003Eb__0()
		{
			TicketPileCoreRefill ticketPileCoreRefill = _003C_003E4__this;
			BoxCollider collider = card.Collider;
			collider.sharedMaterial = ticketPileCoreRefill.settlingGrip;
			bool flag = ticketPileCoreRefill.grippingCards.Add(card);
			card.PutDown(settling);
		}
	}

	private const float NearFace = 1.5f;

	private const float FirstLookDelay = 0.12f;

	private const float SecondLookDelay = 1.2f;

	private const float RayStart = 2.5f;

	private const float RaySpacing = 0.2f;

	private const float RayPastFace = 0.3f;

	private const float CellSize = 0.5f;

	private const float LayingGap = 0.004f;

	private const float NudgeStep = 0.01f;

	private const int Nudges = 12;

	private const float Tilt = 12f;

	private const float Turn = 15f;

	private const float SlideTurn = 10f;

	private const float MaxSlideTip = 40f;

	private const int HandfulColumns = 3;

	private const float HandfulSpacing = 0.8f;

	private const int MaxPushesPerFrame = 4;

	private const float RepeatWindow = 10f;

	private const int MaxRepeatDoublings = 6;

	private const int MaxLooksPerFrame = 64;

	private static readonly RaycastHit[] Hits;

	private static readonly Collider[] Overlaps;

	private PhysicsMaterial settlingGrip;

	private readonly List<Look> looks;

	private readonly HashSet<PileTicket> grippingCards;

	private readonly HashSet<(Vector2Int, LookKind)> pendingLooks;

	private readonly Dictionary<Vector2Int, BusyCell> busyCells;

	private TicketPileCoreConfig config;

	private TicketPileCore core;

	private TicketRoom room;

	private CharacterController player;

	private int pushesThisFrame;

	private Action<Vector3> m_OnPushedOut;

	private CharacterController Player
	{
		get
		{
			if ((bool)player)
			{
				return player;
			}
			TicketRoom ticketRoom = room;
			if ((object)room != null && (object)ticketRoom.playerHands != null)
			{
				return player = ticketRoom.playerHands.GetComponent<CharacterController>();
			}
			return (CharacterController)(object)new NullReferenceException();
		}
	}

	private bool CanPushOut
	{
		get
		{
			//IL_00ae: Expected I4, but got Obj
			if ((object)core != null)
			{
				int hiddenCardCount = core.HiddenCardCount;
				int num = hiddenCardCount ^ hiddenCardCount;
				int num2 = hiddenCardCount & num;
				bool flag = num2 < 0;
				bool flag2 = hiddenCardCount < 0;
				bool flag3 = hiddenCardCount == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action<Vector3> OnPushedOut
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPushedOut;
			Action<Vector3> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<Vector3> onPushedOut;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPushedOut = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Vector3>);
					onPushedOut = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPushedOut;
				Delegate obj3;
				if ((object)obj == this.m_OnPushedOut)
				{
					this.m_OnPushedOut = onPushedOut;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPushedOut;
				}
				object obj4 = this + 112;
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
			Delegate obj = this.m_OnPushedOut;
			Action<Vector3> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<Vector3> onPushedOut;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPushedOut = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Vector3>);
					onPushedOut = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPushedOut;
				Delegate obj3;
				if ((object)obj == this.m_OnPushedOut)
				{
					this.m_OnPushedOut = onPushedOut;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPushedOut;
				}
				object obj4 = this + 112;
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
		TicketPileCoreConfig ticketPileCoreConfig = default;
		config = ticketPileCoreConfig;
	}

	private void Awake()
	{
		TicketPileCore component = GetComponent<TicketPileCore>();
		core = component;
		TicketRoom componentInParent = GetComponentInParent<TicketRoom>();
		room = componentInParent;
	}

	private void Start()
	{
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0651: Expected I, but got Obj
		//IL_0039: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I4
		//IL_00b9: Expected I, but got Obj
		//IL_03fa: Expected Obj, but got I
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_00f1: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I4
		//IL_0175: Expected I, but got Obj
		//IL_0198: Expected Obj, but got I4
		//IL_043d: Expected Obj, but got I
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected Obj, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_01bf: Expected Obj, but got I4
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_023a: Expected I, but got Obj
		//IL_025d: Expected Obj, but got I4
		//IL_0480: Expected Obj, but got I
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected Obj, but got Unknown
		//IL_027b: Expected Obj, but got I
		//IL_0284: Expected Obj, but got I4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_02ff: Expected I, but got Obj
		//IL_0322: Expected Obj, but got I4
		//IL_04c3: Expected Obj, but got I
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Expected Obj, but got Unknown
		//IL_0340: Expected Obj, but got I
		//IL_0349: Expected Obj, but got I4
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected Obj, but got Unknown
		//IL_0506: Expected Obj, but got I
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected Obj, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected Obj, but got Unknown
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		object obj19 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0079;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r8_v32+v214 @ rax_v67*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0079;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r8_v32+8+v318 @ rcx_v59*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0088;
			IL_0140:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v409 @ rax_v8] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value = LookAfterTake;
			ticketPile.OnCardTaken += value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_01f6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ r9_v20+v455 @ rax_v50*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_01f6;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ r9_v20+8+v513 @ rcx_v46*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_0205;
			IL_038f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v712 @ rax_v23] (should have been resolved before IL gen)");
			Action<PileTicket> value2 = LetGoOfGrip;
			ticketPile2.OnCardReturnedToCone += value2;
			obj2++;
			obj = obj2;
			continue;
			IL_0380:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_038f;
			IL_0079:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0088;
			IL_0088:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v315 @ rax_v5] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
			{
				break;
			}
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj20 = 0;
			object obj21 = 0;
			while (true)
			{
				object obj22 = obj21 + obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r8_v29+v356 @ rcx_v52*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj21++;
				object obj23 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj23 < 0)
				{
					continue;
				}
				goto IL_0131;
			}
			object obj24 = obj21 + obj21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r8_v29+8+v412 @ rcx_v54*8]");
			object obj25 = (nint)0 + (nint)19;
			object obj26 = obj25 << 4;
			object obj27 = obj26 + num3;
			goto IL_0140;
			IL_02bb:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02ca;
			IL_01f6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0205;
			IL_0205:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v510 @ rax_v13] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = LookAfterFall;
			ticketPile3.OnCardWoken += value3;
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj28 = 0;
			if (flag2)
			{
				goto IL_02bb;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v554 @ r9_v18+v556 @ rax_v41*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_02bb;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v554 @ r9_v18+8+v614 @ rcx_v40*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_02ca;
			IL_02ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v611 @ rax_v18] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = LetGoOfGrip;
			ticketPile4.OnCardFrozen += value4;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj36 = 0;
				object obj37 = 0;
				while (true)
				{
					object obj38 = obj37 + obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v655 @ r9_v16+v657 @ rax_v32*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj37++;
					object obj39 = obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj39 < 0)
					{
						continue;
					}
					goto IL_0380;
				}
				object obj40 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v655 @ r9_v16+8+v715 @ rcx_v34*8]");
				object obj41 = (nint)0 + (nint)19;
				object obj42 = obj41 << 4;
				object obj43 = obj42 + num5;
				goto IL_038f;
			}
			goto IL_0380;
			IL_0131:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0140;
		}
	}

	private void OnDestroy()
	{
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0651: Expected I, but got Obj
		//IL_0039: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I4
		//IL_00b9: Expected I, but got Obj
		//IL_03fa: Expected Obj, but got I
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_00f1: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I4
		//IL_0175: Expected I, but got Obj
		//IL_0198: Expected Obj, but got I4
		//IL_043d: Expected Obj, but got I
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected Obj, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_01bf: Expected Obj, but got I4
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_023a: Expected I, but got Obj
		//IL_025d: Expected Obj, but got I4
		//IL_0480: Expected Obj, but got I
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected Obj, but got Unknown
		//IL_027b: Expected Obj, but got I
		//IL_0284: Expected Obj, but got I4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_02ff: Expected I, but got Obj
		//IL_0322: Expected Obj, but got I4
		//IL_04c3: Expected Obj, but got I
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Expected Obj, but got Unknown
		//IL_0340: Expected Obj, but got I
		//IL_0349: Expected Obj, but got I4
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected Obj, but got Unknown
		//IL_0506: Expected Obj, but got I
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected Obj, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected Obj, but got Unknown
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		object obj19 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0079;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r8_v32+v214 @ rax_v67*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0079;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r8_v32+8+v318 @ rcx_v59*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0088;
			IL_0140:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v409 @ rax_v8] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value = LookAfterTake;
			ticketPile.OnCardTaken -= value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_01f6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ r9_v20+v455 @ rax_v50*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_01f6;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ r9_v20+8+v513 @ rcx_v46*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_0205;
			IL_038f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v712 @ rax_v23] (should have been resolved before IL gen)");
			Action<PileTicket> value2 = LetGoOfGrip;
			ticketPile2.OnCardReturnedToCone -= value2;
			obj2++;
			obj = obj2;
			continue;
			IL_0380:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_038f;
			IL_0079:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0088;
			IL_0088:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v315 @ rax_v5] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
			{
				break;
			}
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj20 = 0;
			object obj21 = 0;
			while (true)
			{
				object obj22 = obj21 + obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r8_v29+v356 @ rcx_v52*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj21++;
				object obj23 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj23 < 0)
				{
					continue;
				}
				goto IL_0131;
			}
			object obj24 = obj21 + obj21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ r8_v29+8+v412 @ rcx_v54*8]");
			object obj25 = (nint)0 + (nint)19;
			object obj26 = obj25 << 4;
			object obj27 = obj26 + num3;
			goto IL_0140;
			IL_02bb:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02ca;
			IL_01f6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0205;
			IL_0205:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v510 @ rax_v13] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = LookAfterFall;
			ticketPile3.OnCardWoken -= value3;
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj28 = 0;
			if (flag2)
			{
				goto IL_02bb;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v554 @ r9_v18+v556 @ rax_v41*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_02bb;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v554 @ r9_v18+8+v614 @ rcx_v40*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_02ca;
			IL_02ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v611 @ rax_v18] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = LetGoOfGrip;
			ticketPile4.OnCardFrozen -= value4;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj36 = 0;
				object obj37 = 0;
				while (true)
				{
					object obj38 = obj37 + obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v655 @ r9_v16+v657 @ rax_v32*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj37++;
					object obj39 = obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj39 < 0)
					{
						continue;
					}
					goto IL_0380;
				}
				object obj40 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v655 @ r9_v16+8+v715 @ rcx_v34*8]");
				object obj41 = (nint)0 + (nint)19;
				object obj42 = obj41 << 4;
				object obj43 = obj42 + num5;
				goto IL_038f;
			}
			goto IL_0380;
			IL_0131:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0140;
		}
	}

	private void Update()
	{
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			return;
		}
		TicketPileCore ticketPileCore = core;
		if (!ticketPileCore.IsSinking__BackingField)
		{
			int hiddenCardCount = ticketPileCore.HiddenCardCount;
			if (hiddenCardCount > 0)
			{
				pushesThisFrame = 0;
				LookAtDueSpots();
				return;
			}
			List<Look> list = looks;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v3 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+1C]");
			_ = (nint)0 + (nint)1;
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
		}
	}

	private unsafe void LookAfterTake(PileTicket card, Ticket ticket)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Ref, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Ref, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected VT, but got Unknown
		//IL_00e5: Invalid comparison between I and F4
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected VT, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected VT, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected VT, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected VT, but got Unknown
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		bool flag = ((HashSet<System.__Canon>)(object)grippingCards).Remove((System.__Canon)(object)card);
		int hiddenCardCount = core.HiddenCardCount;
		if (hiddenCardCount <= 0)
		{
			return;
		}
		Vector3 centre = card.Centre;
		object obj = default;
		ref Vector3 outward = ref *(Vector3*)(obj - 64);
		ref Vector3 facePoint = ref *(Vector3*)(obj - 80);
		_ = centre.z;
		Vector3 point = (Vector3)(obj - 48);
		_ = centre.x;
		ref float reference = default;
		if (core.TryFindFaceNear(point, out facePoint, out outward, out reference))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+20]");
			if (!(0f > 1.5f))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-48]");
				_ = 0;
				Vector3 centre2 = card.Centre;
				Vector3 face = (Vector3)(obj - 48);
				Vector3 spot = (Vector3)(obj - 64);
				_ = centre2.x;
				_ = centre2.z;
				QueueLook(spot, face, 0.12f, (LookKind)(int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-48]");
				_ = 0;
				Vector3 centre3 = card.Centre;
				Vector3 face2 = (Vector3)(obj - 48);
				Vector3 spot2 = (Vector3)(obj - 64);
				_ = centre3.x;
				_ = centre3.z;
				QueueLook(spot2, face2, 1.2f, (LookKind)(int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
			}
		}
	}

	private unsafe void LookAfterFall(PileTicket card)
	{
		//IL_00a3: Expected VT, but got Ref
		//IL_00c9: Invalid comparison between Obj and F4
		//IL_0101: Expected VT, but got Ref
		//IL_0101: Expected VT, but got Ref
		_ = 0;
		_ = 0;
		_ = 0;
		if (!card.IsKnockedLooseByTake)
		{
			return;
		}
		int hiddenCardCount = core.HiddenCardCount;
		if (hiddenCardCount > 0)
		{
			Vector3 centre = card.Centre;
			Vector3 vector = default;
			ref float reference = default;
			object obj = default;
			if (core.TryFindFaceNear((Vector3)(&vector), out var _, out var outward, out reference) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.5f))
			{
				Vector3 centre2 = card.Centre;
				QueueLook((Vector3)(&outward), (Vector3)(&vector), 1.2f, (LookKind)(int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
			}
		}
	}

	private void QueueLook(Vector3 spot, Vector3 face, float delay, LookKind kind)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected VT, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected VT, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected VT, but got Unknown
		//IL_0131: Expected Obj, but got I
		//IL_01c0: Expected Obj, but got I
		//IL_01fe: Expected Obj, but got I
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected VT, but got Unknown
		object obj2 = default;
		object obj = obj2 - 79;
		Vector3 face2 = (Vector3)(obj - 57);
		_ = face.x;
		_ = face.z;
		Vector2Int vector2Int = CellOf(face2);
		object obj3 = obj - 73;
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD1950");
		(Vector2Int, LookKind) item = ((Vector2Int, LookKind))(obj - 57);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-49]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-41]");
		_ = 0;
		if (pendingLooks.Add(item))
		{
			List<Look> list = looks;
			Transform transform = base.transform;
			Vector3 position = (Vector3)(obj - 57);
			_ = spot.z;
			_ = spot.x;
			Vector3 vector = transform.InverseTransformPoint(position);
			_ = 0;
			_ = vector.x;
			_ = vector.z;
			float time = Time.time;
			float num = time + delay;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rdi_v6 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rdi_v6 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rdi_v6 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+18]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rdx_v9+18]");
			if (num2 >= 0)
			{
				Look item2 = (Look)(obj - 9);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1+77]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-29]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-19]");
				_ = 0;
				list.AddWithResize(item2);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rdi_v6 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+18]");
				object obj5 = (nint)0 + (nint)1;
				_ = vector.x;
				_ = vector.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rdi_v6 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+18]");
				object obj6 = (nint)0 * (nint)28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-29]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-19]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1+77]");
				_ = 0;
			}
		}
	}

	private unsafe void LookAtDueSpots()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002c: Expected VT, but got I4
		//IL_0035: Expected Obj, but got I4
		//IL_00a8: Invalid comparison between F4 and I4
		//IL_00b6: Invalid comparison between Obj and F4
		//IL_01f8: Expected Obj, but got I4
		//IL_00f7: Expected VT, but got Ref
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_012f: Expected VT, but got Ref
		//IL_0142: Expected VT, but got Ref
		//IL_0189: Expected Obj, but got I4
		//IL_0193: Expected Obj, but got I4
		//IL_01ab: Expected VT, but got Ref
		//IL_01d0: Expected Obj, but got I4
		//IL_01da: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		List<Look> list = looks;
		bool flag = (nint)looks < 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rdi_v1 (System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPileCoreRefill+Look>)+18]");
		int num = (int)(-1);
		Vector3 face = (Vector3)0;
		object obj3 = 0;
		if (flag)
		{
			return;
		}
		object obj4 = default;
		object obj5 = default;
		Vector3 localSpot = default;
		float x = default;
		Vector3 vector2 = default;
		while ((nint)obj3 < 64 && pushesThisFrame < 4)
		{
			Look look = looks.get_Item(num);
			_ = look.Cell;
			float time = Time.time;
			float num2 = (float)obj4 - time;
			bool flag2 = num2 < 0f;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)time))
			{
				looks.RemoveAt(num);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD1950");
				bool flag3 = ((HashSet<(Vector2Int, Unity.IL2CPP.Metadata.__Il2CppInt32Enum)>)(object)pendingLooks).Remove(((Vector2Int, Unity.IL2CPP.Metadata.__Il2CppInt32Enum))(&obj5));
				obj3++;
				Transform transform = base.transform;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm7,8\"");
				Vector3 vector = transform.TransformPoint((Vector3)(&localSpot));
				bool flag4 = TryFindBareFace((Vector3)(&x), out face);
				flag2 = (flag4 ? 1 : 0) < (false ? 1 : 0);
				bool flag5 = !flag4;
				x = vector.x;
				localSpot = look.LocalSpot;
				obj5 = 0;
				object obj6 = 0;
				if (!flag5)
				{
					PushOut((Vector3)(&vector2));
					x = vector.x;
					localSpot = look.LocalSpot;
					obj5 = 0;
					obj6 = 0;
				}
			}
			num--;
			object obj7 = !flag2;
			if (obj7 == null)
			{
				break;
			}
		}
	}

	private unsafe bool TryFindBareFace(Vector3 spot, out Vector3 face)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0220: Expected I4, but got Obj
		//IL_0029: Expected VT, but got Ref
		//IL_0054: Expected Obj, but got Ref
		//IL_0062: Expected VT, but got Ref
		//IL_0062: Expected VT, but got Obj
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Expected Obj, but got I4
		//IL_008a: Expected Obj, but got I8
		//IL_0093: Expected Obj, but got I4
		//IL_00a0: Expected Obj, but got VT
		//IL_02c7: Expected Obj, but got I8
		//IL_02e8: Expected VT, but got Ref
		//IL_02e8: Expected VT, but got Ref
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected I4, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected I4, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0116: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		if ((object)core != null)
		{
			float num = default;
			ref float reference = default;
			if (!core.TryFindFaceNear((Vector3)(&num), out face, out var outward, out reference))
			{
				return false;
			}
			TicketPileCoreRefill ticketPileCoreRefill = (TicketPileCoreRefill)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 80));
			object obj3 = default;
			(Vector3, Vector3) tuple = ticketPileCoreRefill.FaceAxes((Vector3)this, (Vector3)(&obj3));
			object obj4 = outward ^ -0f;
			object obj5 = 0;
			object obj6 = 4294967295L;
			object obj7 = 0;
			obj3 = face;
			Vector3 vector = outward;
			RaycastHit raycastHit = default;
			Vector3 vector2 = default;
			while (true)
			{
				object obj8 = 4294967295L;
				while (true)
				{
					if (FindNearestCardOrCone((Vector3)(&vector), (Vector3)(&obj3), 2.8f, out System.Runtime.CompilerServices.Unsafe.As<float, RaycastHit>(ref reference)))
					{
						Collider collider = raycastHit.collider;
						if ((object)core == null)
						{
							break;
						}
						MeshCollider coneCollider = core.ConeCollider;
						if (obj5 == null)
						{
							obj5 = 1;
						}
						if (collider == coneCollider)
						{
							obj7++;
						}
					}
					obj8++;
					bool flag = (nint)obj8 <= 1;
					obj3 = obj4;
					vector = vector2;
					if (flag)
					{
						continue;
					}
					goto IL_012e;
				}
				break;
				IL_012e:
				obj6++;
				bool flag2 = (nint)obj6 <= 1;
				obj3 = obj4;
				vector = vector2;
				if (!flag2)
				{
					TicketPileCoreConfig ticketPileCoreConfig = config;
					if ((object)config == null)
					{
						break;
					}
					object obj9 = obj7 - ticketPileCoreConfig.BareRays__BackingField;
					int num2 = obj7 ^ ticketPileCoreConfig.BareRays__BackingField;
					object obj10 = obj7 ^ obj9;
					int num3 = num2 & obj10;
					bool flag3 = num3 < 0;
					bool flag4 = (nint)obj9 < 0;
					return flag4 == flag3;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe void PushOut(Vector3 near)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0029: Expected VT, but got Ref
		//IL_0056: Expected Obj, but got I
		//IL_0060: Expected VT, but got Ref
		//IL_00a2: Expected Obj, but got I4
		//IL_018f: Expected Obj, but got Ref
		//IL_00c9: Invalid comparison between I and F4
		//IL_0a5c: Expected VT, but got Ref
		//IL_0a5c: Expected VT, but got Obj
		//IL_0a75: Expected Obj, but got I
		//IL_0118: Expected Obj, but got I4
		//IL_013c: Expected Obj, but got I
		//IL_0157: Expected Obj, but got I4
		//IL_036c: Expected Obj, but got I4
		//IL_0a9b: Expected Obj, but got I4
		//IL_096c: Expected VT, but got I
		//IL_03c6: Expected Obj, but got I4
		//IL_03cf: Expected Obj, but got I4
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected Obj, but got Unknown
		//IL_09dd: Expected Obj, but got Ref
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Expected Obj, but got Unknown
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected Obj, but got Unknown
		//IL_0595: Expected VT, but got Ref
		//IL_05d4: Expected Obj, but got VT
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Expected Obj, but got Unknown
		//IL_05f1: Expected VT, but got Ref
		//IL_0633: Expected VT, but got Obj
		//IL_0633: Expected Obj, but got Ref
		//IL_0652: Expected VT, but got Ref
		//IL_066d: Expected VT, but got Ref
		//IL_094c: Expected Obj, but got I
		//IL_06df: Expected VT, but got Ref
		//IL_06fa: Expected VT, but got Ref
		//IL_0753: Expected VT, but got Ref
		//IL_0781: Expected VT, but got Ref
		//IL_0781: Expected VT, but got Ref
		//IL_0925: Expected Obj, but got I
		//IL_0b4d: Expected F8, but got I
		//IL_07ac: Expected VT, but got Ref
		//IL_07d7: Expected VT, but got Ref
		//IL_080a: Expected VT, but got Ref
		//IL_0825: Expected VT, but got Ref
		//IL_0898: Expected F4, but got Ref
		//IL_0898: Expected VT, but got Ref
		//IL_08aa: Expected VT, but got Ref
		//IL_08d4: Expected Obj, but got Ref
		//IL_0b1c: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		float num = default;
		ref float reference = default;
		if (!core.TryFindFaceNear((Vector3)(&num), out var _, out var outward, out reference))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-80]");
		object obj3 = 0;
		Vector2Int key = CellOf((Vector3)(&num));
		bool flag = busyCells.TryGetValue(key, out System.Runtime.CompilerServices.Unsafe.As<object, BusyCell>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96)));
		bool flag2 = !flag;
		object obj4 = 0;
		if (!flag2)
		{
			float time = Time.time;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-60]");
			if (0f > time)
			{
				return;
			}
			float time2 = Time.time;
			float num2 = time2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-60]");
			float num3 = num2 - 0f;
			bool flag3 = !(10f > num3);
			obj4 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-5C]");
				object obj5 = (nint)0 + (nint)1;
				bool flag4 = (nint)obj5 >= 6;
				object obj6 = 6;
				if (!flag4)
				{
					obj6 = obj5;
				}
				obj4 = obj6;
			}
		}
		TicketPileCoreConfig ticketPileCoreConfig = config;
		int hiddenCardCount = core.HiddenCardCount;
		TicketPileCoreRefill ticketPileCoreRefill = (TicketPileCoreRefill)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 208));
		bool flag5 = ticketPileCoreConfig.PushedCardCount__BackingField >= hiddenCardCount;
		int num4 = hiddenCardCount;
		if (!flag5)
		{
			num4 = ticketPileCoreConfig.PushedCardCount__BackingField;
		}
		(Vector3, Vector3) tuple = ticketPileCoreRefill.FaceAxes((Vector3)this, (Vector3)(&outward));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v755 @ rax_v14 (System.ValueTuple`2<UnityEngine.Vector3, UnityEngine.Vector3>)+10]");
		obj = 0;
		CharacterController characterController;
		if ((bool)player)
		{
			characterController = player;
		}
		else
		{
			TicketRoom ticketRoom = room;
			characterController = (player = ticketRoom.playerHands.GetComponent<CharacterController>());
		}
		TicketPileCascade ticketPileCascade = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		ticketPileCascade.Taker__BackingField = characterController;
		int wakesLeft = num4 * 2;
		ticketPileCascade.IsFromTake__BackingField = false;
		ticketPileCascade.wakesLeft = wakesLeft;
		TicketPile pileGivingOutNext = core.PileGivingOutNext;
		PileTicket nextHiddenCard = pileGivingOutNext.NextHiddenCard;
		BoxCollider collider = nextHiddenCard.Collider;
		Vector3 size = collider.size;
		Vector3 nextHiddenCardScale = pileGivingOutNext.NextHiddenCardScale;
		_ = size.x;
		float num5 = size.z * nextHiddenCardScale.z;
		TicketPileCoreConfig ticketPileCoreConfig2 = config;
		_ = nextHiddenCardScale.x;
		float num6 = size.x * nextHiddenCardScale.x;
		_ = 0;
		float num7 = (float)num4 * ticketPileCoreConfig2.PushInterval__BackingField;
		bool flag6 = num4 <= 0;
		object obj7 = 0;
		if (!flag6)
		{
			float num8 = (float)num4 / 3f;
			double num9 = Math.Ceiling(num8);
			double num10 = num9 - 1.0;
			bool flag7 = false;
			double num11 = num10;
			obj7 = 0;
			object obj8 = 0;
			TicketPile ticketPile = pileGivingOutNext;
			object obj18 = default;
			float num26 = default;
			Vector2 vector2 = default;
			ref Vector3 reference2 = default;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul esi\"");
				double num12 = num11 * 0.5;
				object obj9 = (object)ticketPile >> 31;
				object obj10 = (object)ticketPile + obj9;
				object obj11 = obj10 * 2;
				object obj12 = obj10 + obj11;
				object obj13 = obj8 - obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul esi\"");
				object obj14 = obj10 >> 31;
				object obj15 = obj10 + obj14;
				float num13 = (float)obj13 - 1f;
				float num14 = num13 * num6;
				double num15 = (double)obj15 - num12;
				float num16 = num14 * 0.8f;
				double num17 = num15 * (double)num5;
				double num18 = num17 * 0.800000011920929;
				Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				TicketPileCoreConfig ticketPileCoreConfig3 = config;
				object obj16 = insideUnitCircle * ticketPileCoreConfig3.PushSpread__BackingField;
				object obj17 = obj18 * ticketPileCoreConfig3.PushSpread__BackingField;
				float num19 = (float)obj16 + num16;
				double num20 = (double)obj17 + num18;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-8]");
				float num21 = 0f * num19;
				float num22 = num21 + (float)obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+4]");
				double num23 = 0.0 * num20;
				float num24 = num22 + (float)num23;
				ref Vector3 outward2 = ref System.Runtime.CompilerServices.Unsafe.As<object, Vector3>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 88));
				ref Vector3 facePoint2 = ref System.Runtime.CompilerServices.Unsafe.As<object, Vector3>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 72));
				Vector3 vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
				bool flag8 = core.TryFindFaceNear(vector, out facePoint2, out outward2, out reference);
				bool flag9 = !flag8;
				float num25 = num26;
				ticketPile = (TicketPile)vector;
				if (!flag9)
				{
					Vector3 outward3 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 48));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-58]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-48]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-40]");
					_ = 0;
					(Vector3, Vector3) tuple2 = ((TicketPileCoreRefill)(&vector2)).FaceAxes((Vector3)this, outward3);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-58]");
					_ = 0;
					Vector3 up = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-50]");
					_ = 0;
					Vector3 outward4 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1039 @ rax_v52 (System.ValueTuple`2<UnityEngine.Vector3, UnityEngine.Vector3>)+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+E4]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+DC]");
					_ = 0;
					Quaternion quaternion = LyingAlong(outward4, up);
					TicketPile pileGivingOutNext2 = core.PileGivingOutNext;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-40]");
					_ = 0;
					Vector3 outward5 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 96));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-58]");
					_ = 0;
					Vector3 spot = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 112));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-48]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-58]");
					_ = 0;
					Vector3 vector3 = FindLayingPlace(spot, outward5);
					Vector3 position = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 144));
					_ = vector3.z;
					_ = vector3.x;
					if (TryMoveClearOfCards(pileGivingOutNext2, position, (Quaternion)(&num), (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference), out reference2))
					{
						Vector3 position2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 160));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-38]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-30]");
						_ = 0;
						PileTicket pileTicket = pileGivingOutNext2.MakeHiddenCard(position2, (Quaternion)(&num));
						if (!flag7)
						{
							flag7 = true;
						}
						Physics.SyncTransforms();
						TicketPileCoreConfig ticketPileCoreConfig4 = config;
						Vector3 up2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 192));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-30]");
						_ = 0;
						Vector3 place = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 32));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-58]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+DC]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+200]");
						float num27 = 0f * ticketPileCoreConfig4.PushInterval__BackingField;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-50]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+E4]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-38]");
						_ = 0;
						Vector3 vector4 = FindSlideStart(place, up2, (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference), (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2));
						Vector3 start = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
						_ = vector4.z;
						_ = vector4.x;
						float num28 = SlideIn(pileTicket, start, num27, (TicketPileCascade)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
						float num29 = num28 + num27;
						if (!(num7 > num29))
						{
							num7 = num29;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+200]");
						obj7 = (nint)0 + (nint)1;
						num25 = num27;
						ticketPile = (TicketPile)(object)pileTicket;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+200]");
						obj7 = 0;
						num25 = num26;
						ticketPile = pileGivingOutNext2;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+218]");
					num11 = 0.0;
				}
				obj8++;
			}
			while ((nint)obj8 < num4);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-80]");
			obj3 = 0;
		}
		float time3 = Time.time;
		object obj19 = 1 << (int)obj4;
		float num30 = (float)obj19 * num7;
		float num31 = time3 + num30;
		Dictionary<Vector2Int, BusyCell> dictionary = busyCells;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+200]");
		dictionary.set_Item(key, (BusyCell)0);
		int num32 = pushesThisFrame + 1;
		pushesThisFrame = num32;
		if ((nint)obj7 > 0)
		{
			Action<Vector3> onPushedOut = this.m_OnPushedOut;
			if (this.m_OnPushedOut != null)
			{
				object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v564 @ rcx_v29 (System.Action`1<UnityEngine.Vector3>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	private unsafe Vector3 FindSlideStart(Vector3 place, Vector3 up, Vector3 outward, float length)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_002b: Expected native int or pointer, but got VT
		//IL_0039: Expected native int or pointer, but got VT
		//IL_0320: Expected VT, but got Obj
		//IL_01a0: Invalid comparison between I4 and F4
		//IL_01b2: Expected F4, but got I4
		//IL_0368: Expected Obj, but got I
		//IL_03af: Expected native int or pointer, but got VT
		//IL_03bc: Expected native int or pointer, but got VT
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Ref, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Ref, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected VT, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected Obj, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected Obj, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected Obj, but got Unknown
		//IL_02fb: Expected native int or pointer, but got VT
		//IL_0308: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = obj2 - 71;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = 0f;
		((Vector3*)(nint)vector)->z = 0f;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		if ((object)core != null)
		{
			Vector3 tip = core.Tip;
			float num2 = default;
			float num = tip.y - num2;
			float num3 = tip.x - place.x;
			TicketPileCoreConfig ticketPileCoreConfig = config;
			_ = up.x;
			float num4 = tip.z - place.z;
			if ((object)config != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-21]");
				float num5 = 0f * num3;
				float num6 = ticketPileCoreConfig.SlideDistance__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-1D]");
				float num7 = 0f * num;
				float num8 = up.z * num4;
				float num9 = num7 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+77]");
				float num10 = 0f * 0.5f;
				float num11 = num9 + num8;
				float num12 = num11 - num10;
				bool flag = !(0f < num12);
				float num13 = 0f;
				if (!flag)
				{
					num13 = num12;
				}
				if (num6 > num13)
				{
					num6 = num13;
				}
				float num14 = up.z * num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+6F]");
				object obj3 = 0;
				float num15 = num14 + place.z;
				float num16 = ticketPileCoreConfig.SlideDepth__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rax_v7+8]");
				float num17 = num16 * 0f;
				float z = num15 - num17;
				((Vector3*)(nint)vector)->x = num2;
				((Vector3*)(nint)vector)->z = z;
				if ((object)core != null)
				{
					ref Vector3 outward2 = ref *(Vector3*)(obj - 49);
					ref Vector3 facePoint = ref *(Vector3*)(obj - 17);
					Vector3 point = (Vector3)(obj - 33);
					ref float distanceOut = default;
					if (core.TryFindFaceNear(point, out facePoint, out outward2, out distanceOut))
					{
						TicketPileCoreConfig ticketPileCoreConfig2 = config;
						if ((object)config == null)
						{
							goto IL_0312;
						}
						float num18 = ticketPileCoreConfig2.SlideDepth__BackingField;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
						object obj4 = num18 ^ 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+4F]");
						if (0 > (nint)obj4)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+4F]");
							object obj5 = 0 + ticketPileCoreConfig2.SlideDepth__BackingField;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-29]");
							object obj6 = 0 * obj5;
							float z2 = vector.z - (float)obj6;
							((Vector3*)(nint)vector)->x = num2;
							((Vector3*)(nint)vector)->z = z2;
						}
					}
					return vector;
				}
			}
		}
		goto IL_0312;
		IL_0312:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	private unsafe Vector3 FindLayingPlace(Vector3 spot, Vector3 outward)
	{
		//IL_0138: Expected VT, but got Ref
		//IL_0138: Expected VT, but got Ref
		//IL_0109: Expected native int or pointer, but got VT
		//IL_015d: Expected native int or pointer, but got VT
		//IL_0121: Expected VT, but got Obj
		//IL_008b: Invalid comparison between F4 and Obj
		//IL_00ce: Expected native int or pointer, but got VT
		object obj = default;
		object obj2 = default;
		ref RaycastHit nearest = default;
		if (!FindNearestCardOrCone((Vector3)(&obj), (Vector3)(&obj2), 2.8f, out nearest))
		{
			goto IL_00d8;
		}
		RaycastHit raycastHit = default;
		Collider collider = raycastHit.collider;
		float z;
		Vector3 vector = default;
		float x = default;
		if ((object)core != null)
		{
			MeshCollider coneCollider = core.ConeCollider;
			if (collider == coneCollider)
			{
				object obj3 = default;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)2.5f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					goto IL_00d8;
				}
			}
			float num = outward.z * 0.004f;
			object obj4 = default;
			z = num + (float)obj4;
			((Vector3*)(nint)vector)->x = x;
			goto IL_0155;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_0155:
		((Vector3*)(nint)vector)->z = z;
		return vector;
		IL_00d8:
		float num2 = outward.z * 0.004f;
		z = num2 + spot.z;
		((Vector3*)(nint)vector)->x = x;
		goto IL_0155;
	}

	private unsafe bool FindNearestCardOrCone(Vector3 origin, Vector3 direction, float length, out RaycastHit nearest)
	{
		//IL_0234: Expected Obj, but got I4
		//IL_024e: Expected I, but got Obj
		//IL_030a: Expected Obj, but got I
		//IL_0027: Expected VT, but got Ref
		//IL_0027: Expected VT, but got Ref
		//IL_006b: Expected Obj, but got I4
		//IL_031d: Expected I, but got Obj
		//IL_032d: Expected Obj, but got I
		//IL_0261: Expected I4, but got Obj
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected Obj, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_01de: Expected Obj, but got VT
		//IL_0171: Expected Obj, but got I4
		object obj = 0;
		_ = 0;
		_ = 0;
		nint num = (nint)typeof(TicketPileCoreRefill);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v3 (Il2CppClass<GameScripts.TicketPiles.TicketPileCoreRefill>)+98]");
		object results = 0;
		object obj2 = default;
		object obj3 = default;
		int layerMask = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num2 = Physics.RaycastNonAlloc((Vector3)(&obj2), (Vector3)(&obj3), (RaycastHit[])results, length, layerMask, queryTriggerInteraction);
		bool flag = num2 <= 0;
		bool result = false;
		if (!flag)
		{
			PileTicket pileTicket = null;
			bool flag2 = false;
			object obj4 = 0;
			PileTicket pileTicket2 = null;
			PileTicket pileTicket3 = null;
			object obj7 = default;
			object obj8 = default;
			object obj9 = default;
			object obj10 = default;
			object obj11 = default;
			object obj12 = default;
			RaycastHit raycastHit = default;
			bool flag6;
			do
			{
				nint num3 = (nint)typeof(TicketPileCoreRefill);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ rax_v17 (Il2CppClass<GameScripts.TicketPiles.TicketPileCoreRefill>)+98]");
				object obj5 = 0;
				object obj6 = obj5;
				PileTicket pileTicket4 = pileTicket;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rax_v18+18]");
				object obj13;
				object obj14;
				object obj15;
				object obj16;
				if ((nint)pileTicket4 < 0)
				{
					if (flag2)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ stack_28+1C]");
						bool flag3 = (nint)obj7 >= 0;
						obj8 = obj9;
						obj10 = obj9;
						obj11 = obj9;
						obj12 = obj9;
						obj13 = obj9;
						obj14 = obj9;
						obj15 = obj9;
						obj16 = obj9;
						if (flag3)
						{
							goto IL_0261;
						}
					}
					Collider collider = raycastHit.collider;
					MeshCollider coneCollider = core.ConeCollider;
					if (obj4 == null)
					{
						obj4 = 1;
					}
					if (collider != coneCollider)
					{
						Collider collider2 = raycastHit.collider;
						bool flag4 = collider2.TryGetComponent<PileTicket>(out var _);
						bool flag5 = !flag4;
						obj13 = obj8;
						obj14 = obj10;
						obj15 = obj11;
						obj16 = obj12;
						if (flag5)
						{
							goto IL_0261;
						}
					}
					obj = raycastHit;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ rdi_v9 (GameScripts.TicketPiles.PileTicket)+30+v181 @ rax_v18]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ rdi_v9 (GameScripts.TicketPiles.PileTicket)+40+v181 @ rax_v18]");
					_ = 0;
					flag2 = true;
					obj13 = obj8;
					obj14 = obj10;
					obj15 = obj11;
					obj16 = obj12;
					goto IL_0261;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
				IL_0261:
				pileTicket = (PileTicket)(pileTicket + 1);
				pileTicket3 = (PileTicket)(pileTicket3 + 1);
				pileTicket2 = (PileTicket)(pileTicket2 + 48);
				flag6 = (nint)pileTicket3 < num2;
				result = flag2;
				obj8 = obj13;
				obj10 = obj14;
				obj11 = obj15;
				obj12 = obj16;
			}
			while (flag6);
		}
		return result;
	}

	private unsafe bool TryMoveClearOfCards(TicketPile pile, Vector3 position, Quaternion rotation, Vector3 outward, out Vector3 clearPosition)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0338: Expected I4, but got Obj
		//IL_0156: Expected VT, but got Ref
		//IL_0164: Expected VT, but got Ref
		//IL_01bc: Expected Obj, but got I
		//IL_01d9: Expected Obj, but got I4
		//IL_0346: Expected VT, but got Ref
		//IL_0378: Expected VT, but got Ref
		//IL_0386: Expected VT, but got Ref
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected Obj, but got Unknown
		//IL_026c: Expected VT, but got Ref
		//IL_027c: Expected Obj, but got I
		//IL_028a: Expected VT, but got Ref
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected Obj, but got Unknown
		//IL_02b2: Expected VT, but got Ref
		//IL_02cc: Expected Obj, but got F4
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected Obj, but got Unknown
		//IL_022f: Expected native int or pointer, but got VT
		//IL_023c: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
		if ((object)pile != null)
		{
			PileTicket nextHiddenCard = pile.NextHiddenCard;
			if ((object)nextHiddenCard != null)
			{
				BoxCollider collider = nextHiddenCard.Collider;
				Vector3 nextHiddenCardScale = pile.NextHiddenCardScale;
				_ = nextHiddenCardScale.x;
				if ((object)collider != null)
				{
					Vector3 size = collider.size;
					_ = nextHiddenCardScale.x;
					float num = nextHiddenCardScale.x * size.x;
					_ = size.x;
					float num2 = num * 0.5f;
					float num4 = default;
					float num3 = num4 * num4;
					float num5 = num3 * 0.5f;
					float num6 = nextHiddenCardScale.z * size.z;
					float num7 = num6 * 0.5f;
					Vector3 center = collider.center;
					Vector3 vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 97));
					Quaternion quaternion = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 81));
					_ = center.x;
					float num8 = nextHiddenCardScale.z * center.z;
					_ = rotation.x;
					Vector3 vector2 = quaternion * vector;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1+6F]");
					object obj3 = 0;
					_ = vector2.x;
					_ = vector2.z;
					object obj4 = 0;
					do
					{
						Quaternion rotation2 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 65));
						_ = position.x;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-71]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-69]");
						_ = 0;
						Vector3 halfSize = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 97));
						Vector3 centre = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 113));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-59]");
						object obj5 = 0 + position.z;
						_ = rotation.x;
						if (!CutsIntoCard(centre, halfSize, rotation2))
						{
							break;
						}
						obj4++;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ rsi_v3+8]");
						float num9 = 0f * 0.01f;
						_ = position.x;
						float z = num9 + position.z;
						((Vector3*)(nint)position)->x = num4;
						((Vector3*)(nint)position)->z = z;
					}
					while ((nint)obj4 < 12);
					Quaternion rotation3 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 65));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1+77]");
					object obj6 = 0;
					Vector3 halfSize2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 97));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-59]");
					object obj7 = 0 + position.z;
					Vector3 centre2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 113));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-71]");
					_ = 0;
					obj6 = position.x;
					_ = position.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-69]");
					_ = 0;
					_ = position.x;
					_ = rotation.x;
					bool flag = CutsIntoCard(centre2, halfSize2, rotation3);
					return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool CutsIntoCard(Vector3 centre, Vector3 halfSize, Quaternion rotation)
	{
		//IL_0129: Expected I, but got Obj
		//IL_0184: Expected Obj, but got I
		//IL_002f: Expected VT, but got Ref
		//IL_002f: Expected Obj, but got I
		//IL_002f: Expected VT, but got Ref
		//IL_002f: Expected VT, but got Ref
		//IL_0066: Expected Obj, but got I4
		//IL_014a: Expected I, but got Obj
		//IL_015a: Expected Obj, but got I
		//IL_016a: Expected Obj, but got I
		//IL_013c: Expected I4, but got Obj
		//IL_00a7: Expected Obj, but got I
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		nint num = (nint)typeof(TicketPileCoreRefill);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v3 (Il2CppClass<GameScripts.TicketPiles.TicketPileCoreRefill>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v4+8]");
		object obj2 = default;
		object obj3 = default;
		object obj4 = default;
		int mask = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num2 = Physics.OverlapBoxNonAlloc((Vector3)(&obj2), (Vector3)(&obj3), (Collider[])0, (Quaternion)(&obj4), mask, queryTriggerInteraction);
		if (num2 > 0)
		{
			PileTicket pileTicket = null;
			PileTicket pileTicket2 = null;
			object obj5 = 32;
			do
			{
				nint num3 = (nint)typeof(TicketPileCoreRefill);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ rax_v17 (Il2CppClass<GameScripts.TicketPiles.TicketPileCoreRefill>)+98]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rcx_v10+8]");
				object obj7 = 0;
				PileTicket pileTicket3 = pileTicket;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ rax_v18+18]");
				if ((nint)pileTicket3 < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rsi_v8+v126 @ rax_v18]");
					if (!((Component)0).TryGetComponent<PileTicket>(out var _))
					{
						pileTicket = (PileTicket)(pileTicket + 1);
						pileTicket2 = (PileTicket)(pileTicket2 + 1);
						obj5 += 8;
						continue;
					}
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			while ((nint)pileTicket2 < num2);
		}
		return false;
	}

	private static Vector2 HandfulPlace(int index, int count, Vector2 size)
	{
		float num = (float)count / 3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ebx\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ebx\"");
		double num2 = Math.Ceiling(num);
		Vector2 result = default;
		return result;
	}

	private static Vector2 LyingSize(TicketPile pile)
	{
		//IL_00a3: Expected VT, but got Obj
		if ((object)pile != null)
		{
			PileTicket nextHiddenCard = pile.NextHiddenCard;
			if ((object)nextHiddenCard != null)
			{
				BoxCollider collider = nextHiddenCard.Collider;
				if ((object)collider != null)
				{
					Vector3 size = collider.size;
					Vector3 nextHiddenCardScale = pile.NextHiddenCardScale;
					Vector2 result = default;
					return result;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	private unsafe static Quaternion LyingAlong(Vector3 outward, Vector3 up)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Ref, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected VT, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected VT, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Ref, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected VT, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected VT, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected Ref, but got Unknown
		//IL_01e8: Expected Obj, but got I
		//IL_021e: Expected I, but got Obj
		//IL_0247: Expected Obj, but got I
		//IL_025e: Expected F4, but got Obj
		//IL_0266: Invalid comparison between Obj and F4
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Expected Obj, but got Unknown
		//IL_0297: Expected Obj, but got I
		//IL_03b5: Expected I, but got Obj
		//IL_03c5: Expected Obj, but got I
		//IL_03cd: Expected F4, but got Obj
		//IL_03dd: Expected F4, but got I
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Expected VT, but got Unknown
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Expected VT, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Expected Ref, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected Ref, but got Unknown
		//IL_04c7: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = obj2 - 95;
		_ = outward.x;
		_ = outward.z;
		float angle = UnityEngine.Random.Range(0f, 360f);
		Quaternion quaternion = Quaternion.Internal_AngleAxis(angle, ref *(Vector3*)(obj - 57));
		Vector3 vector = (Vector3)(obj - 41);
		Quaternion quaternion2 = (Quaternion)(obj - 25);
		_ = up.x;
		_ = up.z;
		_ = quaternion.x;
		Vector3 vector2 = quaternion2 * vector;
		_ = vector2.x;
		_ = vector2.z;
		float angle2 = UnityEngine.Random.Range(-12f, 12f);
		Quaternion quaternion3 = Quaternion.Internal_AngleAxis(angle2, ref *(Vector3*)(obj - 41));
		Vector3 vector3 = (Vector3)(obj - 57);
		Quaternion quaternion4 = (Quaternion)(obj - 41);
		_ = outward.x;
		_ = outward.z;
		_ = quaternion3.x;
		Vector3 vector4 = quaternion4 * vector3;
		_ = vector4.x;
		_ = vector4.z;
		float angle3 = UnityEngine.Random.Range(-15f, 15f);
		Quaternion quaternion5 = Quaternion.Internal_AngleAxis(angle3, ref *(Vector3*)(obj - 41));
		_ = vector4.x;
		_ = up.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-35]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-35]");
		object obj3 = num * 0;
		float num2 = vector4.x * vector4.x;
		float num3 = num2 + (float)obj3;
		nint num4 = (nint)typeof(Mathf);
		float num5 = vector4.z * vector4.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rax_v9 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj4 = 0;
		float num6 = num3 + num5;
		float num7 = (float)obj4;
		float num19 = default;
		float num20;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-35]");
			nint num8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-25]");
			object obj5 = num8 * 0;
			float num9 = vector4.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-29]");
			float num10 = num9 * 0f;
			float num11 = vector4.z * up.z;
			float num12 = (float)obj5 + num10;
			float num13 = num12 + num11;
			float num14 = num13 / num6;
			float num15 = num14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-35]");
			num5 = num15 * 0f;
			float num16 = num14 * vector4.z;
			float num17 = up.z - num16;
			float num18 = num19;
			num20 = num17;
			num7 = num19;
		}
		else
		{
			float num18 = up.x;
			_ = up.x;
			num20 = up.z;
		}
		object obj6 = obj - 41;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		if (num7 > 1E-05f)
		{
			float num21 = num20 / num7;
			float num22 = num19;
			float num23 = num21;
		}
		else
		{
			nint num24 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ rax_v16 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj7 = 0;
			float num22 = (float)obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ rcx_v13+8]");
			float num23 = 0f;
		}
		Vector3 vector5 = (Vector3)(obj - 41);
		Quaternion quaternion6 = (Quaternion)(obj - 9);
		_ = quaternion5.x;
		_ = vector4.x;
		_ = vector4.z;
		Vector3 vector6 = quaternion6 * vector5;
		ref Vector3 upwards = ref *(Vector3*)(obj - 57);
		ref Vector3 forward = ref *(Vector3*)(obj - 41);
		_ = vector6.x;
		_ = vector6.z;
		Quaternion quaternion7 = default;
		((Quaternion*)(nint)quaternion7)->x = Quaternion.Internal_LookRotation(ref forward, ref upwards).x;
		return quaternion7;
	}

	private unsafe float SlideIn(PileTicket card, Vector3 start, float delay, TicketPileCascade settling)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_07f0: Expected F4, but got I4
		//IL_003e: Expected Obj, but got I
		//IL_005b: Expected F4, but got I4
		//IL_00a1: Expected F4, but got I4
		//IL_00cc: Expected F4, but got I4
		//IL_010d: Expected F4, but got I4
		//IL_0145: Expected F4, but got I4
		//IL_019f: Expected Obj, but got VT
		//IL_01f7: Expected VT, but got Ref
		//IL_0209: Expected I, but got Obj
		//IL_0219: Expected Obj, but got I
		//IL_0227: Expected I, but got Obj
		//IL_0237: Expected Obj, but got I
		//IL_0254: Expected Obj, but got I
		//IL_0261: Expected Obj, but got VT
		//IL_027e: Expected Obj, but got I
		//IL_0395: Expected VT, but got F4
		//IL_0818: Expected Obj, but got VT
		//IL_0851: Expected I, but got Obj
		//IL_0861: Expected Obj, but got I
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected Obj, but got Unknown
		//IL_0359: Expected F4, but got VT
		//IL_051e: Expected VT, but got I
		//IL_03a8: Expected Obj, but got Ref
		//IL_03cb: Expected Obj, but got VT
		//IL_03fb: Expected Obj, but got VT
		//IL_0408: Expected Obj, but got VT
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Expected F4, but got Unknown
		//IL_0501: Expected VT, but got F4
		//IL_0509: Expected F4, but got Ref
		//IL_0498: Invalid comparison between F4 and I4
		//IL_05af: Expected Obj, but got I4
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Expected Obj, but got Unknown
		//IL_0618: Invalid comparison between I4 and F4
		//IL_08c9: Expected VT, but got F4
		//IL_08d9: Expected F4, but got Ref
		//IL_063f: Expected F4, but got I4
		//IL_0668: Expected VT, but got Ref
		//IL_067a: Expected VT, but got Ref
		//IL_0696: Expected VT, but got Ref
		//IL_06da: Expected VT, but got Ref
		//IL_070c: Expected VT, but got Ref
		//IL_078f: Expected F4, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
		_003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass58_0();
		bool flag = CS_0024_003C_003E8__locals17 == null;
		float num = 0f;
		PileTicket card2;
		Quaternion localRotation;
		float num2;
		float num3;
		object obj3;
		Vector3 axis = default;
		if (!flag)
		{
			CS_0024_003C_003E8__locals17._003C_003E4__this = this;
			CS_0024_003C_003E8__locals17.card = card;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+70]");
			CS_0024_003C_003E8__locals17.settling = (TicketPileCascade)0;
			bool flag2 = (object)CS_0024_003C_003E8__locals17.card == null;
			num = 0f;
			if (!flag2)
			{
				CS_0024_003C_003E8__locals17.card.Lift();
				card2 = CS_0024_003C_003E8__locals17.card;
				bool flag3 = (object)CS_0024_003C_003E8__locals17.card == null;
				num = 0f;
				if (!flag3)
				{
					bool flag4 = (object)card2.Model__BackingField == null;
					num = 0f;
					if (!flag4)
					{
						card2.Model__BackingField.GetLocalPositionAndRotation(out var _, out localRotation);
						bool flag5 = (object)CS_0024_003C_003E8__locals17.card == null;
						num = 0f;
						if (!flag5)
						{
							Transform transform = CS_0024_003C_003E8__locals17.card.transform;
							bool flag6 = (object)transform == null;
							num = 0f;
							if (!flag6)
							{
								Vector3 position = transform.position;
								num2 = start.z - position.z;
								num3 = start.x - position.x;
								Vector3 vector = default;
								obj3 = vector - vector;
								Transform parent = card2.Model__BackingField.parent;
								float num4 = num2 ^ -0f;
								bool flag7 = (object)parent == null;
								num = -0f;
								if (!flag7)
								{
									float num5 = default;
									Vector3 vector2 = parent.InverseTransformDirection((Vector3)(&num5));
									nint num6 = (nint)typeof(Vector3);
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v461 @ rcx_v14 (Il2CppClass<UnityEngine.Vector3>)+98]");
									object obj4 = 0;
									nint num7 = (nint)typeof(Mathf);
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ rax_v16 (Il2CppClass<UnityEngine.Mathf>)+98]");
									object obj5 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+18]");
									nint num8 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+18]");
									object obj6 = num8 * 0;
									object obj7 = vector * vector;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+20]");
									nint num9 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+20]");
									object obj8 = num9 * 0;
									object obj9 = obj7 + obj6;
									object obj10 = obj9 + obj8;
									object obj12 = default;
									float num17;
									Vector3 toDirection;
									float num18;
									if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
									{
										object obj11 = vector * obj12;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+18]");
										float num10 = 0f * vector2.x;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+20]");
										float num11 = 0f * vector2.z;
										float num12 = (float)obj11 + num10;
										float num13 = num12 + num11;
										float num14 = num13 / (float)obj10;
										float num15 = num14;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+20]");
										float num16 = num15 * 0f;
										num4 = vector2.z - num16;
										num17 = (float)vector;
										toDirection = vector;
										num18 = num4;
									}
									else
									{
										num17 = vector2.x;
										num18 = vector2.z;
										toDirection = (Vector3)vector2.x;
									}
									object obj13 = obj12 * obj12;
									object obj14 = toDirection * toDirection;
									float num19 = num18 * num18;
									object obj15 = obj13 + obj14;
									float num20 = (float)obj15 + num19;
									nint num21 = (nint)typeof(Quaternion);
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v563 @ rax_v17 (Il2CppClass<UnityEngine.Quaternion>)+98]");
									object obj16 = 0;
									if (num20 > 1E-06f)
									{
										object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
										Quaternion quaternion = Quaternion.Internal_FromToRotation(ref axis, ref toDirection);
										object obj18 = vector * vector;
										float num22 = (float)obj16 * quaternion.x;
										float num23 = (float)obj18 + num22;
										object obj19 = vector * vector;
										object obj20 = vector * vector;
										float num24 = num23 + (float)obj19;
										float num25 = num24 + (float)obj20;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
										num4 = num25 & 0;
										if (!(1f > num4))
										{
											num4 = 1f;
										}
										if (!(num4 > 0.999999f))
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C06B0");
											float num26 = num4 + num4;
											float num27 = num26 * 57.29578f;
											bool flag8 = num27 == 0f;
											Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018068C572h\"");
											if (!flag8)
											{
												float num28 = 40f / num27;
												bool flag9 = num28 > 1f;
												float num29 = 1f;
												if (!flag9)
												{
													num29 = num28;
												}
												ref Quaternion reference = ref System.Runtime.CompilerServices.Unsafe.As<object, Quaternion>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
												Quaternion b = default;
												Quaternion quaternion2 = Quaternion.Internal_SlerpUnclamped(ref reference, ref b, num29);
												axis = (Vector3)num17;
												num4 = num29;
												num18 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
												goto IL_08de;
											}
										}
										axis = (Vector3)num17;
										num18 = (nint)(&axis);
									}
									else
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rdx_v12+18]");
										axis = (Vector3)0;
									}
									goto IL_08de;
								}
							}
						}
					}
				}
			}
		}
		goto IL_07c3;
		IL_07c3:
		throw new NullReferenceException();
		IL_08de:
		float angle = UnityEngine.Random.Range(-10f, 10f);
		Quaternion quaternion3 = Quaternion.Internal_AngleAxis(angle, ref axis);
		object obj21 = obj3 * obj3;
		num = num3 * num3;
		float num30 = num2 * num2;
		float num31 = (float)obj21 + num;
		float num32 = num31 + num30;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm2\"");
		TicketPileCoreConfig ticketPileCoreConfig = config;
		object obj22 = (object)config ^ (object)config;
		object obj23 = (object)config & obj22;
		bool flag10 = (nint)obj23 < 0;
		bool flag11 = (nint)config < 0;
		bool flag12 = (object)config == null;
		if (!flag12)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			bool flag13 = flag11 == flag10;
			object obj24 = !flag12;
			object obj25 = flag13 & obj24;
			if (obj25 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			}
			else
			{
				double num33 = Math.Sqrt(0.0);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
			float num34 = 0f / ticketPileCoreConfig.SlideAcceleration__BackingField;
			float num35;
			if (!(0f > num34))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm13,xmm1\"");
				num35 = 0f;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
				num35 = num34;
			}
			Transform parent2 = card2.Model__BackingField.parent;
			num = card2.Model__BackingField.position.x;
			if ((object)parent2 != null)
			{
				float num36 = default;
				Vector3 vector3 = parent2.InverseTransformPoint((Vector3)(&num36));
				Quaternion localRotation2 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
				card2.Model__BackingField.SetLocalPositionAndRotation((Vector3)(&axis), localRotation2);
				Sequence s = DOTween.Sequence();
				Sequence s2 = TweenSettingsExtensions.AppendInterval(s, delay);
				float num37 = default;
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(card2.Model__BackingField, (Vector3)(&num37), num35);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t = default;
				Sequence s3 = TweenSettingsExtensions.Append(s2, t);
				Quaternion endValue = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
				TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotateQuaternion(card2.Model__BackingField, endValue, num35);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t2 = default;
				Sequence sequence = TweenSettingsExtensions.Join(s3, t2);
				TweenCallback tweenCallback = () =>
				{
					TicketPileCoreRefill ticketPileCoreRefill = CS_0024_003C_003E8__locals17._003C_003E4__this;
					BoxCollider collider = CS_0024_003C_003E8__locals17.card.Collider;
					collider.sharedMaterial = ticketPileCoreRefill.settlingGrip;
					bool flag15 = ticketPileCoreRefill.grippingCards.Add(CS_0024_003C_003E8__locals17.card);
					CS_0024_003C_003E8__locals17.card.PutDown(CS_0024_003C_003E8__locals17.settling);
				};
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
				bool flag14 = (object)CS_0024_003C_003E8__locals17.card == null;
				num = (float)localRotation;
				if (!flag14)
				{
					GameObject gameObject = CS_0024_003C_003E8__locals17.card.gameObject;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
					return num35;
				}
			}
		}
		goto IL_07c3;
	}

	private void Settle(PileTicket card, TicketPileCascade settling)
	{
		BoxCollider collider = card.Collider;
		collider.sharedMaterial = settlingGrip;
		bool flag = grippingCards.Add(card);
		card.PutDown(settling);
	}

	private void LetGoOfGrip(PileTicket card)
	{
		if (((HashSet<System.__Canon>)(object)grippingCards).Remove((System.__Canon)(object)card))
		{
			BoxCollider collider = card.Collider;
			collider.sharedMaterial = null;
		}
	}

	private (Vector3, Vector3) FaceAxes(Vector3 face, Vector3 outward)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_002b: Expected I, but got Obj
		//IL_004f: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_06d5: Expected I, but got Obj
		//IL_01a3: Expected Obj, but got VT
		//IL_04f2: Expected VT, but got Obj
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected VT, but got Unknown
		//IL_020a: Expected Obj, but got VT
		//IL_03f5: Expected F8, but got I4
		//IL_029c: Expected I, but got Obj
		//IL_02ac: Expected Obj, but got I
		//IL_02bc: Expected Obj, but got I
		//IL_02cc: Expected F4, but got I
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Expected Obj, but got Unknown
		//IL_0660: Invalid comparison between Obj and F4
		//IL_043c: Expected F8, but got I4
		//IL_0445: Expected F8, but got I4
		//IL_044e: Expected F8, but got I4
		//IL_04b7: Expected I, but got Obj
		//IL_04c7: Expected Obj, but got I
		//IL_04df: Expected F8, but got I
		//IL_0685: Expected Obj, but got I4
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Expected Obj, but got Unknown
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Expected Obj, but got Unknown
		//IL_06c7: Expected VT, but got Obj
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected VT, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected Obj, but got Unknown
		//IL_0389: Expected I, but got Obj
		//IL_0399: Expected Obj, but got I
		//IL_03a9: Expected F4, but got I
		//IL_0531: Expected Obj, but got I
		//IL_054e: Expected Obj, but got I
		//IL_056b: Expected Obj, but got I
		//IL_05ae: Expected Obj, but got I
		//IL_05e6: Expected I, but got Obj
		object obj2 = default;
		object obj = obj2 - 87;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rcx_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-41]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+20]");
		object obj4 = num2 * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+18]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+20]");
		object obj6 = default;
		object obj5 = obj6 * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-51]");
		object obj7 = obj6 * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r9 (Il2CppMethodInfo)+8]");
		float num3 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-51]");
		float num4 = num3 * 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-41]");
		object obj8 = 0 * obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r9 (Il2CppMethodInfo)+8]");
		object obj9 = 0 * obj6;
		float num5 = (float)obj4 - num4;
		object obj10 = obj7 - obj8;
		float num6 = (float)obj9 - (float)obj5;
		float num7 = num5 * num5;
		object obj11 = obj10 * obj10;
		float num8 = num6 * num6;
		float num9 = num7 + num8;
		float num10 = num9 + (float)obj11;
		bool flag = !(0.0001f > num10);
		IntPtr intPtr = default;
		nint num11 = intPtr;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+18]");
			_ = 0;
			Vector3 vector = default;
			Transform transform = ((Component)vector).transform;
			if ((object)transform != null)
			{
				Vector3 position = (Vector3)(obj - 81);
				Vector3 vector2 = default;
				_ = vector2.z;
				_ = vector2.x;
				Vector3 vector3 = transform.InverseTransformPoint(position);
				_ = vector3.x;
				Transform transform2 = ((Component)vector).transform;
				float num12 = vector3.x * vector3.x;
				float num13 = vector3.z * vector3.z;
				float num14 = num12 + num13;
				if (num14 > 1E-06f)
				{
					object obj12 = obj6;
					float z = vector3.z;
				}
				else
				{
					nint num15 = (nint)typeof(Vector3);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rax_v27 (Il2CppClass<UnityEngine.Vector3>)+98]");
					object obj13 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ rcx_v21+3C]");
					object obj12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ rcx_v21+44]");
					float z = 0f;
				}
				if ((object)transform2 != null)
				{
					vector2 = (Vector3)(obj - 81);
					Vector3 vector4 = transform2.TransformDirection(vector2);
					object obj14 = obj - 81;
					_ = vector4.x;
					_ = vector4.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
					float num17;
					if (vector4.x > 1E-05f)
					{
						float num16 = vector4.z / vector4.x;
						num17 = num16;
					}
					else
					{
						nint num18 = (nint)typeof(Vector3);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ rax_v24 (Il2CppClass<UnityEngine.Vector3>)+98]");
						object obj15 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ rcx_v20+8]");
						num17 = 0f;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-3D]");
					nint num19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-51]");
					object obj16 = num19 * 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+20]");
					nint num20 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-4D]");
					object obj17 = num20 * 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v2+20]");
					nint num21 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-51]");
					object obj18 = num21 * 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-3D]");
					float num22 = 0f * num17;
					num6 = num22 - (float)obj17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-41]");
					nint num23 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-4D]");
					object obj19 = num23 * 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-41]");
					float num24 = 0f * num17;
					object obj20 = obj19 - obj16;
					num5 = (float)obj18 - num24;
					num11 = unchecked((nint)null);
					obj10 = obj20;
					num4 = num17;
					goto IL_06c7;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return ((Vector3, Vector3))ex;
		}
		goto IL_06c7;
		IL_06c7:
		nint num25 = (nint)typeof(Math);
		float num26 = num6 * num6;
		float num27 = num5 * num5;
		object obj21 = obj10 * obj10;
		float num28 = num26 + num27;
		float num29 = num28 + (float)obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm10\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rcx_v4 (Il2CppClass<System.Math>)+DC]");
		double num30;
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm10\"");
			num30 = 0.0;
		}
		else
		{
			num30 = Math.Sqrt(num29);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		double num31;
		double num32;
		if (!(num30 > 9.999999747378752E-06))
		{
			num31 = 0.0;
			num32 = 0.0;
			double num33 = 0.0;
		}
		else
		{
			num32 = (double)num6 / num30;
			num31 = (double)num5 / num30;
			double num33 = (double)obj10 / num30;
		}
		object obj22 = obj - 65;
		double num34 = (double)obj6 * num32;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rbp_v1-41]");
		double num35 = 0.0 * num31;
		double num36 = num35 - num34;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
		{
			double num37 = num36 / (double)obj6;
			object obj23 = obj6;
			double num38 = num37;
		}
		else
		{
			nint num39 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ rax_v10 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj24 = 0;
			object obj23 = obj24;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v449 @ rcx_v9+8]");
			double num38 = 0.0;
		}
		TicketPileCoreRefill ticketPileCoreRefill = (TicketPileCoreRefill)0;
		object obj25 = obj - 65;
		((UnityEngine.Object)this).m_CachedPtr = (IntPtr)0;
		object obj26 = obj - 81;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804B0FE0");
		return ((Vector3, Vector3))this;
	}

	private unsafe Vector3 FromMiddle(Vector3 point)
	{
		//IL_01a4: Expected VT, but got Obj
		//IL_0034: Expected VT, but got Ref
		//IL_00c3: Expected I, but got Obj
		//IL_00d3: Expected Obj, but got I
		//IL_00e3: Expected F4, but got I
		//IL_00f5: Expected VT, but got Ref
		//IL_0169: Expected I, but got Obj
		//IL_0179: Expected Obj, but got I
		//IL_0181: Expected F4, but got Obj
		//IL_0191: Expected F4, but got I
		//IL_01c9: Expected native int or pointer, but got VT
		//IL_01d6: Expected native int or pointer, but got VT
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			float num = default;
			Vector3 vector = transform.InverseTransformPoint((Vector3)(&num));
			Transform transform2 = base.transform;
			float num2 = vector.x * vector.x;
			float num3 = vector.z * vector.z;
			float num4 = num2 + num3;
			float num6 = default;
			if (num4 > 1E-06f)
			{
				float num5 = num6;
			}
			else
			{
				nint num7 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rax_v14 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rcx_v10+3C]");
				float num5 = 0f;
			}
			if ((object)transform2 != null)
			{
				Vector3 vector2 = transform2.TransformDirection((Vector3)(&num));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
				float x;
				float z;
				if (vector2.x > 1E-05f)
				{
					float num8 = vector2.z / vector2.x;
					x = num6;
					z = num8;
				}
				else
				{
					nint num9 = (nint)typeof(Vector3);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rax_v11 (Il2CppClass<UnityEngine.Vector3>)+98]");
					object obj2 = 0;
					x = (float)obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rcx_v9+8]");
					z = 0f;
				}
				Vector3 vector3 = default;
				((Vector3*)(nint)vector3)->x = x;
				((Vector3*)(nint)vector3)->z = z;
				return vector3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	private unsafe Vector2Int CellOf(Vector3 face)
	{
		//IL_00bd: Expected VT, but got Obj
		//IL_0034: Expected VT, but got Ref
		//IL_00cb: Expected I, but got Obj
		//IL_00af: Expected VT, but got F8
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			object obj = default;
			Vector3 vector = transform.InverseTransformPoint((Vector3)(&obj));
			nint num = (nint)typeof(Math);
			float num2 = vector.z * vector.z;
			float num3 = vector.x * vector.x;
			float num4 = num2 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BED90");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm1,xmm7\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rbx_v3 (Il2CppClass<System.Math>)+DC]");
			double num5;
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
				num5 = vector.z;
			}
			else
			{
				num5 = Math.Sqrt(num4);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
			float num6 = vector.z * (float)num5;
			float num7 = num6 + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
			double num8 = Math.Floor(num7);
			object obj2 = default;
			double d = (double)obj2 + (double)obj2;
			double num9 = Math.Floor(d);
			return (Vector2Int)num8;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2Int)ex;
	}

	public TicketPileCoreRefill()
	{
		List<Look> list = new List<Look>();
		looks = list;
		grippingCards = (HashSet<PileTicket>)(object)new HashSet<System.__Canon>();
		pendingLooks = (HashSet<(Vector2Int, LookKind)>)(object)new HashSet<(Vector2Int, Unity.IL2CPP.Metadata.__Il2CppInt32Enum)>();
		busyCells = new Dictionary<Vector2Int, BusyCell>();
		base._002Ector();
	}

	static TicketPileCoreRefill()
	{
		//IL_0045: Expected I, but got Obj
		//IL_0055: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		RaycastHit[] array = new RaycastHit[128];
		nint num = (nint)typeof(TicketPileCoreRefill);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.TicketPiles.TicketPileCoreRefill>)+98]");
		object obj = 0;
		obj = array;
		Collider[] array2 = new Collider[16];
		nint num2 = (nint)typeof(TicketPileCoreRefill);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rcx_v7 (Il2CppClass<GameScripts.TicketPiles.TicketPileCoreRefill>)+98]");
		object obj2 = 0;
	}
}
