using System;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerHandsOutline : MonoBehaviour, IInjectable
{
	private IInputService inputService;

	private CameraOutline outline;

	private PlayerHands hands;

	private GameObject outlinedTarget;

	private void Construct(IInputService inputService, ICameraService cameraService)
	{
		//IL_0026: Expected Obj, but got I
		this.inputService = inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v5+38]");
		outline = (CameraOutline)0;
	}

	private void Awake()
	{
		PlayerHands component = GetComponent<PlayerHands>();
		hands = component;
	}

	private void LateUpdate()
	{
		FollowNextClickTarget();
	}

	private void OnDisable()
	{
		if ((object)outlinedTarget != null)
		{
			outline.Hide(outlinedTarget, this);
			outlinedTarget = null;
		}
	}

	private void FollowNextClickTarget()
	{
		//IL_0066: Expected Obj, but got I4
		//IL_00cb: Expected Obj, but got I4
		//IL_0094: Expected Obj, but got I4
		//IL_00bd: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		object obj4;
		if (obj != null)
		{
			HandsClick nextClick = hands.NextClick;
			if (nextClick != HandsClick.None)
			{
				object obj2 = nextClick - 5;
				if ((nint)obj2 > 2)
				{
					object obj3 = nextClick + -14;
					if ((nint)obj3 > 1)
					{
						obj4 = 1;
						goto IL_01d0;
					}
				}
				obj4 = 0;
				goto IL_01d0;
			}
		}
		goto IL_0143;
		IL_01d0:
		UnityEngine.Object obj5;
		if (obj4 != null)
		{
			PlayerHands playerHands = hands;
			bool flag = playerHands.heldTicket != null;
			if (!flag && playerHands.IsHoldingNote__BackingField == flag)
			{
				GameObject gameObject = playerHands.FindAimedTargetObject();
				obj5 = gameObject;
				goto IL_01f2;
			}
		}
		goto IL_0143;
		IL_01f2:
		if ((object)obj5 != outlinedTarget)
		{
			if ((object)outlinedTarget != null)
			{
				outline.Hide(outlinedTarget, this);
				outlinedTarget = null;
			}
			if (obj5 != null)
			{
				outline.Show((GameObject)obj5, this);
				outlinedTarget = (GameObject)obj5;
			}
		}
		return;
		IL_0143:
		obj5 = null;
		goto IL_01f2;
	}

	private bool IsNextClickAction()
	{
		//IL_00ed: Expected I4, but got Obj
		//IL_0085: Expected Obj, but got I4
		//IL_00b3: Expected Obj, but got I4
		if (inputService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				if ((object)hands == null)
				{
					goto IL_00df;
				}
				HandsClick nextClick = hands.NextClick;
				if (nextClick != HandsClick.None)
				{
					object obj2 = nextClick + -5;
					if ((nint)obj2 > 2)
					{
						object obj3 = nextClick - 14;
						if ((nint)obj3 > 1)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		goto IL_00df;
		IL_00df:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void HideOutline()
	{
		if ((object)outlinedTarget != null)
		{
			outline.Hide(outlinedTarget, this);
			outlinedTarget = null;
		}
	}
}
