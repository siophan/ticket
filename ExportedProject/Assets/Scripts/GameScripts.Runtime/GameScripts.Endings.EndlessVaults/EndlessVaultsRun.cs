using DG.Tweening;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.EndlessVaults
{
	public class EndlessVaultsRun : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Volume blur;

		[SerializeField]
		[Unit(Units.Degree)]
		private float widening = 35f;

		private EndlessVaultsConfig config;

		private IAudioService audioService;

		private Vector3 middleLinePoint;

		private Vector3 direction;

		private float startSpeed;

		private float elapsed;

		private SoundHandle wind;

		private bool isWindDying;

		public bool IsStarted { get; private set; }

		public Player Runner { get; private set; }

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IAudioService audioService)
		{
			config = configsProvider.GetConfig<EndlessVaultsConfig>();
			this.audioService = audioService;
		}

		// [recovered]
		private void Update()
		{
			if (IsStarted)
			{
				RunOn();
			}
		}

		// [recovered] body identical to StopRun (inlined)
		private void OnDestroy()
		{
			StopRun();
		}

		// [recovered]
		public void StartRun(Player player, Vector3 middleLinePoint, Vector3 direction)
		{
			Runner = player;
			this.middleLinePoint = middleLinePoint;
			this.direction = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
			startSpeed = player.Movement.HorizontalSpeed;
			elapsed = 0f;
			blur.weight = 0f;
			blur.gameObject.SetActive(true);
			blur.enabled = true;
			player.Movement.DisableMoveInput();
			player.Look.DisableLookInput();
			player.Movement.StartScriptedMove();
			player.Zoom.StartWidening();
			wind = audioService.PlayAtListener(SoundId.RunIntoEternity, 1f);
			wind.SetVolumeScale(0f);
			isWindDying = false;
			IsStarted = true;
		}

		// [recovered]
		public void StopRun()
		{
			if (!IsStarted)
			{
				return;
			}
			IsStarted = false;
			wind.Stop();
			if ((bool)blur)
			{
				blur.weight = 0f;
			}
			if ((bool)Runner)
			{
				LetGoOf(Runner);
			}
			Runner = null;
		}

		// [recovered]
		private static void LetGoOf(Player player)
		{
			player.Movement.StopScriptedMove();
			player.Movement.EnableMoveInput();
			player.Look.EnableLookInput();
			player.Zoom.StopWidening();
			player.Footsteps.SetVolumeScale(1f);
		}

		// [recovered] Mathf.Exp identified from GameAssembly (expf)
		private void RunOn()
		{
			elapsed += Time.deltaTime;
			float progress = Mathf.Clamp01(elapsed / config.RunDuration);
			float eased = DOVirtual.EasedValue(0f, 1f, progress, config.RunEase);
			float speed = Mathf.Lerp(startSpeed, config.RunTopSpeed, eased);
			PlayerMovement movement = Runner.Movement;
			movement.SetScriptedVelocity(direction * speed - OffMiddleLine() / config.RunSettleTime);
			Runner.Look.TurnToward(direction, 1f - Mathf.Exp(-Time.deltaTime / config.RunSettleTime));
			Runner.Zoom.SetWidening(eased * widening);
			blur.weight = eased;
			float crossfade = Mathf.Clamp01(elapsed / config.RunSoundCrossfadeTime);
			Runner.Footsteps.SetVolumeScale(1f - crossfade);
			BlowWind(crossfade);
		}

		// [recovered]
		private void BlowWind(float volumeScale)
		{
			if (isWindDying)
			{
				return;
			}
			if (elapsed >= config.RunDuration)
			{
				wind.Stop(config.WindFadeOutTime);
				isWindDying = true;
			}
			else
			{
				wind.SetVolumeScale(volumeScale);
			}
		}

		// [recovered] horizontal offset of the runner from the middle line
		private Vector3 OffMiddleLine()
		{
			Vector3 offset = Vector3.ProjectOnPlane(Runner.transform.position - middleLinePoint, Vector3.up);
			return offset - direction * Vector3.Dot(offset, direction);
		}
	}
}
