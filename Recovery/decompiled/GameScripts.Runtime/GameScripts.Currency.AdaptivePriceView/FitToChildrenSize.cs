using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView;

public class FitToChildrenSize : MonoBehaviour
{
	private enum FitType
	{
		TopChildren,
		AllChildren,
		ContentSizeFitter
	}

	private enum OrientationType
	{
		Both,
		Horizontal,
		Vertical
	}

	private FitType fitType;

	private OrientationType orientation;

	private List<RectTransform> childrenToIgnore;

	private bool autoUpdate;

	private RectTransform rectTransform;

	private bool isInitialized;

	private void Awake()
	{
		if (!isInitialized)
		{
			isInitialized = true;
			RectTransform component = GetComponent<RectTransform>();
			rectTransform = component;
		}
	}

	private void TryInitialize()
	{
		if (!isInitialized)
		{
			isInitialized = true;
			RectTransform component = GetComponent<RectTransform>();
			rectTransform = component;
		}
	}

	private void Update()
	{
		if (autoUpdate)
		{
			UpdateSize();
		}
	}

	public void UpdateSize()
	{
		//IL_0058: Expected Obj, but got I4
		if (!isInitialized)
		{
			isInitialized = true;
			RectTransform component = GetComponent<RectTransform>();
			rectTransform = component;
		}
		bool flag = fitType == FitType.TopChildren;
		ArgumentOutOfRangeException ex = default;
		Action action;
		if (!flag)
		{
			object obj = fitType - 1;
			if (!flag)
			{
				if ((nint)obj != 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
					ex = new ArgumentOutOfRangeException();
					goto IL_00f0;
				}
				action = null;
				nint num = 0;
			}
			else
			{
				nint num = default;
				action = new Action(this, num);
				num = 0;
			}
		}
		else
		{
			action = null;
			nint num = 0;
		}
		IntPtr invoke_impl = ((Delegate)action).invoke_impl;
		IntPtr method = ((Delegate)action).method;
		IntPtr method_code = ((Delegate)action).method_code;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v155 @ rax_v7 (System.IntPtr) (should have been resolved before IL gen)");
		goto IL_00f0;
		IL_00f0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex;
	}

	private unsafe void CalculateBounds(RectTransform[] children)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0054: Expected Obj, but got I4
		//IL_005d: Expected Obj, but got I4
		//IL_0177: Expected Obj, but got I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00a7: Expected Obj, but got I4
		//IL_00bc: Expected VT, but got Ref
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected Obj, but got Unknown
		Vector3[] array = new Vector3[4];
		object obj = children + 32;
		float num = -3.4028235E+38f;
		float num2 = -3.4028235E+38f;
		float num3 = 3.4028235E+38f;
		float num4 = 3.4028235E+38f;
		object obj2 = 0;
		object obj3 = 0;
		object obj6 = default;
		float num5 = default;
		while ((nint)obj3 < children.Length)
		{
			if (!((List<System.__Canon>)(object)childrenToIgnore).Contains((System.__Canon)obj))
			{
				((RectTransform)obj).GetWorldCorners(array);
				object obj4 = array + 32;
				object obj5 = 0;
				while ((nint)obj5 < array.Length)
				{
					Vector3 vector = this.rectTransform.InverseTransformPoint((Vector3)(&obj6));
					if (!(vector.x > num4))
					{
						num4 = vector.x;
					}
					if (!(num5 > num3))
					{
						num3 = num5;
					}
					if (!(num2 > vector.x))
					{
						num2 = vector.x;
					}
					if (!(num > num5))
					{
						num = num5;
					}
					obj5++;
					obj4 += 12;
					obj6 = obj4;
				}
			}
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
		bool flag = orientation == OrientationType.Both;
		Vector2 sizeDelta2;
		Vector2 vector2 = default;
		RectTransform rectTransform2;
		if (!flag)
		{
			object obj7 = orientation - 1;
			RectTransform rectTransform;
			if (!flag)
			{
				if ((nint)obj7 != 1)
				{
					return;
				}
				rectTransform = this.rectTransform;
				Vector2 sizeDelta = this.rectTransform.sizeDelta;
				sizeDelta2 = vector2;
			}
			else
			{
				rectTransform = this.rectTransform;
				Vector2 sizeDelta3 = this.rectTransform.sizeDelta;
				sizeDelta2 = vector2;
			}
			rectTransform2 = rectTransform;
		}
		else
		{
			rectTransform2 = this.rectTransform;
			sizeDelta2 = vector2;
		}
		rectTransform2.sizeDelta = sizeDelta2;
	}

	private void UpdateSizeTopChildren()
	{
		//IL_024b: Expected I, but got Obj
		//IL_0045: Expected I, but got Obj
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_009d: Expected I, but got Obj
		//IL_00d6: Expected Obj, but got I4
		//IL_00e0: Expected I, but got Obj
		//IL_0168: Expected Obj, but got I4
		//IL_0176: Expected I, but got Obj
		//IL_0192: Expected Obj, but got I4
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01b5: Expected I, but got Obj
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_01f5: Expected Obj, but got I4
		//IL_0271: Expected Obj, but got I4
		//IL_0287: Expected I, but got Obj
		//IL_020c: Expected Obj, but got I4
		bool flag = (object)rectTransform == null;
		nint num = (nint)rectTransform;
		if (!flag)
		{
			int childCount = rectTransform.childCount;
			RectTransform[] array = new RectTransform[childCount];
			bool flag2 = (object)rectTransform == null;
			num = (nint)typeof(RectTransform[]);
			if (!flag2)
			{
				object obj = array + 32;
				int num2 = 0;
				int num3 = 0;
				Transform transform = rectTransform;
				while (true)
				{
					int childCount2 = transform.childCount;
					if (num2 < childCount2)
					{
						bool flag3 = (object)rectTransform == null;
						num = (nint)rectTransform;
						if (flag3)
						{
							break;
						}
						Transform child = rectTransform.GetChild(num3);
						bool flag4 = array == null;
						object obj2 = 0;
						num = (nint)rectTransform;
						if (flag4)
						{
							break;
						}
						bool flag5 = (object)child == null;
						Transform transform2 = null;
						IndexOutOfRangeException ex;
						if (!flag5)
						{
							bool flag6 = (object)child.GetType() != typeof(RectTransform);
							transform2 = null;
							if (!flag6)
							{
								transform2 = child;
							}
							bool flag7 = (object)transform2 == null;
							obj2 = 0;
							ex = (IndexOutOfRangeException)(object)child;
							num = (nint)typeof(RectTransform);
							if (flag7)
							{
								goto IL_02d0;
							}
						}
						bool flag8 = num3 >= array.Length;
						obj2 = 0;
						num = (nint)typeof(RectTransform);
						if (!flag8)
						{
							object obj3 = num3 + 4;
							obj = transform2;
							object obj4 = obj3 * 8;
							num = (nint)((object)array + obj4);
							transform = rectTransform;
							num3++;
							obj += 8;
							bool flag9 = (object)rectTransform == null;
							obj2 = 0;
							if (flag9)
							{
								break;
							}
							obj2 = 0;
							num2 = num3;
							continue;
						}
						ex = new IndexOutOfRangeException();
						goto IL_02d0;
					}
					CalculateBounds(array);
					return;
					IL_02d0:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void UpdateSizeAllChildren()
	{
		RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
		CalculateBounds(componentsInChildren);
	}

	private void UpdateSizeContentSizeFitter()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0046: Expected Obj, but got I4
		//IL_005c: Expected Obj, but got I
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		ContentSizeFitter[] componentsInChildren = GetComponentsInChildren<ContentSizeFitter>();
		RectTransform[] array = new RectTransform[componentsInChildren.Length];
		object obj = componentsInChildren + 24;
		object obj2 = (object)componentsInChildren - (object)array;
		object obj3 = array + 32;
		object obj4 = 0;
		while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v4+v74 @ rbp_v4]");
			RectTransform component = ((Component)0).GetComponent<RectTransform>();
			obj3 = component;
			obj4++;
			obj3 += 8;
		}
		CalculateBounds(array);
	}

	public FitToChildrenSize()
	{
		List<RectTransform> list = new List<RectTransform>();
		childrenToIgnore = list;
		base._002Ector();
	}
}
