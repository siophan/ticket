using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Core.Services
{
	public static class ServicesInjector
	{
		public static void Inject(object runtimeObject, InjectionMethod injectionMethod)
		{
		}

		private static void TryInjectConstructor(object runtimeObject, Type type)
		{
		}

		private static void TryInjectConstructor(object runtimeObject)
		{
		}

		private static void TryInjectConstructorForTypeHierarchy(object runtimeObject)
		{
		}

		private static void TryInjectConstructorInAllComponents(GameObject gameObject)
		{
		}

		private static void TryInjectConstructorInAllComponents(MonoBehaviour monoBehaviour)
		{
		}

		private static void TryInjectConstructorForTypeHierarchyInAllComponents(GameObject gameObject)
		{
		}

		private static void TryInjectConstructorForTypeHierarchyInAllComponents(MonoBehaviour monoBehaviour)
		{
		}

		private static void TryInjectConstructorForTypeHierarchyInTopComponents(GameObject gameObject)
		{
		}

		private static void TryInjectConstructorForTypeHierarchyInTopComponents(MonoBehaviour monoBehaviour)
		{
		}

		public static void InjectAllGameObjectsInScene(Scene scene)
		{
		}
	}
}
