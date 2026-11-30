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

		private RectTransform RectTransform => null;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnTransformParentChanged()
		{
		}

		private void LateUpdate()
		{
		}

		private void Snap()
		{
		}

		private Vector2 ToCanvasPixels(Transform space, Vector2 point)
		{
			return default;
		}

		private void FindRootCanvas()
		{
		}

		private void RememberAuthoredOffsets()
		{
		}

		private static Vector2 Round(Vector2 value)
		{
			return default;
		}
	}
}
