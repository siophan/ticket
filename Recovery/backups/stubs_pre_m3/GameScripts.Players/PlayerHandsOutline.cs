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

		[Inject]
		private void Construct(IInputService inputService, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		private void FollowNextClickTarget()
		{
		}

		private bool IsNextClickAction()
		{
			return false;
		}

		private void HideOutline()
		{
		}
	}
}
