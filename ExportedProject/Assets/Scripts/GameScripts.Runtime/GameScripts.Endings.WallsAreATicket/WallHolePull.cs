using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.WallsAreATicket
{
	public class WallHolePull : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Volume blur;

		[SerializeField]
		[Unit(Units.Degree)]
		private float widening = 25f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float approach = 0.6f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lookDepth = 1f;

		private WallsAreATicketConfig config;

		private IAudioService audioService;

		private Player pulled;

		private Transform eyesEnd;

		private Vector3 eyesStart;

		private float elapsed;

		public bool IsStarted { get; private set; }

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IAudioService audioService)
		{
			config = configsProvider.GetConfig<WallsAreATicketConfig>();
			this.audioService = audioService;
		}

		// [recovered]
		private void Update()
		{
			if (IsStarted)
			{
				PullOn();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			StopPull();
		}

		// [recovered]
		public void StartPull(Player player, Transform eyesEnd)
		{
			pulled = player;
			this.eyesEnd = eyesEnd;
			eyesStart = player.Look.EyePosition;
			elapsed = 0f;
			blur.weight = 0f;
			blur.gameObject.SetActive(true);
			blur.enabled = true;
			player.Movement.DisableMoveInput();
			player.Look.DisableLookInput();
			player.Movement.StartCarrying();
			player.Zoom.StartWidening();
			audioService.PlayAtListener(SoundId.PulledIntoWallHole, 1f);
			IsStarted = true;
		}

		// [recovered]
		public void StopPull()
		{
			if (!IsStarted)
			{
				return;
			}
			IsStarted = false;
			if ((bool)blur)
			{
				blur.weight = 0f;
			}
			if ((bool)pulled)
			{
				LetGoOf(pulled);
			}
			pulled = null;
		}

		// [recovered]
		private static void LetGoOf(Player player)
		{
			player.Movement.StopCarrying();
			player.Movement.EnableMoveInput();
			player.Look.EnableLookInput();
			player.Zoom.StopWidening();
		}

		// [recovered] turn share = 1 - exp(-dt / PullTurnTime)
		private void PullOn()
		{
			elapsed += Time.deltaTime;
			float pull = DOVirtual.EasedValue(0f, 1f, Mathf.Clamp01(elapsed / config.PullDuration), config.PullEase);
			Vector3 eyesAt = GetEyesAt(pull);
			Vector3 lookPoint = eyesEnd.position + eyesEnd.forward * lookDepth;
			pulled.Look.TurnToward(lookPoint - eyesAt, 1f - Mathf.Exp(-Time.deltaTime / config.PullTurnTime));
			pulled.Movement.CarryTo(eyesAt + pulled.transform.position - pulled.Look.EyePosition);
			pulled.Zoom.SetWidening(pull * widening);
			blur.weight = pull;
		}

		// [recovered] quadratic bezier: eyesStart -> (end - forward * approach) -> end
		private Vector3 GetEyesAt(float pull)
		{
			Vector3 end = eyesEnd.position;
			Vector3 near = end - eyesEnd.forward * approach;
			Vector3 a = Vector3.Lerp(eyesStart, near, pull);
			Vector3 b = Vector3.Lerp(near, end, pull);
			return Vector3.Lerp(a, b, pull);
		}
	}
}
