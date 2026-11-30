using DG.Tweening;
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
		private float fillDuration = 1f;

		[SerializeField]
		private Color highlightColor = new Color(1f, 0f, 1f, 1f);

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

		public Direction CurrentDirection => direction; // [recovered]

		protected override void Initialize() // [recovered]
		{
			fillTweenId = fill.GetEntityId().ToString();
			popTweenId = fill.transform.GetEntityId().ToString();
			fullFillSizeX = fill.size.x;
			fillInitialLocalPosition = fill.transform.localPosition;
			fillInitialScale = fill.transform.localScale;
			initialColor = fill.color;
			base.Initialize();
		}

		public void UpdateFillAnimated(float normalizedValue) // [recovered]
		{
			PopAnimation();
			DOTween.Kill(fillTweenId);
			DOVirtual.Float(NormalizedValue, normalizedValue, fillDuration, UpdateFillNow).SetId(fillTweenId).SetUpdate(true);
		}

		public void UpdateFillNow(float normalizedValue) // [recovered]
		{
			TryInitialize();
			NormalizedValue = normalizedValue;
			float currentSizeX = normalizedValue * fullFillSizeX;
			fill.size = new Vector2(currentSizeX, fill.size.y);
			ReanchorFill(currentSizeX);
		}

		private void ReanchorFill(float currentSizeX) // [recovered]
		{
			float halfFull = fillInitialScale.x * fullFillSizeX * 0.5f;
			float halfCurrent = currentSizeX * fillInitialScale.x * 0.5f;
			Vector3 localPosition = fill.transform.localPosition;
			if (direction != Direction.LeftToRight)
			{
				localPosition.x = fillInitialLocalPosition.x + halfFull - halfCurrent;
			}
			else
			{
				localPosition.x = fillInitialLocalPosition.x - halfFull + halfCurrent;
			}
			fill.transform.localPosition = localPosition;
		}

		private void PopAnimation() // [recovered]
		{
			DOTween.Kill(popTweenId);
			DOTween.Sequence().SetId(popTweenId).SetUpdate(true)
				.Append(fill.transform.DOScale(fillInitialScale * 1.05f, 0.1f))
				.Join(fill.DOColor(highlightColor, 0.1f))
				.Append(fill.transform.DOScale(fillInitialScale, 0.2f))
				.Join(fill.DOColor(overrideColor ?? initialColor, 0.2f));
		}

		public void OverrideColor(Color color) // [recovered]
		{
			TryInitialize();
			overrideColor = color;
			fill.color = color;
		}

		public void RemoveColorOverride() // [recovered]
		{
			TryInitialize();
			overrideColor = null;
			fill.color = initialColor;
		}
	}
}
