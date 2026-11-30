using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Achievements;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPileCoreAchievements : MonoBehaviour, IInjectable
{
	private float eyesAboveTip = 1f;

	private float topRadius = 1.5f;

	private ICameraService cameraService;

	private IAchievementsService achievementsService;

	private TicketPileCore core;

	private TicketPileCore Core
	{
		get
		{
			if ((bool)core)
			{
				return core;
			}
			return core = GetComponent<TicketPileCore>();
		}
	}

	private unsafe Vector3 EyesPosition
	{
		get
		{
			//IL_0196: Expected VT, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_0168: Expected Obj, but got I
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_0129: Expected native int or pointer, but got VT
			//IL_013b: Expected native int or pointer, but got VT
			ICameraService cameraService = this.cameraService;
			if (this.cameraService != null)
			{
				nint num = (nint)cameraService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0085;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r8_v7+v119 @ rax_v15*8]");
					if (0 == (nint)typeof(ICameraService))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_0085;
				}
				object obj5 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r8_v7+8+v177 @ rcx_v13*8]");
				object obj6 = (nint)0 + (nint)19;
				object obj7 = obj6 << 4;
				object obj8 = obj7 + num;
				goto IL_0094;
			}
			goto IL_0188;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v174 @ rax_v4] (should have been resolved before IL gen)");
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
			goto IL_0188;
			IL_0188:
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
		}
	}

	private void Construct(ICameraService cameraService, IAchievementsService achievementsService)
	{
		this.cameraService = cameraService;
		this.achievementsService = achievementsService;
	}

	private void Update()
	{
		if (IsPlayerOnTop())
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		}
	}

	private bool IsPlayerOnTop()
	{
		//IL_02b8: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_017b: Expected Obj, but got I
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		if (this.cameraService != null)
		{
			nint num = (nint)cameraService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ r8_v8+v144 @ rax_v25*8]");
				if (0 == (nint)typeof(ICameraService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ r8_v8+8+v202 @ rcx_v22*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num;
			goto IL_0094;
		}
		goto IL_02aa;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v199 @ rax_v4] (should have been resolved before IL gen)");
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
					TicketPileCore ticketPileCore = ((!core) ? (core = GetComponent<TicketPileCore>()) : core);
					if ((object)ticketPileCore != null)
					{
						Vector3 tip = ticketPileCore.Tip;
						float num2 = position.z - tip.z;
						float num3 = position.x - tip.x;
						object obj10 = default;
						object obj9 = obj10 + eyesAboveTip;
						object obj11 = default;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
						{
							return false;
						}
						float num4 = num2 * num2;
						float num5 = num3 * num3;
						float num6 = topRadius * topRadius;
						float num7 = num4 + num5;
						bool flag = num6 < num7;
						return !flag;
					}
				}
			}
		}
		goto IL_02aa;
		IL_02aa:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}
}
