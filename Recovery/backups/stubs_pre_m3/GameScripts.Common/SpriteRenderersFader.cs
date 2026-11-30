using UnityEngine;

namespace GameScripts.Common
{
	public class SpriteRenderersFader : ShowerHider
	{
		[SerializeField]
		protected SpriteRenderer[] spriteRenderers;

		private Color[] initialColors;

		protected override void Initialize()
		{
		}

		public void Show(Color color)
		{
		}

		public void Show(Color color, float duration)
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
