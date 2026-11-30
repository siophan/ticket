using DG.Tweening;
using UnityEngine;

namespace GameScripts.Common
{
	public class GameObjectShower : ShowerHider
	{
		private Vector3 initialScale;

		// [recovered]
		protected override void Initialize()
		{
			initialScale = transform.localScale;
			base.Initialize();
		}

		// [recovered:inferred] two DOScale steps appended, targets lost: small overshoot (1.1x) then settle on initial scale
		public override void Show(float duration)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				transform.localScale = Vector3.zero;
			}
			gameObject.SetActive(true);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(transform.DOScale(initialScale * 1.1f, duration))
				.Append(transform.DOScale(initialScale, duration));
		}

		// [recovered]
		public override void ShowNow()
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			gameObject.SetActive(true);
			transform.localScale = initialScale;
		}

		// [recovered]
		public override void Hide(float duration)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(transform.DOScale(0f, duration))
				.AppendCallback(() => gameObject.SetActive(false));
		}

		// [recovered]
		public override void HideNow()
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			gameObject.SetActive(false);
			transform.localScale = Vector3.zero;
		}
	}
}
