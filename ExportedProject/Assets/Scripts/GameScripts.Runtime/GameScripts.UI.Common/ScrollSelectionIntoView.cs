using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollSelectionIntoView : MonoBehaviour
	{
		[SerializeField]
		private float margin = 24f;

		[SerializeField]
		[Unit(Units.Second)]
		private float scrollDuration = 0.15f;

		private readonly Vector3[] corners = new Vector3[4];

		private ScrollRect scrollRect;

		private GameObject shown;

		private Tween scroll;

		private ScrollRect ScrollRect // [recovered]
		{
			get
			{
				if ((bool)scrollRect)
				{
					return scrollRect;
				}
				return scrollRect = GetComponent<ScrollRect>();
			}
		}

		private void LateUpdate() // [recovered]
		{
			GameObject selected = (bool)EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
			if (selected == shown)
			{
				return;
			}
			shown = selected;
			if ((bool)selected && selected.transform.IsChildOf(ScrollRect.content))
			{
				ScrollTo((RectTransform)selected.transform);
			}
		}

		private void ScrollTo(RectTransform target) // [recovered]
		{
			RectTransform viewport = ScrollRect.viewport;
			RectTransform content = ScrollRect.content;
			target.GetWorldCorners(corners);
			float bottom = viewport.InverseTransformPoint(corners[0]).y;
			float top = viewport.InverseTransformPoint(corners[2]).y;
			Rect viewRect = viewport.rect;
			float delta = 0f;
			if (top > viewRect.yMax - margin)
			{
				delta = viewRect.yMax - margin - top;
			}
			else if (viewRect.y + margin > bottom)
			{
				delta = viewRect.y + margin - bottom;
			}
			if (Mathf.Approximately(delta, 0f))
			{
				return;
			}
			float targetY = content.anchoredPosition.y + delta;
			float y = Mathf.Clamp(targetY, 0f, Mathf.Max(0f, content.rect.height - viewRect.height));
			ScrollRect.StopMovement();
			if (scroll != null)
			{
				scroll.Kill();
			}
			scroll = content.DOAnchorPosY(y, scrollDuration).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
		}
	}
}
