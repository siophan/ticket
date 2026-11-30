using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerMovementFeedback : MonoBehaviour, IInjectable
{
	private PlayerMovement movement;

	private PlayerFootsteps footsteps;

	private ICameraService cameraService;

	private IAudioService audioService;

	private void Construct(ICameraService cameraService, IAudioService audioService)
	{
		this.cameraService = cameraService;
		this.audioService = audioService;
	}

	private void Awake()
	{
		PlayerMovement component = GetComponent<PlayerMovement>();
		movement = component;
		PlayerFootsteps component2 = GetComponent<PlayerFootsteps>();
		footsteps = component2;
	}

	private void OnEnable()
	{
		//IL_0344: Expected Obj, but got I4
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected Obj, but got Unknown
		//IL_0390: Expected Obj, but got I4
		//IL_0395: Expected I, but got Obj
		//IL_0109: Expected Obj, but got I4
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected Obj, but got Unknown
		//IL_042c: Expected Obj, but got I4
		//IL_0431: Expected I, but got Obj
		//IL_0221: Expected Obj, but got I4
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Expected Obj, but got Unknown
		//IL_04c8: Expected Obj, but got I4
		//IL_04cd: Expected I, but got Obj
		PlayerFootsteps playerFootsteps = footsteps;
		Action b = PlayFootstep;
		bool flag = (object)footsteps == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_02fb;
		}
		Delegate obj3 = playerFootsteps.OnStepped;
		while (true)
		{
			Delegate obj4 = Delegate.Combine(obj3, b);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == playerFootsteps.OnStepped;
			Delegate obj6;
			if ((object)obj3 == playerFootsteps.OnStepped)
			{
				playerFootsteps.OnStepped = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = playerFootsteps.OnStepped;
			}
			object obj7 = footsteps + 72;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_0534;
		IL_0534:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_02fb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_054f;
		IL_01d8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		PlayerMovement playerMovement = movement;
		Action b2 = PlayLanding;
		bool flag6 = (object)movement == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_02fb;
		}
		Delegate obj8 = playerMovement.OnLanded;
		while (true)
		{
			Delegate obj9 = Delegate.Combine(obj8, b2);
			bool flag7 = (object)obj9 == null;
			Delegate obj10 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj9.GetType() != typeof(Action);
				obj10 = null;
				if (!flag8)
				{
					obj10 = obj9;
				}
				bool flag9 = (object)obj10 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj9;
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj8 == playerMovement.OnLanded;
			Delegate obj11;
			if ((object)obj8 == playerMovement.OnLanded)
			{
				playerMovement.OnLanded = (Action)obj10;
				obj11 = obj8;
			}
			else
			{
				obj11 = playerMovement.OnLanded;
			}
			object obj12 = movement + 152;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj11;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			return;
		}
		goto IL_054f;
		IL_054f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_053f;
		IL_053f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0534;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		PlayerMovement playerMovement2 = movement;
		Action b3 = PlayJump;
		bool flag11 = (object)movement == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag11)
		{
			goto IL_02fb;
		}
		Delegate obj13 = playerMovement2.OnJumped;
		while (true)
		{
			Delegate obj14 = Delegate.Combine(obj13, b3);
			bool flag12 = (object)obj14 == null;
			Delegate obj15 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj14.GetType() != typeof(Action);
				obj15 = null;
				if (!flag13)
				{
					obj15 = obj14;
				}
				bool flag14 = (object)obj15 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag14)
				{
					break;
				}
			}
			bool flag15 = (object)obj13 == playerMovement2.OnJumped;
			Delegate obj16;
			if ((object)obj13 == playerMovement2.OnJumped)
			{
				playerMovement2.OnJumped = (Action)obj15;
				obj16 = obj13;
			}
			else
			{
				obj16 = playerMovement2.OnJumped;
			}
			object obj17 = movement + 144;
			if (!flag15)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj13 = obj16;
				continue;
			}
			goto IL_01d8;
		}
		goto IL_053f;
	}

	private void OnDisable()
	{
		//IL_0344: Expected Obj, but got I4
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected Obj, but got Unknown
		//IL_0390: Expected Obj, but got I4
		//IL_0395: Expected I, but got Obj
		//IL_0109: Expected Obj, but got I4
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected Obj, but got Unknown
		//IL_042c: Expected Obj, but got I4
		//IL_0431: Expected I, but got Obj
		//IL_0221: Expected Obj, but got I4
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Expected Obj, but got Unknown
		//IL_04c8: Expected Obj, but got I4
		//IL_04cd: Expected I, but got Obj
		PlayerFootsteps playerFootsteps = footsteps;
		Action value = PlayFootstep;
		bool flag = (object)footsteps == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_02fb;
		}
		Delegate obj3 = playerFootsteps.OnStepped;
		while (true)
		{
			Delegate obj4 = Delegate.Remove(obj3, value);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == playerFootsteps.OnStepped;
			Delegate obj6;
			if ((object)obj3 == playerFootsteps.OnStepped)
			{
				playerFootsteps.OnStepped = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = playerFootsteps.OnStepped;
			}
			object obj7 = footsteps + 72;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_0534;
		IL_0534:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_02fb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_054f;
		IL_01d8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		PlayerMovement playerMovement = movement;
		Action value2 = PlayLanding;
		bool flag6 = (object)movement == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_02fb;
		}
		Delegate obj8 = playerMovement.OnLanded;
		while (true)
		{
			Delegate obj9 = Delegate.Remove(obj8, value2);
			bool flag7 = (object)obj9 == null;
			Delegate obj10 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj9.GetType() != typeof(Action);
				obj10 = null;
				if (!flag8)
				{
					obj10 = obj9;
				}
				bool flag9 = (object)obj10 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj9;
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj8 == playerMovement.OnLanded;
			Delegate obj11;
			if ((object)obj8 == playerMovement.OnLanded)
			{
				playerMovement.OnLanded = (Action)obj10;
				obj11 = obj8;
			}
			else
			{
				obj11 = playerMovement.OnLanded;
			}
			object obj12 = movement + 152;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj11;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			return;
		}
		goto IL_054f;
		IL_054f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_053f;
		IL_053f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0534;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		PlayerMovement playerMovement2 = movement;
		Action value3 = PlayJump;
		bool flag11 = (object)movement == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag11)
		{
			goto IL_02fb;
		}
		Delegate obj13 = playerMovement2.OnJumped;
		while (true)
		{
			Delegate obj14 = Delegate.Remove(obj13, value3);
			bool flag12 = (object)obj14 == null;
			Delegate obj15 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj14.GetType() != typeof(Action);
				obj15 = null;
				if (!flag13)
				{
					obj15 = obj14;
				}
				bool flag14 = (object)obj15 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag14)
				{
					break;
				}
			}
			bool flag15 = (object)obj13 == playerMovement2.OnJumped;
			Delegate obj16;
			if ((object)obj13 == playerMovement2.OnJumped)
			{
				playerMovement2.OnJumped = (Action)obj15;
				obj16 = obj13;
			}
			else
			{
				obj16 = playerMovement2.OnJumped;
			}
			object obj17 = movement + 144;
			if (!flag15)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj13 = obj16;
				continue;
			}
			goto IL_01d8;
		}
		goto IL_053f;
	}

	private void PlayFootstep()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void PlayJump()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00e3: Expected Obj, but got I
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0097;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r8_v8+v175 @ rax_v14*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0097;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r8_v8+8+v231 @ rcx_v13*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a6;
		IL_0097:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a6;
		IL_00a6:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v228 @ rax_v6] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void PlayLanding()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00e3: Expected Obj, but got I
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0097;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r8_v8+v175 @ rax_v14*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0097;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ r8_v8+8+v231 @ rcx_v13*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a6;
		IL_0097:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a6;
		IL_00a6:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v228 @ rax_v6] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}
}
