using GameScripts.Audio;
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
		private SoundId scrapeSound;

		[SerializeField]
		private SoundId textureSound;

		[SerializeField]
		private SoundId cuttingStrokeSound;

		[SerializeField]
		private float fullRemovalRate;

		[SerializeField]
		private float levelSmoothTime;

		[SerializeField]
		private float glintsPerSecond;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		private ScratchTool tool;

		private float scrapeLevel;

		private float scrapeLevelVelocity;

		private SoundHandle scrapePlayback;

		private SoundHandle texturePlayback;

		private SoundHandle cuttingPlayback;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void PlayRaised()
		{
		}

		private void PlayPutAway()
		{
		}

		private void PlayCuttingStroke()
		{
		}

		private void PlaySwipeBite()
		{
		}

		private void FollowScrapeLevel()
		{
		}

		private void FollowContact()
		{
		}

		private void FollowScratchedTicket()
		{
		}

		private void ApplyScrapeLevel()
		{
		}

		private void StopScrapeSound()
		{
		}
	}
}
