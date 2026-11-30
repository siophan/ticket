using DG.Tweening;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars
{
	[ExecuteInEditMode]
	public class ProgressBar : MonoBehaviour
	{
		public enum Type
		{
			Sliced,
			Filled,
			Filled360
		}

		public enum Direction
		{
			LeftToRight,
			RightToLeft
		}

		[SerializeField]
		private Image fill;

		[SerializeField]
		private float fillDuration = 1f;

		[SerializeField]
		private Color highlightColor = new Color(1f, 0f, 1f, 1f);

		[SerializeField]
		private TextMeshProUGUI text;

		[SerializeField]
		private Type type;

		[SerializeField]
		private Direction direction;

		[SerializeField]
		private bool fixSmallValueScale;

		private string fillTweenId;

		private string fillAreaTweenId;

		private RectTransform fillRect;

		private RectTransform fillArea;

		private Color initialColor;

		private bool isInitialized;

		private Color? overrideColor;

		public float NormalizedValue { get; private set; }

		public Type CurrentType => type; // [recovered]

		public Direction CurrentDirection => direction; // [recovered]

		public string Text // [recovered]
		{
			get
			{
				return text.text;
			}
			set
			{
				text.text = value;
			}
		}

		private void Awake() // [recovered]
		{
			TryInitialize();
		}

		private void TryInitialize() // [recovered]
		{
			if (isInitialized)
			{
				return;
			}
			isInitialized = true;
			fillRect = fill.rectTransform;
			fillArea = fillRect.parent.GetComponent<RectTransform>();
			initialColor = fill.color;
			fillTweenId = fill.GetEntityId().ToString();
			fillAreaTweenId = fillArea.GetEntityId().ToString();
			switch (type)
			{
				case Type.Sliced:
					fill.type = Image.Type.Sliced;
					if (direction == Direction.LeftToRight)
					{
						fillRect.anchorMin = new Vector2(0f, fillRect.anchorMin.y);
					}
					else if (direction == Direction.RightToLeft)
					{
						fillRect.anchorMax = new Vector2(1f, fillRect.anchorMax.y);
					}
					break;
				case Type.Filled:
					fill.type = Image.Type.Filled;
					fillRect.anchorMin = Vector2.zero;
					fillRect.anchorMax = Vector2.one;
					if (direction == Direction.LeftToRight)
					{
						fill.fillOrigin = 0;
					}
					else if (direction == Direction.RightToLeft)
					{
						fill.fillOrigin = 1;
					}
					break;
				case Type.Filled360:
					fill.fillClockwise = direction == Direction.RightToLeft;
					break;
			}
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
			if (type != Type.Sliced)
			{
				fill.fillAmount = normalizedValue;
				return;
			}
			if (direction == Direction.LeftToRight)
			{
				fillRect.anchorMax = new Vector2(normalizedValue, fillRect.anchorMax.y);
			}
			else if (direction == Direction.RightToLeft)
			{
				fillRect.anchorMin = new Vector2(1f - normalizedValue, fillRect.anchorMin.y);
			}
			FixScale(NormalizedValue);
		}

		private void FixScale(float normalizedValue) // [recovered]
		{
			if (!fixSmallValueScale)
			{
				return;
			}
			Vector3 localScale;
			if (0.07f < normalizedValue)
			{
				if (fill.rectTransform.localScale.y == 1f)
				{
					return;
				}
				localScale = fill.rectTransform.localScale;
				localScale.y = 1f;
			}
			else
			{
				localScale = fill.rectTransform.localScale;
				localScale.y = normalizedValue.Remap(0f, 0.07f, 0.5f, 1f);
			}
			fill.rectTransform.localScale = localScale;
		}

		[ContextMenu("ShowNow")]
		public void ShowProgressBarNow() // [recovered]
		{
			DOTween.Kill(fillTweenId);
			gameObject.SetActive(true);
		}

		[ContextMenu("HideNow")]
		public void HideProgressBarNow() // [recovered]
		{
			DOTween.Kill(fillTweenId);
			gameObject.SetActive(false);
		}

		public void SetDirection(Direction direction) // [recovered]
		{
			this.direction = direction;
			TryInitialize();
		}

		public void SetType(Type type) // [recovered]
		{
			this.type = type;
			TryInitialize();
		}

		private void PopAnimation() // [recovered]
		{
			DOTween.Kill(fillAreaTweenId);
			DOTween.Sequence().SetId(fillAreaTweenId).SetUpdate(true)
				.Append(fillArea.DOScale(1.01f, 0.1f))
				.Join(fill.DOColor(highlightColor, 0.1f))
				.Append(fillArea.DOScale(1f, 0.2f))
				.Join(fill.DOColor(overrideColor ?? initialColor, 0.2f));
		}

		public void OverrideColor(Color color) // [recovered] (only stores; colour applied by next PopAnimation)
		{
			TryInitialize();
			overrideColor = color;
		}

		public void RemoveColorOverride() // [recovered]
		{
			TryInitialize();
			overrideColor = null;
		}

		private void OnDestroy() // [recovered]
		{
			DOTween.Kill(fillAreaTweenId);
			DOTween.Kill(fillTweenId);
		}
	}
}
