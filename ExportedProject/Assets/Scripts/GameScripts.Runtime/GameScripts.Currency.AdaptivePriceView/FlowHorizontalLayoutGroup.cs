using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView
{
	[ExecuteAlways]
	public class FlowHorizontalLayoutGroup : LayoutGroup
	{
		[SerializeField]
		private float paddingMultiplier = 1f;

		[SerializeField]
		private float spacing;

		[SerializeField]
		private float maxChildWidth = 50f;

		// [recovered]
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			ArrangeChildren();
		}

		// [recovered]
		public override void CalculateLayoutInputVertical()
		{
			ArrangeChildren();
		}

		// [recovered]
		public override void SetLayoutHorizontal()
		{
			ArrangeChildren();
		}

		// [recovered]
		public override void SetLayoutVertical()
		{
			ArrangeChildren();
		}

		// [recovered:inferred] child height along the vertical axis not visible in Cpp2IL; uses rect height minus vertical padding
		private void ArrangeChildren()
		{
			int count = rectChildren.Count;
			if (count == 0)
			{
				return;
			}
			float horizontalPadding = (float)m_Padding.horizontal * paddingMultiplier;
			float verticalPadding = (float)m_Padding.vertical * paddingMultiplier;
			float left = (float)m_Padding.left * paddingMultiplier;
			float top = (float)m_Padding.top * paddingMultiplier;
			float availableWidth = rectTransform.rect.width - horizontalPadding;
			float childHeight = rectTransform.rect.height - verticalPadding;
			float totalSpacing = (float)(count - 1) * spacing;
			float childWidth = maxChildWidth;
			float fitWidth = (availableWidth - totalSpacing) / (float)count;
			if (!(fitWidth > maxChildWidth))
			{
				childWidth = fitWidth;
			}
			float totalWidth = (float)count * childWidth + totalSpacing;
			if (availableWidth > totalWidth)
			{
				childWidth = maxChildWidth;
				float fitWidth2 = (availableWidth - totalSpacing) / (float)count;
				if (!(fitWidth2 > maxChildWidth))
				{
					childWidth = fitWidth2;
				}
			}
			float offset = (availableWidth - totalWidth) * 0.5f + left;
			for (int i = 0; i < count; i++)
			{
				float x = (childWidth + spacing) * (float)i + offset;
				RectTransform child = rectChildren[i];
				SetChildAlongAxis(child, 0, x, childWidth);
				SetChildAlongAxis(child, 1, top, childHeight);
			}
		}
	}
}
