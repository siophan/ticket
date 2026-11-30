using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView
{
	[ExecuteInEditMode]
	public class StaticHorizontalLayoutGroup : MonoBehaviour
	{
		public float spacing;

		// [recovered]
		private void Update()
		{
			AlignChildren();
		}

		// [recovered:inferred] enumerator code garbled: sums child widths + spacing, then lays children out left-to-right centred on the parent
		private void AlignChildren()
		{
			float totalWidth = 0f;
			bool first = true;
			foreach (Transform child in base.transform)
			{
				RectTransform rectChild = child as RectTransform;
				if (rectChild != null)
				{
					if (!first)
					{
						totalWidth += spacing;
					}
					totalWidth += rectChild.rect.width;
					first = false;
				}
			}
			float x = (0f - totalWidth) * 0.5f;
			Vector2 center = new Vector2(0.5f, 0.5f);
			foreach (Transform child2 in base.transform)
			{
				RectTransform rectChild2 = child2 as RectTransform;
				if (rectChild2 != null)
				{
					rectChild2.anchorMin = center;
					rectChild2.anchorMax = center;
					rectChild2.pivot = center;
					float childWidth = rectChild2.rect.width;
					rectChild2.anchoredPosition = new Vector2(x + childWidth * 0.5f, 0f);
					x += rectChild2.rect.width + spacing;
				}
			}
		}
	}
}
