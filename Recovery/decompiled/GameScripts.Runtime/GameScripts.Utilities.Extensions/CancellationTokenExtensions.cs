using System;
using System.Threading;
using GameScripts.Utilities.Common;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class CancellationTokenExtensions
{
	public static CancellationToken GetCancellationTokenOnDisable(MonoBehaviour behaviour)
	{
		//IL_009e: Expected VT, but got Obj
		if ((object)behaviour != null)
		{
			DisableCancellationTokenProvider component = behaviour.GetComponent<DisableCancellationTokenProvider>();
			bool flag = component;
			DisableCancellationTokenProvider disableCancellationTokenProvider = component;
			if (!flag)
			{
				GameObject gameObject = behaviour.gameObject;
				if ((object)gameObject == null)
				{
					goto IL_0090;
				}
				DisableCancellationTokenProvider disableCancellationTokenProvider2 = gameObject.AddComponent<DisableCancellationTokenProvider>();
				disableCancellationTokenProvider = disableCancellationTokenProvider2;
			}
			if ((object)disableCancellationTokenProvider != null)
			{
				return disableCancellationTokenProvider.Token;
			}
		}
		goto IL_0090;
		IL_0090:
		NullReferenceException ex = new NullReferenceException();
		return (CancellationToken)ex;
	}
}
