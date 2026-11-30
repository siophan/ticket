using System;
using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class CountdownTextAnimation : AttractAnimation
	{
		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private AttractAnimationPopup popupAnimation;

		public override void StartAnimation() // [recovered]
		{
			base.StartAnimation();
			DOTween.Kill(tweenId);
			Sequence sequence = DOTween.Sequence().SetId(tweenId).SetUpdate(true);
			for (double i = Math.Ceiling(duration); i > 0.0; i--)
			{
				int value = (int)i;
				sequence.AppendCallback(() =>
				{
					text.text = $"{value}";
					popupAnimation.StartAnimation();
				}).AppendInterval(1f);
			}
			sequence.OnComplete(StopAnimation);
		}

		public override void StopAnimation() // [recovered]
		{
			base.StopAnimation();
			DOTween.Kill(tweenId);
			text.text = "0";
		}
	}
}
