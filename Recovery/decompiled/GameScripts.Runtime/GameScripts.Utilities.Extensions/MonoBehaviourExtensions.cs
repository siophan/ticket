using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class MonoBehaviourExtensions
{
	public unsafe static void InstantiateAroundPoint(GameObject gameObject, Vector3 origin, float radius, int quantity)
	{
		//IL_0039: Expected Obj, but got I4
		//IL_0124: Expected I, but got Obj
		//IL_0134: Expected Obj, but got I
		//IL_0097: Expected VT, but got Ref
		//IL_0097: Expected VT, but got Ref
		//IL_0054: Expected Obj, but got I4
		int num2 = default;
		float num = 360f / (float)num2;
		if (360f < num)
		{
			return;
		}
		float num3 = num;
		object obj = 0;
		GameObject gameObject3 = default;
		GameObject gameObject2 = gameObject3;
		object obj3 = default;
		object obj4 = default;
		bool flag;
		object obj5 = default;
		do
		{
			float num4 = num3 * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
			float num5 = num3 * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
			nint num6 = (nint)typeof(Quaternion);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rax_v7 (Il2CppClass<UnityEngine.Quaternion>)+98]");
			object obj2 = 0;
			if (obj == null)
			{
				obj = 1;
			}
			GameObject gameObject4 = UnityEngine.Object.Instantiate(gameObject3, (Vector3)(&obj3), (Quaternion)(&obj4));
			num3 += num;
			flag = !(360f < num3);
			obj4 = obj2;
			obj3 = obj5;
			gameObject2 = gameObject3;
		}
		while (flag);
	}

	public unsafe static T[] GetComponentsInTopChildren<T>(MonoBehaviour mono) where T : Component
	{
		//IL_03a0: Expected I, but got Obj
		//IL_00a8: Expected Obj, but got Ref
		//IL_00b0: Expected Obj, but got Ref
		//IL_00b9: Expected Obj, but got I4
		//IL_010f: Expected I, but got Obj
		//IL_019a: Expected Obj, but got I4
		//IL_043d: Expected I, but got Obj
		//IL_0462: Expected I, but got Obj
		//IL_0470: Expected I, but got Obj
		//IL_0147: Expected Obj, but got I
		//IL_0150: Expected Obj, but got I4
		//IL_041a: Expected Obj, but got I
		//IL_01cf: Expected Obj, but got I
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		//IL_0205: Expected I, but got Obj
		//IL_0215: Expected Obj, but got I
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_0267: Expected Obj, but got I
		//IL_02e5: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		UnityEngine.Transform transform = (UnityEngine.Transform)(object)new List<T>();
		bool flag = (object)mono == null;
		Component component = transform;
		nint num4;
		if (!flag)
		{
			UnityEngine.Transform transform2 = mono.transform;
			bool flag2 = (object)transform2 == null;
			component = mono;
			if (!flag2)
			{
				IEnumerator enumerator = transform2.GetEnumerator();
				UnityEngine.Transform transform3 = default;
				object obj = (object)(&transform3);
				object obj3 = default;
				object obj2 = (object)(&obj3);
				object obj4 = 0;
				object obj5 = default;
				UnityEngine.Transform transform5 = default;
				object obj17 = default;
				UnityEngine.Transform transform6;
				while (true)
				{
					object obj6;
					object obj14;
					if ((object)transform3 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						if (obj5 == null)
						{
							break;
						}
						bool flag3 = (object)transform3 == null;
						UnityEngine.Transform transform4 = null;
						if (flag3)
						{
							goto IL_03ba;
						}
						nint num = (nint)transform3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r10_v8 (Il2CppClass<UnityEngine.Transform>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_0187;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r10_v8 (Il2CppClass<UnityEngine.Transform>)+90]");
						obj6 = 0;
						object obj7 = 0;
						while (true)
						{
							object obj8 = obj7 + obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v566 @ r8_v11+v460 @ rax_v41*8]");
							if (0 == (nint)typeof(IEnumerator))
							{
								break;
							}
							obj7++;
							object obj9 = obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r10_v8 (Il2CppClass<UnityEngine.Transform>)+126]");
							if ((nint)obj9 < 0)
							{
								continue;
							}
							goto IL_0187;
						}
						object obj10 = obj7 + obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v566 @ r8_v11+8+v559 @ rcx_v33*8]");
						object obj11 = (nint)0 + (nint)1;
						object obj12 = obj11 + 19;
						object obj13 = obj12 << 4;
						obj14 = obj13 + num;
						goto IL_0425;
					}
					throw new NullReferenceException();
					IL_0425:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v567 @ rdx_v20] (should have been resolved before IL gen)");
					nint num2 = (nint)typeof(UnityEngine.Transform);
					bool flag4 = (object)transform5 == null;
					transform6 = transform5;
					nint num3 = (nint)typeof(IEnumerator);
					num4 = (nint)typeof(UnityEngine.Transform);
					UnityEngine.Object typeFromHandle;
					if (!flag4)
					{
						num3 = (nint)transform5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ rcx_v23 (Il2CppClass<UnityEngine.Transform>)+128]");
						object obj15 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r9_v5 (Il2CppClass<System.Collections.IEnumerator>)+128]");
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ rcx_v23 (Il2CppClass<UnityEngine.Transform>)+128]");
						bool flag5 = num5 < 0;
						transform6 = transform5;
						typeFromHandle = (UnityEngine.Object)(object)typeof(UnityEngine.Transform);
						if (!flag5)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r9_v5 (Il2CppClass<System.Collections.IEnumerator>)+A8]");
							object obj16 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ rax_v30+FFFFFFF8+v273 @ rax_v29*8]");
							bool flag6 = 0 != (nint)typeof(UnityEngine.Transform);
							transform6 = transform5;
							typeFromHandle = (UnityEngine.Object)(object)typeof(UnityEngine.Transform);
							if (!flag6)
							{
								UnityEngine.Object component2 = transform5.GetComponent<T>();
								if (obj4 == null)
								{
									obj4 = 1;
								}
								if (component2 != null)
								{
									bool flag7 = (object)transform == null;
									transform6 = null;
									typeFromHandle = component2;
									if (flag7)
									{
										throw new NullReferenceException();
									}
									((List<T>)(object)transform).Add((T)component2);
								}
								continue;
							}
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
						goto IL_03ba;
					}
					typeFromHandle = (UnityEngine.Object)num4;
					throw new NullReferenceException();
					IL_03ba:
					throw new NullReferenceException();
					IL_0187:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					obj6 = 1;
					obj14 = obj17;
					goto IL_0425;
				}
				component = (Component)obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				UnityEngine.Transform transform7 = default;
				obj2 = transform7;
				bool flag8 = (object)transform7 == null;
				transform6 = transform3;
				if (!flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					transform6 = transform7;
					component = null;
				}
				if ((object)transform != null)
				{
					return ((List<T>)(object)transform).ToArray();
				}
			}
		}
		num4 = (nint)component;
		throw new NullReferenceException();
	}
}
