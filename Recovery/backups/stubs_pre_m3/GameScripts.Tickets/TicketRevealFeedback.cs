using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.EffectsFactory;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(Ticket))]
	public class TicketRevealFeedback : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private ShineSweep shine;

		[SerializeField]
		private AttractAnimation pop;

		[SerializeField]
		private ParticleSystem sparkles;

		[SerializeField]
		private float sparkleIntensity;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IEffectsFactory effectsFactory;

		private TicketTiersConfig tiersConfig;

		private Ticket ticket;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IEffectsFactory effectsFactory, IConfigsProvider configsProvider)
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

		private void PlayRevealFeedback()
		{
		}

		private void PlayCueInHands(SoundId cue)
		{
		}

		private void BurstSparkles(TicketTiersConfig.TicketTierConfig tier)
		{
		}

		private void PlayRevealEffect(TicketTiersConfig.TicketTierConfig tier)
		{
		}
	}
}
