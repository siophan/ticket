using System;
using System.Reflection;
using GameScripts.Core.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Core.Services
{
	public static class ServicesInjector
	{
		// [recovered] GameObject-based methods accept either a GameObject or a MonoBehaviour (its gameObject).
		public static void Inject(object runtimeObject, InjectionMethod injectionMethod)
		{
			switch (injectionMethod)
			{
			case InjectionMethod.None:
				break;
			case InjectionMethod.Class:
				TryInjectConstructor(runtimeObject, runtimeObject.GetType());
				break;
			case InjectionMethod.ClassHierarchy:
				TryInjectConstructorForTypeHierarchy(runtimeObject);
				break;
			case InjectionMethod.GameObject:
				if (runtimeObject is GameObject gameObject)
				{
					TryInjectConstructorInAllComponents(gameObject);
				}
				else if (runtimeObject is MonoBehaviour monoBehaviour)
				{
					TryInjectConstructorInAllComponents(monoBehaviour.gameObject);
				}
				break;
			case InjectionMethod.GameObjectTopHierarchyOnly:
				if (runtimeObject is GameObject gameObject2)
				{
					TryInjectConstructorForTypeHierarchyInTopComponents(gameObject2);
				}
				else if (runtimeObject is MonoBehaviour monoBehaviour2)
				{
					TryInjectConstructorForTypeHierarchyInTopComponents(monoBehaviour2.gameObject);
				}
				break;
			case InjectionMethod.GameObjectHierarchy:
				if (runtimeObject is GameObject gameObject3)
				{
					TryInjectConstructorForTypeHierarchyInAllComponents(gameObject3);
				}
				else if (runtimeObject is MonoBehaviour monoBehaviour3)
				{
					TryInjectConstructorForTypeHierarchyInAllComponents(monoBehaviour3.gameObject);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException("injectionMethod", injectionMethod, null);
			}
		}

		// [recovered] calls the type's own [Inject] Construct(...) with services resolved by parameter type.
		private static void TryInjectConstructor(object runtimeObject, Type type)
		{
			MethodInfo method = type.GetMethod("Construct", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null || !Attribute.IsDefined(method, typeof(InjectAttribute)))
			{
				return;
			}
			ParameterInfo[] parameters = method.GetParameters();
			object[] array = new object[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = ServicesProvider.Instance.GetService(parameters[i].ParameterType);
			}
			method.Invoke(runtimeObject, array);
		}

		// [recovered]
		private static void TryInjectConstructor(object runtimeObject)
		{
			TryInjectConstructor(runtimeObject, runtimeObject.GetType());
		}

		// [recovered] walks the class hierarchy so each level's private Construct gets called (stop type inferred: typeof(object), the constant was not resolvable).
		internal static void TryInjectConstructorForTypeHierarchy(object runtimeObject)
		{
			Type type = runtimeObject.GetType();
			while (type != null)
			{
				TryInjectConstructor(runtimeObject, type);
				if (type == typeof(object))
				{
					break;
				}
				type = type.BaseType;
			}
		}

		// [recovered]
		private static void TryInjectConstructorInAllComponents(GameObject gameObject)
		{
			IInjectable[] componentsInChildren = gameObject.GetComponentsInChildren<IInjectable>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				TryInjectConstructor(componentsInChildren[i], componentsInChildren[i].GetType());
			}
		}

		// [recovered]
		private static void TryInjectConstructorInAllComponents(MonoBehaviour monoBehaviour)
		{
			TryInjectConstructorInAllComponents(monoBehaviour.gameObject);
		}

		// [recovered]
		private static void TryInjectConstructorForTypeHierarchyInAllComponents(GameObject gameObject)
		{
			IInjectable[] componentsInChildren = gameObject.GetComponentsInChildren<IInjectable>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				TryInjectConstructorForTypeHierarchy(componentsInChildren[i]);
			}
		}

		// [recovered]
		private static void TryInjectConstructorForTypeHierarchyInAllComponents(MonoBehaviour monoBehaviour)
		{
			IInjectable[] componentsInChildren = monoBehaviour.gameObject.GetComponentsInChildren<IInjectable>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				TryInjectConstructorForTypeHierarchy(componentsInChildren[i]);
			}
		}

		// [recovered] only the direct children of the GameObject (one IInjectable each).
		private static void TryInjectConstructorForTypeHierarchyInTopComponents(GameObject gameObject)
		{
			foreach (Transform item in gameObject.transform)
			{
				IInjectable component = item.GetComponent<IInjectable>();
				if (component != null)
				{
					TryInjectConstructorForTypeHierarchy(component);
				}
			}
		}

		// [recovered]
		private static void TryInjectConstructorForTypeHierarchyInTopComponents(MonoBehaviour monoBehaviour)
		{
			TryInjectConstructorForTypeHierarchyInTopComponents(monoBehaviour.gameObject);
		}

		// [recovered]
		public static void InjectAllGameObjectsInScene(Scene scene)
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				IInjectable[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<IInjectable>(true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					TryInjectConstructorForTypeHierarchy(componentsInChildren[j]);
				}
			}
		}
	}
}
