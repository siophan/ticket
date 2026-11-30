using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Common;

public class DeactivateOnStart : MonoBehaviour
{
	private sealed class _003C_003CStart_003Eg__Delay_007C1_0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DeactivateOnStart _003C_003E4__this;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003C_003CStart_003Eg__Delay_007C1_0_003Ed(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0031: Expected I4, but got I8
			//IL_007a: Expected I4, but got I8
			//IL_00ec: Expected I4, but got Obj
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (_003C_003E1__state == 1)
			{
				_003C_003E1__state = -1;
				if ((object)_003C_003E4__this != null)
				{
					GameObject gameObject = _003C_003E4__this.gameObject;
					if ((object)gameObject != null)
					{
						gameObject.SetActive(value: false);
						goto IL_00d8;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_00d8;
			IL_00d8:
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			NotSupportedException ex = new NotSupportedException();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			throw ex;
		}
	}

	private bool skipOneFrame = true;

	private void Start()
	{
		if (!skipOneFrame)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
			return;
		}
		_003C_003CStart_003Eg__Delay_007C1_0_003Ed obj = new _003C_003CStart_003Eg__Delay_007C1_0_003Ed(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		Coroutine coroutine = StartCoroutine(obj);
	}

	private void Deactivate()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	private IEnumerator _003CStart_003Eg__Delay_007C1_0()
	{
		_003C_003CStart_003Eg__Delay_007C1_0_003Ed obj = new _003C_003CStart_003Eg__Delay_007C1_0_003Ed(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		return obj;
	}
}
