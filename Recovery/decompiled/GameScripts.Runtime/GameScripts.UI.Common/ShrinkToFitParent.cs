using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.UI.Common;

public class ShrinkToFitParent : MonoBehaviour
{
	private float margin = 16f;

	private Vector3 authoredScale;

	private bool isAuthoredScaleKnown;

	private unsafe void OnEnable()
	{
		//IL_05d7: Expected I, but got Obj
		//IL_0023: Expected I, but got Obj
		//IL_041d: Expected I, but got Obj
		//IL_005f: Expected VT, but got F4
		//IL_0079: Expected I, but got Obj
		//IL_011f: Expected I, but got Obj
		//IL_012d: Expected I, but got Obj
		//IL_0447: Expected I, but got Obj
		//IL_0455: Expected I, but got Obj
		//IL_0499: Expected I, but got Obj
		//IL_04a9: Expected Obj, but got I
		//IL_04f0: Expected F4, but got VT
		//IL_0524: Expected VT, but got F4
		//IL_0529: Expected I, but got Obj
		//IL_01d7: Expected VT, but got F4
		//IL_01dc: Expected I, but got Obj
		//IL_0214: Expected F4, but got I4
		//IL_0230: Expected VT, but got F4
		//IL_0235: Expected I, but got Obj
		//IL_0297: Expected VT, but got F4
		//IL_029c: Expected I, but got Obj
		//IL_0567: Expected VT, but got Ref
		//IL_031d: Expected VT, but got F4
		//IL_0322: Expected I, but got Obj
		//IL_035a: Expected Obj, but got F4
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Expected Obj, but got Unknown
		//IL_039c: Expected Obj, but got I4
		//IL_0620: Expected VT, but got F4
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Expected Obj, but got Unknown
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected Obj, but got Unknown
		nint num;
		Component component;
		if (!isAuthoredScaleKnown)
		{
			Transform transform = base.transform;
			bool flag = (object)transform == null;
			num = unchecked((nint)null);
			component = this;
			if (flag)
			{
				goto IL_03d2;
			}
			Vector3 localScale = transform.localScale;
			float x = localScale.x;
			authoredScale = (Vector3)localScale.x;
			_ = localScale.z;
			isAuthoredScaleKnown = true;
			nint num2 = unchecked((nint)null);
		}
		Transform transform2 = base.transform;
		bool flag2 = (object)transform2 == null;
		num = (nint)typeof(RectTransform);
		component = this;
		Transform transform3;
		if (!flag2)
		{
			bool flag3 = (object)transform2.GetType() != typeof(RectTransform);
			transform3 = null;
			if (!flag3)
			{
				transform3 = transform2;
			}
			bool flag4 = (object)transform3 == null;
			num = (nint)typeof(RectTransform);
			if (flag4)
			{
				goto IL_05ea;
			}
			Rect rect = ((RectTransform)transform3).rect;
			Vector3 vector = authoredScale;
			float num4 = default;
			float num3 = num4 * num4;
			float num5 = (float)authoredScale * num4;
			Transform parent = transform3.parent;
			bool flag5 = (object)parent == null;
			float x = num4;
			nint num2 = unchecked((nint)null);
			num = (nint)typeof(RectTransform);
			component = parent;
			if (!flag5)
			{
				bool flag6 = (object)parent.GetType() != typeof(RectTransform);
				Component component2 = null;
				if (!flag6)
				{
					component2 = parent;
				}
				bool flag7 = (object)component2 == null;
				x = num4;
				num2 = unchecked((nint)null);
				num = (nint)typeof(RectTransform);
				component = parent;
				if (flag7)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					goto IL_05ea;
				}
				bool flag8 = (object)parent.GetType() != typeof(RectTransform);
				Component component3 = null;
				if (!flag8)
				{
					component3 = parent;
				}
				Rect rect2 = ((RectTransform)component3).rect;
				float num6 = margin + margin;
				nint num7 = (nint)typeof(Vector2);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v524 @ rax_v15 (Il2CppClass<UnityEngine.Vector2>)+98]");
				object obj = 0;
				float num8 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ rcx_v12+8]");
				float num9 = num8 * 0f;
				float num10 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ rcx_v12+C]");
				float num11 = num10 * 0f;
				float num12 = num4 - num9;
				x = (float)authoredScale;
				float num13 = num4 - num11;
				float[] array = new float[3];
				bool flag9 = array == null;
				vector = (Vector3)num11;
				num2 = unchecked((nint)null);
				num = 3;
				component = (Component)(object)typeof(float[]);
				if (!flag9)
				{
					bool flag10 = array.Length <= 0;
					vector = (Vector3)num11;
					num2 = unchecked((nint)null);
					num = 3;
					component = (Component)(object)typeof(float[]);
					if (!flag10)
					{
						array[0] = 1.0653532E+09f;
						bool flag11 = array.Length <= 1;
						vector = (Vector3)num11;
						num2 = unchecked((nint)null);
						num = 3;
						component = (Component)(object)typeof(float[]);
						if (!flag11)
						{
							float num14 = num12 / num5;
							array[1] = num14;
							bool flag12 = array.Length <= 2;
							vector = (Vector3)num11;
							num2 = unchecked((nint)null);
							num = 3;
							component = (Component)(object)typeof(float[]);
							if (!flag12)
							{
								float num15 = num13 / num3;
								array[2] = num15;
								if (array.Length == 0)
								{
									goto IL_055a;
								}
								bool flag13 = array.Length <= 0;
								vector = (Vector3)num11;
								num2 = unchecked((nint)null);
								num = array.Length;
								component = (Component)(object)typeof(float[]);
								if (!flag13)
								{
									object obj2 = array[0];
									if (array.Length <= 1)
									{
										goto IL_055a;
									}
									object obj3 = array + 36;
									num = 1;
									component = (Component)1;
									while (true)
									{
										bool flag14 = (nint)component >= array.Length;
										vector = (Vector3)num11;
										num2 = array.Length;
										if (flag14)
										{
											break;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
										{
											obj2 = obj3;
										}
										component = (Component)(component + 1);
										num++;
										obj3 += 4;
										if (num < array.Length)
										{
											continue;
										}
										goto IL_055a;
									}
								}
							}
						}
					}
					throw new IndexOutOfRangeException();
				}
			}
		}
		goto IL_03d2;
		IL_055a:
		float num16 = default;
		transform3.localScale = (Vector3)(&num16);
		return;
		IL_03d2:
		throw new NullReferenceException();
		IL_05ea:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private void RememberAuthoredScale()
	{
		//IL_004d: Expected VT, but got F4
		if (!isAuthoredScaleKnown)
		{
			Transform transform = base.transform;
			Vector3 localScale = transform.localScale;
			authoredScale = (Vector3)localScale.x;
			_ = localScale.z;
			isAuthoredScaleKnown = true;
		}
	}
}
