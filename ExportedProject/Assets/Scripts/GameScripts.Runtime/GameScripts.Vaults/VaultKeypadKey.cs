using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultKeypadKey : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform cap;

		[SerializeField]
		private float pressDepth = 0.006f;

		[SerializeField]
		private float pressDuration = 0.05f;

		[SerializeField]
		private float releaseDuration = 0.12f;

		private IAudioService audioService;

		private VaultKeypad keypad;

		private Vector3 capRestPosition;

		private Sequence press;

		[field: SerializeField]
		public VaultKeypadKeyId Id { get; private set; }

		// [recovered] keypad.IsActive inlined in the build
		public bool IsPressable => keypad.IsActive;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService)
		{
			this.audioService = audioService;
		}

		// [recovered]
		private void Awake()
		{
			keypad = GetComponentInParent<VaultKeypad>();
			capRestPosition = cap.localPosition;
		}

		// [recovered]
		private void OnDisable()
		{
			press?.Kill();
			cap.localPosition = capRestPosition;
		}

		// [recovered] SinkCap inlined in the build
		public void Press()
		{
			SinkCap();
			audioService.PlayAt(SoundId.VaultKeypadKeyPressed, cap.position);
			keypad.PressKey(Id);
		}

		// [recovered]
		private void SinkCap()
		{
			press?.Kill();
			cap.localPosition = capRestPosition;
			press = DOTween.Sequence()
				.Append(cap.DOLocalMove(capRestPosition + Vector3.forward * pressDepth, pressDuration).SetEase(Ease.OutQuad))
				.Append(cap.DOLocalMove(capRestPosition, releaseDuration).SetEase(Ease.OutBack))
				.SetLink(gameObject);
		}
	}
}
