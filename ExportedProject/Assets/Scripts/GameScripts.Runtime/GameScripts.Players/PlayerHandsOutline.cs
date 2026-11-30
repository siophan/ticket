using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	public class PlayerHandsOutline : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private CameraOutline outline;

		private PlayerHands hands;

		private GameObject outlinedTarget;

		// [recovered:inferred] the outline is read from the main camera agent (field load at +0x38 resolved to CameraAgent.Outline)
		[Inject]
		private void Construct(IInputService inputService, ICameraService cameraService)
		{
			this.inputService = inputService;
			outline = cameraService.MainCamera.Outline;
		}

		// [recovered]
		private void Awake()
		{
			hands = GetComponent<PlayerHands>();
		}

		// [recovered]
		private void LateUpdate()
		{
			FollowNextClickTarget();
		}

		// [recovered]
		private void OnDisable()
		{
			HideOutline();
		}

		// [recovered] (inlines IsNextClickAction)
		private void FollowNextClickTarget()
		{
			GameObject target = null;
			if (IsNextClickAction() && !hands.IsHoldingTicket && !hands.IsHoldingNote)
			{
				target = hands.FindAimedTargetObject();
			}
			if (target != outlinedTarget)
			{
				HideOutline();
				if (target != null)
				{
					outline.Show(target, this);
					outlinedTarget = target;
				}
			}
		}

		// [recovered:inferred] the unresolved input-service getter is assumed to be IsPlayerInputEnabled
		private bool IsNextClickAction()
		{
			return inputService.IsPlayerInputEnabled && hands.NextClick.IsAction();
		}

		// [recovered]
		private void HideOutline()
		{
			if (outlinedTarget != null)
			{
				outline.Hide(outlinedTarget, this);
				outlinedTarget = null;
			}
		}
	}
}
