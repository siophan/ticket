using GameScripts.AttractAttentionAnimations;
using GameScripts.Cameras;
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
		private float sparkleIntensity = 2.5f;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IEffectsFactory effectsFactory;

		private TicketTiersConfig tiersConfig;

		private Ticket ticket;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IEffectsFactory effectsFactory, IConfigsProvider configsProvider)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.effectsFactory = effectsFactory;
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
		}

		// [recovered]
		private void Awake()
		{
			ticket = GetComponent<Ticket>();
		}

		// [recovered]
		private void OnEnable()
		{
			ticket.ScratchSurface.OnRevealed += PlayRevealFeedback;
		}

		// [recovered]
		private void OnDisable()
		{
			ticket.ScratchSurface.OnRevealed -= PlayRevealFeedback;
		}

		// [recovered] shake per tier from constants 16..19 (Common..Legendary TicketRevealed); pop read as StartAnimation() [recovered:inferred]
		private void PlayRevealFeedback()
		{
			shine.Play();
			pop.StartAnimation();
			if (ticket.IsCodeTicket)
			{
				PlayCueInHands(SoundId.CodeTicketRevealed);
				if (ticket.IsHeld)
				{
					cameraService.PlayShake(CameraShakeId.CodeTicketRevealed, base.transform.position);
				}
				return;
			}
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(ticket.Tier);
			PlayCueInHands(config.RevealSound);
			if (ticket.IsHeld)
			{
				CameraShakeId shake;
				switch (ticket.Tier)
				{
				case TicketTierId.Common:
					shake = CameraShakeId.CommonTicketRevealed;
					break;
				case TicketTierId.Rare:
					shake = CameraShakeId.RareTicketRevealed;
					break;
				case TicketTierId.Epic:
					shake = CameraShakeId.EpicTicketRevealed;
					break;
				default:
					shake = CameraShakeId.LegendaryTicketRevealed;
					break;
				}
				cameraService.PlayShake(shake, base.transform.position);
			}
			BurstSparkles(config);
			PlayRevealEffect(config);
		}

		// [recovered]
		private void PlayCueInHands(SoundId cue)
		{
			if (ticket.IsHeld)
			{
				audioService.PlayAt(cue, base.transform.position);
			}
		}

		// [recovered] tier colour rgb boosted by sparkleIntensity (HDR)
		private void BurstSparkles(TicketTiersConfig.TicketTierConfig tier)
		{
			if (tier.RevealSparkles != 0)
			{
				ParticleSystem.MainModule main = sparkles.main;
				Color color = tier.Color;
				main.startColor = new Color(color.r * sparkleIntensity, color.g * sparkleIntensity, color.b * sparkleIntensity, color.a);
				sparkles.Emit(tier.RevealSparkles);
			}
		}

		// [recovered]
		private void PlayRevealEffect(TicketTiersConfig.TicketTierConfig tier)
		{
			if (tier.RevealEffect != EffectId.None)
			{
				Vector3 point = base.transform.position;
				Quaternion rotation = base.transform.rotation;
				effectsFactory.GetEffect(tier.RevealEffect, delegate(ParticlesEffect effect)
				{
					effect.Play(point, rotation);
				});
			}
		}
	}
}
