using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView
{
	[ExecuteAlways]
	public class FlowHorizontalLayoutGroup : LayoutGroup
	{
		[SerializeField]
		private float paddingMultiplier;

		[SerializeField]
		private float spacing;

		[SerializeField]
		private float maxChildWidth;

		public override void CalculateLayoutInputHorizontal()
		{
		}

		public override void CalculateLayoutInputVertical()
		{
		}

		public override void SetLayoutHorizontal()
		{
		}

		public override void SetLayoutVertical()
		{
		}

		private void ArrangeChildren()
		{
		}
	}
}
