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
		private AnimationCurve fillBlink;

		[SerializeField]
		private float highlightFadeInDuration;

		private Transform card;

		private GameObject highlightedCard;

		private Tween highlightFade;

		private IAudioService audioService;

		private ICameraService cameraService;

		public bool IsVisible { get; private set; }

		private CameraOutline Highlight => null;

		private float Beat => 0f;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		public void Show(Transform cardToFollow)
		{
		}

		public void Hide()
		{
		}

		private void FollowCard()
		{
		}

		private void BlinkFill()
		{
		}

		private void ShowHighlight()
		{
		}

		private void HideHighlight()
		{
		}
	}
}
