using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonImage : BaseButton
	{
		[Header("Settings")]
		[SerializeField]
		protected RectTransform baseRect;

		[SerializeField]
		private Vector2 scale = new Vector2(0.85f, 1.15f); // [recovered] ctor

		[SerializeField]
		private Image baseImage;

		[SerializeField]
		private Sprite pressedImage;

		[SerializeField]
		private Sprite inactiveImage;

		[SerializeField]
		private bool animateTextColor = true; // [recovered] ctor

		private Vector3 initialScale;

		private Sprite initialImage;

		[field: SerializeField]
		public TextMeshProUGUI Text { get; private set; }

		protected override void OnInitialize()
		{
			// [recovered] (base.OnInitialize inlined at the end)
			if (baseRect != null)
			{
				initialScale = baseRect.localScale;
			}
			initialImage = baseImage.sprite;
			base.OnInitialize();
		}

		protected override void OnDestroy()
		{
			// [recovered] (ISIL shows folded empty BaseButton.DoStateTransition = base.OnDestroy)
			base.OnDestroy();
			DOTween.Kill(this);
		}

		protected override void Down()
		{
			// [recovered]
			if (!gameObject.activeSelf)
			{
				return;
			}
			DOTween.Kill(this);
			if (baseRect != null)
			{
				baseRect.DOScale(scale.x, 0.2f).SetTarget(this);
			}
			if ((bool)pressedImage)
			{
				baseImage.sprite = pressedImage;
			}
		}

		protected override void Up()
		{
			// [recovered]
			if (!gameObject.activeSelf)
			{
				return;
			}
			DOTween.Kill(this);
			Sequence sequence = DOTween.Sequence().SetTarget(this);
			if (baseRect != null)
			{
				sequence.Append(baseRect.DOScale(scale.y, 0.1f));
			}
			baseImage.sprite = initialImage;
			if (baseRect != null)
			{
				sequence.Append(baseRect.DOScale(initialScale, 0.2f));
			}
		}

		protected override void FailedUp()
		{
			// [recovered]
			if (!gameObject.activeSelf)
			{
				return;
			}
			DOTween.Kill(this);
			if (baseRect != null)
			{
				baseRect.DOScale(initialScale, 0.2f).SetTarget(this);
			}
			baseImage.sprite = initialImage;
		}

		protected override void ToInteractive()
		{
			// [recovered]
			base.ToInteractive();
			baseImage.sprite = initialImage;
			if (animateTextColor && (bool)Text)
			{
				Text.color = new Color(1f, 1f, 1f, 1f);
			}
		}

		protected override void ToNonInteractive()
		{
			// [recovered]
			base.ToNonInteractive();
			baseImage.sprite = inactiveImage;
			if (animateTextColor && (bool)Text)
			{
				Text.color = new Color(1f, 0.2f, 0.2f, 1f);
			}
		}

		public void ScaleReset()
		{
			// [recovered]
			if (baseRect != null)
			{
				baseRect.DOScale(initialScale, 0.2f).SetTarget(this).SetUpdate(true);
			}
		}

		[ContextMenu("Activate")]
		public virtual void Activate()
		{
			// [recovered]
			ToInteractive();
		}

		[ContextMenu("Deactivate")]
		public virtual void Deactivate()
		{
			// [recovered]
			ToNonInteractive();
		}
	}
}
