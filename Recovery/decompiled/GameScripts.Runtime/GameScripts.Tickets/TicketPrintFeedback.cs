using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketPrintFeedback : MonoBehaviour, IInjectable
{
	private IAudioService audioService;

	private ICameraService cameraService;

	private new TicketPrint print;

	private void Construct(IAudioService audioService, ICameraService cameraService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private void Awake()
	{
		TicketPrint component = GetComponent<TicketPrint>();
		print = component;
	}

	private void OnEnable()
	{
		Action<TicketPrintSpot, int> value = PlaySymbolFoundFeedback;
		print.OnSymbolFound += value;
	}

	private void OnDisable()
	{
		Action<TicketPrintSpot, int> value = PlaySymbolFoundFeedback;
		print.OnSymbolFound -= value;
	}

	private void PlaySymbolFoundFeedback(TicketPrintSpot spot, int foundOfKind)
	{
		//IL_003d: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I4
		//IL_00d2: Expected Obj, but got I4
		//IL_036f: Expected I, but got Obj
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected Obj, but got Unknown
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Expected Obj, but got Unknown
		//IL_03a7: Expected Obj, but got I
		//IL_03b0: Expected Obj, but got I4
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0463: Expected I, but got Obj
		//IL_053e: Expected Obj, but got I
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Expected Obj, but got Unknown
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected Obj, but got Unknown
		//IL_032e: Expected Obj, but got I4
		//IL_0337: Expected Obj, but got I4
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Expected Obj, but got Unknown
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected Obj, but got Unknown
		//IL_049b: Expected Obj, but got I
		//IL_04a4: Expected Obj, but got I4
		//IL_027e: Expected Obj, but got I4
		//IL_0287: Expected Obj, but got I4
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_058f: Expected Obj, but got I
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Expected Obj, but got Unknown
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Expected Obj, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected Obj, but got Unknown
		//IL_01cd: Expected Obj, but got I4
		//IL_01d6: Expected Obj, but got I4
		TicketPrint ticketPrint = print;
		if (ticketPrint.foundSpots != null)
		{
			bool[] foundSpots = ticketPrint.foundSpots;
			object obj = 0;
			object obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				if ((nint)obj2 < foundSpots.Length)
				{
					if (!foundSpots[obj])
					{
						break;
					}
					obj3++;
					obj++;
					obj2 = obj3;
					continue;
				}
				return;
			}
		}
		object obj7 = default;
		if (foundOfKind != ticketPrint.matchCount)
		{
			object obj4 = foundOfKind - 1;
			bool flag = foundOfKind == 1;
			if (!flag)
			{
				object obj5 = obj4 - 1;
				if (!flag)
				{
					if ((nint)obj5 != 1)
					{
						return;
					}
					Transform transform = base.transform;
					Vector3 position = transform.position;
					object obj6 = obj7 - 32;
					_ = position.x;
					_ = position.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015080");
					ICameraService cameraService = this.cameraService;
					Transform transform2 = base.transform;
					Vector3 position2 = transform2.position;
					float x = position2.x;
					_ = position2.z;
					_ = position2.x;
					object obj8 = 61;
					object obj9 = 10;
				}
				else
				{
					Transform transform3 = base.transform;
					Vector3 position3 = transform3.position;
					object obj10 = obj7 - 32;
					_ = position3.x;
					_ = position3.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015080");
					ICameraService cameraService = this.cameraService;
					Transform transform4 = base.transform;
					Vector3 position4 = transform4.position;
					float x = position4.x;
					_ = position4.z;
					_ = position4.x;
					object obj8 = 14;
					object obj9 = 10;
				}
			}
			else
			{
				Transform transform5 = base.transform;
				Vector3 position5 = transform5.position;
				object obj11 = obj7 - 32;
				_ = position5.x;
				_ = position5.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015080");
				ICameraService cameraService = this.cameraService;
				Transform transform6 = base.transform;
				Vector3 position6 = transform6.position;
				float x = position6.x;
				_ = position6.z;
				_ = position6.x;
				object obj8 = 13;
				object obj9 = 10;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014CF0");
			return;
		}
		IAudioService audioService = this.audioService;
		Transform transform7 = base.transform;
		Vector3 position7 = transform7.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v594 @ r10_v5 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_03e7;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v594 @ r10_v5 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		ticketPrint = (TicketPrint)0;
		object obj12 = 0;
		while (true)
		{
			object obj13 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v617 @ r9_v9 (GameScripts.Tickets.TicketPrint)+v619 @ rax_v32*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj12++;
			object obj14 = obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v594 @ r10_v5 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj14 < 0)
			{
				continue;
			}
			goto IL_03e7;
		}
		object obj15 = obj12 + obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v617 @ r9_v9 (GameScripts.Tickets.TicketPrint)+8+v682 @ rcx_v23*8]");
		object obj16 = (nint)0 + (nint)7;
		object obj17 = obj16 + 19;
		object obj18 = obj17 << 4;
		object obj19 = obj18 + num;
		goto IL_03f6;
		IL_04db:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_04ea;
		IL_04ea:
		object obj20 = obj7 - 48;
		Vector3 position8;
		_ = position8.x;
		_ = position8.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v801 @ rax_v15] (should have been resolved before IL gen)");
		return;
		IL_03f6:
		object obj21 = obj7 - 48;
		object obj22 = obj7 - 32;
		_ = position7.x;
		_ = position7.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v679 @ rax_v10] (should have been resolved before IL gen)");
		ICameraService cameraService2 = this.cameraService;
		Transform transform8 = base.transform;
		position8 = transform8.position;
		nint num2 = (nint)cameraService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v716 @ r9_v7 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_04db;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v716 @ r9_v7 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj23 = 0;
		object obj24 = 0;
		while (true)
		{
			object obj25 = obj24 + obj24;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v744 @ r8_v14+v749 @ rax_v21*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj24++;
			object obj26 = obj24;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v716 @ r9_v7 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj26 < 0)
			{
				continue;
			}
			goto IL_04db;
		}
		object obj27 = obj24 + obj24;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v744 @ r8_v14+8+v804 @ rcx_v18*8]");
		object obj28 = (nint)0 + (nint)10;
		object obj29 = obj28 + 19;
		object obj30 = obj29 << 4;
		object obj31 = obj30 + num2;
		goto IL_04ea;
		IL_03e7:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_03f6;
	}
}
