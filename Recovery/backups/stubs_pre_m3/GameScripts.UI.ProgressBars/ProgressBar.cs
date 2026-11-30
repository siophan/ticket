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
		private float fillDuration;

		[SerializeField]
		private Color highlightColor;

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

		public Type CurrentType => Type.Sliced;

		public Direction CurrentDirection => Direction.LeftToRight;

		public string Text
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void TryInitialize()
		{
		}

		public void UpdateFillAnimated(float normalizedValue)
		{
		}

		public void UpdateFillNow(float normalizedValue)
		{
		}

		private void FixScale(float normalizedValue)
		{
		}

		[ContextMenu("ShowNow")]
		public void ShowProgressBarNow()
		{
		}

		[ContextMenu("HideNow")]
		public void HideProgressBarNow()
		{
		}

		public void SetDirection(Direction direction)
		{
		}

		public void SetType(Type type)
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

		private void OnDestroy()
		{
		}
	}
}
