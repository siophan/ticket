using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView;

public class FlowLayoutGroup : LayoutGroup
{
	public enum ChildSizing
	{
		Flexible,
		Square
	}

	private ChildSizing childSizing;

	private float spacing = 10f;

	protected override void OnEnable()
	{
		base.OnEnable();
		SetDirty();
	}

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

	public override void CalculateLayoutInputVertical()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 13 Invalid \"Jump target not found in method: 0x1805DE560\"");
		ArrangeChildrenFlexible();
	}

	public override void SetLayoutHorizontal()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 13 Invalid \"Jump target not found in method: 0x1805DE560\"");
		ArrangeChildrenFlexible();
	}

	public override void SetLayoutVertical()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 13 Invalid \"Jump target not found in method: 0x1805DE560\"");
		ArrangeChildrenFlexible();
	}

	private void ArrangeChildren()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 13 Invalid \"Jump target not found in method: 0x1805DE560\"");
		ArrangeChildrenFlexible();
	}

	private void ArrangeChildrenFlexible()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_00be: Invalid comparison between I4 and F8
		//IL_00e5: Expected F8, but got I4
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Expected Obj, but got Unknown
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Expected Obj, but got Unknown
		//IL_06e9: Invalid comparison between I4 and F8
		//IL_0114: Expected F8, but got I4
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		//IL_0340: Expected Obj, but got I4
		//IL_0363: Invalid comparison between F8 and I4
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected Obj, but got Unknown
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Expected Obj, but got Unknown
		List<RectTransform> list = base.m_RectChildren;
		if (list._size == 0)
		{
			return;
		}
		RectTransform rectTransform = base.rectTransform;
		Rect rect = rectTransform.rect;
		int horizontal = m_Padding.horizontal;
		object obj2 = default;
		object obj = obj2 - horizontal;
		int vertical = m_Padding.vertical;
		List<RectTransform> list2 = base.m_RectChildren;
		object obj3 = obj2 - vertical;
		object obj4 = obj / obj3;
		double num = (double)obj4 * (double)list2._size;
		double a;
		if (!(0.0 > num))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm6,xmm2\"");
			a = 0.0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			a = num;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num2 = Math.Ceiling(a);
		double a2 = (double)list2._size / num2;
		double num3 = Math.Ceiling(a2);
		object obj5 = obj3 / obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
		object obj6 = 0 * spacing;
		object obj7 = obj - obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
		double num4 = (double)obj7 / 0.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		object obj8 = 0 * spacing;
		object obj9 = obj3 - obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		double num5 = (double)obj9 / 0.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,r15d\"");
		double num6 = (double)obj5 * 0.0;
		double a3;
		if (!(0.0 > num6))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm6,xmm2\"");
			a3 = 0.0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			a3 = num6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num7 = Math.Ceiling(a3);
		double a4 = (double)list2._size / num7;
		double num8 = Math.Ceiling(a4);
		double num9 = num8 - 1.0;
		double num10 = num9 * (double)spacing;
		double num11 = (double)obj - num10;
		double num12 = num11 / num8;
		double num13 = num7 - 1.0;
		double num14 = num13 * (double)spacing;
		double num15 = num5 * num4;
		double num16 = (double)obj3 - num14;
		double num17 = num16 / num7;
		double num18 = num17 * num12;
		double num19;
		double num20;
		if (!(num15 < num18))
		{
			num19 = num2;
			num20 = num3;
		}
		else
		{
			num19 = num8;
			num5 = num17;
			num4 = num12;
			num20 = num7;
		}
		double num21 = num20 - 1.0;
		double num22 = num21 * (double)spacing;
		double num23 = num20 * num5;
		double num24 = num22 + num23;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm6,eax\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,r13d\"");
		object obj10 = 0 * spacing;
		double num25 = 0.0 * num4;
		double num26 = (double)obj10 + num25;
		int left = m_Padding.left;
		double num27 = (double)obj - num26;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm13,eax\"");
		double num28 = num27 * 0.5;
		int top = m_Padding.top;
		double num29 = (double)obj3 - num24;
		double num30 = num29 * 0.5;
		double num31 = (double)top + num30;
		if (list2._size <= 0)
		{
			return;
		}
		double num32 = num20 - 1.0;
		object obj11 = 0;
		RectTransform rect2 = default;
		float size = default;
		RectTransform rect3 = default;
		do
		{
			double num33 = (double)obj11 / num19;
			double num34 = (double)obj11 % num19;
			double num42;
			if (num33 == num32)
			{
				double num35 = (double)list2._size % num19;
				if (num35 != 0.0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm6,eax\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,edx\"");
					object obj12 = 0 * spacing;
					double num36 = 0.0 * num4;
					double num37 = (double)obj12 + num36;
					int left2 = m_Padding.left;
					double num38 = (double)obj - num37;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
					double num39 = num38 * 0.5;
					if (!(num34 < num35))
					{
						goto IL_04c7;
					}
					double num40 = num4 + (double)spacing;
					double num41 = num40 * num34;
					num42 = num41 + num39;
					goto IL_05aa;
				}
			}
			double num43 = num4 + (double)spacing;
			double num44 = num43 * num34;
			num42 = num44 + num28;
			goto IL_05aa;
			IL_04c7:
			obj11++;
			continue;
			IL_05aa:
			double num45 = num5 + (double)spacing;
			double num46 = num45 * num33;
			num30 = num46 + num31;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			SetChildAlongAxis(rect2, 0, (float)num42, size);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			SetChildAlongAxis(rect3, 1, (float)num30, size);
			goto IL_04c7;
		}
		while ((nint)obj11 < list2._size);
	}

	private void ArrangeChildrenSquare()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_00be: Invalid comparison between I4 and F8
		//IL_00e5: Expected F8, but got I4
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Expected Obj, but got Unknown
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Expected Obj, but got Unknown
		//IL_059f: Invalid comparison between I4 and F8
		//IL_0121: Expected F8, but got I4
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_030e: Expected Obj, but got I4
		//IL_03e7: Invalid comparison between F8 and I4
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Expected Obj, but got Unknown
		List<RectTransform> list = base.m_RectChildren;
		if (list._size == 0)
		{
			return;
		}
		RectTransform rectTransform = base.rectTransform;
		Rect rect = rectTransform.rect;
		int horizontal = m_Padding.horizontal;
		object obj2 = default;
		object obj = obj2 - horizontal;
		int vertical = m_Padding.vertical;
		List<RectTransform> list2 = base.m_RectChildren;
		object obj3 = obj2 - vertical;
		object obj4 = obj / obj3;
		double num = (double)obj4 * (double)list2._size;
		double a;
		if (!(0.0 > num))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm6,xmm2\"");
			a = 0.0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			a = num;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num2 = Math.Ceiling(a);
		double a2 = (double)list2._size / num2;
		double num3 = Math.Ceiling(a2);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
		object obj5 = 0 * spacing;
		object obj6 = obj3 - obj5;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
		double num4 = (double)obj6 / 0.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		object obj7 = 0 * spacing;
		object obj8 = obj - obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		double num5 = (double)obj8 / 0.0;
		if (!(num4 > num5))
		{
			num5 = num4;
		}
		object obj9 = obj3 / obj;
		double num6 = (double)obj9 * (double)list2._size;
		double a3;
		if (!(0.0 > num6))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm7,xmm2\"");
			a3 = 0.0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			a3 = num6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm7,xmm7\"");
		double num7 = Math.Ceiling(a3);
		double a4 = (double)list2._size / num7;
		double num8 = Math.Ceiling(a4);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
		object obj10 = 0 * spacing;
		object obj11 = obj3 - obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
		double num9 = (double)obj11 / 0.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		object obj12 = 0 * spacing;
		object obj13 = obj - obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		double num10 = (double)obj13 / 0.0;
		if (!(num9 > num10))
		{
			num10 = num9;
		}
		bool flag = num5 < num10;
		double num11 = num8;
		double num12 = num7;
		if (!flag)
		{
			num11 = num2;
			num12 = num3;
			num10 = num5;
		}
		double num13 = num12 - 1.0;
		double num14 = num13 * (double)spacing;
		double num15 = num12 * num10;
		double num16 = num14 + num15;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm6,eax\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,r13d\"");
		object obj14 = 0 * spacing;
		double num17 = 0.0 * num10;
		double num18 = (double)obj14 + num17;
		int left = m_Padding.left;
		double num19 = (double)obj - num18;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm12,eax\"");
		float num20 = (float)num19 * 0.5f;
		int top = m_Padding.top;
		double num21 = (double)obj3 - num16;
		double num22 = num21 * 0.5;
		double num23 = (double)top + num22;
		if (list2._size <= 0)
		{
			return;
		}
		double num24 = num12 - 1.0;
		object obj15 = 0;
		RectTransform rect2 = default;
		float size = default;
		RectTransform rect3 = default;
		RectTransform rect4 = default;
		RectTransform rect5 = default;
		do
		{
			double num25 = (double)obj15 / num11;
			double num26 = (double)obj15 % num11;
			if (num25 != num24)
			{
				double num27 = num10 + (double)spacing;
				double num28 = num10 + (double)spacing;
				double num29 = num27 * num26;
				double num30 = num29 + (double)num20;
				double num31 = num28 * num25;
				double num32 = num31 + num23;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				SetChildAlongAxis(rect2, 0, (float)num30, size);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				SetChildAlongAxis(rect3, 1, (float)num32, size);
			}
			else
			{
				double num33 = (double)list2._size % num11;
				bool flag2 = num33 == 0.0;
				double num34 = num11;
				if (!flag2)
				{
					num34 = num33;
				}
				double num35 = num34 - 1.0;
				double num36 = num35 * (double)spacing;
				double num37 = num34 * num10;
				double num38 = num36 + num37;
				int left2 = m_Padding.left;
				double num39 = (double)obj - num38;
				double num40 = num10 + (double)spacing;
				double num41 = num10 + (double)spacing;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,eax\"");
				double num42 = num39 * 0.5;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,r14d\"");
				double num43 = num40 * 0.0;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,esi\"");
				double num44 = num43 + num42;
				double num45 = num41 * 0.0;
				double num46 = num45 + num23;
				if (num26 < num34)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					SetChildAlongAxis(rect4, 0, (float)num44, size);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					SetChildAlongAxis(rect5, 1, (float)num46, size);
				}
			}
			obj15++;
		}
		while ((nint)obj15 < list2._size);
	}
}
