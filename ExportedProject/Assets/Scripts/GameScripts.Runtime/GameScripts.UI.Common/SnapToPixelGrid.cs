using UnityEngine;

namespace GameScripts.UI.Common
{
	public class SnapToPixelGrid : MonoBehaviour
	{
		private RectTransform rectTransform;

		private Canvas rootCanvas;

		private Vector2 authoredOffsetMin;

		private Vector2 authoredOffsetMax;

		private bool isAuthoredOffsetKnown;

		private Vector2 snappedPixelMin;

		private Vector2 snappedPixelMax;

		private RectTransform RectTransform // [recovered]
		{
			get
			{
				if ((bool)rectTransform)
				{
					return rectTransform;
				}
				return rectTransform = transform as RectTransform;
			}
		}

		private void OnEnable() // [recovered]
		{
			RememberAuthoredOffsets();
			FindRootCanvas();
			Snap();
		}

		private void OnDisable() // [recovered]
		{
			RectTransform.offsetMin = authoredOffsetMin;
			RectTransform.offsetMax = authoredOffsetMax;
			snappedPixelMax = new Vector2(float.NaN, float.NaN);
			snappedPixelMin = new Vector2(float.NaN, float.NaN);
		}

		private void OnTransformParentChanged() // [recovered]
		{
			FindRootCanvas();
		}

		private void LateUpdate() // [recovered]
		{
			Snap();
		}

		private void Snap() // [recovered]
		{
			if (rootCanvas == null)
			{
				return;
			}
			if (rootCanvas.renderMode == RenderMode.WorldSpace)
			{
				return;
			}
			RectTransform parent = RectTransform.parent as RectTransform;
			Rect rect = parent.rect;
			Vector2 anchorMin = RectTransform.anchorMin;
			Vector2 localMin = new Vector2(anchorMin.x * rect.width + rect.x + authoredOffsetMin.x, anchorMin.y * rect.height + rect.y + authoredOffsetMin.y);
			Vector2 anchorMax = RectTransform.anchorMax;
			Vector2 localMax = new Vector2(anchorMax.x * rect.width + rect.x + authoredOffsetMax.x, anchorMax.y * rect.height + rect.y + authoredOffsetMax.y);
			Vector2 pixelMin = ToCanvasPixels(parent, localMin);
			Vector2 pixelMax = ToCanvasPixels(parent, localMax);
			if (pixelMin == snappedPixelMin && pixelMax == snappedPixelMax)
			{
				return;
			}
			Vector2 pixelSize = pixelMax - pixelMin;
			if (pixelSize.x < 1f || pixelSize.y < 1f)
			{
				return;
			}
			Vector2 localSize = localMax - localMin;
			snappedPixelMin = pixelMin;
			snappedPixelMax = pixelMax;
			float scaleX = localSize.x / pixelSize.x;
			float scaleY = localSize.y / pixelSize.y;
			Vector2 deltaMin = Round(pixelMin) - pixelMin;
			RectTransform.offsetMin = new Vector2(deltaMin.x * scaleX + authoredOffsetMin.x, deltaMin.y * scaleY + authoredOffsetMin.y);
			Vector2 deltaMax = Round(pixelMax) - pixelMax;
			RectTransform.offsetMax = new Vector2(deltaMax.x * scaleX + authoredOffsetMax.x, deltaMax.y * scaleY + authoredOffsetMax.y);
		}

		private Vector2 ToCanvasPixels(Transform space, Vector2 point) // [recovered]
		{
			RectTransform canvasRect = rootCanvas.transform as RectTransform;
			Vector3 p = new Vector3(point.x, point.y, 0f);
			Transform t = space;
			while (t != canvasRect && t != null)
			{
				Vector3 localPosition = t.localPosition;
				Quaternion localRotation = t.localRotation;
				Vector3 localScale = t.localScale;
				p = localPosition + localRotation * Vector3.Scale(localScale, p);
				t = t.parent;
			}
			Rect rect = canvasRect.rect;
			float scaleFactor = rootCanvas.scaleFactor;
			return new Vector2((p.x - rect.x) * scaleFactor, (p.y - rect.y) * scaleFactor);
		}

		private void FindRootCanvas() // [recovered]
		{
			Canvas componentInParent = GetComponentInParent<Canvas>();
			rootCanvas = componentInParent != null ? componentInParent.rootCanvas : null;
			snappedPixelMax = new Vector2(float.NaN, float.NaN);
			snappedPixelMin = new Vector2(float.NaN, float.NaN);
		}

		private void RememberAuthoredOffsets() // [recovered]
		{
			if (!isAuthoredOffsetKnown)
			{
				authoredOffsetMin = RectTransform.offsetMin;
				authoredOffsetMax = RectTransform.offsetMax;
				isAuthoredOffsetKnown = true;
			}
		}

		private static Vector2 Round(Vector2 value) // [recovered]
		{
			return new Vector2(Mathf.Round(value.x), Mathf.Round(value.y));
		}
	}
}
