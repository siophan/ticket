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

		[Inject]
		private void Construct(IConfigsProvider configsProvider, ISettingsService settingsService)
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void FollowGroundSpeed()
		{
		}
	}
}
