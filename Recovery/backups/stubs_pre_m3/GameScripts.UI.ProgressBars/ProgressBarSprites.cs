using GameScripts.Common;
using UnityEngine;

namespace GameScripts.UI.ProgressBars
{
	public class ProgressBarSprites : GameObjectShower
	{
		public enum Direction
		{
			LeftToRight,
			RightToLeft
		}

		[SerializeField]
		private SpriteRenderer fill;

		[SerializeField]
		private float fillDuration;

		[SerializeField]
		private Color highlightColor;

		[SerializeField]
		private Direction direction;

		private string fillTweenId;

		private string popTweenId;

		private float fullFillSizeX;

		private Vector3 fillInitialLocalPosition;

		private Vector3 fillInitialScale;

		private Color initialColor;

		private Color? overrideColor;

		public float NormalizedValue { get; private set; }

		public Direction CurrentDirection => Direction.LeftToRight;

		protected override void Initialize()
		{
		}

		public void UpdateFillAnimated(float normalizedValue)
		{
		}

		public void UpdateFillNow(float normalizedValue)
		{
		}

		private void ReanchorFill(float currentSizeX)
		{
		}

		private void PopAnimation()
		{
		}

		public void OverrideColor(Color color)
		{
		}

		public void RemoveColorOverride()
		{
		}
	}
}
