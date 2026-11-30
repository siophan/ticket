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

		public float VolumeScale { get; private set; } = 1f;

		public event Action OnStepped
		{
			[CompilerGenerated]
			add
			{
				m_OnStepped = (Action)Delegate.Combine(m_OnStepped, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnStepped = (Action)Delegate.Remove(m_OnStepped, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, IConfigsProvider configsProvider)
		{
			this.audioService = audioService;
			config = configsProvider.GetConfig<PlayerConfig>();
		}

		// [recovered]
		private void Awake()
		{
			movement = GetComponent<PlayerMovement>();
		}

		// [recovered]
		private void OnEnable()
		{
			movement.OnGroundDistanceMoved += FollowGroundDistance;
		}

		// [recovered]
		private void OnDisable()
		{
			movement.OnGroundDistanceMoved -= FollowGroundDistance;
			ResetStride();
		}

		// [recovered]
		public void SetVolumeScale(float volumeScale)
		{
			VolumeScale = volumeScale;
		}

		// [recovered:inferred] the unresolved call before the sound (@1803BF1B0) is dropped; footstep sound
		// assumed SoundId.PlayerFootstep via PlayAt at the player position
		private void FollowGroundDistance(float distance)
		{
			if (0f < distance)
			{
				distanceSinceFootstep += distance;
				float stride = hasPlayedFootstep ? config.FootstepDistance : config.FirstFootstepDistance;
				if (stride > distanceSinceFootstep)
				{
					return;
				}
				hasPlayedFootstep = true;
				distanceSinceFootstep -= stride;
				if (0f < VolumeScale)
				{
					audioService.PlayAt(SoundId.PlayerFootstep, base.transform.position, VolumeScale);
					m_OnStepped?.Invoke();
				}
			}
			else
			{
				ResetStride();
			}
		}

		// [recovered]
		private void ResetStride()
		{
			distanceSinceFootstep = 0f;
			hasPlayedFootstep = false;
		}
	}
}
