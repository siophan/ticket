using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions;

public static class UIExtensions
{
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public ScrollRect scrollRect;

		internal void _003CSnapVerticallyAnimated_003Eb__0()
		{
			//IL_001d: Invalid comparison between I4 and F4
			float verticalNormalizedPosition = scrollRect.verticalNormalizedPosition;
			if (!(0f > verticalNormalizedPosition))
			{
				float verticalNormalizedPosition2 = scrollRect.verticalNormalizedPosition;
				if (!(verticalNormalizedPosition2 > 1f))
				{
					return;
				}
			}
			int num = DOTween.Kill(scrollRect);
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public ScrollRect scrollRect;

		internal void _003CSnapHorizontallyAnimated_003Eb__0()
		{
			//IL_001d: Invalid comparison between I4 and F4
			float verticalNormalizedPosition = scrollRect.verticalNormalizedPosition;
			if (!(0f > verticalNormalizedPosition))
			{
				float verticalNormalizedPosition2 = scrollRect.verticalNormalizedPosition;
				if (!(verticalNormalizedPosition2 > 1f))
				{
					return;
				}
			}
			int num = DOTween.Kill(scrollRect);
		}
	}

	public unsafe static Vector2 WorldToCanvasPosition(RectTransform canvas, Camera camera, Vector3 position)
	{
		//IL_00bb: Expected VT, but got Obj
		//IL_002a: Expected VT, but got Ref
		if ((object)camera != null)
		{
			object obj = default;
			Vector3 vector = camera.WorldToViewportPoint((Vector3)(&obj));
			if ((object)canvas != null)
			{
				Vector2 sizeDelta = canvas.sizeDelta;
				Vector2 sizeDelta2 = canvas.sizeDelta;
				Vector2 sizeDelta3 = canvas.sizeDelta;
				Vector2 pivot = canvas.pivot;
				Vector2 sizeDelta4 = canvas.sizeDelta;
				Vector2 pivot2 = canvas.pivot;
				Vector2 result = default;
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public unsafe static Vector2 WorldToCanvasPosition(Canvas canvas, RectTransform canvasRect, Camera worldCamera, Vector3 worldPosition)
	{
		//IL_0012: Expected VT, but got Ref
		//IL_00a8: Expected VT, but got Obj
		object obj = default;
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(worldCamera, (Vector3)(&obj));
		if ((object)canvas == null)
		{
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
		Camera cam = ((canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null);
		bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, cam, out var localPoint);
		return localPoint;
	}

	public unsafe static void SnapVerticallyNow(ScrollRect scrollRect, RectTransform target)
	{
		//IL_0037: Expected VT, but got Ref
		//IL_006c: Expected VT, but got Ref
		UnityEngine.Transform transform = scrollRect.transform;
		Vector3 position = scrollRect.m_Content.position;
		float num = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&num));
		UnityEngine.Transform transform2 = scrollRect.transform;
		Vector3 position2 = target.position;
		Vector3 vector2 = transform2.InverseTransformPoint((Vector3)(&num));
		Vector2 anchoredPosition = default;
		scrollRect.m_Content.anchoredPosition = anchoredPosition;
	}

	public unsafe static void SnapVerticallyAnimated(ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
	{
		//IL_0060: Expected VT, but got Ref
		//IL_009f: Expected VT, but got Ref
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals9.scrollRect = scrollRect;
		UnityEngine.Transform transform = CS_0024_003C_003E8__locals9.scrollRect.transform;
		ScrollRect scrollRect2 = CS_0024_003C_003E8__locals9.scrollRect;
		Vector3 position = scrollRect2.m_Content.position;
		float num = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&num));
		UnityEngine.Transform transform2 = CS_0024_003C_003E8__locals9.scrollRect.transform;
		Vector3 position2 = target.position;
		object obj = default;
		float endValue = (float)obj - transform2.InverseTransformPoint((Vector3)(&num)).y;
		int num2 = DOTween.Kill(CS_0024_003C_003E8__locals9.scrollRect);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		ScrollRect scrollRect3 = CS_0024_003C_003E8__locals9.scrollRect;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosY(scrollRect3.m_Content, endValue, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s = default;
		Tween t = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback tweenCallback = () =>
		{
			//IL_001d: Invalid comparison between I4 and F4
			float verticalNormalizedPosition = CS_0024_003C_003E8__locals9.scrollRect.verticalNormalizedPosition;
			if (!(0f > verticalNormalizedPosition))
			{
				float verticalNormalizedPosition2 = CS_0024_003C_003E8__locals9.scrollRect.verticalNormalizedPosition;
				if (!(verticalNormalizedPosition2 > 1f))
				{
					return;
				}
			}
			int num3 = DOTween.Kill(CS_0024_003C_003E8__locals9.scrollRect);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69800");
	}

	public unsafe static void SnapHorizontallyNow(ScrollRect scrollRect, RectTransform target)
	{
		//IL_0037: Expected VT, but got Ref
		//IL_006c: Expected VT, but got Ref
		UnityEngine.Transform transform = scrollRect.transform;
		Vector3 position = scrollRect.m_Content.position;
		float num = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&num));
		UnityEngine.Transform transform2 = scrollRect.transform;
		Vector3 position2 = target.position;
		Vector3 vector2 = transform2.InverseTransformPoint((Vector3)(&num));
		Vector2 anchoredPosition = default;
		scrollRect.m_Content.anchoredPosition = anchoredPosition;
	}

	public unsafe static void SnapHorizontallyAnimated(ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
	{
		//IL_0060: Expected VT, but got Ref
		//IL_009f: Expected VT, but got Ref
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals9.scrollRect = scrollRect;
		UnityEngine.Transform transform = CS_0024_003C_003E8__locals9.scrollRect.transform;
		ScrollRect scrollRect2 = CS_0024_003C_003E8__locals9.scrollRect;
		Vector3 position = scrollRect2.m_Content.position;
		float num = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&num));
		UnityEngine.Transform transform2 = CS_0024_003C_003E8__locals9.scrollRect.transform;
		Vector3 position2 = target.position;
		Vector3 vector2 = transform2.InverseTransformPoint((Vector3)(&num));
		float endValue = vector.x - vector2.x;
		int num2 = DOTween.Kill(CS_0024_003C_003E8__locals9.scrollRect);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		ScrollRect scrollRect3 = CS_0024_003C_003E8__locals9.scrollRect;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(scrollRect3.m_Content, endValue, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s = default;
		Tween t = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback tweenCallback = () =>
		{
			//IL_001d: Invalid comparison between I4 and F4
			float verticalNormalizedPosition = CS_0024_003C_003E8__locals9.scrollRect.verticalNormalizedPosition;
			if (!(0f > verticalNormalizedPosition))
			{
				float verticalNormalizedPosition2 = CS_0024_003C_003E8__locals9.scrollRect.verticalNormalizedPosition;
				if (!(verticalNormalizedPosition2 > 1f))
				{
					return;
				}
			}
			int num3 = DOTween.Kill(CS_0024_003C_003E8__locals9.scrollRect);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69800");
	}

	public unsafe static void SnapNow(ScrollRect scrollRect, RectTransform target)
	{
		//IL_0036: Expected VT, but got Ref
		//IL_006b: Expected VT, but got Ref
		UnityEngine.Transform transform = scrollRect.transform;
		Vector3 position = scrollRect.m_Content.position;
		object obj = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&obj));
		UnityEngine.Transform transform2 = scrollRect.transform;
		Vector3 position2 = target.position;
		object obj2 = default;
		Vector3 vector2 = transform2.InverseTransformPoint((Vector3)(&obj2));
		Vector2 anchoredPosition = default;
		scrollRect.m_Content.anchoredPosition = anchoredPosition;
	}

	public unsafe static void SnapAnimated(ScrollRect scrollRect, RectTransform target, float duration = 1f, Ease easing = Ease.Unset)
	{
		//IL_003b: Expected VT, but got Ref
		//IL_0070: Expected VT, but got Ref
		UnityEngine.Transform transform = scrollRect.transform;
		Vector3 position = scrollRect.m_Content.position;
		object obj = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&obj));
		UnityEngine.Transform transform2 = scrollRect.transform;
		Vector3 position2 = target.position;
		object obj2 = default;
		Vector3 vector2 = transform2.InverseTransformPoint((Vector3)(&obj2));
		int num = DOTween.Kill(scrollRect);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Vector2 endValue = default;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPos(scrollRect.m_Content, endValue, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s = default;
		Tween t = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
	}
}
