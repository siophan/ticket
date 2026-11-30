using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common;

public class ScrollRectAdaptiveBackground : MonoBehaviour
{
	private RectTransform background;

	private float heightOffset;

	private ScrollRect scrollRect;

	private RectTransform scrollRectTransform;

	private void Awake()
	{
		ScrollRect component = GetComponent<ScrollRect>();
		scrollRect = component;
		RectTransform component2 = scrollRect.GetComponent<RectTransform>();
		scrollRectTransform = component2;
	}

	private void Update()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		ScrollRect scrollRect = this.scrollRect;
		Rect rect = scrollRect.m_Content.rect;
		Vector2 vector = default;
		object obj = vector - scrollRectTransform.rect.m_Height;
		if ((nint)obj > 0)
		{
		}
		Vector2 sizeDelta = background.sizeDelta;
		background.sizeDelta = vector;
	}

	private void LateUpdate()
	{
		ScrollRect scrollRect = this.scrollRect;
		Vector2 sizeDelta = background.sizeDelta;
		scrollRect.m_Viewport.sizeDelta = sizeDelta;
	}
}
