using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.TicketPiles;
using UnityEngine;

namespace GameScripts.TicketRooms;

public class TicketRoomPileFeedback : MonoBehaviour, IInjectable
{
	private float slideInterval = 0.15f;

	private float hiddenSlideInterval = 0.2f;

	private IAudioService audioService;

	private ICameraService cameraService;

	private TicketRoom room;

	private TicketPileCoreRefill[] refills;

	private bool isStarted;

	private float nextSlideTime;

	private float nextHiddenSlideTime;

	private int totalTicketCount;

	private void Construct(IAudioService audioService, ICameraService cameraService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
		TicketPileCoreRefill[] componentsInChildren = GetComponentsInChildren<TicketPileCoreRefill>();
		refills = componentsInChildren;
	}

	private void Start()
	{
		isStarted = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 2 Invalid \"Jump target not found in method: 0x18066ACE0\"");
	}

	private void OnEnable()
	{
		if (isStarted)
		{
			Subscribe();
		}
	}

	private void OnDisable()
	{
		//IL_004f: Expected Obj, but got I4
		//IL_0058: Expected Obj, but got I4
		//IL_04c7: Expected I, but got Obj
		//IL_006d: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I4
		//IL_032b: Expected Obj, but got I4
		//IL_0334: Expected Obj, but got I4
		//IL_033d: Expected Obj, but got I4
		//IL_00ed: Expected I, but got Obj
		//IL_01d2: Expected Obj, but got I
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got I
		//IL_012e: Expected Obj, but got I4
		//IL_046d: Expected Obj, but got I
		//IL_0215: Expected Obj, but got I
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected Obj, but got Unknown
		//IL_037c: Expected Obj, but got I
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected Obj, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_025c: Expected I, but got Obj
		//IL_01a1: Expected I, but got Obj
		//IL_01aa: Expected Obj, but got I4
		//IL_02d1: Expected Obj, but got I
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected Obj, but got Unknown
		//IL_0306: Expected Obj, but got I4
		if (!isStarted)
		{
			return;
		}
		Action value = PlayRoomCleared;
		room.OnPaidTicketCountChanged -= value;
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		object obj23 = default;
		object obj28 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00ad;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v430 @ r8_v22+v433 @ rax_v50*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00ad;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v430 @ r8_v22+8+v491 @ rcx_v43*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00bc;
			IL_00bc:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v488 @ rax_v12] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0165;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj12 = 0;
			object obj13 = 0;
			while (true)
			{
				object obj14 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v534 @ r8_v19+v539 @ rcx_v36*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj13++;
				object obj15 = obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj15 < 0)
				{
					continue;
				}
				goto IL_0165;
			}
			object obj16 = obj13 + obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v534 @ r8_v19+8+v596 @ rcx_v38*8]");
			object obj17 = (nint)0 + (nint)19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num2;
			goto IL_0174;
			IL_0165:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0174;
			IL_0174:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v593 @ rax_v22] (should have been resolved before IL gen)");
			Action<PileTicket> action = PlaySlide;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ rax_v23+D0]");
			Delegate obj20 = (Delegate)0;
			while (true)
			{
				Delegate obj21 = Delegate.Remove(obj20, action);
				if ((object)obj21 == null)
				{
					nint num3 = (nint)action;
					object obj22 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj23 == null;
					nint num3 = (nint)typeof(Action<PileTicket>);
					object obj22 = obj23;
					if (flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
						throw new NullReferenceException();
					}
				}
				Delegate obj24 = obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ rax_v23+D0]");
				bool flag2 = (object)obj24 == null;
				Delegate obj25 = obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ rax_v23+D0]");
				Delegate obj26;
				if ((object)obj25 == null)
				{
					obj26 = obj20;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ rax_v23+D0]");
					obj26 = (Delegate)0;
				}
				object obj27 = obj28 + 208;
				if (flag2)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj20 = obj26;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			obj = 0 + 1;
			obj2 = obj;
			continue;
			IL_00ad:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00bc;
		}
		TicketPileCoreRefill[] array = refills;
		object obj29 = 0;
		object obj30 = 32;
		object obj31 = 0;
		while ((nint)obj31 < array.Length)
		{
			TicketPileCoreRefill[] array2 = refills;
			Action<Vector3> value2 = PlayHiddenSlide;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ rbx_v8+v262 @ rax_v16 (GameScripts.TicketPiles.TicketPileCoreRefill[])]");
			((TicketPileCoreRefill)0).OnPushedOut -= value2;
			array = refills;
			obj29++;
			obj30 += 8;
			obj31 = obj29;
		}
	}

	private void Subscribe()
	{
		//IL_0039: Expected Obj, but got I4
		//IL_0042: Expected Obj, but got I4
		//IL_04a9: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_0315: Expected Obj, but got I4
		//IL_031e: Expected Obj, but got I4
		//IL_0327: Expected Obj, but got I4
		//IL_00d7: Expected I, but got Obj
		//IL_01bc: Expected Obj, but got I
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_010f: Expected Obj, but got I
		//IL_0118: Expected Obj, but got I4
		//IL_044f: Expected Obj, but got I
		//IL_01ff: Expected Obj, but got I
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		//IL_0366: Expected Obj, but got I
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected Obj, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0246: Expected I, but got Obj
		//IL_018b: Expected I, but got Obj
		//IL_0194: Expected Obj, but got I4
		//IL_02bb: Expected Obj, but got I
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected Obj, but got Unknown
		//IL_02f0: Expected Obj, but got I4
		Action value = PlayRoomCleared;
		room.OnPaidTicketCountChanged += value;
		TicketRoom ticketRoom = room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		object obj23 = default;
		object obj28 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0097;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ r8_v21+v332 @ rax_v49*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0097;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ r8_v21+8+v435 @ rcx_v42*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00a6;
			IL_00a6:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v432 @ rax_v11] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_014f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj12 = 0;
			object obj13 = 0;
			while (true)
			{
				object obj14 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ r8_v18+v483 @ rcx_v35*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj13++;
				object obj15 = obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj15 < 0)
				{
					continue;
				}
				goto IL_014f;
			}
			object obj16 = obj13 + obj13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ r8_v18+8+v540 @ rcx_v37*8]");
			object obj17 = (nint)0 + (nint)19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num2;
			goto IL_015e;
			IL_014f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_015e;
			IL_015e:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v537 @ rax_v21] (should have been resolved before IL gen)");
			Action<PileTicket> action = PlaySlide;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v555 @ rax_v22+D0]");
			Delegate obj20 = (Delegate)0;
			while (true)
			{
				Delegate obj21 = Delegate.Combine(obj20, action);
				if ((object)obj21 == null)
				{
					nint num3 = (nint)action;
					object obj22 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj23 == null;
					nint num3 = (nint)typeof(Action<PileTicket>);
					object obj22 = obj23;
					if (flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
						throw new NullReferenceException();
					}
				}
				Delegate obj24 = obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v555 @ rax_v22+D0]");
				bool flag2 = (object)obj24 == null;
				Delegate obj25 = obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v555 @ rax_v22+D0]");
				Delegate obj26;
				if ((object)obj25 == null)
				{
					obj26 = obj20;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v555 @ rax_v22+D0]");
					obj26 = (Delegate)0;
				}
				object obj27 = obj28 + 208;
				if (flag2)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj20 = obj26;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			obj2 = 0 + 1;
			obj = obj2;
			continue;
			IL_0097:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00a6;
		}
		TicketPileCoreRefill[] array = refills;
		object obj29 = 32;
		object obj30 = 0;
		object obj31 = 0;
		while ((nint)obj31 < array.Length)
		{
			TicketPileCoreRefill[] array2 = refills;
			Action<Vector3> value2 = PlayHiddenSlide;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rbx_v7+v132 @ rax_v15 (GameScripts.TicketPiles.TicketPileCoreRefill[])]");
			((TicketPileCoreRefill)0).OnPushedOut += value2;
			array = refills;
			obj30++;
			obj29 += 8;
			obj31 = obj30;
		}
	}

	private void PlayRoomCleared()
	{
		TicketRoom ticketRoom = room;
		if (ticketRoom.IsRestored__BackingField)
		{
			if (totalTicketCount == 0)
			{
				int num = ticketRoom.TotalTicketCount;
				totalTicketCount = num;
			}
			TicketRoom ticketRoom2 = room;
			if (ticketRoom2.PaidTicketCount__BackingField >= totalTicketCount)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			}
		}
	}

	private unsafe void PlaySlide(PileTicket card)
	{
		//IL_0029: Expected VT, but got Ref
		Transform transform = card.transform;
		Vector3 position = transform.position;
		object obj = default;
		PlaySlideAt((Vector3)(&obj));
	}

	private void PlaySlideAt(Vector3 position)
	{
		//IL_0089: Expected I, but got Obj
		//IL_00c1: Expected Obj, but got I
		//IL_00ca: Expected Obj, but got I4
		//IL_0132: Expected I, but got Obj
		//IL_01eb: Expected Obj, but got I
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected Obj, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_016a: Expected Obj, but got I
		//IL_0173: Expected Obj, but got I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_023c: Expected Obj, but got I
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			return;
		}
		float time = Time.time;
		if (nextSlideTime > time)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + slideInterval;
		IAudioService audioService = this.audioService;
		nextSlideTime = num;
		nint num2 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0101;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r8_v12+v239 @ rax_v26*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0101;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r8_v12+8+v297 @ rcx_v20*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_0110;
		IL_01b9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v389 @ rax_v9] (should have been resolved before IL gen)");
		return;
		IL_01aa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01b9;
		IL_0101:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0110;
		IL_0110:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v294 @ rax_v6] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		nint num3 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01aa;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ r8_v9+v338 @ rax_v15*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_01aa;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ r8_v9+8+v392 @ rcx_v15*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num3;
		goto IL_01b9;
	}

	private void PlayHiddenSlide(Vector3 position)
	{
		//IL_0089: Expected I, but got Obj
		//IL_00c1: Expected Obj, but got I
		//IL_00ca: Expected Obj, but got I4
		//IL_0132: Expected I, but got Obj
		//IL_01eb: Expected Obj, but got I
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected Obj, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_016a: Expected Obj, but got I
		//IL_0173: Expected Obj, but got I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_023c: Expected Obj, but got I
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			return;
		}
		float time = Time.time;
		if (nextHiddenSlideTime > time)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + hiddenSlideInterval;
		IAudioService audioService = this.audioService;
		nextHiddenSlideTime = num;
		nint num2 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0101;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r8_v12+v239 @ rax_v26*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0101;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r8_v12+8+v297 @ rcx_v20*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_0110;
		IL_01b9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v389 @ rax_v9] (should have been resolved before IL gen)");
		return;
		IL_01aa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01b9;
		IL_0101:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0110;
		IL_0110:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v294 @ rax_v6] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		nint num3 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01aa;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ r8_v9+v338 @ rax_v15*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_01aa;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ r8_v9+8+v392 @ rcx_v15*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num3;
		goto IL_01b9;
	}
}
