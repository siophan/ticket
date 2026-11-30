using UnityEngine;

namespace GameScripts.UI.Common
{
	public class ShrinkToFitParent : MonoBehaviour
	{
		[SerializeField]
		private float margin = 16f;

		private Vector3 authoredScale;

		private bool isAuthoredScaleKnown;

		private void OnEnable() // [recovered]
		{
			RememberAuthoredScale();
			RectTransform rectTransform = transform as RectTransform;
			Rect rect = rectTransform.rect;
			float width = authoredScale.x * rect.width;
			float height = authoredScale.y * rect.height;
			Rect parentRect = ((RectTransform)rectTransform.parent).rect;
			Vector2 available = parentRect.size - Vector2.one * (margin + margin);
			float scale = Mathf.Min(1f, available.x / width, available.y / height);
			rectTransform.localScale = authoredScale * scale;
		}

		private void RememberAuthoredScale() // [recovered]
		{
			if (!isAuthoredScaleKnown)
			{
				authoredScale = transform.localScale;
				isAuthoredScaleKnown = true;
			}
		}
	}
}
