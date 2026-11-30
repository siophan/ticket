using System.Collections;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.CoroutineRunner
{
	public interface ICoroutineRunner : IService, IInjectable
	{
		Coroutine StartCoroutine(IEnumerator coroutine);

		void StopCoroutine(Coroutine coroutine);
	}
}
