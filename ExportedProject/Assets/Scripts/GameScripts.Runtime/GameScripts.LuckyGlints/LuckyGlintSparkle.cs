using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.LuckyGlints
{
	public class LuckyGlintSparkle : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private ParticleSystem twinkles;

		[SerializeField]
		private AnimationCurve fillBlink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 0f), new Keyframe(1f, 1f)); // [recovered] initializer from .ctor

		[SerializeField]
		private float highlightFadeInDuration = 0.35f; // [recovered] initializer from .ctor

		private Transform card;

		private GameObject highlightedCard;

		private Tween highlightFade;

		private IAudioService audioService;

		private ICameraService cameraService;

		public bool IsVisible { get; private set; }

		// [recovered]
		private CameraOutline Highlight => cameraService.MainCamera.Highlight;

		// [recovered]
		private float Beat => twinkles.time / twinkles.main.duration;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
		}

		// [recovered]
		private void LateUpdate()
		{
			if (IsVisible && (bool)card)
			{
				FollowCard();
				BlinkFill();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			HideHighlight();
		}

		// [recovered]
		public void Show(Transform cardToFollow)
		{
			if (IsVisible && !(card != cardToFollow))
			{
				return;
			}
			HideHighlight();
			card = cardToFollow;
			IsVisible = true;
			FollowCard();
			twinkles.Play(true);
			ShowHighlight();
			audioService.PlayAttached(SoundId.LuckyGlintSparkled, card, 1f);
			cameraService.PlayShake(CameraShakeId.LuckyGlintAppeared, card.position);
		}

		// [recovered]
		public void Hide()
		{
			HideHighlight();
			card = null;
			IsVisible = false;
			twinkles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
		}

		// [recovered]
		private void FollowCard()
		{
			transform.SetPositionAndRotation(card.position, card.rotation);
		}

		// [recovered]
		private void BlinkFill()
		{
			Highlight.FillOpacity = fillBlink.Evaluate(Beat);
		}

		// [recovered]
		private void ShowHighlight()
		{
			highlightedCard = card.gameObject;
			Highlight.Show(highlightedCard, this);
			Highlight.Opacity = 0f;
			BlinkFill();
			highlightFade = DOTween.To(() => Highlight.Opacity, opacity => Highlight.Opacity = opacity, 1f, highlightFadeInDuration);
		}

		// [recovered]
		private void HideHighlight()
		{
			if (highlightFade != null)
			{
				highlightFade.Kill();
			}
			highlightFade = null;
			if ((object)highlightedCard != null)
			{
				Highlight.Hide(highlightedCard, this);
				highlightedCard = null;
			}
		}
	}
}
