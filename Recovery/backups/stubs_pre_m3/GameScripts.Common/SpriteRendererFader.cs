using UnityEngine;

namespace GameScripts.Common
{
	public class SpriteRendererFader : ShowerHider
	{
		[SerializeField]
		protected SpriteRenderer spriteRenderer;

		private Color initialColor;

		public SpriteRenderer SpriteRenderer => null;

		protected override void Initialize()
		{
		}

		public void Show(Color color, float duration)
		{
		}

		public void Show(Color color)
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

		public virtual void SetInitialColor(Color color)
		{
		}

		public void SetSprite(Sprite sprite)
		{
		}
	}
}
