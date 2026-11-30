using GameScripts.Common;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class CanvasGroupFader : ShowerHider
	{
		[SerializeField]
		private CanvasGroup canvasGroup;

		private Vector3 initialScale;

		protected override void Initialize()
		{
		}

		public override void Show(float duration)
		{
		}

		public override void ShowNow()
		{
		}

		public override void Hide(float duration)
		{
		}

		public override void HideNow()
		{
		}
	}
}
