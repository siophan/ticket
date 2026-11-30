using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerMovement))]
	public class PlayerFootsteps : MonoBehaviour, IInjectable
	{
		private PlayerMovement movement;

		private IAudioService audioService;

		private PlayerConfig config;

		private float distanceSinceFootstep;

		private bool hasPlayedFootstep;

		[CompilerGenerated]
		private Action m_OnStepped;

		public float VolumeScale { get; private set; }

		public event Action OnStepped
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IAudioService audioService, IConfigsProvider configsProvider)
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

		public void SetVolumeScale(float volumeScale)
		{
		}

		private void FollowGroundDistance(float distance)
		{
		}

		private void ResetStride()
		{
		}
	}
}
