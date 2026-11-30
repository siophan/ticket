using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.CoroutineRunner;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.SceneLoader;

public class SceneLoader : ISceneLoader, IService, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public Action onLoaded;

		internal void _003CLoadInitialSceneAsync_003Eb__0()
		{
			Action action = onLoaded;
			if (onLoaded != null)
			{
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				IntPtr method = ((Delegate)action).method;
				IntPtr method_code = ((Delegate)action).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Action onLoaded;

		internal void _003CLoadMainSceneAsync_003Eb__0()
		{
			Action action = onLoaded;
			if (onLoaded != null)
			{
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				IntPtr method = ((Delegate)action).method;
				IntPtr method_code = ((Delegate)action).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private sealed class _003CLoadingSceneAsync_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string sceneName;

		public Action onLoaded;

		public Action<float> onLoading;

		public SceneLoader _003C_003E4__this;

		private AsyncOperation _003Coperation_003E5__2;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CLoadingSceneAsync_003Ed__10(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00ce: Expected I4, but got I8
			//IL_0059: Expected Obj, but got I4
			//IL_010c: Expected Obj, but got I
			//IL_008e: Expected Obj, but got I4
			//IL_0278: Expected I4, but got Obj
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Expected Obj, but got Unknown
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Expected Obj, but got Unknown
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Expected Obj, but got Unknown
			//IL_01eb: Expected Obj, but got I4
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Scene activeScene = SceneManager.GetActiveScene();
				Scene scene = default;
				string name = scene.name;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
				object obj = default;
				bool flag = obj != null;
				object obj2 = 0;
				if (flag)
				{
					goto IL_01f8;
				}
				AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
				_003Coperation_003E5__2 = asyncOperation;
				obj2 = 0;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_0252;
				}
				Action<float> action = onLoading;
				_003C_003E1__state = -1;
				if (onLoading != null)
				{
					float progress = _003Coperation_003E5__2.progress;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rsi_v11 (System.Action`1<System.Single>)+28]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v77 @ rsi_v11 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
				}
			}
			if (!_003Coperation_003E5__2.isDone)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			Scene sceneByName = SceneManager.GetSceneByName(sceneName);
			Scene scene2 = default;
			GameObject[] rootGameObjects = scene2.GetRootGameObjects();
			if (rootGameObjects != null)
			{
				object obj3 = rootGameObjects + 32;
				object obj4 = null;
				object obj5 = null;
				while ((nint)obj5 < rootGameObjects.Length)
				{
					ServicesInjector.Inject(obj3, InjectionMethod.GameObjectHierarchy);
					obj4++;
					obj3 += 8;
					object obj2 = 0;
					obj5 = obj4;
				}
				goto IL_01f8;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_01f8:
			Action action2 = onLoaded;
			if (onLoaded != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v113.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			goto IL_0252;
			IL_0252:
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

	private ICoroutineRunner coroutineRunner;

	public bool IsInitialSceneLoaded
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392979F]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			Scene activeScene = SceneManager.GetActiveScene();
			Scene scene = default;
			string name = scene.name;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
			bool result = default;
			return result;
		}
	}

	public bool IsMainSceneLoaded
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839297A0]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			Scene activeScene = SceneManager.GetActiveScene();
			Scene scene = default;
			string name = scene.name;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
			bool result = default;
			return result;
		}
	}

	public Scene GetActiveScene()
	{
		return SceneManager.GetActiveScene();
	}

	private void Construct(ICoroutineRunner coroutineRunner)
	{
		this.coroutineRunner = coroutineRunner;
	}

	public void LoadSceneAsync(string sceneName, Action<float> onLoading, Action onLoaded)
	{
		//IL_003e: Expected I, but got Obj
		//IL_00dd: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I
		//IL_00f4: Expected Obj, but got I4
		//IL_010a: Expected Obj, but got I
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0146: Expected Obj, but got I4
		ICoroutineRunner coroutineRunner = this.coroutineRunner;
		_003CLoadingSceneAsync_003Ed__10 obj = new _003CLoadingSceneAsync_003Ed__10(0);
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = 0;
		obj.sceneName = sceneName;
		obj.onLoading = onLoading;
		obj.onLoaded = onLoaded;
		nint num = (nint)coroutineRunner;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r9_v1 (Il2CppClass<GameScripts.Services.CoroutineRunner.ICoroutineRunner>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00b6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r9_v1 (Il2CppClass<GameScripts.Services.CoroutineRunner.ICoroutineRunner>)+90]");
		object obj2 = 0;
		int num2 = 0;
		while (true)
		{
			object obj3 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r8_v5+v103 @ rax_v15*8]");
			if (0 == (nint)typeof(ICoroutineRunner))
			{
				break;
			}
			num2++;
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r9_v1 (Il2CppClass<GameScripts.Services.CoroutineRunner.ICoroutineRunner>)+126]");
			if ((nint)num3 < (nint)0)
			{
				continue;
			}
			goto IL_00b6;
		}
		goto IL_00e7;
		IL_00b6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00c5;
		IL_00c5:
		object obj5 = default;
		object obj4 = obj5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rax_v10+8]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v171 @ r9_v2 (should have been resolved before IL gen)");
		goto IL_00e7;
		IL_00e7:
		object obj7 = num2 + num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r8_v5+8+v159 @ rcx_v14*8]");
		object obj8 = (nint)0 + (nint)19;
		object obj9 = obj8 << 4;
		obj5 = obj9 + num;
		goto IL_00c5;
	}

	public void LoadInitialSceneAsync(Action<float> onLoading = null, Action onLoaded = null)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals3.onLoaded = onLoaded;
		Action onLoaded2 = () =>
		{
			Action onLoaded3 = CS_0024_003C_003E8__locals3.onLoaded;
			if (CS_0024_003C_003E8__locals3.onLoaded != null)
			{
				IntPtr invoke_impl = ((Delegate)onLoaded3).invoke_impl;
				IntPtr method = ((Delegate)onLoaded3).method;
				IntPtr method_code = ((Delegate)onLoaded3).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		LoadSceneAsync("Initial", onLoading, onLoaded2);
	}

	public void LoadMainSceneAsync(Action<float> onLoading = null, Action onLoaded = null)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals3.onLoaded = onLoaded;
		Action onLoaded2 = () =>
		{
			Action onLoaded3 = CS_0024_003C_003E8__locals3.onLoaded;
			if (CS_0024_003C_003E8__locals3.onLoaded != null)
			{
				IntPtr invoke_impl = ((Delegate)onLoaded3).invoke_impl;
				IntPtr method = ((Delegate)onLoaded3).method;
				IntPtr method_code = ((Delegate)onLoaded3).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		LoadSceneAsync("Main", onLoading, onLoaded2);
	}

	private IEnumerator LoadingSceneAsync(string sceneName, Action<float> onLoading = null, Action onLoaded = null)
	{
		_003CLoadingSceneAsync_003Ed__10 obj = new _003CLoadingSceneAsync_003Ed__10(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.sceneName = sceneName;
		obj.onLoading = onLoading;
		obj.onLoaded = onLoaded;
		return obj;
	}

	private void InjectAllObjectsInCurrentScene(string sceneName)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		Scene sceneByName = SceneManager.GetSceneByName(sceneName);
		Scene scene = default;
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		object obj = rootGameObjects + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < rootGameObjects.Length)
		{
			ServicesInjector.Inject(obj, InjectionMethod.GameObjectHierarchy);
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}
}
