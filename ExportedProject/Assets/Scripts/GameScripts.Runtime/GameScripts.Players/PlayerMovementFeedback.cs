using GameScripts.Cameras;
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

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService, IAudioService audioService)
		{
			this.cameraService = cameraService;
			this.audioService = audioService;
		}

		// [recovered]
		private void Awake()
		{
			movement = GetComponent<PlayerMovement>();
			footsteps = GetComponent<PlayerFootsteps>();
		}

		// [recovered]
		private void OnEnable()
		{
			footsteps.OnStepped += PlayFootstep;
			movement.OnJumped += PlayJump;
			movement.OnLanded += PlayLanding;
		}

		// [recovered]
		private void OnDisable()
		{
			footsteps.OnStepped -= PlayFootstep;
			movement.OnJumped -= PlayJump;
			movement.OnLanded -= PlayLanding;
		}

		// [recovered:inferred] interface call lost; shake id picked by name
		private void PlayFootstep()
		{
			cameraService.PlayShake(CameraShakeId.PlayerFootstep);
		}

		// [recovered:inferred] IAudioService slot 7 = PlayAt; sound/shake ids picked by name
		private void PlayJump()
		{
			audioService.PlayAt(SoundId.PlayerJumped, base.transform.position);
			cameraService.PlayShake(CameraShakeId.PlayerJumped);
		}

		// [recovered:inferred] IAudioService slot 7 = PlayAt; sound/shake ids picked by name
		private void PlayLanding()
		{
			audioService.PlayAt(SoundId.PlayerLanded, base.transform.position);
			cameraService.PlayShake(CameraShakeId.PlayerLanded);
		}
	}
}
