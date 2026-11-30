using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.LuckyGlints;

public class LuckyGlint : MonoBehaviour, IInjectable
{
	private const int SearchAttempts = 400;

	private const float SearchRetryInterval = 2f;

	private LuckyGlintSparkle sparkle;

	private readonly List<TicketPile> nearbyPiles;

	private IUpgradesService upgradesService;

	private ICameraService cameraService;

	private LuckyGlintConfig config;

	private TicketRoom room;

	private Bounds[] pileBounds;

	private PileTicket glintingCard;

	private int ticketsUntilNextGlint;

	private float nextSearchTime;

	private Action m_OnGlintTaken;

	public bool IsGlinting => glintingCard != null;

	private bool IsBought
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private unsafe Vector3 EyesPosition
	{
		get
		{
			//IL_00c4: Expected VT, but got Obj
			//IL_009a: Expected native int or pointer, but got VT
			//IL_00ac: Expected native int or pointer, but got VT
			if (cameraService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				CameraAgent cameraAgent = default;
				if ((object)cameraAgent != null)
				{
					Camera camera = cameraAgent.Camera;
					if ((object)camera != null)
					{
						Transform transform = camera.transform;
						if ((object)transform != null)
						{
							Vector3 position = transform.position;
							Vector3 vector = default;
							((Vector3*)(nint)vector)->x = position.x;
							((Vector3*)(nint)vector)->z = position.z;
							return vector;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	public event Action OnGlintTaken
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnGlintTaken;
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
				bool flag3 = (object)obj == this.m_OnGlintTaken;
				Delegate obj4;
				if ((object)obj == this.m_OnGlintTaken)
				{
					this.m_OnGlintTaken = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnGlintTaken;
				}
				object obj5 = this + 104;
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
			Delegate obj = this.m_OnGlintTaken;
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
				bool flag3 = (object)obj == this.m_OnGlintTaken;
				Delegate obj4;
				if ((object)obj == this.m_OnGlintTaken)
				{
					this.m_OnGlintTaken = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnGlintTaken;
				}
				object obj5 = this + 104;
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

	private void Construct(IUpgradesService upgradesService, ICameraService cameraService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.upgradesService = upgradesService;
		this.cameraService = cameraService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+v71 @ rax_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+8+v127 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rax_v5+8]");
		LuckyGlintConfig luckyGlintConfig = ((IConfigsProvider)0).GetConfig<LuckyGlintConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rax_v6 (GameScripts.LuckyGlints.LuckyGlintConfig)+8] (should have been resolved before IL gen)");
		LuckyGlintConfig luckyGlintConfig2 = default;
		config = luckyGlintConfig2;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
	}

	private void Start()
	{
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_06b8: Expected I, but got Obj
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0079;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r8_v35+v229 @ rax_v73*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0079;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r8_v35+8+v334 @ rcx_v64*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0088;
			IL_0140:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v440 @ rax_v13] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value = CountTakenCard;
			ticketPile.OnCardTaken += value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_01f6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v503 @ r9_v22+v505 @ rax_v55*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_01f6;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v503 @ r9_v22+8+v563 @ rcx_v52*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_0205;
			IL_038f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v762 @ rax_v28] (should have been resolved before IL gen)");
			Action<PileTicket> value2 = MoveGlintGoneInside;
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
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v331 @ rax_v5] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
			{
				break;
			}
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj20 = 0;
			object obj21 = 0;
			while (true)
			{
				object obj22 = obj21 + obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r8_v32+v383 @ rax_v64*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj21++;
				object obj23 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj23 < 0)
				{
					continue;
				}
				goto IL_0131;
			}
			object obj24 = obj21 + obj21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r8_v32+8+v443 @ rcx_v58*8]");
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
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v560 @ rax_v18] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = MoveGlintIfBuried;
			ticketPile3.OnCardFrozen += value3;
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj28 = 0;
			if (flag2)
			{
				goto IL_02bb;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ r9_v20+v606 @ rax_v46*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_02bb;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ r9_v20+8+v664 @ rcx_v46*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_02ca;
			IL_02ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v661 @ rax_v23] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = IncludeInPileBounds;
			ticketPile4.OnCardFrozen += value4;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj36 = 0;
				object obj37 = 0;
				while (true)
				{
					object obj38 = obj37 + obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v705 @ r9_v18+v707 @ rax_v37*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj37++;
					object obj39 = obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj39 < 0)
					{
						continue;
					}
					goto IL_0380;
				}
				object obj40 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v705 @ r9_v18+8+v765 @ rcx_v40*8]");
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
		TicketRoom ticketRoom2 = room;
		if (!ticketRoom2.IsRestored__BackingField)
		{
			Action value5 = MeasurePiles;
			ticketRoom2.OnRestored += value5;
		}
		else
		{
			MeasurePiles();
		}
	}

	private void OnDestroy()
	{
		//IL_0039: Expected Obj, but got I4
		//IL_0042: Expected Obj, but got I4
		//IL_0676: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00d7: Expected I, but got Obj
		//IL_0418: Expected Obj, but got I
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_010f: Expected Obj, but got I
		//IL_0118: Expected Obj, but got I4
		//IL_0193: Expected I, but got Obj
		//IL_01b6: Expected Obj, but got I4
		//IL_045b: Expected Obj, but got I
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Expected Obj, but got Unknown
		//IL_01d4: Expected Obj, but got I
		//IL_01dd: Expected Obj, but got I4
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0258: Expected I, but got Obj
		//IL_027b: Expected Obj, but got I4
		//IL_049e: Expected Obj, but got I
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Expected Obj, but got Unknown
		//IL_0299: Expected Obj, but got I
		//IL_02a2: Expected Obj, but got I4
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_031d: Expected I, but got Obj
		//IL_0340: Expected Obj, but got I4
		//IL_04e1: Expected Obj, but got I
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Expected Obj, but got Unknown
		//IL_035e: Expected Obj, but got I
		//IL_0367: Expected Obj, but got I4
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected Obj, but got Unknown
		//IL_0524: Expected Obj, but got I
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected Obj, but got Unknown
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		Action value = MeasurePiles;
		room.OnRestored -= value;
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0097;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ r8_v34+v289 @ rax_v70*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0097;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ r8_v34+8+v349 @ rcx_v62*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00a6;
			IL_015e:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v438 @ rax_v11] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value2 = CountTakenCard;
			ticketPile.OnCardTaken -= value2;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_0214;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v482 @ r9_v21+v484 @ rax_v53*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_0214;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v482 @ r9_v21+8+v542 @ rcx_v49*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_0223;
			IL_03ad:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v741 @ rax_v26] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = MoveGlintGoneInside;
			ticketPile2.OnCardReturnedToCone -= value3;
			obj++;
			obj2 = obj;
			continue;
			IL_039e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_03ad;
			IL_0097:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00a6;
			IL_00a6:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v346 @ rax_v8] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
			{
				break;
			}
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_014f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj20 = 0;
			object obj21 = 0;
			while (true)
			{
				object obj22 = obj21 + obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r8_v31+v385 @ rcx_v55*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj21++;
				object obj23 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj23 < 0)
				{
					continue;
				}
				goto IL_014f;
			}
			object obj24 = obj21 + obj21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r8_v31+8+v441 @ rcx_v57*8]");
			object obj25 = (nint)0 + (nint)19;
			object obj26 = obj25 << 4;
			object obj27 = obj26 + num3;
			goto IL_015e;
			IL_02d9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02e8;
			IL_0214:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0223;
			IL_0223:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v539 @ rax_v16] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = MoveGlintIfBuried;
			ticketPile3.OnCardFrozen -= value4;
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj28 = 0;
			if (flag2)
			{
				goto IL_02d9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v583 @ r9_v19+v585 @ rax_v44*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_02d9;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v583 @ r9_v19+8+v643 @ rcx_v43*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_02e8;
			IL_02e8:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v640 @ rax_v21] (should have been resolved before IL gen)");
			Action<PileTicket> value5 = IncludeInPileBounds;
			ticketPile4.OnCardFrozen -= value5;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj36 = 0;
				object obj37 = 0;
				while (true)
				{
					object obj38 = obj37 + obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v684 @ r9_v17+v686 @ rax_v35*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj37++;
					object obj39 = obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj39 < 0)
					{
						continue;
					}
					goto IL_039e;
				}
				object obj40 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v684 @ r9_v17+8+v744 @ rcx_v37*8]");
				object obj41 = (nint)0 + (nint)19;
				object obj42 = obj41 << 4;
				object obj43 = obj42 + num5;
				goto IL_03ad;
			}
			goto IL_039e;
			IL_014f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_015e;
		}
	}

	private void MeasurePiles()
	{
		//IL_0064: Expected Obj, but got I4
		//IL_006d: Expected Obj, but got I4
		//IL_0076: Expected Obj, but got I4
		//IL_030b: Expected I, but got Obj
		//IL_008b: Expected Obj, but got I
		//IL_0094: Expected Obj, but got I4
		//IL_010b: Expected I, but got Obj
		//IL_021b: Expected Obj, but got I
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_014d: Expected Obj, but got I
		//IL_0156: Expected Obj, but got I4
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_025e: Expected Obj, but got I
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		Action value = MeasurePiles;
		room.OnRestored -= value;
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		Bounds[] array = new Bounds[obj];
		pileBounds = array;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj13 = default;
		TicketPile pile = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00cb;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj5 = 0;
			object obj6 = 0;
			while (true)
			{
				object obj7 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r8_v16+v251 @ rax_v30*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj6++;
				object obj8 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj8 < 0)
				{
					continue;
				}
				goto IL_00cb;
			}
			object obj9 = obj6 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r8_v16+8+v309 @ rcx_v27*8]");
			object obj10 = (nint)0 + (nint)19;
			object obj11 = obj10 << 4;
			object obj12 = obj11 + num;
			goto IL_00da;
			IL_00da:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v306 @ rax_v11] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
			{
				break;
			}
			nint num2 = (nint)piles;
			Bounds[] array2 = pileBounds;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_018d;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj14 = 0;
			object obj15 = 0;
			while (true)
			{
				object obj16 = obj15 + obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r8_v13+v345 @ rcx_v20*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj15++;
				object obj17 = obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj17 < 0)
				{
					continue;
				}
				goto IL_018d;
			}
			object obj18 = obj15 + obj15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r8_v13+8+v401 @ rcx_v22*8]");
			object obj19 = (nint)0 + (nint)19;
			object obj20 = obj19 << 4;
			object obj21 = obj20 + num2;
			goto IL_019c;
			IL_018d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019c;
			IL_019c:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v398 @ rax_v14] (should have been resolved before IL gen)");
			Bounds bounds = MeasurePile(pile);
			obj3++;
			_ = bounds.m_Center;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v16 (UnityEngine.Bounds)+10]");
			_ = 0;
			obj2 += 24;
			obj4 = obj3;
			continue;
			IL_00cb:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00da;
		}
	}

	private void IncludeInPileBounds(PileTicket card)
	{
		//IL_002f: Expected Obj, but got I4
		//IL_0038: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I4
		//IL_0053: Expected Obj, but got I4
		//IL_04fd: Expected I, but got Obj
		//IL_0068: Expected Obj, but got I
		//IL_00e7: Expected I, but got Obj
		//IL_02ef: Expected Obj, but got I
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_011e: Expected Obj, but got I
		//IL_0332: Expected Obj, but got I
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected Obj, but got Unknown
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Expected Obj, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected Obj, but got Unknown
		//IL_0436: Expected Obj, but got I4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_01b6: Expected Obj, but got I4
		//IL_022a: Expected Obj, but got I
		//IL_0493: Expected Obj, but got I
		if (pileBounds == null)
		{
			return;
		}
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		object obj15 = default;
		UnityEngine.Object obj25 = default;
		object obj27 = default;
		while (true)
		{
			nint num = (nint)piles;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)obj6 >= 0)
			{
				goto IL_00a7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj7 = 0;
			object obj8 = obj5;
			while (true)
			{
				object obj9 = obj8 + obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r8_v16+v399 @ rax_v33*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj8++;
				object obj10 = obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj10 < 0)
				{
					continue;
				}
				goto IL_00a7;
			}
			object obj11 = obj8 + obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r8_v16+8+v457 @ rcx_v28*8]");
			object obj12 = (nint)0 + (nint)19;
			object obj13 = obj12 << 4;
			object obj14 = obj13 + num;
			goto IL_00b6;
			IL_00b6:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v454 @ rax_v7] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
			{
				break;
			}
			nint num2 = (nint)piles;
			object obj16 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)obj16 >= 0)
			{
				goto IL_015d;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj17 = 0;
			object obj18 = obj5;
			while (true)
			{
				object obj19 = obj18 + obj18;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ r8_v13+v491 @ rax_v24*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj18++;
				object obj20 = obj18;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj20 < 0)
				{
					continue;
				}
				goto IL_015d;
			}
			object obj21 = obj18 + obj18;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ r8_v13+8+v549 @ rcx_v22*8]");
			object obj22 = (nint)0 + (nint)19;
			object obj23 = obj22 << 4;
			object obj24 = obj23 + num2;
			goto IL_016c;
			IL_015d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_016c;
			IL_016c:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v546 @ rax_v9] (should have been resolved before IL gen)");
			TicketPile pile = card.Pile;
			if (obj == null)
			{
				obj = 1;
			}
			if (obj25 == pile)
			{
				Bounds[] array = pileBounds;
				Transform transform = card.transform;
				Vector3 position = transform.position;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+20+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num3 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+2C+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num4 = num3 - 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+24+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rdi_v9 (UnityEngine.Bounds[])+30+v214 @ rsi_v4]");
				object obj26 = num5 - 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+28+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num6 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+34+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num7 = num6 - 0f;
				if (!(position.x > num4))
				{
					num4 = position.x;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26))
				{
					obj26 = obj27;
				}
				if (!(position.z > num7))
				{
					num7 = position.z;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+20+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num8 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+2C+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num9 = num8 + 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rdi_v9 (UnityEngine.Bounds[])+30+v214 @ rsi_v4]");
				nint num10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+24+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				object obj28 = num10 + 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+34+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num11 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rsi_v4+28+v218 @ rdi_v9 (UnityEngine.Bounds[])]");
				float num12 = num11 + 0f;
				if (!(num9 > position.x))
				{
					num9 = position.x;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27))
				{
					obj28 = obj27;
				}
				if (!(num12 > position.z))
				{
					num12 = position.z;
				}
				object obj29 = obj28 - obj26;
				float num13 = num12 - num7;
				float num14 = num9 - num4;
				float num15 = (float)obj29 * 0.5f;
				float num16 = num13 * 0.5f;
				float num17 = num14 * 0.5f;
				float num18 = num15 + (float)obj26;
				float num19 = num16 + num7;
				float num20 = num4 + num17;
			}
			obj4++;
			obj2 += 24;
			obj3 = obj4;
			obj5 = 0;
			continue;
			IL_00a7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00b6;
		}
	}

	private void Update()
	{
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if ((nint)obj > 0)
		{
			if (!(glintingCard != null))
			{
				GlintWhenDue();
			}
			else
			{
				MoveGlintLeftBehind();
			}
		}
	}

	public TicketTierId GetLowestTier(PileTicket card)
	{
		//IL_00a6: Expected I4, but got Obj
		if (glintingCard != null && card == glintingCard)
		{
			LuckyGlintConfig luckyGlintConfig = config;
			if ((object)config != null)
			{
				return luckyGlintConfig.LowestTier__BackingField;
			}
			NullReferenceException ex = new NullReferenceException();
			return (TicketTierId)ex;
		}
		return TicketTierId.Common;
	}

	public bool IsGlintingOn(PileTicket card)
	{
		bool flag = glintingCard != null;
		if (!flag)
		{
			return flag;
		}
		return card == glintingCard;
	}

	private void StartGlint(PileTicket card)
	{
		glintingCard = card;
		Transform cardToFollow = card.transform;
		sparkle.Show(cardToFollow);
	}

	private void EndGlint()
	{
		glintingCard = null;
		LuckyGlintSparkle luckyGlintSparkle = sparkle;
		sparkle.HideHighlight();
		luckyGlintSparkle.card = null;
		luckyGlintSparkle.IsVisible__BackingField = false;
		luckyGlintSparkle.twinkles.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
	}

	private void CountTakenCard(PileTicket card, Ticket ticket)
	{
		while (true)
		{
			if (!(card == glintingCard))
			{
				if (ticketsUntilNextGlint > 0)
				{
					int num = ticketsUntilNextGlint - 1;
					ticketsUntilNextGlint = num;
				}
				break;
			}
			EndGlint();
			LuckyGlintConfig luckyGlintConfig = config;
			Action onGlintTaken = this.m_OnGlintTaken;
			ticketsUntilNextGlint = luckyGlintConfig.TicketsBetweenGlints__BackingField;
			if (this.m_OnGlintTaken != null)
			{
				IntPtr invoke_impl = ((Delegate)onGlintTaken).invoke_impl;
				IntPtr method = ((Delegate)onGlintTaken).method;
				IntPtr method_code = ((Delegate)onGlintTaken).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v122 @ rax_v9 (System.IntPtr) (should have been resolved before IL gen)");
				continue;
			}
			break;
		}
	}

	private void MoveGlintLeftBehind()
	{
		//IL_00f3: Expected Obj, but got I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_0147: Invalid comparison between F4 and I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent = default;
		Camera camera = cameraAgent.Camera;
		Transform transform = camera.transform;
		Vector3 position = transform.position;
		Transform transform2 = glintingCard.transform;
		Vector3 position2 = transform2.position;
		float num = position.x - position2.x;
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		float num2 = num * num;
		object obj4 = obj * obj;
		float num3 = position.z - position2.z;
		float num4 = num2 + (float)obj4;
		float num5 = num3 * num3;
		float num6 = num4 + num5;
		LuckyGlintConfig luckyGlintConfig = config;
		object obj5 = (object)config ^ (object)config;
		object obj6 = (object)config & obj5;
		bool flag = (nint)obj6 < 0;
		bool flag2 = (nint)config < 0;
		bool flag3 = (object)config == null;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		bool flag4 = flag2 == flag;
		object obj7 = !flag3;
		object obj8 = flag4 & obj7;
		if (obj8 == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
		}
		else
		{
			double num7 = Math.Sqrt(num6);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
		if (luckyGlintConfig.RelocateDistance__BackingField < 0f)
		{
			EndGlint();
			GlintWhenDue();
		}
	}

	private void MoveGlintIfBuried(PileTicket card)
	{
		if (glintingCard != null && card == glintingCard)
		{
			LuckyGlintConfig luckyGlintConfig = config;
			if (!card.IsUncovered(luckyGlintConfig.CoverCheckHeight__BackingField, luckyGlintConfig.CoverMask__BackingField))
			{
				EndGlint();
				GlintWhenDue();
			}
		}
	}

	private void MoveGlintGoneInside(PileTicket card)
	{
		if (card == glintingCard)
		{
			EndGlint();
			GlintWhenDue();
		}
	}

	private void GlintWhenDue()
	{
		if (ticketsUntilNextGlint > 0)
		{
			return;
		}
		float time = Time.time;
		if (!(nextSearchTime > time))
		{
			if (!TryFindOpenCardNearPlayer(out var card))
			{
				float time2 = Time.time;
				float num = time2 + 2f;
				nextSearchTime = num;
			}
			else
			{
				glintingCard = card;
				Transform cardToFollow = card.transform;
				sparkle.Show(cardToFollow);
			}
		}
	}

	private unsafe bool TryFindOpenCardNearPlayer(out PileTicket card)
	{
		//IL_0328: Expected I4, but got Obj
		//IL_0098: Expected VT, but got Ref
		//IL_00e3: Expected Obj, but got I4
		//IL_00ec: Expected Obj, but got I4
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected Obj, but got Unknown
		//IL_01ad: Expected Obj, but got I4
		//IL_01f8: Expected VT, but got Ref
		//IL_0210: Expected Obj, but got I4
		//IL_027a: Expected Obj, but got I4
		//IL_02a3: Expected VT, but got Ref
		//IL_02b0: Expected Obj, but got I4
		ref PileTicket reference = ref *(PileTicket*)null;
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			if ((object)cameraAgent != null)
			{
				Camera camera = cameraAgent.Camera;
				if ((object)camera != null)
				{
					Transform transform = camera.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						float x = default;
						CollectNearbyPiles((Vector3)(&x));
						List<TicketPile> list = nearbyPiles;
						if (nearbyPiles != null)
						{
							bool flag = list._size == 0;
							object obj = 0;
							object obj2 = 0;
							x = position.x;
							if (flag)
							{
								goto IL_02f6;
							}
							TicketPile ticketPile = default;
							float num2 = default;
							while (true)
							{
								List<TicketPile> list2 = nearbyPiles;
								if (nearbyPiles == null)
								{
									break;
								}
								int num = UnityEngine.Random.Range(0, list2._size);
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if ((object)ticketPile == null)
								{
									break;
								}
								int placedCardCount = ticketPile.PlacedCardCount;
								int cardIndex = UnityEngine.Random.Range(0, placedCardCount);
								PileTicket card2 = ticketPile.GetCard(cardIndex);
								if (obj2 == null)
								{
									obj2 = 1;
								}
								if (card2 != null)
								{
									if ((object)card2 == null)
									{
										break;
									}
									if (!card2.IsAwake)
									{
										bool flag2 = IsInRange(card2, (Vector3)(&x));
										bool flag3 = !flag2;
										object obj3 = 0;
										if (!flag3)
										{
											LuckyGlintConfig luckyGlintConfig = config;
											if ((object)config == null)
											{
												break;
											}
											bool flag4 = card2.IsUncovered(luckyGlintConfig.CoverCheckHeight__BackingField, luckyGlintConfig.CoverMask__BackingField);
											bool flag5 = !flag4;
											obj3 = 0;
											x = position.x;
											if (!flag5)
											{
												bool flag6 = IsInSight(card2, (Vector3)(&num2));
												obj3 = 0;
												x = position.x;
												if (flag6)
												{
													reference = ref *(PileTicket*)card2;
													return true;
												}
											}
										}
									}
								}
								obj++;
								if ((nint)obj < 400)
								{
									continue;
								}
								goto IL_02f6;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_02f6:
		return false;
	}

	private unsafe void CollectNearbyPiles(Vector3 eyes)
	{
		//IL_02a5: Expected I, but got Obj
		//IL_00bc: Expected Obj, but got I
		//IL_0273: Expected Obj, but got I4
		//IL_0220: Expected Obj, but got I4
		//IL_0236: Expected Obj, but got I
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_0148: Expected Obj, but got I4
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_0180: Expected VT, but got Obj
		//IL_018d: Expected Ref, but got VT
		List<TicketPile> list = nearbyPiles;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		int num = 0;
		int num2 = 0;
		object obj7 = default;
		Vector3 point = default;
		TicketPile item = default;
		while (true)
		{
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00fc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj = 0;
			int num4 = 0;
			while (true)
			{
				object obj2 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r8_v13+v274 @ rax_v21*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_00fc;
			}
			object obj3 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r8_v13+8+v332 @ rcx_v21*8]");
			object obj4 = (nint)0 + (nint)19;
			object obj5 = obj4 << 4;
			object obj6 = obj5 + num3;
			goto IL_010b;
			IL_010b:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v329 @ rax_v7] (should have been resolved before IL gen)");
			if (num < (nint)obj7)
			{
				object obj8 = num2 + 2;
				object obj9 = obj8 * 2;
				object obj10 = num2 + obj9;
				object obj11 = obj10 * 8;
				Bounds bounds = (Bounds)((object)pileBounds + obj11);
				float num6 = ((Bounds*)bounds)->Internal_SqrDistance(ref point);
				LuckyGlintConfig luckyGlintConfig = config;
				float num7 = luckyGlintConfig.MaxDistance__BackingField * luckyGlintConfig.MaxDistance__BackingField;
				if (!(num7 < num6))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					nearbyPiles.Add(item);
				}
				num2++;
				num = num2;
				continue;
			}
			break;
			IL_00fc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_010b;
		}
	}

	private bool IsInRange(PileTicket card, Vector3 eyes)
	{
		//IL_0139: Expected I4, but got Obj
		//IL_016d: Expected I, but got Obj
		//IL_00ea: Invalid comparison between I4 and F4
		//IL_0115: Invalid comparison between F4 and I4
		if ((object)card != null)
		{
			Transform transform = card.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				float num = eyes.x - position.x;
				object obj2 = default;
				object obj3 = default;
				object obj = obj2 - obj3;
				nint num2 = (nint)typeof(Math);
				float num3 = num * num;
				float num4 = eyes.z - position.z;
				object obj4 = obj * obj;
				float num5 = num4 * num4;
				float num6 = num3 + (float)obj4;
				float num7 = num6 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				}
				else
				{
					double num8 = Math.Sqrt(num7);
				}
				LuckyGlintConfig luckyGlintConfig = config;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
				if ((object)config != null)
				{
					if (0f < luckyGlintConfig.MinDistance__BackingField)
					{
						return false;
					}
					bool flag = luckyGlintConfig.MaxDistance__BackingField < 0f;
					return !flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsOpen(PileTicket card)
	{
		//IL_0078: Expected I4, but got Obj
		LuckyGlintConfig luckyGlintConfig = config;
		if ((object)config != null && (object)card != null)
		{
			return card.IsUncovered(luckyGlintConfig.CoverCheckHeight__BackingField, luckyGlintConfig.CoverMask__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool IsInSight(PileTicket card, Vector3 eyes)
	{
		//IL_029e: Expected I4, but got Obj
		//IL_02c9: Expected I, but got Obj
		//IL_023f: Expected VT, but got Ref
		//IL_023f: Expected VT, but got Ref
		if ((object)card != null)
		{
			BoxCollider collider = card.Collider;
			if ((object)collider != null)
			{
				Bounds bounds = collider.bounds;
				Transform transform = card.transform;
				if ((object)transform != null)
				{
					Vector3 up = transform.up;
					BoxCollider collider2 = card.Collider;
					if ((object)collider2 != null)
					{
						Vector3 size = collider2.size;
						object obj = default;
						float num = size.y * (float)obj;
						float num2 = size.y * up.x;
						object obj2 = default;
						float num3 = num + (float)obj2;
						float num4 = size.y * up.z;
						float num5 = num2 + (float)bounds.m_Center;
						float num6 = num3 - (float)obj2;
						float num7 = num4 + (float)obj2;
						float num8 = num5 - eyes.x;
						float num9 = num7 - eyes.z;
						nint num10 = (nint)typeof(Math);
						float num11 = num6 * num6;
						float num12 = num8 * num8;
						float num13 = num9 * num9;
						float num14 = num11 + num12;
						float num15 = num14 + num13;
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rcx_v10 (Il2CppClass<System.Math>)+DC]");
						if ((nint)0 <= (nint)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
						}
						else
						{
							double num16 = Math.Sqrt(num15);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm10,xmm0\"");
						BoxCollider collider3 = card.Collider;
						if ((object)collider3 != null)
						{
							Vector3 size2 = collider3.size;
							if ((object)config != null)
							{
								float num17 = default;
								object obj3 = default;
								int layerMask = default;
								QueryTriggerInteraction queryTriggerInteraction = default;
								bool flag = Physics.Raycast((Vector3)(&num17), (Vector3)(&obj3), out var hitInfo, size2.y, layerMask, queryTriggerInteraction);
								if (flag)
								{
									Collider collider4 = hitInfo.collider;
									BoxCollider collider5 = card.Collider;
									flag = collider4 == collider5;
								}
								return flag;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe static Bounds MeasurePile(TicketPile pile)
	{
		//IL_027a: Expected VT, but got I4
		//IL_0275: Expected native int or pointer, but got VT
		//IL_026c: Expected VT, but got Obj
		//IL_004a: Expected I, but got Obj
		//IL_005a: Expected Obj, but got I
		//IL_0062: Expected F4, but got Obj
		//IL_0074: Expected VT, but got F4
		//IL_006f: Expected native int or pointer, but got VT
		//IL_00b0: Expected VT, but got F4
		//IL_00ab: Expected native int or pointer, but got VT
		//IL_00db: Expected Obj, but got I4
		//IL_0128: Expected Obj, but got I4
		//IL_01b7: Expected Obj, but got I
		//IL_0329: Expected Obj, but got I
		//IL_044b: Expected VT, but got F4
		//IL_0446: Expected native int or pointer, but got VT
		//IL_04ae: Expected VT, but got F4
		//IL_04a9: Expected native int or pointer, but got VT
		Bounds bounds = default;
		((Bounds*)(nint)bounds)->m_Center = (Vector3)0;
		_ = 0;
		if ((object)pile != null)
		{
			Transform transform = pile.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				nint num = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rcx_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj = 0;
				float num2 = (float)obj;
				((Bounds*)(nint)bounds)->m_Center = (Vector3)position.x;
				object obj2 = default;
				float num3 = (float)obj2 * 0.5f;
				_ = position.z;
				float num4 = (float)obj * 0.5f;
				((Bounds*)(nint)bounds)->m_Extents = (Vector3)num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ rdx_v4+8]");
				float num5 = 0f * 0.5f;
				object obj3 = 0;
				int num6 = 0;
				object obj5 = default;
				while (true)
				{
					int placedCardCount = pile.PlacedCardCount;
					if (num6 < placedCardCount)
					{
						PileTicket card = pile.GetCard(num6);
						if (obj3 == null)
						{
							obj3 = 1;
						}
						if (card != null)
						{
							if ((object)card == null)
							{
								break;
							}
							Transform transform2 = card.transform;
							if ((object)transform2 == null)
							{
								break;
							}
							Vector3 position2 = transform2.position;
							float num7 = (float)bounds.m_Center - (float)bounds.m_Extents;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+4]");
							nint num8 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+10]");
							object obj4 = num8 - 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+8]");
							float num9 = 0f;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+14]");
							float num10 = num9 - 0f;
							if (!(position2.x > num7))
							{
								num7 = position2.x;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
							{
								obj4 = obj5;
							}
							if (!(position2.z > num10))
							{
								num10 = position2.z;
							}
							float num11 = (float)bounds.m_Extents + (float)bounds.m_Center;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+10]");
							nint num12 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+4]");
							object obj6 = num12 + 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+8]");
							float num13 = 0f;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+14]");
							float num14 = num13 + 0f;
							if (!(num11 > position2.x))
							{
								num11 = position2.x;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
							{
								obj6 = obj5;
							}
							if (!(num14 > position2.z))
							{
								num14 = position2.z;
							}
							float num15 = num11 - num7;
							object obj7 = obj6 - obj4;
							float num16 = num14 - num10;
							num2 = num15 * 0.5f;
							num4 = (float)obj7 * 0.5f;
							((Bounds*)(nint)bounds)->m_Extents = (Vector3)num2;
							num5 = num16 * 0.5f;
							float num17 = (float)obj4 + num4;
							float num18 = num10 + num5;
							float num19 = num7 + (float)bounds.m_Extents;
							((Bounds*)(nint)bounds)->m_Center = (Vector3)num19;
						}
						num6++;
						continue;
					}
					return bounds;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Bounds)ex;
	}

	public LuckyGlint()
	{
		List<TicketPile> list = new List<TicketPile>();
		nearbyPiles = list;
		base._002Ector();
	}
}
