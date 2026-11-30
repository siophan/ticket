using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	public class ImageFader : ShowerHider
	{
		[SerializeField]
		protected Image image;

		private Color initialColor;

		protected override void Initialize()
		{
		}

		public override void Show(float duration)
		{
		}

		public void Show(Action onComplete = null)
		{
		}

		public void Show(Color color, float duration)
		{
		}

		public void Show(Color color)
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

		private void ResetColor()
		{
		}
	}
}
