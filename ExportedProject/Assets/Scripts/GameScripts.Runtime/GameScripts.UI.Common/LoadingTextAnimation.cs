using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class LoadingTextAnimation : AttractAnimation
	{
		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private string loadingText = "Loading";

		public override void StartAnimation() // [recovered]
		{
			base.StartAnimation();
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).SetLoops(-1, LoopType.Restart).SetUpdate(true)
				.AppendCallback(() => text.text = loadingText)
				.AppendInterval(delay)
				.AppendCallback(() => text.text = loadingText + ".")
				.AppendInterval(delay)
				.AppendCallback(() => text.text = loadingText + "..")
				.AppendInterval(delay)
				.AppendCallback(() => text.text = loadingText + "...")
				.AppendInterval(delay);
		}

		public override void StopAnimation() // [recovered]
		{
			base.StopAnimation();
			DOTween.Kill(tweenId);
			text.text = loadingText;
		}
	}
}
