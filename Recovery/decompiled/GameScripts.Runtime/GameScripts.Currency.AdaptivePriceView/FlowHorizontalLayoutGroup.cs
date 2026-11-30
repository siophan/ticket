using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView;

public class FlowHorizontalLayoutGroup : LayoutGroup
{
	private float paddingMultiplier = 1f;

	private float spacing;

	private float maxChildWidth = 50f;

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		ArrangeChildren();
	}

	public override void CalculateLayoutInputVertical()
	{
		ArrangeChildren();
	}

	public override void SetLayoutHorizontal()
	{
		ArrangeChildren();
	}

	public override void SetLayoutVertical()
	{
		ArrangeChildren();
	}

	private void ArrangeChildren()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_0117: Expected Obj, but got I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected I4, but got Unknown
		//IL_014f: Invalid comparison between I4 and F4
		//IL_02a1: Invalid comparison between Obj and F4
		//IL_0306: Expected Obj, but got I4
		//IL_016b: Expected F4, but got I4
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected Obj, but got Unknown
		List<RectTransform> list = base.m_RectChildren;
		if (list._size == 0)
		{
			return;
		}
		int horizontal = m_Padding.horizontal;
		object obj = horizontal * paddingMultiplier;
		int vertical = m_Padding.vertical;
		int left = m_Padding.left;
		object obj2 = left * paddingMultiplier;
		int top = m_Padding.top;
		float pos = (float)top * paddingMultiplier;
		RectTransform rectTransform = base.rectTransform;
		Rect rect = rectTransform.rect;
		object obj4 = default;
		object obj3 = obj4 - obj;
		RectTransform rectTransform2 = base.rectTransform;
		Rect rect2 = rectTransform2.rect;
		List<RectTransform> list2 = base.m_RectChildren;
		float num = maxChildWidth;
		object obj5 = list2._size - 1;
		object obj6 = obj5 * spacing;
		object obj7 = obj3 - obj6;
		int num2 = obj7 / list2._size;
		if (!((float)num2 > maxChildWidth))
		{
			num = num2;
		}
		float num3 = (float)list2._size * num;
		float num4 = num3 + (float)obj6;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4))
		{
			num = maxChildWidth;
			object obj8 = obj3 - obj6;
			float num5 = (float)obj8 / (float)list2._size;
			if (!(num5 > maxChildWidth))
			{
				num = num5;
			}
		}
		float num6 = (float)obj3 - num4;
		float num7 = num6 * 0.5f;
		float num8 = num7 + (float)obj2;
		bool flag = list2._size <= 0;
		object obj9 = 0;
		if (!flag)
		{
			RectTransform rect3 = default;
			float size = default;
			do
			{
				float num9 = num + spacing;
				float num10 = num9 * (float)obj9;
				float pos2 = num10 + num8;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				SetChildAlongAxis(rect3, 0, pos2, size);
				SetChildAlongAxis(rect3, 1, pos, size);
				obj9++;
			}
			while ((nint)obj9 < list2._size);
		}
	}
}
