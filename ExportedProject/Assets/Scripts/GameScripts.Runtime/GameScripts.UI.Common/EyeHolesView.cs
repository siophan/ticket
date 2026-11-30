using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class EyeHolesView : UIPanel
	{
		[SerializeField]
		private Image holes;

		[SerializeField]
		private RectTransform frame;

		[SerializeField]
		private RectTransform topLid;

		[SerializeField]
		private RectTransform bottomLid;

		[SerializeField]
		private float closeInStartScale = 2.4f;

		[SerializeField]
		private Ease closeInEase = Ease.OutCubic;

		[SerializeField]
		private Ease lidEase = Ease.InOutSine;

		private Tween closeIn;

		private Sequence blink;

		public void Show(Sprite holesShape, float closeInDuration) // [recovered]
		{
			holes.sprite = holesShape;
			KillTweens();
			SetLidsClosedShare(0f);
			frame.localScale = Vector3.one * closeInStartScale;
			ShowRoot();
			closeIn = frame.DOScale(1f, closeInDuration).SetEase(closeInEase).SetLink(gameObject);
		}

		public void ShutHoles(float duration) // [recovered]
		{
			MoveLids(1f, duration);
		}

		public void OpenHoles(float duration) // [recovered]
		{
			MoveLids(0f, duration);
		}

		public void Hide() // [recovered]
		{
			KillTweens();
			HideRoot();
		}

		public void HideNow() // [recovered]
		{
			KillTweens();
			HideRootNow();
		}

		private void MoveLids(float closedShare, float duration) // [recovered]
		{
			if (closeIn != null && closeIn.IsActive())
			{
				closeIn.Complete();
			}
			KillTweens();
			blink = DOTween.Sequence()
				.Join(topLid.DOScaleY(closedShare, duration).SetEase(lidEase))
				.Join(bottomLid.DOScaleY(closedShare, duration).SetEase(lidEase))
				.SetLink(gameObject);
		}

		private void SetLidsClosedShare(float closedShare) // [recovered]
		{
			topLid.localScale = new Vector3(1f, closedShare, 1f);
			bottomLid.localScale = new Vector3(1f, closedShare, 1f);
		}

		private void KillTweens() // [recovered]
		{
			if (closeIn != null)
			{
				closeIn.Kill();
			}
			closeIn = null;
			if (blink != null)
			{
				blink.Kill();
			}
			blink = null;
		}
	}
}
