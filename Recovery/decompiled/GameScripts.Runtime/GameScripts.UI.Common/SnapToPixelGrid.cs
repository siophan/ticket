using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.UI.Common;

public class SnapToPixelGrid : MonoBehaviour
{
	private RectTransform rectTransform;

	private Canvas rootCanvas;

	private Vector2 authoredOffsetMin;

	private Vector2 authoredOffsetMax;

	private bool isAuthoredOffsetKnown;

	private Vector2 snappedPixelMin;

	private Vector2 snappedPixelMax;

	private RectTransform RectTransform
	{
		get
		{
			if ((bool)rectTransform)
			{
				return rectTransform;
			}
			Transform transform = base.transform;
			bool flag = (object)transform == null;
			RectTransform result = null;
			if (!flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag2)
				{
					transform2 = transform;
				}
				bool flag3 = (object)transform2 == null;
				result = (RectTransform)transform2;
				if (flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					RectTransform result2 = default;
					return result2;
				}
			}
			rectTransform = result;
			return result;
		}
	}

	private void OnEnable()
	{
		if (!isAuthoredOffsetKnown)
		{
			RectTransform rectTransform = RectTransform;
			Vector2 offsetMin = rectTransform.offsetMin;
			authoredOffsetMin = offsetMin;
			RectTransform rectTransform2 = RectTransform;
			Vector2 offsetMax = rectTransform2.offsetMax;
			authoredOffsetMax = offsetMax;
			isAuthoredOffsetKnown = true;
		}
		FindRootCanvas();
		Snap();
	}

	private void OnDisable()
	{
		//IL_0043: Expected VT, but got I4
		//IL_0054: Expected VT, but got I4
		RectTransform rectTransform = RectTransform;
		Vector2 vector = default;
		rectTransform.offsetMin = vector;
		RectTransform rectTransform2 = RectTransform;
		rectTransform2.offsetMax = vector;
		snappedPixelMax = (Vector2)2143289344;
		_ = 2143289344;
		snappedPixelMin = (Vector2)2143289344;
		_ = 2143289344;
	}

	private void OnTransformParentChanged()
	{
		FindRootCanvas();
	}

	private void LateUpdate()
	{
		Snap();
	}

	private void Snap()
	{
		//IL_0042: Expected VT, but got I4
		//IL_00a3: Expected VT, but got I4
		//IL_00e4: Expected VT, but got I4
		//IL_05f4: Expected VT, but got I4
		//IL_0167: Expected VT, but got I4
		//IL_018f: Expected Obj, but got VT
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_020f: Expected VT, but got I4
		//IL_0237: Expected Obj, but got VT
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected Obj, but got Unknown
		//IL_02d8: Expected Obj, but got VT
		//IL_0308: Invalid comparison between F4 and Obj
		//IL_0394: Expected Obj, but got VT
		//IL_03a1: Expected Obj, but got VT
		//IL_03aa: Invalid comparison between F4 and Obj
		//IL_032e: Expected Obj, but got VT
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_0373: Invalid comparison between F4 and Obj
		//IL_03c7: Invalid comparison between F4 and Obj
		//IL_045a: Expected Obj, but got VT
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected Obj, but got Unknown
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Expected Obj, but got Unknown
		//IL_04ca: Expected Obj, but got I4
		//IL_051b: Expected Obj, but got VT
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected Obj, but got Unknown
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Expected Obj, but got Unknown
		//IL_058b: Expected Obj, but got I4
		//IL_0599: Expected VT, but got I4
		if (!(rootCanvas != null))
		{
			return;
		}
		bool flag = (object)rootCanvas == null;
		UnityEngine.Object obj = null;
		Vector2 vector = (Vector2)0;
		NullReferenceException ex;
		if (!flag)
		{
			RenderMode renderMode = rootCanvas.renderMode;
			if (renderMode == RenderMode.WorldSpace)
			{
				return;
			}
			RectTransform rectTransform = RectTransform;
			bool flag2 = (object)rectTransform == null;
			obj = null;
			vector = (Vector2)0;
			if (!flag2)
			{
				Transform parent = rectTransform.parent;
				bool flag3 = (object)parent == null;
				obj = (UnityEngine.Object)(object)typeof(RectTransform);
				vector = (Vector2)0;
				if (!flag3)
				{
					bool flag4 = (object)parent.GetType() != typeof(RectTransform);
					Transform transform = null;
					if (!flag4)
					{
						transform = parent;
					}
					bool flag5 = (object)transform == null;
					obj = (UnityEngine.Object)(object)typeof(RectTransform);
					vector = (Vector2)0;
					ex = (NullReferenceException)(object)parent;
					if (flag5)
					{
						goto IL_060a;
					}
					Rect rect = ((RectTransform)transform).rect;
					RectTransform rectTransform2 = RectTransform;
					bool flag6 = (object)rectTransform2 == null;
					obj = null;
					vector = (Vector2)0;
					if (!flag6)
					{
						Vector2 anchorMin = rectTransform2.anchorMin;
						Vector2 vector2 = default;
						object obj2 = anchorMin * vector2;
						object obj4 = default;
						object obj3 = obj4 * vector2;
						float num = (float)obj2 + rect.m_XMin;
						object obj5 = obj3 + vector2;
						float num2 = num + (float)authoredOffsetMin;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SnapToPixelGrid)+34]");
						object obj6 = obj5 + 0;
						RectTransform rectTransform3 = RectTransform;
						bool flag7 = (object)rectTransform3 == null;
						obj = null;
						vector = (Vector2)0;
						if (!flag7)
						{
							Vector2 anchorMax = rectTransform3.anchorMax;
							object obj7 = anchorMax * vector2;
							object obj8 = obj4 * vector2;
							float num3 = (float)obj7 + rect.m_XMin;
							object obj9 = obj8 + vector2;
							float num4 = num3 + (float)authoredOffsetMax;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SnapToPixelGrid)+3C]");
							object obj10 = obj9 + 0;
							Vector2 vector3 = ToCanvasPixels(transform, vector2);
							Vector2 vector4 = ToCanvasPixels(transform, vector2);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SnapToPixelGrid)+48]");
							object obj11 = vector2 - 0;
							object obj12 = vector3 - snappedPixelMin;
							object obj13 = obj11 * obj11;
							object obj14 = obj12 * obj12;
							object obj15 = obj14 + obj13;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
							{
								object obj16 = vector4 - snappedPixelMax;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SnapToPixelGrid)+50]");
								object obj17 = vector2 - 0;
								object obj18 = obj16 * obj16;
								object obj19 = obj17 * obj17;
								object obj20 = obj18 + obj19;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
								{
									return;
								}
							}
							object obj21 = vector4 - vector3;
							object obj22 = vector2 - vector2;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21))
							{
								return;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22))
							{
								return;
							}
							float num5 = num4 - num2;
							snappedPixelMin = vector3;
							object obj23 = obj10 - obj6;
							snappedPixelMax = vector4;
							float num6 = num5 / (float)obj21;
							object obj24 = obj23 / obj22;
							RectTransform rectTransform4 = RectTransform;
							Vector2 vector5 = Round(vector3);
							object obj25 = vector5 - vector3;
							object obj26 = obj4 - vector2;
							float num7 = (float)obj25 * num6;
							object obj27 = obj26 * obj24;
							float num8 = num7 + (float)authoredOffsetMin;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SnapToPixelGrid)+34]");
							object obj28 = obj27 + 0;
							bool flag8 = (object)rectTransform4 == null;
							float num9 = 1f;
							object obj29 = 0;
							obj = null;
							vector = vector2;
							if (!flag8)
							{
								rectTransform4.offsetMin = vector2;
								RectTransform rectTransform5 = RectTransform;
								Vector2 vector6 = Round(vector4);
								object obj30 = vector6 - vector4;
								object obj31 = obj4 - vector2;
								float num10 = (float)obj30 * num6;
								object obj32 = obj31 * obj24;
								num8 = num10 + (float)authoredOffsetMax;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SnapToPixelGrid)+3C]");
								obj28 = obj32 + 0;
								bool flag9 = (object)rectTransform5 == null;
								num9 = 1f;
								obj29 = 0;
								obj = null;
								vector = (Vector2)0;
								if (!flag9)
								{
									rectTransform5.offsetMax = vector2;
									return;
								}
							}
						}
					}
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_060a;
		IL_060a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private unsafe Vector2 ToCanvasPixels(Transform space, Vector2 point)
	{
		//IL_007b: Expected Obj, but got I4
		//IL_0295: Expected VT, but got I4
		//IL_009e: Expected Obj, but got I4
		//IL_02cd: Expected VT, but got I4
		//IL_01d5: Expected VT, but got I4
		//IL_00ee: Expected VT, but got I4
		//IL_00d1: Expected Obj, but got I4
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0147: Expected VT, but got Ref
		//IL_0147: Expected VT, but got Ref
		//IL_015d: Expected Obj, but got VT
		bool flag = (object)rootCanvas == null;
		UnityEngine.Object obj = space;
		NullReferenceException ex;
		if (!flag)
		{
			Transform transform = rootCanvas.transform;
			bool flag2 = (object)transform == null;
			UnityEngine.Object obj2 = null;
			if (!flag2)
			{
				bool flag3 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag3)
				{
					transform2 = transform;
				}
				bool flag4 = (object)transform2 == null;
				obj2 = transform2;
				obj = (UnityEngine.Object)(object)typeof(RectTransform);
				ex = (NullReferenceException)(object)transform;
				if (flag4)
				{
					goto IL_0300;
				}
			}
			object obj3 = 0;
			object obj5 = default;
			object obj4 = obj5;
			Transform transform3 = space;
			Vector2 vector2 = default;
			float x = default;
			Vector2 vector4 = default;
			while (true)
			{
				if (obj3 == null)
				{
					obj3 = 1;
				}
				bool flag5 = transform3 != obj2;
				bool flag6 = !flag5;
				Vector2 vector = (Vector2)0;
				obj = obj2;
				if (!flag6)
				{
					if (obj3 == null)
					{
						obj3 = 1;
					}
					bool flag7 = transform3 != null;
					bool flag8 = !flag7;
					vector = (Vector2)0;
					obj = null;
					if (!flag8)
					{
						bool flag9 = (object)transform3 == null;
						vector = (Vector2)0;
						obj = null;
						if (flag9)
						{
							break;
						}
						Vector3 localPosition = transform3.localPosition;
						Quaternion localRotation = transform3.localRotation;
						Vector3 localScale = transform3.localScale;
						object obj6 = vector2 * obj4;
						Vector3 vector3 = (Quaternion)(&x) * (Vector3)(&vector4);
						obj4 = vector2 + vector2;
						Transform parent = transform3.parent;
						vector4 = vector2;
						x = vector3.x;
						transform3 = parent;
						continue;
					}
				}
				if ((object)obj2 == null)
				{
					break;
				}
				Rect rect = ((RectTransform)obj2).rect;
				bool flag10 = (object)rootCanvas == null;
				vector = (Vector2)0;
				obj = obj2;
				if (flag10)
				{
					break;
				}
				float scaleFactor = rootCanvas.scaleFactor;
				return vector2;
			}
		}
		ex = new NullReferenceException();
		goto IL_0300;
		IL_0300:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		Vector2 result = default;
		return result;
	}

	private void FindRootCanvas()
	{
		//IL_005d: Expected VT, but got I4
		//IL_006e: Expected VT, but got I4
		Canvas componentInParent = GetComponentInParent<Canvas>();
		Canvas canvas = ((!(componentInParent != null)) ? null : componentInParent.rootCanvas);
		rootCanvas = canvas;
		snappedPixelMax = (Vector2)2143289344;
		_ = 2143289344;
		snappedPixelMin = (Vector2)2143289344;
		_ = 2143289344;
	}

	private void RememberAuthoredOffsets()
	{
		if (!isAuthoredOffsetKnown)
		{
			RectTransform rectTransform = RectTransform;
			Vector2 offsetMin = rectTransform.offsetMin;
			authoredOffsetMin = offsetMin;
			RectTransform rectTransform2 = RectTransform;
			Vector2 offsetMax = rectTransform2.offsetMax;
			authoredOffsetMax = offsetMax;
			isAuthoredOffsetKnown = true;
		}
	}

	private static Vector2 Round(Vector2 value)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		Vector2 result = default;
		return result;
	}
}
