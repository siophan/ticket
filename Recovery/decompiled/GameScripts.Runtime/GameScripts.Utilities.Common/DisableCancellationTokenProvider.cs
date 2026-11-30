using System;
using System.Threading;
using UnityEngine;

namespace GameScripts.Utilities.Common;

public class DisableCancellationTokenProvider : MonoBehaviour
{
	private CancellationTokenSource cancellationTokenSource;

	public CancellationToken Token
	{
		get
		{
			//IL_0045: Expected VT, but got Obj
			if (this.cancellationTokenSource == null)
			{
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				this.cancellationTokenSource = cancellationTokenSource;
			}
			if (this.cancellationTokenSource != null)
			{
				return this.cancellationTokenSource.Token;
			}
			NullReferenceException ex = new NullReferenceException();
			return (CancellationToken)ex;
		}
	}

	private void OnEnable()
	{
		if (this.cancellationTokenSource == null)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			this.cancellationTokenSource = cancellationTokenSource;
		}
	}

	private void OnDisable()
	{
		if (cancellationTokenSource != null)
		{
			cancellationTokenSource.Cancel();
		}
		if (cancellationTokenSource != null)
		{
			cancellationTokenSource.Dispose();
		}
		cancellationTokenSource = null;
	}

	private CancellationTokenSource GetOrCreateCancellationTokenSource()
	{
		if (this.cancellationTokenSource == null)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			this.cancellationTokenSource = cancellationTokenSource;
		}
		return this.cancellationTokenSource;
	}
}
