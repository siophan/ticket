using System;
using System.Collections;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView;

public class StaticHorizontalLayoutGroup : MonoBehaviour
{
	public float spacing = 10f;

	private void Update()
	{
		AlignChildren();
	}

	private unsafe void AlignChildren()
	{
		//IL_0030: Expected Obj, but got Ref
		//IL_0038: Expected Obj, but got Ref
		//IL_0043: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_00be: Expected I, but got Obj
		//IL_0385: Expected Obj, but got Ref
		//IL_038d: Expected Obj, but got Ref
		//IL_0145: Expected Obj, but got I4
		//IL_0840: Expected I, but got Obj
		//IL_00f6: Expected Obj, but got I
		//IL_01c3: Expected I, but got Obj
		//IL_01d3: Expected Obj, but got I
		//IL_039a: Expected I, but got Obj
		//IL_0160: Expected I, but got Obj
		//IL_018d: Expected Obj, but got I
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_0421: Expected Obj, but got I4
		//IL_0225: Expected Obj, but got I
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_03d2: Expected Obj, but got I
		//IL_0522: Expected Obj, but got I
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Expected Obj, but got Unknown
		//IL_02dc: Expected Obj, but got Ref
		//IL_02b0: Expected Obj, but got I4
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Expected Obj, but got Unknown
		//IL_0453: Expected I, but got Obj
		//IL_04da: Expected Obj, but got I4
		//IL_02f9: Expected Obj, but got I4
		//IL_0989: Expected I, but got Obj
		//IL_048b: Expected Obj, but got I
		//IL_059b: Expected I, but got Obj
		//IL_05ab: Expected Obj, but got I
		//IL_04f5: Expected I, but got Obj
		//IL_0565: Expected Obj, but got I
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Expected Obj, but got Unknown
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Expected Obj, but got Unknown
		//IL_05fd: Expected Obj, but got I
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected Obj, but got Unknown
		//IL_0687: Expected Obj, but got I4
		//IL_0a0a: Expected Obj, but got Ref
		//IL_071f: Expected Obj, but got I4
		Transform transform = base.transform;
		IEnumerator enumerator = transform.GetEnumerator();
		Transform transform2 = default;
		object obj = (object)(&transform2);
		object obj3 = default;
		object obj2 = (object)(&obj3);
		object obj4 = 0;
		object obj5 = 0;
		UnityEngine.Object obj6 = null;
		object obj7 = default;
		object obj17 = default;
		Transform transform5 = default;
		object obj21 = default;
		object obj22 = default;
		while (true)
		{
			bool flag = (object)transform2 == null;
			Transform transform3 = transform2;
			object obj8;
			object obj16;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (obj7 != null)
				{
					bool flag2 = (object)transform2 == null;
					transform3 = transform2;
					obj6 = (UnityEngine.Object)(object)typeof(IEnumerator);
					Transform transform4 = null;
					if (flag2)
					{
						goto IL_0768;
					}
					nint num = (nint)transform2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v12 (Il2CppClass<UnityEngine.Transform>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0132;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v12 (Il2CppClass<UnityEngine.Transform>)+90]");
					obj8 = 0;
					UnityEngine.Object obj9 = null;
					while (true)
					{
						object obj10 = (object)obj9 + (object)obj9;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v777 @ r8_v31+v659 @ rax_v89*8]");
						if (0 == (nint)typeof(IEnumerator))
						{
							break;
						}
						obj9 = (UnityEngine.Object)(obj9 + 1);
						UnityEngine.Object obj11 = obj9;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v12 (Il2CppClass<UnityEngine.Transform>)+126]");
						if ((nint)obj11 < 0)
						{
							continue;
						}
						goto IL_0132;
					}
					object obj12 = (object)obj9 + (object)obj9;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v777 @ r8_v31+8+v770 @ rcx_v75*8]");
					object obj13 = (nint)0 + (nint)1;
					object obj14 = obj13 + 19;
					object obj15 = obj14 << 4;
					obj16 = obj15 + num;
					goto IL_0828;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				obj2 = obj17;
				if (obj17 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				break;
			}
			throw new NullReferenceException();
			IL_0828:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v778 @ rdx_v50] (should have been resolved before IL gen)");
			nint num2 = (nint)typeof(Transform);
			UnityEngine.Object obj18;
			nint num3;
			if ((object)transform5 == null)
			{
				num3 = (nint)typeof(IEnumerator);
				obj18 = null;
				goto IL_0808;
			}
			num3 = (nint)transform5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v797 @ rdx_v52 (Il2CppClass<UnityEngine.Transform>)+128]");
			object obj19 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ r9_v13 (Il2CppClass<System.Collections.IEnumerator>)+128]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v797 @ rdx_v52 (Il2CppClass<UnityEngine.Transform>)+128]");
			bool flag3 = num4 < 0;
			transform3 = transform5;
			obj6 = (UnityEngine.Object)(object)typeof(Transform);
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ r9_v13 (Il2CppClass<System.Collections.IEnumerator>)+A8]");
				object obj20 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v855 @ rax_v84+FFFFFFF8+v812 @ rax_v83*8]");
				bool flag4 = 0 != (nint)typeof(Transform);
				transform3 = transform5;
				obj6 = (UnityEngine.Object)(object)typeof(Transform);
				if (!flag4)
				{
					nint num5 = num3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1836854F0]");
					bool flag5 = num5 != 0;
					obj18 = null;
					if (!flag5)
					{
						obj18 = transform5;
					}
					goto IL_0808;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			goto IL_0768;
			IL_0132:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			obj8 = 1;
			obj16 = obj21;
			goto IL_0828;
			IL_0768:
			throw new NullReferenceException();
			IL_0808:
			if (obj5 == null)
			{
				obj5 = 1;
			}
			bool flag6 = obj18 != null;
			bool flag7 = !flag6;
			obj6 = null;
			if (!flag7)
			{
				Rect rect = ((RectTransform)obj18).rect;
				bool flag8 = obj4 != null;
				Transform transform4 = (Transform)(&obj22);
				if (!flag8)
				{
					obj4 = 1;
					transform4 = (Transform)(object)typeof(Rect);
				}
				obj6 = obj18;
			}
		}
		Transform transform6 = base.transform;
		int childCount = transform6.childCount;
		Transform transform7 = base.transform;
		IEnumerator enumerator2 = transform7.GetEnumerator();
		object obj23 = (object)(&transform2);
		object obj24 = (object)(&obj3);
		object obj35 = default;
		Vector2 vector = default;
		object obj37 = default;
		UnityEngine.Object obj38 = default;
		object obj41 = default;
		object obj42 = default;
		object obj50 = default;
		while (true)
		{
			object obj25;
			object obj32;
			if ((object)transform2 != null)
			{
				nint num6 = (nint)transform2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r10_v9 (Il2CppClass<UnityEngine.Transform>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_040e;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r10_v9 (Il2CppClass<UnityEngine.Transform>)+90]");
				obj25 = 0;
				UnityEngine.Object obj26 = null;
				while (true)
				{
					object obj27 = (object)obj26 + (object)obj26;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v687 @ r8_v11+v1045 @ rax_v64*8]");
					if (0 == (nint)typeof(IEnumerator))
					{
						break;
					}
					obj26 = (UnityEngine.Object)(obj26 + 1);
					UnityEngine.Object obj28 = obj26;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r10_v9 (Il2CppClass<UnityEngine.Transform>)+126]");
					if ((nint)obj28 < 0)
					{
						continue;
					}
					goto IL_040e;
				}
				object obj29 = (object)obj26 + (object)obj26;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v687 @ r8_v11+8+v1078 @ rcx_v54*8]");
				object obj30 = (nint)0 + (nint)19;
				object obj31 = obj30 << 4;
				obj32 = obj31 + num6;
				goto IL_094a;
			}
			throw new NullReferenceException();
			IL_04c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj33 = 1;
			object obj34 = obj35;
			goto IL_0971;
			IL_092a:
			if (obj5 == null)
			{
				obj5 = 1;
			}
			UnityEngine.Object obj36;
			Transform transform3;
			if (obj36 != null)
			{
				bool flag9 = (object)obj36 == null;
				transform3 = null;
				obj6 = null;
				if (flag9)
				{
					break;
				}
				((RectTransform)obj36).anchorMin = vector;
				((RectTransform)obj36).anchorMax = vector;
				((RectTransform)obj36).pivot = vector;
				Rect rect2 = ((RectTransform)obj36).rect;
				if (obj4 == null)
				{
					obj4 = 1;
				}
				((RectTransform)obj36).anchoredPosition = vector;
				float num7 = ((RectTransform)obj36).rect.m_Width + spacing;
				Transform transform8 = (Transform)(&obj37);
			}
			continue;
			IL_079a:
			throw new NullReferenceException();
			IL_0971:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1199 @ rdx_v25] (should have been resolved before IL gen)");
			nint num8 = (nint)typeof(Transform);
			nint num9;
			if ((object)obj38 == null)
			{
				num9 = (nint)typeof(IEnumerator);
				obj36 = null;
				goto IL_092a;
			}
			num9 = (nint)obj38;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ rdx_v27 (Il2CppClass<UnityEngine.Transform>)+128]");
			object obj39 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ r9_v11 (Il2CppClass<System.Collections.IEnumerator>)+128]");
			nint num10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ rdx_v27 (Il2CppClass<UnityEngine.Transform>)+128]");
			bool flag10 = num10 < 0;
			transform3 = (Transform)obj38;
			obj6 = (UnityEngine.Object)(object)typeof(Transform);
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ r9_v11 (Il2CppClass<System.Collections.IEnumerator>)+A8]");
				object obj40 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v629 @ rax_v54+FFFFFFF8+v628 @ rax_v53*8]");
				bool flag11 = 0 != (nint)typeof(Transform);
				transform3 = (Transform)obj38;
				obj6 = (UnityEngine.Object)(object)typeof(Transform);
				if (!flag11)
				{
					nint intPtr = num9;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1836854F0]");
					bool flag12 = intPtr != 0;
					obj36 = null;
					if (!flag12)
					{
						obj36 = obj38;
					}
					goto IL_092a;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			goto IL_079a;
			IL_040e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			obj25 = 0;
			obj32 = obj41;
			goto IL_094a;
			IL_094a:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1083 @ rdx_v19] (should have been resolved before IL gen)");
			if (obj42 != null)
			{
				if ((object)transform2 == null)
				{
					goto IL_079a;
				}
				nint num11 = (nint)transform2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ r10_v10 (Il2CppClass<UnityEngine.Transform>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_04c7;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ r10_v10 (Il2CppClass<UnityEngine.Transform>)+90]");
				obj33 = 0;
				UnityEngine.Object obj43 = null;
				while (true)
				{
					object obj44 = (object)obj43 + (object)obj43;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1198 @ r8_v14+v1151 @ rax_v59*8]");
					if (0 == (nint)typeof(IEnumerator))
					{
						break;
					}
					obj43 = (UnityEngine.Object)(obj43 + 1);
					UnityEngine.Object obj45 = obj43;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ r10_v10 (Il2CppClass<UnityEngine.Transform>)+126]");
					if ((nint)obj45 < 0)
					{
						continue;
					}
					goto IL_04c7;
				}
				object obj46 = (object)obj43 + (object)obj43;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1198 @ r8_v14+8+v1191 @ rcx_v46*8]");
				object obj47 = (nint)0 + (nint)1;
				object obj48 = obj47 + 19;
				object obj49 = obj48 << 4;
				obj34 = obj49 + num11;
				goto IL_0971;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			obj24 = obj50;
			if (obj50 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
		}
		throw new NullReferenceException();
	}
}
