using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView
{
	[ExecuteAlways]
	public class FitToChildrenSize : MonoBehaviour
	{
		private enum FitType
		{
			TopChildren,
			AllChildren,
			ContentSizeFitter
		}

		private enum OrientationType
		{
			Both,
			Horizontal,
			Vertical
		}

		[SerializeField]
		private FitType fitType;

		[SerializeField]
		private OrientationType orientation;

		[SerializeField]
		private List<RectTransform> childrenToIgnore = new List<RectTransform>();

		[SerializeField]
		private bool autoUpdate;

		private RectTransform rectTransform;

		private bool isInitialized;

		// [recovered]
		private void Awake()
		{
			TryInitialize();
		}

		// [recovered]
		private void TryInitialize()
		{
			if (!isInitialized)
			{
				isInitialized = true;
				rectTransform = GetComponent<RectTransform>();
			}
		}

		// [recovered]
		private void Update()
		{
			if (autoUpdate)
			{
				UpdateSize();
			}
		}

		// [recovered]
		public void UpdateSize()
		{
			TryInitialize();
			Action action;
			switch (fitType)
			{
			case FitType.TopChildren:
				action = UpdateSizeTopChildren;
				break;
			case FitType.AllChildren:
				action = UpdateSizeAllChildren;
				break;
			case FitType.ContentSizeFitter:
				action = UpdateSizeContentSizeFitter;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			action();
		}

		// [recovered]
		private void CalculateBounds(RectTransform[] children)
		{
			Vector3[] corners = new Vector3[4];
			float maxY = float.MinValue;
			float maxX = float.MinValue;
			float minY = float.MaxValue;
			float minX = float.MaxValue;
			for (int i = 0; i < children.Length; i++)
			{
				RectTransform child = children[i];
				if (childrenToIgnore.Contains(child))
				{
					continue;
				}
				child.GetWorldCorners(corners);
				for (int j = 0; j < corners.Length; j++)
				{
					Vector3 local = rectTransform.InverseTransformPoint(corners[j]);
					if (!(local.x > minX))
					{
						minX = local.x;
					}
					if (!(local.y > minY))
					{
						minY = local.y;
					}
					if (!(maxX > local.x))
					{
						maxX = local.x;
					}
					if (!(maxY > local.y))
					{
						maxY = local.y;
					}
				}
			}
			Vector2 size = new Vector2(maxX - minX, maxY - minY);
			switch (orientation)
			{
			case OrientationType.Both:
				rectTransform.sizeDelta = size;
				break;
			case OrientationType.Horizontal:
				rectTransform.sizeDelta = new Vector2(size.x, rectTransform.sizeDelta.y);
				break;
			case OrientationType.Vertical:
				rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, size.y);
				break;
			}
		}

		// [recovered]
		private void UpdateSizeTopChildren()
		{
			RectTransform[] children = new RectTransform[rectTransform.childCount];
			for (int i = 0; i < rectTransform.childCount; i++)
			{
				children[i] = rectTransform.GetChild(i) as RectTransform;
			}
			CalculateBounds(children);
		}

		// [recovered]
		private void UpdateSizeAllChildren()
		{
			RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
			CalculateBounds(componentsInChildren);
		}

		// [recovered]
		private void UpdateSizeContentSizeFitter()
		{
			ContentSizeFitter[] componentsInChildren = GetComponentsInChildren<ContentSizeFitter>();
			RectTransform[] children = new RectTransform[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				children[i] = componentsInChildren[i].GetComponent<RectTransform>();
			}
			CalculateBounds(children);
		}
	}
}
