using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView;

public class FlowVerticalLayoutGroup : LayoutGroup
{
	public float spacing = 10f;

	public override void CalculateLayoutInputVertical()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_013f: Expected Obj, but got I4
		//IL_0148: Expected F4, but got I4
		//IL_0151: Expected Obj, but got I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected I4, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		List<RectTransform> list = base.m_RectChildren;
		object obj = list._size - 1;
		object obj2 = obj * spacing;
		RectTransform rectTransform = base.rectTransform;
		Rect rect = rectTransform.rect;
		List<RectTransform> list2 = base.m_RectChildren;
		int num;
		if (list2._size > 0)
		{
			object obj4 = default;
			object obj3 = obj4 - obj2;
			num = obj3 / list2._size;
		}
		else
		{
			num = 0;
		}
		object obj5 = 0;
		float num2 = 0f;
		object obj6 = 0;
		List<RectTransform> list3 = list2;
		RectTransform rect2 = default;
		float size = default;
		while ((nint)obj6 < list3._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			SetChildAlongAxis(rect2, 1, num2, size);
			list2 = base.m_RectChildren;
			obj5++;
			object obj7 = num + spacing;
			num2 += (float)obj7;
			obj6 = obj5;
			list3 = base.m_RectChildren;
		}
	}

	public override void SetLayoutHorizontal()
	{
		//IL_00a3: Expected Obj, but got I4
		//IL_00ac: Expected Obj, but got I4
		//IL_00b5: Expected Obj, but got I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_007d: Expected Obj, but got I4
		List<RectTransform> list = base.m_RectChildren;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		RectTransform rect2 = default;
		float size = default;
		while ((nint)obj3 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			RectTransform rectTransform = base.rectTransform;
			Rect rect = rectTransform.rect;
			if (obj2 == null)
			{
				obj2 = 1;
			}
			SetChildAlongAxis(rect2, 0, 0f, size);
			list = base.m_RectChildren;
			obj++;
			obj3 = obj;
		}
	}

	public override void SetLayoutVertical()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.Currency.AdaptivePriceView.FlowVerticalLayoutGroup>)+320]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.Currency.AdaptivePriceView.FlowVerticalLayoutGroup>)+328]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
