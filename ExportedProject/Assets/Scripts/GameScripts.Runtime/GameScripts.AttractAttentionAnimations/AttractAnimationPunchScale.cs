using DG.Tweening;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations
{
	public class AttractAnimationPunchScale : AttractAnimation
	{
		[SerializeField]
		private float strength = 0.15f; // [recovered] .ctor

		[SerializeField]
		private int vibrato = 10; // [recovered] .ctor

		[SerializeField]
		private float elasticity = 0.6f; // [recovered] .ctor

		private Vector3 initialScale;

		// [recovered]
		protected override void OnInitialize()
		{
			base.OnInitialize();
			initialScale = transform.localScale;
		}

		// [recovered]
		private void TrySaveInitialScale()
		{
			if (!IsPlaying)
			{
				initialScale = transform.localScale;
			}
		}

		// [recovered] the Sequence's two setters and OnComplete were unresolved calls:
		// [recovered:inferred] read as SetId(tweenId), SetLink(gameObject) and OnComplete(CompleteAnimation);
		// the punch vector as initialScale * strength.
		public override void StartAnimation()
		{
			TrySaveInitialScale();
			base.StartAnimation();
			transform.localScale = initialScale;
			DOTween.Kill(tweenId);
			DOTween.Sequence()
				.SetId(tweenId)
				.SetLink(gameObject)
				.AppendInterval(delay)
				.Append(transform.DOPunchScale(initialScale * strength, duration, vibrato, elasticity))
				.OnComplete(CompleteAnimation);
		}

		// [recovered]
		public override void StopAnimation()
		{
			base.StopAnimation();
			DOTween.Kill(tweenId);
			RestoreInitialScale();
		}

		// [recovered]
		private void CompleteAnimation()
		{
			RestoreInitialScale();
			base.StopAnimation();
		}

		// [recovered]
		private void RestoreInitialScale()
		{
			transform.localScale = initialScale;
		}
	}
}
