using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions;

public static class DOTweenExtensions
{
	public unsafe static Sequence DOPopup(UnityEngine.Transform transform, float scaleMultiplier, float duration)
	{
		//IL_0042: Expected VT, but got Ref
		//IL_009b: Expected VT, but got Ref
		if ((object)transform != null)
		{
			Vector3 localScale = transform.localScale;
			Sequence s = DOTween.Sequence();
			float duration2 = duration / 3f;
			float num = default;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(transform, (Vector3)(&num), duration2);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t = default;
			Sequence s2 = TweenSettingsExtensions.Append(s, t);
			float num2 = duration + duration;
			float duration3 = num2 / 3f;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(transform, (Vector3)(&num), duration3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t2 = default;
			return TweenSettingsExtensions.Append(s2, t2);
		}
		return (Sequence)(object)new NullReferenceException();
	}

	public unsafe static Sequence DOAppearAnimation(UnityEngine.Transform transform, float duration, float scaleMax = 1.05f, float delay = 0f)
	{
		//IL_0017: Invalid comparison between F4 and I4
		//IL_00aa: Expected VT, but got Ref
		Sequence sequence = DOTween.Sequence();
		if (delay > 0f)
		{
			Sequence sequence2 = TweenSettingsExtensions.AppendInterval(sequence, delay);
		}
		float duration2 = duration * 0.5f;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(transform, scaleMax, duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence sequence3 = TweenSettingsExtensions.Append(sequence, t);
		float duration3 = duration * 0.5f;
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(transform, (Vector3)(&obj), duration3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence4 = TweenSettingsExtensions.Append(sequence, t2);
		return sequence;
	}

	public unsafe static Sequence DOPopupAnimation(UnityEngine.Transform transform, float duration, float scaleMax = 1.1f, float delay = 0f)
	{
		//IL_0017: Invalid comparison between F4 and I4
		//IL_00b9: Expected VT, but got Ref
		Sequence sequence = DOTween.Sequence();
		if (delay > 0f)
		{
			Sequence sequence2 = TweenSettingsExtensions.AppendInterval(sequence, delay);
		}
		float duration2 = duration / 3f;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(transform, scaleMax, duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence sequence3 = TweenSettingsExtensions.Append(sequence, t);
		float num = duration + duration;
		float duration3 = num / 3f;
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(transform, (Vector3)(&obj), duration3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence4 = TweenSettingsExtensions.Append(sequence, t2);
		return sequence;
	}

	public unsafe static Sequence DOPopupGeneric(UnityEngine.Transform transform, float duration, float scaleMax = 1.1f, float scaleMin = 1f, float delay = 0f, float extremum01 = 0.333f)
	{
		//IL_0017: Invalid comparison between F4 and I4
		//IL_00b8: Expected VT, but got Ref
		Sequence sequence = DOTween.Sequence();
		float num = default;
		if (num > 0f)
		{
			Sequence sequence2 = TweenSettingsExtensions.AppendInterval(sequence, num);
		}
		object obj = default;
		float duration2 = duration * (float)obj;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(transform, scaleMax, duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence sequence3 = TweenSettingsExtensions.Append(sequence, t);
		float num2 = 1f - (float)obj;
		float duration3 = num2 * duration;
		object obj2 = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(transform, (Vector3)(&obj2), duration3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence4 = TweenSettingsExtensions.Append(sequence, t2);
		return sequence;
	}

	public unsafe static Sequence DOBlinkColor(Image image, Color blinkColor, float duration, Color? finalColor = null)
	{
		//IL_0102: Invalid comparison between VT and I4
		//IL_002f: Expected I, but got Obj
		//IL_0069: Expected VT, but got Ref
		//IL_00c2: Expected VT, but got Ref
		if ((Color)finalColor == (Color)(object)0)
		{
			if ((object)image == null)
			{
				return (Sequence)(object)new NullReferenceException();
			}
			nint num = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v97 @ r8_v6 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		}
		Sequence s = DOTween.Sequence();
		float duration2 = duration / 3f;
		object obj = default;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOColor(image, (Color)(&obj), duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		float num2 = duration + duration;
		float duration3 = num2 / 3f;
		TweenerCore<Color, Color, ColorOptions> tweenerCore2 = DOTweenModuleUI.DOColor(image, (Color)(&obj), duration3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		return TweenSettingsExtensions.Append(s2, t2);
	}
}
