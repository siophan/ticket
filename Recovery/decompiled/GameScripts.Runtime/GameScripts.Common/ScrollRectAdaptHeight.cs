using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common;

public class ScrollRectAdaptHeight : MonoBehaviour
{
	private ScrollRect scrollRect;

	private RectTransform rectTransform;

	private RectTransform parentRectTransform;

	private void Start()
	{
		ScrollRect component = GetComponent<ScrollRect>();
		scrollRect = component;
		RectTransform component2 = scrollRect.GetComponent<RectTransform>();
		rectTransform = component2;
		Transform parent = rectTransform.parent;
		RectTransform component3 = parent.GetComponent<RectTransform>();
		parentRectTransform = component3;
	}

	private void Update()
	{
		ScrollRect scrollRect = this.scrollRect;
		Rect rect = scrollRect.m_Content.rect;
		ScrollRect scrollRect2 = this.scrollRect;
		Rect rect2 = scrollRect2.m_Content.rect;
		Rect rect3 = parentRectTransform.rect;
		if (!(rect2.m_Height < rect3.m_Height))
		{
			Rect rect4 = parentRectTransform.rect;
		}
		Vector2 sizeDelta = rectTransform.sizeDelta;
		Rect rect5 = parentRectTransform.rect;
		Vector2 sizeDelta2 = default;
		rectTransform.sizeDelta = sizeDelta2;
	}
}
