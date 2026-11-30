using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(CinemachineBasicMultiChannelPerlin))]
	public class PlayerWalkBob : MonoBehaviour, IInjectable
	{
		private CinemachineBasicMultiChannelPerlin noise;

		private Player player;

		private PlayerConfig config;

		private ISettingsService settingsService;

		private float bobGain;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, ISettingsService settingsService)
		{
			config = configsProvider.GetConfig<PlayerConfig>();
			this.settingsService = settingsService;
		}

		// [recovered]
		private void Awake()
		{
			noise = GetComponent<CinemachineBasicMultiChannelPerlin>();
			player = GetComponentInParent<Player>();
		}

		// [recovered]
		private void Update()
		{
			FollowGroundSpeed();
		}

		// [recovered:inferred] settings call assumed IsOn(SettingId.HeadBob); body is an inlined Mathf.MoveTowards
		private void FollowGroundSpeed()
		{
			PlayerMovement movement = player.Movement;
			float target = 0f;
			if (movement.IsGrounded && settingsService.IsOn(SettingId.HeadBob))
			{
				target = movement.HorizontalSpeed / config.WalkSpeed;
			}
			float maxDelta = Time.deltaTime * (config.Acceleration / config.WalkSpeed);
			bobGain = Mathf.MoveTowards(bobGain, target, maxDelta);
			noise.AmplitudeGain = bobGain;
			noise.FrequencyGain = Time.timeScale * bobGain;
		}
	}
}
