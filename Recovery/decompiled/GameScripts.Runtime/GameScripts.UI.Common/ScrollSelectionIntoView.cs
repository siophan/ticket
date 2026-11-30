using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class ScrollSelectionIntoView : MonoBehaviour
{
	private float margin = 24f;

	private float scrollDuration = 0.15f;

	private readonly Vector3[] corners = new Vector3[4];

	private ScrollRect scrollRect;

	private GameObject shown;

	private Tween scroll;

	private ScrollRect ScrollRect
	{
		get
		{
			if ((bool)scrollRect)
			{
				return scrollRect;
			}
			return scrollRect = GetComponent<ScrollRect>();
		}
	}

	private void LateUpdate()
	{
		//IL_0056: Expected I, but got Obj
		//IL_00cd: Expected Obj, but got I4
		//IL_00d2: Expected I, but got Obj
		//IL_0114: Expected Obj, but got I4
		//IL_0119: Expected I, but got Obj
		//IL_013f: Expected Obj, but got I4
		//IL_0144: Expected I, but got Obj
		//IL_0251: Expected Obj, but got I4
		//IL_025f: Expected I, but got Obj
		EventSystem current = EventSystem.current;
		GameObject gameObject;
		nint num;
		if ((bool)current)
		{
			EventSystem current2 = EventSystem.current;
			bool flag = (object)current2 == null;
			num = unchecked((nint)null);
			if (flag)
			{
				goto IL_01fc;
			}
			gameObject = current2.m_CurrentSelected;
		}
		else
		{
			gameObject = null;
		}
		if (!(gameObject != shown))
		{
			return;
		}
		shown = gameObject;
		if (!gameObject)
		{
			return;
		}
		bool flag2 = (object)gameObject == null;
		object obj = 0;
		num = unchecked((nint)null);
		NullReferenceException ex;
		if (!flag2)
		{
			Transform transform = gameObject.transform;
			ScrollRect scrollRect = ScrollRect;
			bool flag3 = (object)scrollRect == null;
			obj = 0;
			num = unchecked((nint)null);
			if (!flag3)
			{
				bool flag4 = (object)transform == null;
				obj = 0;
				num = unchecked((nint)null);
				if (!flag4)
				{
					if (!transform.IsChildOf(scrollRect.m_Content))
					{
						return;
					}
					Transform transform2 = gameObject.transform;
					bool flag5 = (object)transform2 == null;
					RectTransform target = null;
					if (!flag5)
					{
						bool flag6 = (object)transform2.GetType() != typeof(RectTransform);
						Transform transform3 = null;
						if (!flag6)
						{
							transform3 = transform2;
						}
						bool flag7 = (object)transform3 == null;
						target = (RectTransform)transform3;
						obj = 0;
						num = (nint)typeof(RectTransform);
						ex = (NullReferenceException)(object)transform2;
						if (flag7)
						{
							goto IL_0275;
						}
					}
					ScrollTo(target);
					return;
				}
			}
		}
		goto IL_01fc;
		IL_01fc:
		ex = new NullReferenceException();
		goto IL_0275;
		IL_0275:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private unsafe void ScrollTo(RectTransform target)
	{
		//IL_003c: Expected VT, but got Ref
		//IL_0057: Expected VT, but got Ref
		//IL_02fc: Expected I, but got Obj
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected F4, but got Unknown
		//IL_0331: Expected Obj, but got I
		//IL_033a: Invalid comparison between F4 and I4
		//IL_00e6: Expected F4, but got I4
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected Obj, but got Unknown
		//IL_03d0: Invalid comparison between F4 and I
		//IL_0359: Invalid comparison between F4 and Obj
		//IL_015e: Expected F4, but got I4
		//IL_0173: Expected F4, but got I
		//IL_01b9: Invalid comparison between I4 and F4
		//IL_01c8: Expected F4, but got I4
		//IL_01d1: Expected F4, but got I4
		//IL_023e: Expected I, but got Obj
		//IL_01fc: Invalid comparison between I4 and F4
		//IL_020e: Expected F4, but got I4
		ScrollRect scrollRect = ScrollRect;
		ScrollRect scrollRect2 = ScrollRect;
		target.GetWorldCorners(corners);
		Vector3 vector2 = default;
		Vector3 vector = scrollRect.m_Viewport.InverseTransformPoint((Vector3)(&vector2));
		Vector3 vector3 = scrollRect.m_Viewport.InverseTransformPoint((Vector3)(&vector2));
		Rect rect = scrollRect.m_Viewport.rect;
		object obj2 = default;
		object obj = obj2 + obj2;
		float num = (float)obj - margin;
		float num3;
		if (!(vector3.y > num))
		{
			float num2 = (float)obj2 + margin;
			bool flag = !(num2 > vector.y);
			num3 = 0f;
			if (!flag)
			{
				float num4 = (float)obj2 + margin;
				num3 = num4 - vector.y;
			}
		}
		else
		{
			object obj3 = obj2 + obj2;
			float num5 = (float)obj3 - margin;
			num3 = num5 - vector3.y;
		}
		nint num6 = (nint)typeof(Mathf);
		float num7 = 0f - num3;
		float num8 = num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float num9 = num8 & 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rax_v17 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj4 = 0;
		if (num9 < 0f)
		{
			num9 = 0f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj5 = num7 & 0;
		float num10 = num9 * 1E-06f;
		float num11 = num10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rcx_v11+4]");
		if (num11 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rcx_v11+4]");
			num10 = 0f;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
		{
			return;
		}
		Vector2 anchoredPosition = scrollRect2.m_Content.anchoredPosition;
		Rect rect2 = scrollRect2.m_Content.rect;
		object obj6 = default;
		float num12 = (float)obj6 + num3;
		bool flag2 = 0f > num12;
		float num13 = 0f;
		float num14 = 0f;
		if (!flag2)
		{
			num14 = rect2.m_Height - (float)obj2;
			bool flag3 = !(0f < num14);
			num13 = 0f;
			if (!flag3)
			{
				num13 = num14;
			}
			if (num13 > num12)
			{
				num13 = num12;
			}
		}
		ScrollRect scrollRect3 = ScrollRect;
		nint num15 = (nint)scrollRect3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v571 @ rdx_v13 (Il2CppClass<UnityEngine.UI.ScrollRect>)+3E0] (should have been resolved before IL gen)");
		if (scroll != null)
		{
			TweenExtensions.Kill(scroll);
		}
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosY(scrollRect2.m_Content, num13, scrollDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		scroll = tween;
	}
}
