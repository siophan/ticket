using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerMovement), typeof(PlayerFootsteps))]
	public class PlayerMovementFeedback : MonoBehaviour, IInjectable
	{
		private PlayerMovement movement;

		private PlayerFootsteps footsteps;

		private ICameraService cameraService;

		private IAudioService audioService;

		[Inject]
		private void Construct(ICameraService cameraService, IAudioService audioService)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void PlayFootstep()
		{
		}

		private void PlayJump()
		{
		}

		private void PlayLanding()
		{
		}
	}
}
