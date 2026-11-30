using System.Collections.Generic;
using UnityEngine;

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
		private List<RectTransform> childrenToIgnore;

		[SerializeField]
		private bool autoUpdate;

		private RectTransform rectTransform;

		private bool isInitialized;

		private void Awake()
		{
		}

		private void TryInitialize()
		{
		}

		private void Update()
		{
		}

		public void UpdateSize()
		{
		}

		private void CalculateBounds(RectTransform[] children)
		{
		}

		private void UpdateSizeTopChildren()
		{
		}

		private void UpdateSizeAllChildren()
		{
		}

		private void UpdateSizeContentSizeFitter()
		{
		}
	}
}
