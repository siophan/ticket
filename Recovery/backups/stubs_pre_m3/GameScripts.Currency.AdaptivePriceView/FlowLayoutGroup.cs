using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView
{
	[ExecuteAlways]
	public class FlowLayoutGroup : LayoutGroup
	{
		public enum ChildSizing
		{
			Flexible,
			Square
		}

		[SerializeField]
		private ChildSizing childSizing;

		[SerializeField]
		private float spacing;

		protected override void OnEnable()
		{
		}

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

		private void ArrangeChildrenFlexible()
		{
		}

		private void ArrangeChildrenSquare()
		{
		}
	}
}
