using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions
{
	public static class UIExtensions
	{
		// [recovered]
		public static Vector2 WorldToCanvasPosition(RectTransform canvas, Camera camera, Vector3 position)
		{
			Vector2 viewportPosition = camera.WorldToViewportPoint(position);
			return new Vector2(viewportPosition.x * canvas.sizeDelta.x - canvas.sizeDelta.x * canvas.pivot.x, viewportPosition.y * canvas.sizeDelta.y - canvas.sizeDelta.y * canvas.pivot.y);
		}

		// [recovered]
		public static Vector2 WorldToCanvasPosition(Canvas canvas, RectTransform canvasRect, Camera worldCamera, Vector3 worldPosition)
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(worldCamera, worldPosition);
			Camera cam = canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, cam, out Vector2 localPoint);
			return localPoint;
		}

		// [recovered]
		public static void SnapVerticallyNow(this ScrollRect scrollRect, RectTransform target)
		{
			Vector2 contentPosition = scrollRect.transform.InverseTransformPoint(scrollRect.content.position);
			Vector2 targetPosition = scrollRect.transform.InverseTransformPoint(target.position);
			scrollRect.content.anchoredPosition = new Vector2(0f, contentPosition.y - targetPosition.y);
		}

		// [recovered]
		public static void SnapVerticallyAnimated(this ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
		{
			Vector2 contentPosition = scrollRect.transform.InverseTransformPoint(scrollRect.content.position);
			Vector2 targetPosition = scrollRect.transform.InverseTransformPoint(target.position);
			float endValue = contentPosition.y - targetPosition.y;
			DOTween.Kill(scrollRect);
			DOTween.Sequence()
				.SetTarget(scrollRect)
				.Append(scrollRect.content.DOAnchorPosY(endValue, duration).SetEase(easing))
				.SetUpdate(true)
				.OnUpdate(delegate
				{
					if (scrollRect.verticalNormalizedPosition < 0f || scrollRect.verticalNormalizedPosition > 1f)
					{
						DOTween.Kill(scrollRect);
					}
				});
		}

		// [recovered]
		public static void SnapHorizontallyNow(this ScrollRect scrollRect, RectTransform target)
		{
			Vector2 contentPosition = scrollRect.transform.InverseTransformPoint(scrollRect.content.position);
			Vector2 targetPosition = scrollRect.transform.InverseTransformPoint(target.position);
			scrollRect.content.anchoredPosition = new Vector2(contentPosition.x - targetPosition.x, 0f);
		}

		// [recovered] the original's OnUpdate guard checks verticalNormalizedPosition here too
		public static void SnapHorizontallyAnimated(this ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
		{
			Vector2 contentPosition = scrollRect.transform.InverseTransformPoint(scrollRect.content.position);
			Vector2 targetPosition = scrollRect.transform.InverseTransformPoint(target.position);
			float endValue = contentPosition.x - targetPosition.x;
			DOTween.Kill(scrollRect);
			DOTween.Sequence()
				.SetTarget(scrollRect)
				.Append(scrollRect.content.DOAnchorPosX(endValue, duration).SetEase(easing))
				.SetUpdate(true)
				.OnUpdate(delegate
				{
					if (scrollRect.verticalNormalizedPosition < 0f || scrollRect.verticalNormalizedPosition > 1f)
					{
						DOTween.Kill(scrollRect);
					}
				});
		}

		// [recovered]
		public static void SnapNow(this ScrollRect scrollRect, RectTransform target)
		{
			scrollRect.content.anchoredPosition = (Vector2)scrollRect.transform.InverseTransformPoint(scrollRect.content.position) - (Vector2)scrollRect.transform.InverseTransformPoint(target.position);
		}

		// [recovered]
		public static void SnapAnimated(this ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
		{
			Vector2 endValue = (Vector2)scrollRect.transform.InverseTransformPoint(scrollRect.content.position) - (Vector2)scrollRect.transform.InverseTransformPoint(target.position);
			DOTween.Kill(scrollRect);
			DOTween.Sequence()
				.SetTarget(scrollRect)
				.Append(scrollRect.content.DOAnchorPos(endValue, duration).SetEase(easing))
				.SetUpdate(true);
		}
	}
}
