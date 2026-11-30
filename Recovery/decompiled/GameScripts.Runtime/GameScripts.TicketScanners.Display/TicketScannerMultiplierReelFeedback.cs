using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.TicketScanners.Common;
using UnityEngine;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerMultiplierReelFeedback : MonoBehaviour, IInjectable
{
	private IAudioService audioService;

	private ICameraService cameraService;

	private TicketScannerMultiplierReel reel;

	private TicketScanner ticketScanner;

	private void Construct(IAudioService audioService, ICameraService cameraService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private void Awake()
	{
		TicketScannerMultiplierReel component = GetComponent<TicketScannerMultiplierReel>();
		reel = component;
		TicketScanner componentInParent = GetComponentInParent<TicketScanner>();
		ticketScanner = componentInParent;
	}

	private void OnEnable()
	{
		//IL_025e: Expected Obj, but got I4
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02aa: Expected Obj, but got I4
		//IL_02af: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I4
		//IL_0156: Expected I, but got Obj
		//IL_017d: Expected Obj, but got I4
		//IL_0182: Expected I, but got Obj
		//IL_0125: Expected I, but got Obj
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		TicketScannerMultiplierReel ticketScannerMultiplierReel = reel;
		Action b = PlayStepFeedback;
		bool flag = (object)reel == null;
		object obj = 0;
		nint num = 0;
		if (!flag)
		{
			Delegate obj2 = ticketScannerMultiplierReel.OnStepped;
			Action<int> action2 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Combine(obj2, b);
				bool flag2 = (object)obj3 == null;
				Delegate obj4 = null;
				Action typeFromHandle;
				if (!flag2)
				{
					bool flag3 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag3)
					{
						obj4 = obj3;
					}
					bool flag4 = (object)obj4 == null;
					typeFromHandle = (Action)(object)typeof(Action);
					obj = 0;
					num = unchecked((nint)null);
					if (flag4)
					{
						goto IL_0385;
					}
				}
				bool flag5 = (object)obj2 == ticketScannerMultiplierReel.OnStepped;
				Delegate obj5;
				if ((object)obj2 == ticketScannerMultiplierReel.OnStepped)
				{
					ticketScannerMultiplierReel.OnStepped = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = ticketScannerMultiplierReel.OnStepped;
				}
				object obj6 = ticketScannerMultiplierReel + 184;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				TicketScannerMultiplierReel ticketScannerMultiplierReel2 = reel;
				Action<int> action = PlayLandedFeedback;
				bool flag6 = (object)reel == null;
				obj = 0;
				num = 0;
				if (flag6)
				{
					break;
				}
				Delegate obj7 = ticketScannerMultiplierReel2.OnLanded;
				Action typeFromHandle2;
				while (true)
				{
					Delegate obj8 = Delegate.Combine(obj7, action);
					Action<int> onLanded;
					if ((object)obj8 == null)
					{
						nint num2 = (nint)action;
						onLanded = null;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag7 = action2 == null;
						nint num2 = (nint)typeof(Action<int>);
						onLanded = action2;
						ticketScannerMultiplierReel = (TicketScannerMultiplierReel)(object)obj8;
						typeFromHandle2 = (Action)(object)typeof(Action<int>);
						obj = 0;
						num = unchecked((nint)null);
						if (flag7)
						{
							break;
						}
					}
					bool flag8 = (object)obj7 == ticketScannerMultiplierReel2.OnLanded;
					Delegate obj9;
					if ((object)obj7 == ticketScannerMultiplierReel2.OnLanded)
					{
						ticketScannerMultiplierReel2.OnLanded = onLanded;
						obj9 = obj7;
					}
					else
					{
						obj9 = ticketScannerMultiplierReel2.OnLanded;
					}
					object obj10 = reel + 192;
					if (!flag8)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
						obj7 = obj9;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					return;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				typeFromHandle = typeFromHandle2;
				goto IL_0385;
				IL_0385:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				return;
			}
		}
		throw new NullReferenceException();
	}

	private void OnDisable()
	{
		//IL_025e: Expected Obj, but got I4
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02aa: Expected Obj, but got I4
		//IL_02af: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I4
		//IL_0156: Expected I, but got Obj
		//IL_017d: Expected Obj, but got I4
		//IL_0182: Expected I, but got Obj
		//IL_0125: Expected I, but got Obj
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		TicketScannerMultiplierReel ticketScannerMultiplierReel = reel;
		Action value = PlayStepFeedback;
		bool flag = (object)reel == null;
		object obj = 0;
		nint num = 0;
		if (!flag)
		{
			Delegate obj2 = ticketScannerMultiplierReel.OnStepped;
			Action<int> action2 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				bool flag2 = (object)obj3 == null;
				Delegate obj4 = null;
				Action typeFromHandle;
				if (!flag2)
				{
					bool flag3 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag3)
					{
						obj4 = obj3;
					}
					bool flag4 = (object)obj4 == null;
					typeFromHandle = (Action)(object)typeof(Action);
					obj = 0;
					num = unchecked((nint)null);
					if (flag4)
					{
						goto IL_0385;
					}
				}
				bool flag5 = (object)obj2 == ticketScannerMultiplierReel.OnStepped;
				Delegate obj5;
				if ((object)obj2 == ticketScannerMultiplierReel.OnStepped)
				{
					ticketScannerMultiplierReel.OnStepped = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = ticketScannerMultiplierReel.OnStepped;
				}
				object obj6 = ticketScannerMultiplierReel + 184;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				TicketScannerMultiplierReel ticketScannerMultiplierReel2 = reel;
				Action<int> action = PlayLandedFeedback;
				bool flag6 = (object)reel == null;
				obj = 0;
				num = 0;
				if (flag6)
				{
					break;
				}
				Delegate obj7 = ticketScannerMultiplierReel2.OnLanded;
				Action typeFromHandle2;
				while (true)
				{
					Delegate obj8 = Delegate.Remove(obj7, action);
					Action<int> onLanded;
					if ((object)obj8 == null)
					{
						nint num2 = (nint)action;
						onLanded = null;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag7 = action2 == null;
						nint num2 = (nint)typeof(Action<int>);
						onLanded = action2;
						ticketScannerMultiplierReel = (TicketScannerMultiplierReel)(object)obj8;
						typeFromHandle2 = (Action)(object)typeof(Action<int>);
						obj = 0;
						num = unchecked((nint)null);
						if (flag7)
						{
							break;
						}
					}
					bool flag8 = (object)obj7 == ticketScannerMultiplierReel2.OnLanded;
					Delegate obj9;
					if ((object)obj7 == ticketScannerMultiplierReel2.OnLanded)
					{
						ticketScannerMultiplierReel2.OnLanded = onLanded;
						obj9 = obj7;
					}
					else
					{
						obj9 = ticketScannerMultiplierReel2.OnLanded;
					}
					object obj10 = reel + 192;
					if (!flag8)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
						obj7 = obj9;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					return;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				typeFromHandle = typeFromHandle2;
				goto IL_0385;
				IL_0385:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				return;
			}
		}
		throw new NullReferenceException();
	}

	private void PlayStepFeedback()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0059: Expected Obj, but got I
		//IL_0062: Expected Obj, but got I4
		//IL_01a4: Expected Obj, but got I
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		//IL_00ef: Expected I, but got Obj
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0127: Expected Obj, but got I
		//IL_0130: Expected Obj, but got I4
		//IL_01f5: Expected Obj, but got I
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = ticketScanner.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r8_v12+v210 @ rax_v27*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0099;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r8_v12+8+v268 @ rcx_v19*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a8;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a8;
		IL_00a8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v265 @ rax_v5] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform2 = ticketScanner.transform;
		Vector3 position = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v288 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0167;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v288 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r8_v9+v309 @ rax_v16*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v288 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0167;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r8_v9+8+v364 @ rcx_v14*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_0176;
		IL_0176:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v361 @ rax_v10] (should have been resolved before IL gen)");
		return;
		IL_0167:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0176;
	}

	private void PlayLandedFeedback(int multiplier)
	{
		//IL_0033: Expected I, but got Obj
		//IL_006c: Expected Obj, but got I
		//IL_0075: Expected Obj, but got I4
		//IL_013f: Expected Obj, but got I
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		Transform transform = ticketScanner.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ac;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r8_v9+v227 @ rax_v16*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00ac;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r8_v9+8+v283 @ rcx_v15*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00bb;
		IL_00ac:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00bb;
		IL_00bb:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rax_v6] (should have been resolved before IL gen)");
		TicketScannerMultiplierReel ticketScannerMultiplierReel = reel;
		if (multiplier > ticketScannerMultiplierReel.SmallestMultiplier__BackingField)
		{
			Transform transform2 = ticketScanner.transform;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014FA0");
		}
	}
}
