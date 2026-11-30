using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class CrosshairView : UIPanel
{
	private enum Mark
	{
		Dot,
		Hand,
		RefusedHand
	}

	private Graphic dot;

	private Graphic hand;

	private Color refusedHandColor;

	private float swapDuration;

	private float handGrowFrom;

	private Mark? shownMark;

	private Color? savedDotColor;

	private Color? savedHandColor;

	private Sequence swap;

	public void ShowDot()
	{
		ShowMark(Mark.Dot);
	}

	public void ShowHand()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 2 Invalid \"Jump target not found in method: 0x180633100\"");
	}

	public void ShowRefusedHand()
	{
		ShowMark(Mark.RefusedHand);
	}

	public void Hide()
	{
		HideRoot();
	}

	public void HideNow()
	{
		if (swap != null)
		{
			TweenExtensions.Kill(swap);
		}
		swap = null;
		HideRootNow();
	}

	private void OnDestroy()
	{
		if (swap != null)
		{
			TweenExtensions.Kill(swap);
		}
		swap = null;
	}

	private void ShowMark(Mark mark)
	{
		//IL_008d: Invalid comparison between VT and I4
		//IL_044c: Invalid comparison between VT and I4
		//IL_002f: Expected Obj, but got VT
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0074: Expected Obj, but got I4
		//IL_00bb: Expected I, but got Obj
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_0122: Expected VT, but got I
		//IL_0134: Expected VT, but got I
		//IL_015d: Expected I, but got Obj
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		//IL_01c4: Expected VT, but got I
		//IL_01d6: Expected VT, but got I
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected Obj, but got Unknown
		//IL_0435: Expected VT, but got I
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected Obj, but got Unknown
		//IL_027a: Expected VT, but got Obj
		//IL_02a2: Expected I, but got Obj
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Expected Obj, but got Unknown
		//IL_0346: Expected Obj, but got I4
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected Obj, but got Unknown
		//IL_0363: Expected I, but got Obj
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Expected Obj, but got Unknown
		//IL_03a7: Expected I, but got Obj
		//IL_03b7: Expected Obj, but got I
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected VT, but got Unknown
		if (base.IsVisible__BackingField)
		{
			object obj = (Nullable)shownMark >> 32;
			object obj2 = mark - obj;
			bool flag = obj2 == null;
			object obj3 = (Nullable)shownMark & flag;
			bool flag2 = obj3 == null;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				return;
			}
		}
		object obj6 = default;
		if ((Color)savedDotColor == (Color)(object)0)
		{
			Graphic graphic = dot;
			nint num = (nint)graphic;
			object obj5 = obj6 - 48;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v236 @ r8_v24 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
			object obj7 = obj6 - 48;
			object obj8 = obj6 - 32;
			object obj10 = default;
			object obj9 = obj10;
			_ = 0;
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-20]");
			Color? color = (Color?)(object)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-20]");
			savedDotColor = (Color?)(object)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-10]");
			_ = 0;
		}
		if ((Color)savedHandColor == (Color)(object)0)
		{
			Graphic graphic2 = hand;
			nint num2 = (nint)graphic2;
			object obj11 = obj6 - 48;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v288 @ r8_v21 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
			object obj12 = obj6 - 48;
			object obj13 = obj6 - 32;
			object obj14 = default;
			object obj9 = obj14;
			_ = 0;
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-20]");
			Color? color = (Color?)(object)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-20]");
			savedHandColor = (Color?)(object)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp-10]");
			_ = 0;
		}
		if (swap != null)
		{
			TweenExtensions.Kill(swap);
		}
		swap = null;
		Graphic graphic4;
		if (!base.IsVisible__BackingField)
		{
			Graphic graphic3 = dot;
			object obj15 = this + 120;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			object obj17 = default;
			object obj18 = default;
			if (mark == Mark.Dot)
			{
				object obj16 = obj17;
			}
			else
			{
				Color? color = (Color?)obj17;
				_ = 0;
				object obj16 = obj18;
				object obj9 = obj18;
			}
			nint num3 = (nint)graphic3;
			object obj19 = obj6 - 48;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v481 @ r8_v11 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
			graphic4 = hand;
			object obj22;
			object obj23;
			object obj24;
			if (mark == Mark.Hand)
			{
				object obj20 = this + 140;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			}
			else if (mark != Mark.RefusedHand)
			{
				object obj21 = this + 140;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
				obj22 = 0;
				obj23 = obj18;
				obj24 = obj18;
				goto IL_035b;
			}
			obj22 = obj18;
			obj23 = obj18;
			obj24 = obj18;
			goto IL_035b;
		}
		SwapTo(mark);
		goto IL_0405;
		IL_035b:
		nint num4 = (nint)graphic4;
		object obj25 = obj6 - 48;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v580 @ r8_v15 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		RectTransform rectTransform = hand.rectTransform;
		nint num5 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ rcx_v18 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj26 = 0;
		Vector3 localScale = (Vector3)(obj6 - 48);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ rcx_v19+14]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ rcx_v19+C]");
		_ = 0;
		rectTransform.localScale = localScale;
		goto IL_0405;
		IL_0405:
		_ = 0;
		object obj27 = obj6 + 16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DB90");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rsp+10]");
		shownMark = (Mark?)(object)0;
		ShowRoot();
	}

	private void RememberColors()
	{
		//IL_000b: Invalid comparison between VT and I4
		//IL_00c0: Invalid comparison between VT and I4
		//IL_0039: Expected I, but got Obj
		//IL_0058: Expected VT, but got I4
		//IL_006f: Expected VT, but got I4
		//IL_008b: Expected I, but got Obj
		//IL_00aa: Expected VT, but got I4
		if ((Color)savedDotColor == (Color)(object)0)
		{
			Graphic graphic = dot;
			nint num = (nint)graphic;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v73 @ r8_v7 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			savedDotColor = (Color?)(object)0;
			_ = 0;
			object obj2 = default;
			object obj = obj2;
			Color? color = (Color?)(object)0;
		}
		if ((Color)savedHandColor == (Color)(object)0)
		{
			Graphic graphic2 = hand;
			nint num2 = (nint)graphic2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v145 @ r8_v4 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			savedHandColor = (Color?)(object)0;
			_ = 0;
		}
	}

	private unsafe void PutInPlace(Mark mark)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0069: Expected I, but got Obj
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_010a: Expected Obj, but got I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_0117: Expected I, but got Obj
		//IL_0147: Expected VT, but got Ref
		Graphic graphic = dot;
		object obj = this + 120;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
		object obj4 = default;
		object obj5 = default;
		if (mark == Mark.Dot)
		{
			object obj3 = default;
			object obj2 = obj3;
		}
		else
		{
			object obj2 = obj4;
			obj5 = obj4;
		}
		nint num = (nint)graphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v99 @ r8_v3 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic2 = hand;
		object obj8;
		object obj9;
		object obj10;
		if (mark == Mark.Hand)
		{
			object obj6 = this + 140;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
		}
		else if (mark != Mark.RefusedHand)
		{
			object obj7 = this + 140;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			obj8 = obj4;
			obj9 = obj4;
			obj10 = 0;
			goto IL_010f;
		}
		obj8 = obj4;
		obj9 = obj4;
		obj10 = obj4;
		goto IL_010f;
		IL_010f:
		nint num2 = (nint)graphic2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v322 @ r8_v7 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		RectTransform rectTransform = hand.rectTransform;
		rectTransform.localScale = (Vector3)(&obj5);
	}

	private unsafe void SwapTo(Mark mark)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_01f8: Expected VT, but got Ref
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0242: Expected VT, but got Ref
		//IL_012b: Expected Obj, but got VT
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_018a: Expected VT, but got Ref
		Sequence s = DOTween.Sequence();
		object obj = this + 120;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
		object obj2;
		object obj4 = default;
		object obj5 = default;
		if (mark == Mark.Dot)
		{
			object obj3 = default;
			obj2 = obj3;
		}
		else
		{
			obj2 = obj4;
			obj5 = obj4;
		}
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor(dot, (Color)(&obj5), swapDuration);
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		switch (mark)
		{
		case Mark.Hand:
		{
			object obj7 = this + 140;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			obj5 = obj2;
			break;
		}
		case Mark.RefusedHand:
			obj5 = obj2;
			break;
		default:
		{
			object obj6 = this + 140;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			obj5 = obj4;
			break;
		}
		}
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOColor(hand, (Color)(&obj5), swapDuration);
		Sequence sequence = TweenSettingsExtensions.Join(s2, t2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		swap = sequence2;
		if (mark != Mark.Dot)
		{
			object obj8 = (Nullable)shownMark >> 32;
			bool flag = obj8 == null;
			object obj9 = (Nullable)shownMark & flag;
			if (obj9 != null)
			{
				RectTransform rectTransform = hand.rectTransform;
				rectTransform.localScale = (Vector3)(&obj5);
			}
			RectTransform rectTransform2 = hand.rectTransform;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(rectTransform2, 1f, swapDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t3 = default;
			Sequence sequence3 = TweenSettingsExtensions.Join(swap, t3);
		}
	}

	private unsafe Color GetDotColor(Mark mark)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0059: Expected native int or pointer, but got VT
		//IL_0042: Expected F4, but got Obj
		//IL_003d: Expected native int or pointer, but got VT
		object obj = this + 120;
		Color color = default;
		if (mark == Mark.Dot)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			object obj2 = default;
			((Color*)(nint)color)->r = (float)obj2;
			return color;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
		float r = default;
		((Color*)(nint)color)->r = r;
		return color;
	}

	private unsafe Color GetHandColor(Mark mark)
	{
		//IL_0009: Expected native int or pointer, but got VT
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_00a6: Expected native int or pointer, but got VT
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0050: Expected F4, but got Obj
		//IL_004b: Expected native int or pointer, but got VT
		//IL_0084: Expected F4, but got VT
		//IL_007f: Expected native int or pointer, but got VT
		Color color = default;
		((Color*)(nint)color)->r = 0f;
		switch (mark)
		{
		case Mark.Hand:
		{
			object obj2 = this + 140;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			object obj3 = default;
			((Color*)(nint)color)->r = (float)obj3;
			return color;
		}
		case Mark.RefusedHand:
			((Color*)(nint)color)->r = (float)refusedHandColor;
			return color;
		default:
		{
			object obj = this + 140;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			float r = default;
			((Color*)(nint)color)->r = r;
			return color;
		}
		}
	}

	private unsafe static Color Transparent(Color color)
	{
		//IL_000d: Expected native int or pointer, but got VT
		//IL_001f: Expected native int or pointer, but got VT
		//IL_0031: Expected native int or pointer, but got VT
		//IL_003f: Expected native int or pointer, but got VT
		Color color2 = default;
		((Color*)(nint)color2)->r = color.r;
		((Color*)(nint)color2)->g = color.g;
		((Color*)(nint)color2)->b = color.b;
		((Color*)(nint)color2)->a = 0f;
		return color2;
	}

	private void KillSwap()
	{
		if (swap != null)
		{
			TweenExtensions.Kill(swap);
		}
		swap = null;
	}

	public CrosshairView()
	{
		//IL_0012: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537F0]");
		refusedHandColor = (Color)0;
		swapDuration = 0.1f;
		handGrowFrom = 0.7f;
		base.fadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
