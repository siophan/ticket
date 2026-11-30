using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView
{
	public class FlowVerticalLayoutGroup : LayoutGroup
	{
		public float spacing = 10f;

		// [recovered]
		public override void CalculateLayoutInputVertical()
		{
			int count = rectChildren.Count;
			float totalSpacing = (float)(count - 1) * spacing;
			Rect rect = rectTransform.rect;
			float childHeight = (count > 0) ? ((rect.height - totalSpacing) / (float)count) : 0f;
			float pos = 0f;
			for (int i = 0; i < rectChildren.Count; i++)
			{
				SetChildAlongAxis(rectChildren[i], 1, pos, childHeight);
				pos += childHeight + spacing;
			}
		}

		// [recovered]
		public override void SetLayoutHorizontal()
		{
			for (int i = 0; i < rectChildren.Count; i++)
			{
				Rect rect = rectTransform.rect;
				SetChildAlongAxis(rectChildren[i], 0, 0f, rect.width);
			}
		}

		// [recovered:inferred] body is a single virtual tail call; read as CalculateLayoutInputVertical()
		public override void SetLayoutVertical()
		{
			CalculateLayoutInputVertical();
		}
	}
}
