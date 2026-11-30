using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions
{
	public static class UIExtensions
	{
		public static Vector2 WorldToCanvasPosition(RectTransform canvas, Camera camera, Vector3 position)
		{
			return default;
		}

		public static Vector2 WorldToCanvasPosition(Canvas canvas, RectTransform canvasRect, Camera worldCamera, Vector3 worldPosition)
		{
			return default;
		}

		public static void SnapVerticallyNow(this ScrollRect scrollRect, RectTransform target)
		{
		}

		public static void SnapVerticallyAnimated(this ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
		{
		}

		public static void SnapHorizontallyNow(this ScrollRect scrollRect, RectTransform target)
		{
		}

		public static void SnapHorizontallyAnimated(this ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
		{
		}

		public static void SnapNow(this ScrollRect scrollRect, RectTransform target)
		{
		}

		public static void SnapAnimated(this ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
		{
		}
	}
}
