using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.SceneManagement;

namespace GameScripts.Utilities.Extensions;

public static class AssetsExtensions
{
	public static bool IsAssetReferenceExists(AssetReferenceGameObject assetReference)
	{
		//IL_003b: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		if (assetReference != null)
		{
			nint num = (nint)assetReference;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ rdx_v1 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+190] (should have been resolved before IL gen)");
			object key = default;
			IResourceLocator result;
			return TryGetResourceLocator<GameObject>(key, out result);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe static bool TryGetResourceLocator<T>(object key, out IResourceLocator result)
	{
		//IL_006f: Expected Obj, but got Ref
		//IL_0078: Expected Obj, but got I4
		//IL_0081: Expected VT, but got I4
		//IL_00c5: Expected VT, but got I4
		//IL_02be: Expected VT, but got I
		//IL_02cb: Invalid comparison between VT and I4
		//IL_02d7: Expected VT, but got I
		//IL_010b: Expected Obj, but got I4
		//IL_0155: Expected Obj, but got I
		//IL_015e: Expected Obj, but got I4
		//IL_01d3: Expected Ref, but got VT
		//IL_0228: Expected Obj, but got I
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		ref IResourceLocator reference;
		if (key != null)
		{
			IEnumerable<IResourceLocator> resourceLocators = Addressables.ResourceLocators;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			object obj = (object)(&obj2);
			object obj3 = 0;
			RuntimeTypeHandle runtimeTypeHandle = (RuntimeTypeHandle)0;
			object obj4 = default;
			RuntimeTypeHandle runtimeTypeHandle2 = default;
			object obj14 = default;
			while (true)
			{
				if (obj2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (obj4 == null)
					{
						break;
					}
					bool flag = obj2 == null;
					runtimeTypeHandle = (RuntimeTypeHandle)0;
					if (!flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						if (obj3 == null)
						{
							obj3 = 1;
						}
						Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
						bool flag2 = runtimeTypeHandle2 == (RuntimeTypeHandle)(object)0;
						runtimeTypeHandle = (RuntimeTypeHandle)0;
						if (!flag2)
						{
							IntPtr value = runtimeTypeHandle2.value;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r10_v6 (System.IntPtr)+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_0195;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r10_v6 (System.IntPtr)+90]");
							object obj5 = 0;
							object obj6 = 0;
							while (true)
							{
								object obj7 = obj6 + obj6;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v469 @ r8_v17+v472 @ rax_v35*8]");
								if (0 == (nint)typeof(IResourceLocator))
								{
									break;
								}
								obj6++;
								object obj8 = obj6;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r10_v6 (System.IntPtr)+126]");
								if ((nint)obj8 < 0)
								{
									continue;
								}
								goto IL_0195;
							}
							object obj9 = obj6 + obj6;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v469 @ r8_v17+8+v530 @ rcx_v27*8]");
							object obj10 = (nint)0 + (nint)3;
							object obj11 = obj10 + 19;
							object obj12 = obj11 << 4;
							object obj13 = obj12 + (nint)value;
							goto IL_01a4;
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
				IL_0195:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_01a4;
				IL_01a4:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v527 @ rax_v24] (should have been resolved before IL gen)");
				if (obj14 != null)
				{
					reference = ref *(IResourceLocator*)runtimeTypeHandle2;
					if (obj != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					}
					return true;
				}
			}
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
		reference = ref *(IResourceLocator*)null;
		return false;
	}

	public static T GetComponentInTopChildren<T>(Scene scene)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002e: Expected Obj, but got I4
		//IL_0037: Expected Obj, but got I4
		//IL_00ac: Expected VT, but got Obj
		//IL_00ba: Expected VT, but got Obj
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		Scene scene2 = default;
		GameObject[] rootGameObjects = scene2.GetRootGameObjects();
		object obj = rootGameObjects + 32;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			if ((nint)obj3 < rootGameObjects.Length)
			{
				if ((nint)obj2 >= rootGameObjects.Length)
				{
					break;
				}
				if (!((GameObject)obj).TryGetComponent(out T component))
				{
					obj2++;
					obj += 8;
					obj3 = obj2;
					continue;
				}
				return component;
			}
			return (T)null;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (T)ex;
	}

	public static T GetComponentInScene<T>(Scene scene) where T : Component
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0056: Expected Obj, but got I4
		//IL_005f: Expected Obj, but got I4
		//IL_0068: Expected Obj, but got I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00c9: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		Scene scene2 = default;
		GameObject[] rootGameObjects = scene2.GetRootGameObjects();
		object obj = rootGameObjects + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			if ((nint)obj4 < rootGameObjects.Length)
			{
				if ((nint)obj2 >= rootGameObjects.Length)
				{
					break;
				}
				UnityEngine.Object componentInChildren = ((GameObject)obj).GetComponentInChildren<T>();
				if (obj3 == null)
				{
					obj3 = 1;
				}
				if (!componentInChildren)
				{
					obj2++;
					obj += 8;
					obj4 = obj2;
					continue;
				}
				return (T)componentInChildren;
			}
			return null;
		}
		return (T)(object)new IndexOutOfRangeException();
	}

	public static T[] GetComponentsInScene<T>(Scene scene) where T : Component
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_003d: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		Scene scene2 = default;
		GameObject[] rootGameObjects = scene2.GetRootGameObjects();
		List<System.__Canon> list = (List<System.__Canon>)(object)new List<T>();
		object obj = rootGameObjects + 32;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			if ((nint)obj3 < rootGameObjects.Length)
			{
				if ((nint)obj2 >= rootGameObjects.Length)
				{
					break;
				}
				IEnumerable<System.__Canon> componentsInChildren = (IEnumerable<System.__Canon>)(object)((GameObject)obj).GetComponentsInChildren<T>();
				list.AddRange(componentsInChildren);
				obj2++;
				obj += 8;
				obj3 = obj2;
				continue;
			}
			return ((List<T>)(object)list).ToArray();
		}
		return (T[])(object)new IndexOutOfRangeException();
	}

	public static GameObject GetGameObjectInTopChildren(Scene scene, string name)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		Scene scene2 = default;
		GameObject[] rootGameObjects = scene2.GetRootGameObjects();
		object obj = rootGameObjects + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = default;
		while (true)
		{
			if ((nint)obj3 < rootGameObjects.Length)
			{
				if ((nint)obj2 >= rootGameObjects.Length)
				{
					break;
				}
				string name2 = ((UnityEngine.Object)obj).name;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
				if (obj4 == null)
				{
					obj2++;
					obj += 8;
					obj3 = obj2;
					continue;
				}
				if ((nint)obj2 >= rootGameObjects.Length)
				{
					break;
				}
				return rootGameObjects[obj2];
			}
			return null;
		}
		return (GameObject)(object)new IndexOutOfRangeException();
	}

	public static T Instantiate<T>(T original, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180804CD0");
		T result = default;
		return result;
	}

	public static T Instantiate<T>(T original, UnityEngine.Transform parent, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180804CD0");
		T result = default;
		return result;
	}

	public static T Instantiate<T>(T original, UnityEngine.Transform parent, bool worldPositionStays, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180804CD0");
		T result = default;
		return result;
	}
}
