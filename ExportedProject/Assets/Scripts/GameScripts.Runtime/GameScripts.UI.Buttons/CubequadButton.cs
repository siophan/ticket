using System.Collections;
using DG.Tweening;
using GameScripts.Utilities.Extensions;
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
		private Vector2 scale = new Vector2(0.85f, 1.15f); // [recovered] ctor

		[SerializeField]
		protected MaskableGraphic[] images = new MaskableGraphic[0]; // [recovered] ctor

		[SerializeField]
		protected Color pressedColor = new Color(1f, 1f, 1f, 1f); // [recovered] ctor

		[SerializeField]
		protected Color inactiveColor = Color.gray; // [recovered] ctor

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

		// [recovered]
		public Color Color => initialColorsImages[0];

		// [recovered]
		public RectTransform BaseRect => baseRect;

		protected override void OnEnable()
		{
			// [recovered]
			base.OnEnable();
			PlayShake();
		}

		protected override void OnDisable()
		{
			// [recovered]
			base.OnDisable();
			StopShakeNow();
		}

		protected override void OnDestroy()
		{
			// [recovered] (ISIL names BaseButton.DoStateTransition: identical empty bodies are folded, this is base.OnDestroy)
			base.OnDestroy();
			StopAnimations();
		}

		protected override void OnInitialize()
		{
			// [recovered] (base.OnInitialize was inlined at the end)
			tweenId = GetEntityId().ToString();
			shakeTweenId = tweenId + "_shake";
			if (baseRect != null)
			{
				initialScale = baseRect.localScale;
				initialRotation = baseRect.localRotation;
			}
			InitializeColors();
			PlayShake();
			base.OnInitialize();
		}

		protected void InitializeColors()
		{
			// [recovered]
			initialColorsImages = new Color[images.Length];
			for (int i = 0; i < images.Length; i++)
			{
				initialColorsImages[i] = images[i].color;
			}
		}

		protected override void Down()
		{
			// [recovered]
			if (!gameObject.activeSelf)
			{
				return;
			}
			StopShake(animateScale: false);
			StartHoldToClick();
			DOTween.Kill(tweenId);
			if (baseRect != null)
			{
				baseRect.DOScale(initialScale * scale.x, 0.2f).SetId(tweenId).SetUpdate(true);
			}
			for (int i = 0; i < images.Length; i++)
			{
				images[i].DOColor(pressedColor, 0.2f).SetId(tweenId).SetUpdate(true);
			}
		}

		protected override void Up()
		{
			// [recovered]
			if (!gameObject.activeSelf)
			{
				return;
			}
			PlayShake();
			DOTween.Kill(tweenId);
			Sequence sequence = DOTween.Sequence().SetId(tweenId).SetUpdate(true);
			if (baseRect != null)
			{
				sequence.Append(baseRect.DOScale(initialScale * scale.y, 0.1f));
			}
			for (int i = 0; i < images.Length; i++)
			{
				sequence.Join(images[i].DOColor(initialColorsImages[i], 0.1f));
			}
			if (baseRect != null)
			{
				sequence.Append(baseRect.DOScale(initialScale, 0.2f));
			}
		}

		protected override void Release()
		{
			// [recovered]
			base.Release();
			StopHoldToClick();
		}

		protected override void FailedUp()
		{
			// [recovered]
			if (!gameObject.activeSelf || !isInteractive)
			{
				return;
			}
			PlayShake();
			StopHoldToClick();
			DOTween.Kill(tweenId);
			if (baseRect != null)
			{
				baseRect.DOScale(initialScale, 0.2f).SetId(tweenId).SetUpdate(true);
			}
			for (int i = 0; i < images.Length; i++)
			{
				images[i].DOColor(initialColorsImages[i], 0.2f).SetId(tweenId).SetUpdate(true);
			}
		}

		[ContextMenu("ToInteractive")]
		protected override void ToInteractive()
		{
			// [recovered]
			if (isInteractive)
			{
				return;
			}
			base.ToInteractive();
			if (!gameObject.activeInHierarchy)
			{
				for (int i = 0; i < images.Length; i++)
				{
					images[i].color = initialColorsImages[i];
				}
			}
			else
			{
				DOTween.Kill(tweenId);
				if (baseRect != null)
				{
					baseRect.DOScale(initialScale, 0.2f).SetId(tweenId).SetUpdate(true);
				}
				for (int i = 0; i < images.Length; i++)
				{
					images[i].DOColor(initialColorsImages[i], 0.2f).SetId(tweenId).SetUpdate(true);
				}
			}
			PlayShake();
		}

		[ContextMenu("ToNonInteractive")]
		protected override void ToNonInteractive()
		{
			// [recovered]
			if (!isInteractive)
			{
				return;
			}
			base.ToNonInteractive();
			if (!gameObject.activeInHierarchy)
			{
				for (int i = 0; i < images.Length; i++)
				{
					images[i].color = inactiveColor;
				}
			}
			else
			{
				DOTween.Kill(tweenId);
				if (baseRect != null)
				{
					baseRect.DOScale(initialScale, 0.2f).SetId(tweenId).SetUpdate(true);
				}
				for (int i = 0; i < images.Length; i++)
				{
					images[i].DOColor(inactiveColor, 0.2f).SetId(tweenId).SetUpdate(true);
				}
			}
			StopShake(animateScale: true);
			StopHoldToClick();
		}

		public virtual void Activate()
		{
			// [recovered]
			ToInteractive();
		}

		public virtual void Deactivate()
		{
			// [recovered]
			ToNonInteractive();
		}

		private void PlayShake()
		{
			// [recovered]
			if (!IsShakeEnabled)
			{
				return;
			}
			baseRect.localRotation = initialRotation;
			DOTween.Kill(shakeTweenId);
			DOTween.Sequence().SetId(shakeTweenId).SetLoops(-1, LoopType.Restart).SetUpdate(true)
				.AppendInterval(1f)
				.Append(baseRect.DOPunchRotation(new Vector3(0f, 0f, 5f), 0.8f, 7, 1f))
				.Join(baseRect.DOPunchScale(initialScale * 0.02f, 0.8f, 3, 1f))
				.AppendCallback(() =>
				{
					baseRect.localScale = initialScale;
					baseRect.localRotation = initialRotation;
				});
		}

		private void StopShake(bool animateScale)
		{
			// [recovered]
			if (!IsShakeEnabled)
			{
				return;
			}
			DOTween.Kill(shakeTweenId);
			Sequence sequence = DOTween.Sequence().SetId(shakeTweenId).SetUpdate(true)
				.Append(baseRect.DOLocalRotateQuaternion(initialRotation, 0.2f).SetEase(Ease.OutCubic));
			if (animateScale)
			{
				sequence.Join(baseRect.DOScale(initialScale, 0.2f).SetEase(Ease.OutCubic));
			}
		}

		private void StopShakeNow()
		{
			// [recovered]
			if (IsShakeEnabled)
			{
				DOTween.Kill(shakeTweenId);
				baseRect.localScale = initialScale;
				baseRect.localRotation = initialRotation;
			}
		}

		public void StopAnimations()
		{
			// [recovered]
			DOTween.Kill(tweenId);
			DOTween.Kill(shakeTweenId);
			StopHoldToClick();
		}

		private void StartHoldToClick()
		{
			// [recovered]
			if (!IsHoldToClickEnabled)
			{
				return;
			}
			if (this is CubequadButtonCurrency currencyButton)
			{
				if (!currencyButton.CanBeBought)
				{
					return;
				}
			}
			else if (this is CubequadButtonPrice priceButton && !priceButton.CanBeBought)
			{
				return;
			}
			StopHoldToClick();
			holdToClick = StartCoroutine(HoldToClick());

			IEnumerator HoldToClick()
			{
				int currentAutoClicksCount = 0;
				yield return new WaitForSecondsRealtime(0.3f);
				TryToInvokeUpEvent();
				while (true)
				{
					float delay = currentAutoClicksCount.Remap(0, 8, 0.2f, 0.05f);
					yield return new WaitForSecondsRealtime(Mathf.Clamp(delay, 0.05f, 0.2f));
					TryToInvokeUpEvent();
					currentAutoClicksCount++;
				}
			}

			void TryToInvokeUpEvent()
			{
				if (isHovered && !isDragged && isInteractive)
				{
					PointerUp();
					return;
				}
				StopHoldToClick();
			}
		}

		private void StopHoldToClick()
		{
			// [recovered]
			if (IsHoldToClickEnabled && holdToClick != null)
			{
				StopCoroutine(holdToClick);
				holdToClick = null;
			}
		}
	}
}
