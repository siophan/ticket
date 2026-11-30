using System.Collections.Generic;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Vaults;

public class CodeStand : MonoBehaviour, IInjectable
{
	private CodeStandSlot[] slots;

	private float placeDuration = 0.45f;

	private float liftDuration = 0.15f;

	private float moveDuration = 0.3f;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IPlayerProgressService playerProgressService;

	private CodeStandSlot LiftedSlot__BackingField;

	public Collider Body
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public IReadOnlyList<CodeStandSlot> Slots => slots;

	public CodeStandSlot LiftedSlot
	{
		get
		{
			return LiftedSlot__BackingField;
		}
		private set
		{
			LiftedSlot__BackingField = value;
		}
	}

	public bool IsTicketLifted => LiftedSlot__BackingField != null;

	private void Construct(IAudioService audioService, ICameraService cameraService, IPlayerProgressService playerProgressService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
		this.playerProgressService = playerProgressService;
	}

	private void Start()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected I4, but got Unknown
		//IL_0071: Expected Obj, but got I
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		CodeStandSlot[] array = slots;
		object obj = 32;
		CodeStandSlot[] array2 = slots;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rdi_v4+v36 @ rax_v6 (GameScripts.Vaults.CodeStandSlot[])]");
			object obj4 = 0;
			int number = obj3 + 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ rcx_v4+30]");
			((NumeralPlate)0).Engrave(number);
			array2 = slots;
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = slots;
		}
	}

	public unsafe void Place(Ticket ticket, CodeStandSlot slot)
	{
		//IL_0063: Expected VT, but got Ref
		//IL_008c: Expected I, but got Obj
		//IL_00c4: Expected Obj, but got I
		//IL_00cd: Expected Obj, but got I4
		//IL_014b: Expected I, but got Obj
		//IL_020f: Expected Obj, but got I
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_0183: Expected Obj, but got I
		//IL_018c: Expected Obj, but got I4
		//IL_0260: Expected Obj, but got I
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected Obj, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		slot.Ticket__BackingField = ticket;
		TicketFlight flight = ticket.Flight;
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		float duration = default;
		CancellationToken cancellationToken = default;
		UniTask uniTask = flight.FlyTo(slot.ticketPoint, slot.ticketPoint, duration, cancellationToken);
		IUniTaskSource uniTaskSource = default;
		UniTaskExtensions.Forget((UniTask)(&uniTaskSource));
		IAudioService audioService = this.audioService;
		Transform transform = ticket.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0104;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r8_v14+v272 @ rax_v32*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0104;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r8_v14+8+v330 @ rcx_v24*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0113;
		IL_0104:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0113;
		IL_0113:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v327 @ rax_v10] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Vector3 position = slot.ticketPoint.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v350 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01c3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v350 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ r8_v11+v369 @ rax_v21*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v350 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_01c3;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ r8_v11+8+v423 @ rcx_v19*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_01d2;
		IL_01d2:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v420 @ rax_v14] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_01c3:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01d2;
	}

	public void Lift(CodeStandSlot slot)
	{
		//IL_0051: Expected I, but got Obj
		//IL_0089: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I4
		//IL_0110: Expected I, but got Obj
		//IL_01c5: Expected Obj, but got I
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_0148: Expected Obj, but got I
		//IL_0151: Expected Obj, but got I4
		//IL_0216: Expected Obj, but got I
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		LiftedSlot__BackingField = slot;
		SlideTicket(slot.Ticket__BackingField, slot.liftPoint, liftDuration);
		IAudioService audioService = this.audioService;
		Transform transform = slot.Ticket__BackingField.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00c9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r8_v13+v225 @ rax_v28*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00c9;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r8_v13+8+v283 @ rcx_v20*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00d8;
		IL_00c9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00d8;
		IL_00d8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rax_v7] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Vector3 position = slot.ticketPoint.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0188;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r8_v10+v324 @ rax_v17*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0188;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ r8_v10+8+v379 @ rcx_v15*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_0197;
		IL_0197:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v376 @ rax_v11] (should have been resolved before IL gen)");
		return;
		IL_0188:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0197;
	}

	public void PutLiftedBack()
	{
		//IL_005b: Expected I, but got Obj
		//IL_0093: Expected Obj, but got I
		//IL_0120: Expected I, but got Obj
		//IL_01e0: Expected Obj, but got I
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_0160: Expected Obj, but got I
		//IL_0231: Expected Obj, but got I
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected Obj, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		CodeStandSlot codeStandSlot = LiftedSlot__BackingField;
		SlideTicket(codeStandSlot.Ticket__BackingField, codeStandSlot.ticketPoint, liftDuration);
		CodeStandSlot codeStandSlot2 = LiftedSlot__BackingField;
		IAudioService audioService = this.audioService;
		Transform transform = codeStandSlot2.Ticket__BackingField.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00cf;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		CodeStandSlot codeStandSlot3 = null;
		while (true)
		{
			object obj2 = (object)codeStandSlot3 + (object)codeStandSlot3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r8_v12+v239 @ rax_v28*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			codeStandSlot3 = (CodeStandSlot)(codeStandSlot3 + 1);
			CodeStandSlot codeStandSlot4 = codeStandSlot3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)codeStandSlot4 < 0)
			{
				continue;
			}
			goto IL_00cf;
		}
		object obj3 = (object)codeStandSlot3 + (object)codeStandSlot3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r8_v12+8+v297 @ rcx_v24*8]");
		object obj4 = (nint)0 + (nint)9;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num;
		goto IL_00de;
		IL_00cf:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00de;
		IL_00de:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v294 @ rax_v6] (should have been resolved before IL gen)");
		CodeStandSlot codeStandSlot5 = LiftedSlot__BackingField;
		ICameraService cameraService = this.cameraService;
		Vector3 position = codeStandSlot5.ticketPoint.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		bool flag = (nint)0 >= (nint)0;
		Transform transform2 = transform;
		if (flag)
		{
			goto IL_019c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		transform2 = (Transform)0;
		CodeStandSlot codeStandSlot6 = null;
		while (true)
		{
			object obj8 = (object)codeStandSlot6 + (object)codeStandSlot6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v335 @ r9_v6 (UnityEngine.Transform)+v337 @ rax_v17*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			codeStandSlot6 = (CodeStandSlot)(codeStandSlot6 + 1);
			CodeStandSlot codeStandSlot7 = codeStandSlot6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)codeStandSlot7 < 0)
			{
				continue;
			}
			goto IL_019c;
		}
		object obj9 = (object)codeStandSlot6 + (object)codeStandSlot6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v335 @ r9_v6 (UnityEngine.Transform)+8+v394 @ rcx_v18*8]");
		object obj10 = (nint)0 + (nint)10;
		object obj11 = obj10 + 19;
		object obj12 = obj11 << 4;
		object obj13 = obj12 + num2;
		goto IL_01ab;
		IL_01ab:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v391 @ rax_v10] (should have been resolved before IL gen)");
		LiftedSlot__BackingField = null;
		return;
		IL_019c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01ab;
	}

	public void MoveLiftedTo(CodeStandSlot slot)
	{
		//IL_00ff: Expected I, but got Obj
		//IL_0136: Expected Obj, but got I
		//IL_01bc: Expected I, but got Obj
		//IL_0276: Expected Obj, but got I
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected Obj, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_01f3: Expected Obj, but got I
		//IL_02c7: Expected Obj, but got I
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected Obj, but got Unknown
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		CodeStandSlot codeStandSlot = LiftedSlot__BackingField;
		slot.Ticket__BackingField = codeStandSlot.Ticket__BackingField;
		bool flag = slot.Ticket__BackingField != null;
		CodeStandSlot codeStandSlot2 = LiftedSlot__BackingField;
		CodeStandSlot codeStandSlot3;
		if (!flag)
		{
			codeStandSlot2.Ticket__BackingField = null;
			codeStandSlot3 = null;
		}
		else
		{
			codeStandSlot2.Ticket__BackingField = slot.Ticket__BackingField;
			CodeStandSlot codeStandSlot4 = LiftedSlot__BackingField;
			SlideTicket(slot.Ticket__BackingField, codeStandSlot4.ticketPoint, moveDuration);
			codeStandSlot3 = null;
		}
		SlideTicket(codeStandSlot.Ticket__BackingField, slot.ticketPoint, moveDuration);
		LiftedSlot__BackingField = codeStandSlot3;
		IAudioService audioService = this.audioService;
		Transform transform = codeStandSlot.Ticket__BackingField.transform;
		nint num = (nint)audioService;
		CodeStandSlot codeStandSlot5 = codeStandSlot3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)codeStandSlot5 >= 0)
		{
			goto IL_0175;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		CodeStandSlot codeStandSlot6 = codeStandSlot3;
		while (true)
		{
			object obj2 = (object)codeStandSlot6 + (object)codeStandSlot6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ r8_v16+v344 @ rax_v33*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			codeStandSlot6 = (CodeStandSlot)(codeStandSlot6 + 1);
			CodeStandSlot codeStandSlot7 = codeStandSlot6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)codeStandSlot7 < 0)
			{
				continue;
			}
			goto IL_0175;
		}
		object obj3 = (object)codeStandSlot6 + (object)codeStandSlot6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ r8_v16+8+v402 @ rcx_v26*8]");
		object obj4 = (nint)0 + (nint)9;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num;
		goto IL_0184;
		IL_022a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0239;
		IL_0239:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v493 @ rax_v15] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_0184:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v399 @ rax_v11] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Vector3 position = slot.ticketPoint.position;
		nint num2 = (nint)cameraService;
		CodeStandSlot codeStandSlot8 = codeStandSlot3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)codeStandSlot8 >= 0)
		{
			goto IL_022a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj8 = 0;
		while (true)
		{
			object obj9 = (object)codeStandSlot3 + (object)codeStandSlot3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v437 @ r8_v13+v442 @ rax_v22*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			codeStandSlot3 = (CodeStandSlot)(codeStandSlot3 + 1);
			CodeStandSlot codeStandSlot9 = codeStandSlot3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)codeStandSlot9 < 0)
			{
				continue;
			}
			goto IL_022a;
		}
		object obj10 = (object)codeStandSlot3 + (object)codeStandSlot3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v437 @ r8_v13+8+v496 @ rcx_v21*8]");
		object obj11 = (nint)0 + (nint)10;
		object obj12 = obj11 + 19;
		object obj13 = obj12 << 4;
		object obj14 = obj13 + num2;
		goto IL_0239;
		IL_0175:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0184;
	}

	public void RestorePlacedTicket(Ticket ticket, int slotIndex)
	{
		CodeStandSlot[] array = slots;
		CodeStandSlot codeStandSlot = array[slotIndex];
		codeStandSlot.Ticket__BackingField = ticket;
		CodeStandSlot[] array2 = slots;
		CodeStandSlot codeStandSlot2 = array2[slotIndex];
		ticket.RestIn(codeStandSlot2.ticketPoint);
	}

	private unsafe void SlideTicket(Ticket ticket, Transform point, float duration)
	{
		//IL_0067: Expected VT, but got Ref
		Transform transform = ticket.transform;
		transform.SetParent(point, worldPositionStays: true);
		TicketFlight flight = ticket.Flight;
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		CancellationToken cancellationToken = default;
		UniTask uniTask = flight.SlideTo(point, duration, cancellationToken);
		object obj = default;
		UniTaskExtensions.Forget((UniTask)(&obj));
	}
}
