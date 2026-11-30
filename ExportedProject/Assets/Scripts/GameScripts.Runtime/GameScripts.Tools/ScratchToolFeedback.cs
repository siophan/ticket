using GameScripts.Audio;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.VibrationsService;
using UnityEngine;

namespace GameScripts.Tools
{
	[RequireComponent(typeof(ScratchTool))]
	public class ScratchToolFeedback : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private ParticleSystem glints;

		[SerializeField]
		private ParticlesBoxCollision glintsCollision;

		[SerializeField]
		private SoundId scrapeSound = SoundId.CoinScrape; // [recovered]

		[SerializeField]
		private SoundId textureSound = SoundId.CoinScrapeTexture; // [recovered]

		[SerializeField]
		private SoundId cuttingStrokeSound;

		[SerializeField]
		private float fullRemovalRate = 0.35f; // [recovered]

		[SerializeField]
		private float levelSmoothTime = 0.06f; // [recovered]

		[SerializeField]
		private float glintsPerSecond = 35f; // [recovered]

		private IAudioService audioService;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		private ScratchTool tool;

		private float scrapeLevel;

		private float scrapeLevelVelocity;

		private SoundHandle scrapePlayback;

		private SoundHandle texturePlayback;

		private SoundHandle cuttingPlayback;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.vibrationsService = vibrationsService;
		}

		// [recovered]
		private void Awake()
		{
			tool = GetComponent<ScratchTool>();
		}

		// [recovered]
		private void OnEnable()
		{
			tool.OnRaised += PlayRaised;
			tool.OnPutAway += PlayPutAway;
			tool.OnCuttingStrokeStarted += PlayCuttingStroke;
			tool.OnSwipeStarted += PlaySwipeBite;
		}

		// [recovered] (the helpers below were inlined into Update in the build)
		private void Update()
		{
			FollowScrapeLevel();
			FollowContact();
			FollowScratchedTicket();
			ApplyScrapeLevel();
		}

		// [recovered]
		private void OnDisable()
		{
			tool.OnRaised -= PlayRaised;
			tool.OnPutAway -= PlayPutAway;
			tool.OnCuttingStrokeStarted -= PlayCuttingStroke;
			tool.OnSwipeStarted -= PlaySwipeBite;
			StopScrapeSound();
			cuttingPlayback.Stop();
		}

		// [recovered] audio slot 9 = PlayAttached, camera slot 10 = PlayShake(id, position)
		private void PlayRaised()
		{
			audioService.PlayAttached(SoundId.ScratchToolRaised, transform);
			cameraService.PlayShake(CameraShakeId.ScratchToolRaised, transform.position);
		}

		// [recovered]
		private void PlayPutAway()
		{
			StopScrapeSound();
			audioService.PlayAttached(SoundId.ScratchToolPutAway, transform);
			cameraService.PlayShake(CameraShakeId.ScratchToolPutAway, transform.position);
		}

		// [recovered]
		private void PlayCuttingStroke()
		{
			cameraService.PlayShake(CameraShakeId.CuttingStroke, transform.position);
			if (cuttingStrokeSound != SoundId.None)
			{
				cuttingPlayback = audioService.PlayAttached(cuttingStrokeSound, transform);
			}
		}

		// [recovered] vibrations slot 7 = TriggerLightImpact
		private void PlaySwipeBite()
		{
			cameraService.PlayShake(CameraShakeId.SwipeStarted, transform.position);
			vibrationsService.TriggerLightImpact();
		}

		// [recovered]
		private void FollowScrapeLevel()
		{
			if (tool.IsInContact && tool.RemovalRate > 0f && Time.deltaTime > 0f)
			{
				cameraService.PlayShake(CameraShakeId.FoilScratched, transform.position);
			}
			float target = 0f;
			if (tool.IsInContact && Time.deltaTime > 0f)
			{
				target = Mathf.Clamp01(tool.RemovalRate / fullRemovalRate);
			}
			scrapeLevel = Mathf.SmoothDamp(scrapeLevel, target, ref scrapeLevelVelocity, levelSmoothTime, Mathf.Infinity, Time.deltaTime);
		}

		// [recovered]
		private void FollowContact()
		{
			if (tool.IsInContact && Time.deltaTime > 0f)
			{
				if (!scrapePlayback.IsActive)
				{
					scrapePlayback = audioService.PlayAttached(scrapeSound, transform);
				}
				if (!texturePlayback.IsActive)
				{
					texturePlayback = audioService.PlayAttached(textureSound, transform);
				}
				return;
			}
			StopScrapeSound();
		}

		// [recovered] CollideWith was inlined (sets the collision box)
		private void FollowScratchedTicket()
		{
			if (tool.Surface != null)
			{
				glintsCollision.CollideWith(tool.Surface.TicketCollider);
			}
		}

		// [recovered]
		private void ApplyScrapeLevel()
		{
			scrapePlayback.SetVolumeScale(scrapeLevel);
			texturePlayback.SetVolumeScale(scrapeLevel * scrapeLevel);
			ParticleSystem.EmissionModule emission = glints.emission;
			emission.rateOverTimeMultiplier = tool.IsInContact ? scrapeLevel * glintsPerSecond : 0f;
		}

		// [recovered] the build zeroes scrapeLevel and its SmoothDamp velocity with one 8-byte store
		private void StopScrapeSound()
		{
			scrapePlayback.Stop();
			texturePlayback.Stop();
			scrapePlayback = default;
			texturePlayback = default;
			scrapeLevel = 0f;
			scrapeLevelVelocity = 0f;
		}
	}
}
