using System.Collections;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.CoroutineRunner
{
	public class CoroutineRunner : MonoBehaviour, ICoroutineRunner, IService, IInjectable
	{
		// [recovered]
		Coroutine ICoroutineRunner.StartCoroutine(IEnumerator coroutine)
		{
			return StartCoroutine(coroutine);
		}

		// [recovered]
		void ICoroutineRunner.StopCoroutine(Coroutine coroutine)
		{
			StopCoroutine(coroutine);
		}
	}
}
