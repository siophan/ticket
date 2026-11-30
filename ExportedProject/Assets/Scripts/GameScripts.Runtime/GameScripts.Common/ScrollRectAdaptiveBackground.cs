using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	[RequireComponent(typeof(ScrollRect))]
	[ExecuteInEditMode]
	public class ScrollRectAdaptiveBackground : MonoBehaviour
	{
		[SerializeField]
		private RectTransform background;

		[SerializeField]
		private float heightOffset;

		private ScrollRect scrollRect;

		private RectTransform scrollRectTransform;

		// [recovered]
		private void Awake()
		{
			scrollRect = GetComponent<ScrollRect>();
			scrollRectTransform = scrollRect.GetComponent<RectTransform>();
		}

		// [recovered:inferred] arithmetic garbled; background height = min(content height + offset, scroll rect height)
		private void Update()
		{
			float height = scrollRect.content.rect.height + heightOffset;
			float maxHeight = scrollRectTransform.rect.height;
			if (height - maxHeight > 0f)
			{
				height = maxHeight;
			}
			Vector2 sizeDelta = background.sizeDelta;
			background.sizeDelta = new Vector2(sizeDelta.x, height);
		}

		// [recovered]
		private void LateUpdate()
		{
			scrollRect.viewport.sizeDelta = background.sizeDelta;
		}
	}
}
