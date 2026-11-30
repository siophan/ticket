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
		private Color refusedHandColor;

		[SerializeField]
		private float swapDuration;

		[SerializeField]
		private float handGrowFrom;

		private Mark? shownMark;

		private Color? savedDotColor;

		private Color? savedHandColor;

		private Sequence swap;

		public void ShowDot()
		{
		}

		public void ShowHand()
		{
		}

		public void ShowRefusedHand()
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowMark(Mark mark)
		{
		}

		private void RememberColors()
		{
		}

		private void PutInPlace(Mark mark)
		{
		}

		private void SwapTo(Mark mark)
		{
		}

		private Color GetDotColor(Mark mark)
		{
			return default;
		}

		private Color GetHandColor(Mark mark)
		{
			return default;
		}

		private static Color Transparent(Color color)
		{
			return default;
		}

		private void KillSwap()
		{
		}
	}
}
