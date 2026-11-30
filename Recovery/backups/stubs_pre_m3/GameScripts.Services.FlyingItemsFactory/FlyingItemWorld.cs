using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	public class FlyingItemWorld : FlyingItem
	{
		[Header("World Settings")]
		[SerializeField]
		private SpriteRenderer[] images;

		[SerializeField]
		private SpriteRenderer icon;

		public override void Play(Vector3 position)
		{
		}

		public override void Play(Vector3 fromPosition, Vector3 toPosition)
		{
		}

		public override void SetIcon(Sprite icon)
		{
		}
	}
}
