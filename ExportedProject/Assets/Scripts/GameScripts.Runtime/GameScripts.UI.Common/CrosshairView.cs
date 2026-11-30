using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class CrosshairView : UIPanel
	{
		private enum Mark
		{
			Dot,
			Hand,
			RefusedHand
		}

		[SerializeField]
		private Graphic dot;

		[SerializeField]
		private Graphic hand;

		[SerializeField]
		private Color refusedHandColor = new Color(0.89f, 0.52f, 0.49f, 1f);

		[SerializeField]
		private float swapDuration = 0.1f;

		[SerializeField]
		private float handGrowFrom = 0.7f;

		private Mark? shownMark;

		private Color? savedDotColor;

		private Color? savedHandColor;

		private Sequence swap;

		public void ShowDot() // [recovered]
		{
			ShowMark(Mark.Dot);
		}

		public void ShowHand() // [recovered]
		{
			ShowMark(Mark.Hand);
		}

		public void ShowRefusedHand() // [recovered]
		{
			ShowMark(Mark.RefusedHand);
		}

		public void Hide() // [recovered]
		{
			HideRoot();
		}

		public void HideNow() // [recovered]
		{
			KillSwap();
			HideRootNow();
		}

		private void OnDestroy() // [recovered]
		{
			KillSwap();
		}

		private void ShowMark(Mark mark) // [recovered]
		{
			if (IsVisible && shownMark == mark)
			{
				return;
			}
			RememberColors();
			KillSwap();
			if (!IsVisible)
			{
				PutInPlace(mark);
			}
			else
			{
				SwapTo(mark);
			}
			shownMark = mark;
			ShowRoot();
		}

		private void RememberColors() // [recovered]
		{
			if (!savedDotColor.HasValue)
			{
				savedDotColor = dot.color;
			}
			if (!savedHandColor.HasValue)
			{
				savedHandColor = hand.color;
			}
		}

		private void PutInPlace(Mark mark) // [recovered]
		{
			dot.color = GetDotColor(mark);
			hand.color = GetHandColor(mark);
			hand.rectTransform.localScale = Vector3.one;
		}

		private void SwapTo(Mark mark) // [recovered]
		{
			swap = DOTween.Sequence()
				.Join(dot.DOColor(GetDotColor(mark), swapDuration))
				.Join(hand.DOColor(GetHandColor(mark), swapDuration))
				.SetUpdate(true)
				.SetLink(gameObject);
			if (mark != Mark.Dot)
			{
				if (shownMark == Mark.Dot)
				{
					hand.rectTransform.localScale = Vector3.one * handGrowFrom;
				}
				swap.Join(hand.rectTransform.DOScale(1f, swapDuration).SetEase(Ease.OutBack));
			}
		}

		private Color GetDotColor(Mark mark) // [recovered]
		{
			if (mark == Mark.Dot)
			{
				return savedDotColor.GetValueOrDefault();
			}
			return Transparent(savedDotColor.GetValueOrDefault());
		}

		private Color GetHandColor(Mark mark) // [recovered]
		{
			switch (mark)
			{
				case Mark.Hand:
					return savedHandColor.GetValueOrDefault();
				case Mark.RefusedHand:
					return refusedHandColor;
				default:
					return Transparent(savedHandColor.GetValueOrDefault());
			}
		}

		private static Color Transparent(Color color) // [recovered]
		{
			return new Color(color.r, color.g, color.b, 0f);
		}

		private void KillSwap() // [recovered]
		{
			if (swap != null)
			{
				swap.Kill();
			}
			swap = null;
		}
	}
}
