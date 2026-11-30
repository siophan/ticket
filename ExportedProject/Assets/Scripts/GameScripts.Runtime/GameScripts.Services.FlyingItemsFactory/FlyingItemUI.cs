using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Currency.AdaptivePriceView;
using GameScripts.Currency.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.UIService;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Services.FlyingItemsFactory
{
	public sealed class FlyingItemUI : FlyingItem, IInjectable
	{
		[Header("UI Settings")]
		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private AdaptivePriceView adaptivePriceView;

		[SerializeField]
		private bool showPriceIcons;

		[SerializeField]
		private Image icon;

		private IUIService uiFactory;

		private ICameraService cameraService;

		// [recovered]
		[Inject]
		private void Construct(IUIService uiFactory, ICameraService cameraService)
		{
			this.cameraService = cameraService;
			this.uiFactory = uiFactory;
		}

		// [recovered]
		private void Awake()
		{
			if (!this.canvasGroup && (bool)adaptivePriceView)
			{
				CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
				if ((object)canvasGroup == null)
				{
					canvasGroup = gameObject.AddComponent<CanvasGroup>();
				}
				this.canvasGroup = canvasGroup;
			}
		}

		// [recovered]
		protected override void SetText(string text)
		{
			if ((bool)textField)
			{
				textField.text = text;
				if ((bool)textField)
				{
					textField.gameObject.SetActive(true);
				}
				if ((bool)adaptivePriceView)
				{
					adaptivePriceView.gameObject.SetActive(false);
				}
			}
		}

		// [recovered]
		protected override void SetTextColor(Color color)
		{
			if ((bool)textField)
			{
				textField.color = color;
			}
			if ((bool)adaptivePriceView)
			{
				adaptivePriceView.SetTextColor(color);
			}
		}

		// [recovered]
		protected override void SetPrice(Price price)
		{
			if ((bool)adaptivePriceView)
			{
				if ((bool)textField)
				{
					textField.gameObject.SetActive(false);
				}
				adaptivePriceView.gameObject.SetActive(true);
				if (!showPriceIcons)
				{
					adaptivePriceView.FillNoIcon(price, "+");
				}
				else
				{
					adaptivePriceView.Fill(price, "+");
				}
				return;
			}
			base.SetPrice(price);
		}

		// [recovered]
		public override void SetIcon(Sprite icon)
		{
			if ((bool)this.icon)
			{
				this.icon.sprite = icon;
			}
		}

		// [recovered] (ease/update args of the generic DOTween setters were lost: inferred)
		public override void Play(Vector3 position)
		{
			if (!IsInSight(position))
			{
				Object.Destroy(gameObject);
				return;
			}
			transform.localPosition = WorldToCanvasPosition(position);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			if ((bool)canvasGroup)
			{
				canvasGroup.alpha = 1f;
			}
			Vector3 localPosition = transform.localPosition;
			float fadeDuration = (1f - fadingStartOffset) * duration;
			DOTween.Kill(transform);
			transform.DOLocalMove(localPosition + Vector3.up * moveUpDistance, duration)
				.SetTarget(transform)
				.SetEase(Ease.OutQuad)
				.SetUpdate(true);
			PlayFade(fadeDuration);
		}

		// [recovered] (ease/update args of the generic DOTween setters were lost: inferred)
		public override void Play(Vector3 fromPosition, Vector3 toPosition)
		{
			if (!IsInSight(fromPosition) || !IsInSight(toPosition))
			{
				Object.Destroy(gameObject);
				return;
			}
			transform.localPosition = WorldToCanvasPosition(fromPosition);
			Vector2 targetPosition = WorldToCanvasPosition(toPosition);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			if ((bool)canvasGroup)
			{
				canvasGroup.alpha = 1f;
			}
			float fadeDuration = (1f - fadingStartOffset) * duration;
			DOTween.Kill(transform);
			transform.DOLocalMove(targetPosition, duration)
				.SetTarget(transform)
				.SetEase(Ease.OutQuad)
				.SetUpdate(true);
			PlayFade(fadeDuration);
		}

		// [recovered] shared tail of both Play overloads (inlined twice in the original)
		private void PlayFade(float fadeDuration)
		{
			Sequence sequence = DOTween.Sequence()
				.SetTarget(transform)
				.SetUpdate(true);
			sequence.AppendInterval(fadingStartOffset * duration);
			Sequence s = sequence.Append(transform.DOScale(finalScale, fadeDuration).SetEase(Ease.InQuad));
			if ((bool)textField)
			{
				s.Join(textField.DOFade(0f, fadeDuration).SetEase(Ease.InQuad));
			}
			if ((bool)canvasGroup)
			{
				s.Join(canvasGroup.DOFade(0f, fadeDuration).SetEase(Ease.InQuad));
			}
			s.OnComplete(() => Object.Destroy(gameObject));
		}

		// [recovered]
		private bool IsInSight(Vector3 position)
		{
			if (cameraService == null || cameraService.MainCamera == null)
			{
				return false;
			}
			CameraAgent mainCamera = cameraService.MainCamera;
			return (object)mainCamera != null && mainCamera.CanSee(position);
		}

		// [recovered:inferred] the UI field read at +0x48 is unresolved; CanvasRectTransform is the canvas rect
		private Vector2 WorldToCanvasPosition(Vector3 position)
		{
			GameScripts.UI.Common.UI ui = uiFactory.UI;
			CameraAgent mainCamera = cameraService.MainCamera;
			return UIExtensions.WorldToCanvasPosition(ui.CanvasRectTransform, mainCamera.Camera, position);
		}
	}
}
