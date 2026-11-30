using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollRectAdaptHeight : MonoBehaviour
	{
		private ScrollRect scrollRect;

		private RectTransform rectTransform;

		private RectTransform parentRectTransform;

		// [recovered]
		private void Start()
		{
			scrollRect = GetComponent<ScrollRect>();
			rectTransform = scrollRect.GetComponent<RectTransform>();
			parentRectTransform = rectTransform.parent.GetComponent<RectTransform>();
		}

		// [recovered] height = min(content height, parent height)
		private void Update()
		{
			float contentHeight = scrollRect.content.rect.height;
			float parentHeight = parentRectTransform.rect.height;
			float height = contentHeight < parentHeight ? contentHeight : parentHeight;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			rectTransform.sizeDelta = new Vector2(sizeDelta.x, height);
		}
	}
}
