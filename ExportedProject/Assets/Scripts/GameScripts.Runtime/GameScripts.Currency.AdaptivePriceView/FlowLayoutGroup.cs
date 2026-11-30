using System;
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
		private float spacing = 10f;

		// [recovered]
		protected override void OnEnable()
		{
			base.OnEnable();
			SetDirty();
		}

		// [recovered]
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			if (childSizing != ChildSizing.Flexible)
			{
				ArrangeChildrenSquare();
			}
			else
			{
				ArrangeChildrenFlexible();
			}
		}

		// [recovered:inferred] Cpp2IL lost the jump table; assumed to dispatch through ArrangeChildren()
		public override void CalculateLayoutInputVertical()
		{
			ArrangeChildren();
		}

		// [recovered:inferred] see CalculateLayoutInputVertical
		public override void SetLayoutHorizontal()
		{
			ArrangeChildren();
		}

		// [recovered:inferred] see CalculateLayoutInputVertical
		public override void SetLayoutVertical()
		{
			ArrangeChildren();
		}

		// [recovered:inferred] switch on childSizing, same as CalculateLayoutInputHorizontal
		private void ArrangeChildren()
		{
			if (childSizing != ChildSizing.Flexible)
			{
				ArrangeChildrenSquare();
			}
			else
			{
				ArrangeChildrenFlexible();
			}
		}

		// [recovered:inferred] grid math rebuilt from garbled float code: picks columns-first or rows-first grid (sqrt of aspect * count) with the larger cell area; last row centred
		private void ArrangeChildrenFlexible()
		{
			int count = rectChildren.Count;
			if (count == 0)
			{
				return;
			}
			Rect rect = rectTransform.rect;
			float width = rect.width - (float)m_Padding.horizontal;
			float height = rect.height - (float)m_Padding.vertical;
			int columnsA = (int)Math.Ceiling(Mathf.Sqrt(width / height * (float)count));
			int rowsA = (int)Math.Ceiling((double)count / (double)columnsA);
			float cellWidthA = (width - (float)(columnsA - 1) * spacing) / (float)columnsA;
			float cellHeightA = (height - (float)(rowsA - 1) * spacing) / (float)rowsA;
			int rowsB = (int)Math.Ceiling(Mathf.Sqrt(height / width * (float)count));
			int columnsB = (int)Math.Ceiling((double)count / (double)rowsB);
			float cellWidthB = (width - (float)(columnsB - 1) * spacing) / (float)columnsB;
			float cellHeightB = (height - (float)(rowsB - 1) * spacing) / (float)rowsB;
			int columns;
			int rows;
			float cellWidth;
			float cellHeight;
			if (!(cellHeightA * cellWidthA < cellHeightB * cellWidthB))
			{
				columns = columnsA;
				rows = rowsA;
				cellWidth = cellWidthA;
				cellHeight = cellHeightA;
			}
			else
			{
				columns = columnsB;
				rows = rowsB;
				cellWidth = cellWidthB;
				cellHeight = cellHeightB;
			}
			float totalHeight = (float)(rows - 1) * spacing + (float)rows * cellHeight;
			float totalWidth = (float)(columns - 1) * spacing + (float)columns * cellWidth;
			float offsetX = (width - totalWidth) * 0.5f + (float)m_Padding.left;
			float offsetY = (float)m_Padding.top + (height - totalHeight) * 0.5f;
			int lastRow = rows - 1;
			for (int i = 0; i < count; i++)
			{
				int row = i / columns;
				int column = i % columns;
				float x;
				int lastRowCount = count % columns;
				if (row == lastRow && lastRowCount != 0)
				{
					float lastRowWidth = (float)(lastRowCount - 1) * spacing + (float)lastRowCount * cellWidth;
					float lastOffsetX = (width - lastRowWidth) * 0.5f + (float)m_Padding.left;
					if (!(column < lastRowCount))
					{
						continue;
					}
					x = (cellWidth + spacing) * (float)column + lastOffsetX;
				}
				else
				{
					x = (cellWidth + spacing) * (float)column + offsetX;
				}
				float y = (cellHeight + spacing) * (float)row + offsetY;
				SetChildAlongAxis(rectChildren[i], 0, x, cellWidth);
				SetChildAlongAxis(rectChildren[i], 1, y, cellHeight);
			}
		}

		// [recovered:inferred] as ArrangeChildrenFlexible but square cells (min of cell width/height), picks the larger square
		private void ArrangeChildrenSquare()
		{
			int count = rectChildren.Count;
			if (count == 0)
			{
				return;
			}
			Rect rect = rectTransform.rect;
			float width = rect.width - (float)m_Padding.horizontal;
			float height = rect.height - (float)m_Padding.vertical;
			int columnsA = (int)Math.Ceiling(Mathf.Sqrt(width / height * (float)count));
			int rowsA = (int)Math.Ceiling((double)count / (double)columnsA);
			float sizeA = (height - (float)(rowsA - 1) * spacing) / (float)rowsA;
			float widthA = (width - (float)(columnsA - 1) * spacing) / (float)columnsA;
			if (!(sizeA > widthA))
			{
				widthA = sizeA;
			}
			sizeA = widthA;
			int rowsB = (int)Math.Ceiling(Mathf.Sqrt(height / width * (float)count));
			int columnsB = (int)Math.Ceiling((double)count / (double)rowsB);
			float sizeB = (height - (float)(rowsB - 1) * spacing) / (float)rowsB;
			float widthB = (width - (float)(columnsB - 1) * spacing) / (float)columnsB;
			if (!(sizeB > widthB))
			{
				widthB = sizeB;
			}
			sizeB = widthB;
			int columns = columnsB;
			int rows = rowsB;
			float cell = sizeB;
			if (!(sizeA < sizeB))
			{
				columns = columnsA;
				rows = rowsA;
				cell = sizeA;
			}
			float totalHeight = (float)(rows - 1) * spacing + (float)rows * cell;
			float totalWidth = (float)(columns - 1) * spacing + (float)columns * cell;
			float offsetX = (width - totalWidth) * 0.5f + (float)m_Padding.left;
			float offsetY = (float)m_Padding.top + (height - totalHeight) * 0.5f;
			int lastRow = rows - 1;
			for (int i = 0; i < count; i++)
			{
				int row = i / columns;
				int column = i % columns;
				if (row != lastRow)
				{
					float x = (cell + spacing) * (float)column + offsetX;
					float y = (cell + spacing) * (float)row + offsetY;
					SetChildAlongAxis(rectChildren[i], 0, x, cell);
					SetChildAlongAxis(rectChildren[i], 1, y, cell);
				}
				else
				{
					int lastRowCount = count % columns;
					if (lastRowCount == 0)
					{
						lastRowCount = columns;
					}
					float lastRowWidth = (float)(lastRowCount - 1) * spacing + (float)lastRowCount * cell;
					float lastOffsetX = (width - lastRowWidth) * 0.5f + (float)m_Padding.left;
					float x2 = (cell + spacing) * (float)column + lastOffsetX;
					float y2 = (cell + spacing) * (float)row + offsetY;
					if (column < lastRowCount)
					{
						SetChildAlongAxis(rectChildren[i], 0, x2, cell);
						SetChildAlongAxis(rectChildren[i], 1, y2, cell);
					}
				}
			}
		}
	}
}
