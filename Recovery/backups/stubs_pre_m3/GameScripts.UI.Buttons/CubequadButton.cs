using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public class CubequadButton : BaseButton
	{
		[Header("Settings")]
		[SerializeField]
		protected RectTransform baseRect;

		[SerializeField]
		private Vector2 scale;

		[SerializeField]
		protected MaskableGraphic[] images;

		[SerializeField]
		protected Color pressedColor;

		[SerializeField]
		protected Color inactiveColor;

		private Vector3 initialScale;

		private Quaternion initialRotation;

		protected Color[] initialColorsImages;

		private Coroutine holdToClick;

		private string tweenId;

		private string shakeTweenId;

		[field: SerializeField]
		public TextMeshProUGUI Text { get; private set; }

		[field: SerializeField]
		public bool IsShakeEnabled { get; private set; }

		[field: SerializeField]
		public bool IsHoldToClickEnabled { get; private set; }

		public Color Color => default;

		public RectTransform BaseRect => null;

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnInitialize()
		{
		}

		protected void InitializeColors()
		{
		}

		protected override void Down()
		{
		}

		protected override void Up()
		{
		}

		protected override void Release()
		{
		}

		protected override void FailedUp()
		{
		}

		[ContextMenu("ToInteractive")]
		protected override void ToInteractive()
		{
		}

		[ContextMenu("ToNonInteractive")]
		protected override void ToNonInteractive()
		{
		}

		public virtual void Activate()
		{
		}

		public virtual void Deactivate()
		{
		}

		private void PlayShake()
		{
		}

		private void StopShake(bool animateScale)
		{
		}

		private void StopShakeNow()
		{
		}

		public void StopAnimations()
		{
		}

		private void StartHoldToClick()
		{
		}

		private void StopHoldToClick()
		{
		}
	}
}
