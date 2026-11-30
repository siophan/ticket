using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Core.Services;

public static class ServicesInjector
{
	public static void Inject(object runtimeObject, InjectionMethod injectionMethod)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 37 Invalid \"Jump target not found in method: 0x18060060C\"");
	}

	private static void TryInjectConstructor(object runtimeObject, Type type)
	{
		//IL_005e: Expected VT, but got I
		//IL_00a2: Expected I, but got Obj
		//IL_00c8: Expected I, but got Obj
		//IL_00d8: Expected Obj, but got I
		//IL_00f6: Expected I, but got Obj
		//IL_011c: Expected Obj, but got I
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0163: Expected Obj, but got I4
		//IL_016c: Expected Obj, but got I4
		//IL_0171: Expected I, but got Obj
		//IL_0196: Expected I, but got Obj
		//IL_01b2: Expected I, but got Obj
		//IL_03a3: Expected Obj, but got I
		//IL_03b3: Expected Obj, but got I
		//IL_038e: Expected Obj, but got I4
		//IL_01c7: Expected Obj, but got I
		//IL_01f4: Expected I, but got Obj
		//IL_0204: Expected Obj, but got I
		//IL_03c8: Expected Obj, but got I
		//IL_024d: Expected Obj, but got I
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected Obj, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected Obj, but got Unknown
		//IL_02a1: Expected I, but got Obj
		//IL_02b1: Expected Obj, but got I
		//IL_02c6: Expected Obj, but got I
		Type type2 = default;
		bool flag = (object)type2 == null;
		IntPtr intPtr = default;
		nint num = intPtr;
		object obj = default;
		Dictionary<Type, IService> dictionary = (Dictionary<Type, IService>)obj;
		if (!flag)
		{
			MethodInfo method = type2.GetMethod("Construct", (BindingFlags)52);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC36D0");
			object obj2 = default;
			if (obj2 == null)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183664860]");
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180583BB0");
			object obj3 = default;
			if (obj3 == null)
			{
				return;
			}
			bool flag2 = (object)method == null;
			num = unchecked((nint)null);
			type2 = typeFromHandle;
			dictionary = (Dictionary<Type, IService>)(object)method;
			if (!flag2)
			{
				nint num2 = (nint)method;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v398 @ rdx_v10 (Il2CppClass<System.Reflection.MethodInfo>)+248]");
				type2 = (Type)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v398 @ rdx_v10 (Il2CppClass<System.Reflection.MethodInfo>)+240] (should have been resolved before IL gen)");
				object obj4 = default;
				bool flag3 = obj4 == null;
				num = unchecked((nint)null);
				dictionary = (Dictionary<Type, IService>)(object)method;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v16+18]");
					type2 = (Type)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v16+18]");
					object[] array = new object[0];
					object obj5 = obj4 + 24;
					object obj6 = obj4 - (object)array;
					object obj7 = array + 32;
					object obj8 = 0;
					object obj9 = 0;
					num = unchecked((nint)null);
					Type type3 = default;
					while (true)
					{
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
						{
							bool flag4 = obj8 != null;
							nint num3 = (nint)typeof(ServicesProvider);
							if (!flag4)
							{
								num3 = (nint)typeof(ServicesProvider);
								obj8 = 1;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v499 @ rax_v24 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
							object obj10 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v25+8]");
							object obj11 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r15_v7+v81 @ r13_v7]");
							dictionary = (Dictionary<Type, IService>)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r15_v7+v81 @ r13_v7]");
							if ((nint)0 == 0)
							{
								break;
							}
							nint num4 = (nint)dictionary;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v501 @ rdx_v15 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.Type, GameScripts.Core.Services.IService>>)+1E8]");
							type2 = (Type)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v501 @ rdx_v15 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.Type, GameScripts.Core.Services.IService>>)+1E0] (should have been resolved before IL gen)");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v25+8]");
							if ((nint)0 == 0)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rbx_v9+20]");
							dictionary = (Dictionary<Type, IService>)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rbx_v9+20]");
							if ((nint)0 == 0)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rbx_v9+20]");
							IService service = ((Dictionary<Type, IService>)0).get_Item(type3);
							bool flag5 = array == null;
							num = 0;
							type2 = type3;
							if (flag5)
							{
								break;
							}
							if (service != null)
							{
								nint num5 = (nint)array;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ rdx_v20 (Il2CppClass<System.Object[]>)+40]");
								type2 = (Type)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ rdx_v20 (Il2CppClass<System.Object[]>)+40]");
								IService service2 = ((Dictionary<Type, IService>)service).get_Item((Type)0);
								bool flag6 = service2 == null;
								num = 0;
								dictionary = (Dictionary<Type, IService>)service;
								if (flag6)
								{
									IService service3 = dictionary.get_Item(type2);
									throw service3;
								}
							}
							obj7 = service;
							obj9++;
							obj7 += 8;
							num = 0;
							type2 = (Type)service;
							continue;
						}
						object obj12 = method.Invoke(obj, array);
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private static void TryInjectConstructor(object runtimeObject)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
		Type type = default;
		TryInjectConstructor(runtimeObject, type);
	}

	private static void TryInjectConstructorForTypeHierarchy(object runtimeObject)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_00db: Expected VT, but got I
		//IL_0093: Expected I, but got Obj
		//IL_0086: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
		object obj = 0;
		object obj2 = default;
		Type type = default;
		while (true)
		{
			if (obj == null)
			{
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180458E20");
			if (obj2 != null)
			{
				TryInjectConstructor(runtimeObject, type);
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18366AB70]");
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				if (!((object)type).Equals((object)typeFromHandle))
				{
					nint num = (nint)type;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v239 @ rdx_v8 (Il2CppClass<System.Type>)+8A0] (should have been resolved before IL gen)");
					continue;
				}
				break;
			}
			break;
		}
	}

	private static void TryInjectConstructorInAllComponents(GameObject gameObject)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0033: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_008a: Expected I4, but got Obj
		IInjectable[] componentsInChildren = gameObject.GetComponentsInChildren<IInjectable>(includeInactive: true);
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		bool flag = true;
		object obj3 = 0;
		Type type = default;
		while ((nint)obj3 < componentsInChildren.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
			TryInjectConstructor(obj, type);
			obj2++;
			obj += 8;
			flag = (byte)(int)type != 0;
			obj3 = obj2;
		}
	}

	private static void TryInjectConstructorInAllComponents(MonoBehaviour monoBehaviour)
	{
		GameObject gameObject = monoBehaviour.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 17 Invalid \"Jump target not found in method: 0x180600B70\"");
		throw new NullReferenceException();
	}

	private static void TryInjectConstructorForTypeHierarchyInAllComponents(GameObject gameObject)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0033: Expected Obj, but got I4
		//IL_003c: Expected Obj, but got I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		IInjectable[] componentsInChildren = gameObject.GetComponentsInChildren<IInjectable>(includeInactive: true);
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < componentsInChildren.Length)
		{
			TryInjectConstructorForTypeHierarchy(obj);
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private static void TryInjectConstructorForTypeHierarchyInAllComponents(MonoBehaviour monoBehaviour)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0040: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		GameObject gameObject = monoBehaviour.gameObject;
		IInjectable[] componentsInChildren = gameObject.GetComponentsInChildren<IInjectable>(includeInactive: true);
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < componentsInChildren.Length)
		{
			TryInjectConstructorForTypeHierarchy(obj);
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	private unsafe static void TryInjectConstructorForTypeHierarchyInTopComponents(GameObject gameObject)
	{
		//IL_002c: Expected Obj, but got Ref
		//IL_0034: Expected Obj, but got Ref
		//IL_0115: Expected Obj, but got I4
		//IL_02ec: Expected I, but got Obj
		//IL_00c2: Expected Obj, but got I
		//IL_00cb: Expected Obj, but got I4
		//IL_0180: Expected I, but got Obj
		//IL_0190: Expected Obj, but got I
		//IL_014a: Expected Obj, but got I
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_01cc: Expected Obj, but got I
		Transform transform = gameObject.transform;
		IEnumerator enumerator = transform.GetEnumerator();
		object obj2 = default;
		object obj = (object)(&obj2);
		object obj4 = default;
		object obj3 = (object)(&obj4);
		object obj5 = default;
		object obj16 = default;
		Transform transform3 = default;
		object obj19 = default;
		while (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj7;
			object obj15;
			if (obj5 != null)
			{
				bool flag = obj2 == null;
				Transform transform2 = null;
				if (flag)
				{
					goto IL_0275;
				}
				object obj6 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v5+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0102;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v5+90]");
				obj7 = 0;
				object obj8 = 0;
				while (true)
				{
					object obj9 = obj8 + obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ r8_v8+v298 @ rax_v31*8]");
					if (0 == (nint)typeof(IEnumerator))
					{
						break;
					}
					obj8++;
					object obj10 = obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r10_v5+126]");
					if ((nint)obj10 < 0)
					{
						continue;
					}
					goto IL_0102;
				}
				object obj11 = obj8 + obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ r8_v8+8+v358 @ rcx_v23*8]");
				object obj12 = (nint)0 + (nint)1;
				object obj13 = obj12 + 19;
				object obj14 = obj13 << 4;
				obj15 = obj14 + obj6;
				goto IL_02d4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			obj3 = obj16;
			if (obj16 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_02d4:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v366 @ rdx_v12] (should have been resolved before IL gen)");
			nint num = (nint)typeof(Transform);
			nint num2 = (nint)transform3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rcx_v15 (Il2CppClass<UnityEngine.Transform>)+128]");
			object obj17 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r9_v2 (Il2CppClass<System.Collections.IEnumerator>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rcx_v15 (Il2CppClass<UnityEngine.Transform>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r9_v2 (Il2CppClass<System.Collections.IEnumerator>)+A8]");
				object obj18 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ rax_v24+FFFFFFF8+v396 @ rax_v23*8]");
				if (0 == (nint)typeof(Transform))
				{
					IInjectable component = transform3.GetComponent<IInjectable>();
					if (component != null)
					{
						TryInjectConstructorForTypeHierarchy(component);
					}
					continue;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			goto IL_0275;
			IL_0275:
			throw new NullReferenceException();
			IL_0102:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			obj7 = 1;
			obj15 = obj19;
			goto IL_02d4;
		}
		throw new NullReferenceException();
	}

	private static void TryInjectConstructorForTypeHierarchyInTopComponents(MonoBehaviour monoBehaviour)
	{
		GameObject gameObject = monoBehaviour.gameObject;
		TryInjectConstructorForTypeHierarchyInTopComponents(gameObject);
	}

	public static void InjectAllGameObjectsInScene(Scene scene)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0065: Expected Obj, but got I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		Scene scene2 = default;
		GameObject[] rootGameObjects = scene2.GetRootGameObjects();
		object obj = rootGameObjects + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < rootGameObjects.Length)
		{
			IInjectable[] componentsInChildren = ((GameObject)obj).GetComponentsInChildren<IInjectable>(true);
			object obj4 = componentsInChildren + 32;
			object obj5 = 0;
			while ((nint)obj5 < componentsInChildren.Length)
			{
				TryInjectConstructorForTypeHierarchy(obj4);
				obj5++;
				obj4 += 8;
			}
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}
}
