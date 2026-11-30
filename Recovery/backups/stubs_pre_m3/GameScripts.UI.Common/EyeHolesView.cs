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
		private float closeInStartScale;

		[SerializeField]
		private Ease closeInEase;

		[SerializeField]
		private Ease lidEase;

		private Tween closeIn;

		private Sequence blink;

		public void Show(Sprite holesShape, float closeInDuration)
		{
		}

		public void ShutHoles(float duration)
		{
		}

		public void OpenHoles(float duration)
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void MoveLids(float closedShare, float duration)
		{
		}

		private void SetLidsClosedShare(float closedShare)
		{
		}

		private void KillTweens()
		{
		}
	}
}
