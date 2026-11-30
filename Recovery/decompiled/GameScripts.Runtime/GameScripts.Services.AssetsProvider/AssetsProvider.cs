using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.AssetsProvider;

public class AssetsProvider : IAssetsProvider, IService, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass5_0<T> where T : class
	{
		public Action<T> onComplete;

		public AssetsProvider _003C_003E4__this;

		public AssetReference assetReference;

		public AsyncOperationHandle<T> handle;

		internal unsafe void _003CLoad_003Eb__0(AsyncOperationHandle completedHandle)
		{
			//IL_0032: Expected Ref, but got VT
			Action<T> action = onComplete;
			if (onComplete != null)
			{
				object result = ((AsyncOperationHandle*)completedHandle)->Result;
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v4 @ rbx_v1 (System.Action`1<T>)+18] (should have been resolved before IL gen)");
			}
		}

		internal unsafe void _003CLoad_003Eb__1(AsyncOperationHandle<T> completedHandle)
		{
			//IL_001c: Expected I, but got Obj
			//IL_004c: Expected VT, but got Ref
			//IL_0072: Expected I, but got Obj
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Expected Obj, but got Unknown
			AssetsProvider assetsProvider = _003C_003E4__this;
			AssetReference assetReference = this.assetReference;
			nint num = (nint)assetReference;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ rdx_v2 (Il2CppClass<UnityEngine.AddressableAssets.AssetReference>)+1A0] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46FE0");
			System.__Canon key = default;
			object obj = default;
			((Dictionary<System.__Canon, AsyncOperationHandle>)(object)assetsProvider.loadedAssets).Add(key, (AsyncOperationHandle)(&obj));
			AssetsProvider assetsProvider2 = _003C_003E4__this;
			AssetReference assetReference2 = this.assetReference;
			nint num2 = (nint)assetReference2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v208 @ rdx_v6 (Il2CppClass<UnityEngine.AddressableAssets.AssetReference>)+1A0] (should have been resolved before IL gen)");
			string key2 = default;
			bool flag = assetsProvider2.currentlyLoadingAssets.Remove(key2);
			Action<T> action = onComplete;
			if (onComplete != null)
			{
				nint num3 = 0;
				object obj2 = this + 40;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E465E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v214 @ rdi_v5 (System.Action`1<T>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0<T> where T : class
	{
		public List<T> assets;

		public Action<List<T>> onComplete;

		public string label;

		internal void _003CLoad_003Eb__0(T asset)
		{
			List<T> list = assets;
			T[] items = list._items;
			int version = list._version + 1;
			list._version = version;
			if (list._size >= items.Length)
			{
				((List<System.__Canon>)(object)list).AddWithResize((System.__Canon)(object)asset);
				return;
			}
			int size = list._size + 1;
			list._size = size;
			int num = default;
			items[num] = asset;
		}

		internal void _003CLoad_003Eb__1(AsyncOperationHandle<IList<T>> operation)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46810");
			object obj = default;
			if ((nint)obj != 1)
			{
				string message = "Failed to load assets with label: " + label;
				Debug.LogError(message);
				Action<List<T>> action = onComplete;
				if (onComplete == null)
				{
					return;
				}
				List<T> list = null;
			}
			else
			{
				Action<List<T>> action = onComplete;
				if (onComplete == null)
				{
					return;
				}
				List<T> list = assets;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v132 @ rcx_v3 (System.Action`1<System.Collections.Generic.List`1<T>>)+18] (should have been resolved before IL gen)");
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CInstantiateAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public AssetsProvider _003C_003E4__this;

		public AssetReference assetReference;

		public InjectionMethod injectionMethod;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_01ad: Expected Obj, but got I
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_0666: Expected Obj, but got I
			//IL_066f: Invalid comparison between VT and I4
			//IL_0204: Expected Obj, but got I
			//IL_024b: Expected Obj, but got I
			//IL_0261: Expected Obj, but got I
			//IL_027b: Expected Obj, but got I4
			//IL_0457: Expected I4, but got I8
			//IL_0468: Invalid comparison between VT and I4
			//IL_030c: Invalid comparison between VT and I4
			//IL_035f: Expected VT, but got I
			//IL_0496: Expected Obj, but got I
			//IL_03be: Expected Obj, but got I
			//IL_03d8: Expected Obj, but got I4
			//IL_03e0: Expected VT, but got Obj
			//IL_04dd: Expected Obj, but got I
			//IL_04f3: Expected Obj, but got I
			//IL_050d: Expected Obj, but got I4
			//IL_0392: Expected Obj, but got Ref
			//IL_0392: Expected Obj, but got I
			//IL_06bc: Expected Obj, but got VT
			//IL_00dc: Expected I, but got Obj
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_03fb: Expected Obj, but got Ref
			//IL_0542: Expected Obj, but got I
			//IL_0136: Expected Obj, but got I
			//IL_05bf: Expected Obj, but got I
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cd: Expected Obj, but got Unknown
			//IL_0555: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Expected Obj, but got Unknown
			UniTask<GameObject>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__10)+48]");
				nint num = 0;
				_003C_003Eu__1 = (UniTask<GameObject>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				UniTask<GameObject>.Awaiter awaiter2 = (UniTask<GameObject>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805670");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v36 (Il2CppMethodInfo)+38]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v36 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				UniTask<GameObject>.Awaiter awaiter4 = default;
				UniTask<GameObject>.Awaiter awaiter3 = awaiter4;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter3 = awaiter4;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v51+18]");
				object obj2 = 0;
				bool flag2 = awaiter3 == (UniTask<GameObject>.Awaiter)(object)0;
				nint num3 = 0;
				IntPtr intPtr = default;
				nint num = intPtr;
				awaiter = awaiter4;
				UniTask<GameObject>.Awaiter awaiter2 = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v37+38]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v37+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v53+28]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rax_v55+12D]");
					object obj5 = (nint)0 & (nint)1;
					bool flag3 = obj5 == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj7 = default;
					bool flag4 = obj7 != null;
					num3 = intPtr;
					num = intPtr;
					awaiter = awaiter4;
					awaiter2 = awaiter3;
					if (!flag4)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter4;
						bool flag5 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder<GameObject>)(object)0;
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon> reference = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>*)null;
						if (!flag5)
						{
							reference = ref System.Runtime.CompilerServices.Unsafe.As<_003CInstantiateAsync_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CInstantiateAsync_003Ed__10, System.__Canon>.SetStateMachine(ref this, ref reference);
						}
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v614 @ rax_v61 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.GameObject>>)+A0]");
						UniTask<GameObject> uniTask = (UniTask<GameObject>)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v614 @ rax_v61 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.GameObject>>)+A0]");
						if ((nint)0 == 0)
						{
							uniTask = ((AssetsProvider)0).Load<GameObject>((AssetReference)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
						}
						AssetsProvider source = (AssetsProvider)uniTask.source;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ rax_v64 (GameScripts.Services.AssetsProvider.AssetsProvider)+12D]");
						object obj8 = (nint)0 & (nint)1;
						bool flag6 = obj8 == null;
						object obj9 = !flag6;
						UniTask<GameObject> uniTask2 = (UniTask<GameObject>)source;
						if (obj9 == null)
						{
							uniTask2 = source.Load<GameObject>((AssetReference)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			GameObject result = awaiter.GetResult();
			bool activeSelf = result.activeSelf;
			result.SetActive(value: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(result);
			ServicesInjector.Inject(gameObject, injectionMethod);
			if ((object)gameObject != null)
			{
				bool flag7 = (object)gameObject.GetType() != typeof(GameObject);
				GameObject gameObject2 = null;
				if (!flag7)
				{
					gameObject2 = gameObject;
				}
				if ((object)gameObject2 == null)
				{
					nint num6 = (nint)gameObject;
					nint num7 = (nint)typeof(Component);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rdx_v17 (Il2CppClass<UnityEngine.Component>)+128]");
					object obj10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v428 @ r8_v13 (Il2CppClass<UnityEngine.GameObject>)+128]");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v432 @ rdx_v17 (Il2CppClass<UnityEngine.Component>)+128]");
					if (num8 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v428 @ r8_v13 (Il2CppClass<UnityEngine.GameObject>)+A8]");
						object obj11 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v437 @ rax_v36+FFFFFFF8+v436 @ rax_v35*8]");
						if (0 == (nint)typeof(Component))
						{
							GameObject gameObject3 = ((Component)(object)gameObject).gameObject;
							gameObject3.SetActive(value: true);
						}
					}
				}
				else
				{
					gameObject2.SetActive(value: true);
				}
			}
			result.SetActive(activeSelf);
			_003C_003E1__state = -2;
			nint num9 = 0;
			if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder<GameObject>)(object)0)
			{
				return;
			}
			AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = _003C_003Et__builder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v513 @ rcx_v13 (Il2CppMethodInfo)+38]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v513 @ rcx_v13 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rax_v16+10]");
			object obj13 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v633 @ rdx_v13+12D]");
			object obj14 = (nint)0 & (nint)1;
			bool flag8 = obj14 == null;
			object obj15 = !flag8;
			if (obj15 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				object obj16 = default;
				obj13 = obj16;
			}
			object obj17 = asyncUniTaskMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ r9_v3+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_057e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ r9_v3+90]");
			object obj18 = 0;
			GameObject gameObject4 = null;
			while (true)
			{
				object obj19 = (object)gameObject4 + (object)gameObject4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v695 @ r8_v11+v700 @ rax_v24*8]");
				if (0 == (nint)obj13)
				{
					break;
				}
				gameObject4 = (GameObject)(gameObject4 + 1);
				GameObject gameObject5 = gameObject4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ r9_v3+126]");
				if ((nint)gameObject5 < 0)
				{
					continue;
				}
				goto IL_057e;
			}
			object obj20 = (object)gameObject4 + (object)gameObject4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v695 @ r8_v11+8+v762 @ rcx_v21*8]");
			object obj21 = (nint)0 + (nint)2;
			object obj22 = obj21 + 19;
			object obj23 = obj22 << 4;
			object obj24 = obj23 + obj17;
			goto IL_058d;
			IL_057e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_058d;
			IL_058d:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v759 @ rax_v18] (should have been resolved before IL gen)");
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CInstantiateAsync_003Ed__9<T> : IAsyncStateMachine where T : UnityEngine.Object
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public AssetsProvider _003C_003E4__this;

		public AssetReference assetReference;

		public InjectionMethod injectionMethod;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0117: Expected Obj, but got I
			//IL_001e: Expected VT, but got I8
			//IL_002e: Expected VT, but got I
			//IL_041a: Expected Obj, but got I
			//IL_0423: Invalid comparison between VT and I4
			//IL_016e: Expected Obj, but got I
			//IL_01b5: Expected Obj, but got I
			//IL_01cb: Expected Obj, but got I
			//IL_01e5: Expected Obj, but got I4
			//IL_0070: Expected Obj, but got I
			//IL_023c: Expected VT, but got Obj
			//IL_00d3: Expected VT, but got I8
			//IL_00df: Expected VT, but got Ref
			//IL_00ec: Expected Ref, but got VT
			//IL_031b: Expected Obj, but got I
			//IL_032b: Expected Obj, but got I
			//IL_0372: Expected Obj, but got I
			//IL_0388: Expected Obj, but got I
			//IL_03a2: Expected Obj, but got I4
			//IL_03d9: Expected Obj, but got I
			//IL_02e9: Expected Obj, but got I
			//IL_02f1: Expected VT, but got Obj
			UniTask<GameObject>.Awaiter awaiter;
			_003CInstantiateAsync_003Ed__9<T> obj;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) == null)
			{
				_ = 0;
				_ = 0;
				obj = (_003CInstantiateAsync_003Ed__9<T>)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1<T>)+38]");
				awaiter = (UniTask<GameObject>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805670");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ rcx_v20 (Il2CppMethodInfo)+38]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ rcx_v20 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				UniTask<GameObject>.Awaiter awaiter3 = default;
				UniTask<GameObject>.Awaiter awaiter2 = awaiter3;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter2 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rax_v27+18]");
				object obj3 = 0;
				bool flag2 = awaiter2 == (UniTask<GameObject>.Awaiter)(object)0;
				awaiter = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rcx_v21+38]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rcx_v21+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v29+28]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ rax_v31+12D]");
					object obj6 = (nint)0 & (nint)1;
					bool flag3 = obj6 == null;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj8 = default;
					bool flag4 = obj8 != null;
					awaiter = awaiter3;
					if (!flag4)
					{
						obj = (_003CInstantiateAsync_003Ed__9<T>)obj8;
						nint num2 = 0;
						IntPtr intPtr = num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ rdi_v5 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1::MoveNext>>)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1<T>)+8]");
						bool flag5 = (nint)0 != 0;
						UniTask<GameObject>.Awaiter awaiter4 = awaiter2;
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon> reference = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>*)null;
						if (!flag5)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ rdi_v5 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1::MoveNext>>)+38]");
							object obj9 = 0;
							awaiter4 = (UniTask<GameObject>.Awaiter)obj9;
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CInstantiateAsync_003Ed__9<System.__Canon>, System.__Canon>.SetStateMachine(ref System.Runtime.CompilerServices.Unsafe.As<_003CInstantiateAsync_003Ed__9<T>, _003CInstantiateAsync_003Ed__9<System.__Canon>>(ref this), ref System.Runtime.CompilerServices.Unsafe.As<_003CInstantiateAsync_003Ed__9<T>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ rdi_v5 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1::MoveNext>>)+20]");
						object obj10 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ rax_v39+A0]");
						object obj11 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ rax_v39+A0]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A840");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v547 @ rax_v41+10]");
						object obj12 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ rax_v43+12D]");
						object obj13 = (nint)0 & (nint)1;
						bool flag6 = obj13 == null;
						object obj14 = !flag6;
						if (obj14 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ rdi_v5 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1::MoveNext>>)+38]");
						object obj15 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			GameObject result = awaiter.GetResult();
			bool activeSelf = result.activeSelf;
			result.SetActive(value: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(result);
			GameObject gameObject2 = (GameObject)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18094F2A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<InstantiateAsync>d__9`1<T>)+30]");
			object obj16 = default;
			ServicesInjector.Inject(obj16, InjectionMethod.None);
			Activate((UnityEngine.Object)obj16);
			result.SetActive(activeSelf);
			obj = (_003CInstantiateAsync_003Ed__9<T>)4294967294L;
			AsyncUniTaskMethodBuilder<System.__Canon> asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder<System.__Canon>*)asyncUniTaskMethodBuilder)->SetResult((System.__Canon)obj16);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLoad_003Ed__4<T> : IAsyncStateMachine where T : class
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public AssetsProvider _003C_003E4__this;

		public AssetReference assetReference;

		private UniTask<T>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_061b: Expected Obj, but got I
			//IL_001e: Expected VT, but got I8
			//IL_002e: Expected Obj, but got I
			//IL_008e: Expected VT, but got I8
			//IL_009e: Expected Obj, but got I
			//IL_06a0: Expected Obj, but got I8
			//IL_0125: Expected Obj, but got I
			//IL_06ed: Expected VT, but got Obj
			//IL_06f9: Expected VT, but got Ref
			//IL_0706: Expected Ref, but got VT
			//IL_015a: Expected Obj, but got I
			//IL_05e7: Expected Obj, but got I
			//IL_05f8: Expected Obj, but got I4
			//IL_0605: Expected Obj, but got I8
			//IL_017c: Expected Obj, but got I
			//IL_01b1: Expected Obj, but got I
			//IL_0442: Expected VT, but got I4
			//IL_0442: Expected Obj, but got Ref
			//IL_0442: Expected VT, but got Ref
			//IL_0461: Expected Obj, but got I
			//IL_0471: Expected Obj, but got I
			//IL_0493: Expected Obj, but got VT
			//IL_01e8: Expected Obj, but got I
			//IL_06b5: Expected Obj, but got I
			//IL_0713: Expected Obj, but got VT
			//IL_04b3: Expected Obj, but got VT
			//IL_0227: Expected VT, but got Ref
			//IL_0227: Expected Obj, but got I
			//IL_04c8: Expected Obj, but got I
			//IL_050f: Expected Obj, but got I
			//IL_0525: Expected Obj, but got I
			//IL_053f: Expected Obj, but got I4
			//IL_0292: Expected VT, but got I4
			//IL_0292: Expected Obj, but got Ref
			//IL_0292: Expected VT, but got Ref
			//IL_058c: Expected VT, but got I4
			//IL_05a7: Expected Obj, but got Ref
			//IL_02b1: Expected Obj, but got I
			//IL_02c1: Expected Obj, but got I
			//IL_02e3: Expected Obj, but got VT
			//IL_0676: Expected Obj, but got I
			//IL_06da: Expected Obj, but got VT
			//IL_0303: Expected Obj, but got VT
			//IL_0318: Expected Obj, but got I
			//IL_035f: Expected Obj, but got I
			//IL_0375: Expected Obj, but got I
			//IL_038f: Expected Obj, but got I4
			//IL_03dc: Expected VT, but got I4
			//IL_03f7: Expected Obj, but got Ref
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ rcx_v2 (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1<T>)+20]");
			object obj = 0;
			object obj3 = default;
			_003CLoad_003Ed__4<T> obj2;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) == null)
			{
				_ = 0;
				_ = 0;
				obj2 = (_003CLoad_003Ed__4<T>)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ rcx_v2 (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1<T>)+30]");
				obj3 = 0;
				nint num = 0;
				goto IL_0638;
			}
			System.__Canon result2;
			object obj7;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) == (void*)1)
			{
				_ = 0;
				_ = 0;
				obj2 = (_003CLoad_003Ed__4<T>)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ rcx_v2 (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1<T>)+30]");
				obj3 = 0;
				nint num2 = 0;
			}
			else
			{
				nint num3 = 0;
				object obj4 = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ rcx_v2 (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1<T>)+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ rcx_v2 (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1<T>)+28]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rax_v15 (System.Object)+18]");
				object obj5 = 0;
				object obj6 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v600 @ rdx_v16+1A0] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r15_v1+10]");
				string key = default;
				if (((Dictionary<string, AsyncOperationHandle>)0).TryGetValue(key, out var value))
				{
					object result = value.Result;
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v723 @ rdx_v21 (Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1::MoveNext>)+10]");
					bool flag = ((Dictionary<string, AsyncOperationHandle>)result).TryGetValue((string)0, out value);
					result2 = (System.__Canon)flag;
					obj7 = 4294967294L;
					goto IL_06e5;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rax_v15 (System.Object)+18]");
				object obj8 = 0;
				object obj9 = obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v683 @ rdx_v25+1A0] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r15_v1+18]");
				string key2 = default;
				bool cancelImmediately = default;
				bool autoReleaseWhenCanceled = default;
				AsyncOperationHandle<System.__Canon> asyncOperationHandle = default;
				if (((Dictionary<string, AsyncOperationHandle>)0).TryGetValue(key2, out var _))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1808063F0");
					CancellationToken exitCancellationToken = Application.exitCancellationToken;
					object obj10 = default;
					UniTask<System.__Canon> uniTask = AddressablesAsyncExtensions.ToUniTask((AsyncOperationHandle<System.__Canon>)(&obj10), (IProgress<float>)(&obj3), PlayerLoopTiming.Initialization, (CancellationToken)8, cancelImmediately, autoReleaseWhenCanceled);
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v874 @ rax_v45 (Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1::MoveNext>)+30]");
					object obj11 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v875 @ rcx_v35+38]");
					object obj12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v875 @ rcx_v35+38]");
					bool flag2 = (nint)0 != 0;
					object obj13 = asyncOperationHandle;
					if (!flag2)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						obj13 = asyncOperationHandle;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v893 @ rax_v47+18]");
					object obj14 = 0;
					if (obj13 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v894 @ rcx_v36+38]");
						object obj15 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v894 @ rcx_v36+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v934 @ rax_v51+28]");
						object obj16 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v961 @ rax_v53+12D]");
						object obj17 = (nint)0 & (nint)1;
						bool flag3 = obj17 == null;
						object obj18 = !flag3;
						if (obj18 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
						object obj19 = default;
						if (obj19 == null)
						{
							obj2 = (_003CLoad_003Ed__4<T>)0;
							nint num6 = 0;
							object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800572F0");
							return;
						}
					}
					obj3 = asyncOperationHandle;
					nint num = 0;
					goto IL_0638;
				}
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18073CD80");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rax_v15 (System.Object)+18]");
				object obj21 = 0;
				object obj22 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v822 @ rdx_v39+1A0] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46FE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r15_v1+18]");
				System.__Canon key3 = default;
				((Dictionary<System.__Canon, AsyncOperationHandle>)0).Add(key3, (AsyncOperationHandle)(&asyncOperationHandle));
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v905 @ r8_v27 (Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1::MoveNext>)+58]");
				Action<AsyncOperationHandle<System.__Canon>> value3 = new Action<AsyncOperationHandle<System.__Canon>>(obj4, (IntPtr)0);
				nint num9 = 0;
				AsyncOperationHandle<System.__Canon> asyncOperationHandle2 = default;
				asyncOperationHandle2.Completed += value3;
				CancellationToken exitCancellationToken2 = Application.exitCancellationToken;
				UniTask<System.__Canon> uniTask2 = AddressablesAsyncExtensions.ToUniTask((AsyncOperationHandle<System.__Canon>)(&obj3), (IProgress<float>)(&asyncOperationHandle), PlayerLoopTiming.Initialization, (CancellationToken)8, cancelImmediately, autoReleaseWhenCanceled);
				nint num10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v990 @ rax_v77 (Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__4`1::MoveNext>)+30]");
				object obj23 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v991 @ rcx_v58+38]");
				object obj24 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v991 @ rcx_v58+38]");
				bool flag4 = (nint)0 != 0;
				object obj25 = asyncOperationHandle;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					obj25 = asyncOperationHandle;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1006 @ rax_v79+18]");
				object obj26 = 0;
				if (obj25 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1007 @ rcx_v59+38]");
					object obj27 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1007 @ rcx_v59+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1038 @ rax_v83+28]");
					object obj28 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1050 @ rax_v85+12D]");
					object obj29 = (nint)0 & (nint)1;
					bool flag5 = obj29 == null;
					object obj30 = !flag5;
					if (obj30 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj31 = default;
					if (obj31 == null)
					{
						obj2 = (_003CLoad_003Ed__4<T>)1;
						nint num11 = 0;
						object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800572F0");
						return;
					}
				}
				obj3 = asyncOperationHandle;
				nint num2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805A39B0");
			System.__Canon _Canon = default;
			result2 = _Canon;
			goto IL_0693;
			IL_0638:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805A39B0");
			System.__Canon _Canon2 = default;
			result2 = _Canon2;
			goto IL_0693;
			IL_0693:
			obj7 = 4294967294L;
			goto IL_06e5;
			IL_06e5:
			obj2 = (_003CLoad_003Ed__4<T>)obj7;
			AsyncUniTaskMethodBuilder<System.__Canon> asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder<System.__Canon>*)asyncUniTaskMethodBuilder)->SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLoad_003Ed__8<T> : IAsyncStateMachine where T : class
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<T>> _003C_003Et__builder;

		public string label;

		private AsyncOperationHandle<IList<T>> _003Chandle_003E5__2;

		private UniTask<IList<T>>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001e: Expected VT, but got I8
			//IL_002e: Expected Obj, but got I
			//IL_0477: Expected Obj, but got Ref
			//IL_025f: Expected Obj, but got Ref
			//IL_00b8: Expected VT, but got I4
			//IL_00b8: Expected Obj, but got Ref
			//IL_00b8: Expected VT, but got Ref
			//IL_020f: Expected Obj, but got I
			//IL_00d7: Expected Obj, but got I
			//IL_00e7: Expected Obj, but got I
			//IL_04d8: Expected VT, but got I8
			//IL_04f0: Expected VT, but got Ref
			//IL_04fd: Expected Ref, but got VT
			//IL_04ae: Expected Obj, but got I
			//IL_013e: Expected Obj, but got I
			//IL_0185: Expected Obj, but got I
			//IL_019b: Expected Obj, but got I
			//IL_01b5: Expected Obj, but got I4
			//IL_029a: Expected VT, but got I4
			//IL_02ba: Expected Obj, but got I
			//IL_036d: Expected Obj, but got I
			//IL_037d: Expected Obj, but got I
			//IL_03c4: Expected Obj, but got I
			//IL_03da: Expected Obj, but got I
			//IL_03f4: Expected Obj, but got I4
			//IL_042b: Expected Obj, but got I
			//IL_033b: Expected Obj, but got I
			object obj2 = default;
			_003CLoad_003Ed__8<T> obj;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) == null)
			{
				_ = 0;
				_ = 0;
				obj = (_003CLoad_003Ed__8<T>)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__8`1<T>)+40]");
				obj2 = 0;
				nint num = 0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18073D8C0");
				CancellationToken exitCancellationToken = Application.exitCancellationToken;
				object obj3 = default;
				bool cancelImmediately = default;
				bool autoReleaseWhenCanceled = default;
				UniTask<System.__Canon> uniTask = AddressablesAsyncExtensions.ToUniTask((AsyncOperationHandle<System.__Canon>)(&obj3), (IProgress<float>)(&obj2), PlayerLoopTiming.Initialization, (CancellationToken)8, cancelImmediately, autoReleaseWhenCanceled);
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v369 @ rax_v28 (Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__8`1::MoveNext>)+18]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ rcx_v27+38]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ rcx_v27+38]");
				bool flag = (nint)0 != 0;
				object obj7 = default;
				object obj6 = obj7;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					obj6 = obj7;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v433 @ rax_v30+18]");
				object obj8 = 0;
				if (obj6 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ rcx_v28+38]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ rcx_v28+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ rax_v34+28]");
					object obj10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v487 @ rax_v36+12D]");
					object obj11 = (nint)0 & (nint)1;
					bool flag2 = obj11 == null;
					object obj12 = !flag2;
					if (obj12 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj13 = default;
					if (obj13 == null)
					{
						obj = (_003CLoad_003Ed__8<T>)0;
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v492 @ rax_v39 (Il2CppMethodRgctx<GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__8`1::MoveNext>)+20]");
						object obj14 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rdi_v4+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__8`1<T>)+8]");
						bool flag3 = (nint)0 != 0;
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon> reference = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>*)null;
						object obj15 = obj6;
						if (!flag3)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rdi_v4+38]");
							object obj16 = 0;
							obj15 = obj16;
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoad_003Ed__8<System.__Canon>, System.__Canon>.SetStateMachine(ref System.Runtime.CompilerServices.Unsafe.As<_003CLoad_003Ed__8<T>, _003CLoad_003Ed__8<System.__Canon>>(ref this), ref System.Runtime.CompilerServices.Unsafe.As<_003CLoad_003Ed__8<T>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rdi_v4+20]");
						object obj17 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v550 @ rax_v43+A0]");
						object obj18 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v550 @ rax_v43+A0]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A840");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ rax_v45+10]");
						object obj19 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v568 @ rax_v47+12D]");
						object obj20 = (nint)0 & (nint)1;
						bool flag4 = obj20 == null;
						object obj21 = !flag4;
						if (obj21 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rdi_v4+38]");
						object obj22 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
				obj2 = obj7;
				nint num = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805A39B0");
			nint num4 = 0;
			object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46810");
			object obj24 = default;
			System.__Canon result;
			if ((nint)obj24 != 1)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AssetsProvider.AssetsProvider+<Load>d__8`1<T>)+20]");
				string message = "Failed to load assets with label: " + (string)0;
				Debug.LogError(message);
				nint num5 = 0;
				System.__Canon _Canon = null;
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2000");
				result = _Canon;
			}
			else
			{
				nint num7 = 0;
				object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E465E0");
				nint num8 = 0;
				IEnumerable<System.__Canon> collection = default;
				List<System.__Canon> list = new List<System.__Canon>(collection);
				result = (System.__Canon)(object)list;
			}
			obj = (_003CLoad_003Ed__8<T>)4294967294L;
			_ = 0;
			_ = 0;
			AsyncUniTaskMethodBuilder<System.__Canon> asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder<System.__Canon>*)asyncUniTaskMethodBuilder)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLoadAdditiveSceneAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Scene> _003C_003Et__builder;

		public AssetReferenceScene sceneReference;

		public AssetsProvider _003C_003E4__this;

		private UniTask<SceneInstance>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0208: Expected I4, but got Obj
			//IL_0208: Expected Obj, but got Ref
			//IL_0226: Expected Obj, but got Ref
			//IL_0050: Expected VT, but got I4
			//IL_006b: Expected I4, but got I8
			//IL_0074: Expected VT, but got I4
			//IL_0092: Expected I4, but got I8
			//IL_00a3: Invalid comparison between VT and I4
			//IL_0265: Expected I, but got Obj
			//IL_00d1: Expected VT, but got I
			//IL_0118: Expected VT, but got Obj
			//IL_012e: Expected Obj, but got I
			//IL_0148: Expected Obj, but got I4
			//IL_02a7: Expected VT, but got Ref
			//IL_062e: Expected Obj, but got VT
			//IL_0167: Expected Ref, but got VT
			//IL_02d4: Expected VT, but got I
			//IL_02ea: Expected Obj, but got I
			//IL_0188: Expected Obj, but got I
			//IL_0697: Expected Obj, but got I
			//IL_06a0: Invalid comparison between VT and I4
			//IL_06b6: Expected Obj, but got I
			//IL_0663: Expected Obj, but got I4
			//IL_0673: Invalid comparison between I and VT
			//IL_0575: Expected Obj, but got I4
			//IL_058b: Expected Obj, but got I
			//IL_0594: Unknown result type (might be due to invalid IL or missing references)
			//IL_0599: Expected Obj, but got Unknown
			//IL_0341: Expected Obj, but got I
			//IL_0388: Expected Obj, but got I
			//IL_039e: Expected Obj, but got I
			//IL_03b8: Expected Obj, but got I4
			//IL_0401: Expected Obj, but got I
			//IL_044f: Invalid comparison between VT and I4
			//IL_04a2: Expected Obj, but got I
			//IL_0500: Expected Obj, but got I
			//IL_051a: Expected Obj, but got I4
			AssetsProvider assetsProvider = _003C_003E4__this;
			if (_003C_003E1__state != 0)
			{
				UnityAction<Scene, LoadSceneMode> value = InjectAdditiveScene;
				SceneManager.sceneLoaded += value;
			}
			object obj = default;
			UniTask<SceneInstance>.Awaiter awaiter2;
			if (obj == null)
			{
				_003C_003Eu__1 = (UniTask<SceneInstance>.Awaiter)0;
				_ = 0;
				_ = 0;
				_003C_003E1__state = -1;
				UniTask<SceneInstance>.Awaiter awaiter = (UniTask<SceneInstance>.Awaiter)0;
				awaiter2 = _003C_003Eu__1;
			}
			else
			{
				UniTask<SceneInstance>.Awaiter awaiter3 = default;
				SceneReleaseMode releaseMode = default;
				AsyncOperationHandle<SceneInstance> asyncOperationHandle = Addressables.LoadSceneAsync((object)(&awaiter3), (LoadSceneMode)sceneReference, activateOnLoad: true, 1, releaseMode);
				bool flag = _003C_003E4__this == null;
				object obj2 = (object)(&awaiter3);
				if (flag)
				{
					throw new NullReferenceException();
				}
				obj2 = sceneReference;
				if (sceneReference == null)
				{
					throw new NullReferenceException();
				}
				nint num = (nint)obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v386 @ rdx_v12 (Il2CppClass<System.Object>)+1A0] (should have been resolved before IL gen)");
				if (assetsProvider.loadedScenes == null)
				{
					throw new NullReferenceException();
				}
				System.__Canon key = default;
				((Dictionary<System.__Canon, AsyncOperationHandle<SceneInstance>>)(object)assetsProvider.loadedScenes).set_Item(key, (AsyncOperationHandle<SceneInstance>)(&awaiter3));
				CancellationToken exitCancellationToken = Application.exitCancellationToken;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180739FD0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v675 @ rax_v45+10]");
				UniTask<SceneInstance>.Awaiter awaiter = (UniTask<SceneInstance>.Awaiter)0;
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rcx_v29 (Il2CppMethodInfo)+38]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v719 @ rcx_v29 (Il2CppMethodInfo)+38]");
				bool flag2 = (nint)0 != 0;
				UniTask<SceneInstance>.Awaiter awaiter4 = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter4 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rax_v48+18]");
				object obj4 = 0;
				bool flag3 = awaiter4 == (UniTask<SceneInstance>.Awaiter)(object)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v675 @ rax_v45+20]");
				object obj5 = 0;
				awaiter2 = awaiter3;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rcx_v30+38]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rcx_v30+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v746 @ rax_v50+28]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v759 @ rax_v52+12D]");
					object obj8 = (nint)0 & (nint)1;
					bool flag4 = obj8 == null;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj10 = default;
					bool flag5 = obj10 != null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v675 @ rax_v45+20]");
					obj5 = 0;
					awaiter2 = awaiter3;
					if (!flag5)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v675 @ rax_v45+20]");
						_ = 0;
						bool flag6 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder<Scene>)(object)0;
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Scene> runnerPromiseFieldRef = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Scene>*)null;
						if (!flag6)
						{
							runnerPromiseFieldRef = ref System.Runtime.CompilerServices.Unsafe.As<_003CLoadAdditiveSceneAsync_003Ed__16, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Scene>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadAdditiveSceneAsync_003Ed__16, Scene>.SetStateMachine(ref this, ref runnerPromiseFieldRef);
						}
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v823 @ rax_v58 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.SceneManagement.Scene>>)+A0]");
						object obj11 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v823 @ rax_v58 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.SceneManagement.Scene>>)+A0]");
						if ((nint)0 == 0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadAdditiveSceneAsync_003Ed__16, Scene>.SetStateMachine(ref *(_003CLoadAdditiveSceneAsync_003Ed__16*)null, ref runnerPromiseFieldRef);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v835 @ rax_v60+10]");
						ref _003CLoadAdditiveSceneAsync_003Ed__16 stateMachine = ref *(_003CLoadAdditiveSceneAsync_003Ed__16*)null;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v841 @ rax_v62 (<LoadAdditiveSceneAsync>d__16&)+12D]");
						object obj12 = (nint)0 & (nint)1;
						bool flag7 = obj12 == null;
						object obj13 = !flag7;
						if (obj13 == null)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadAdditiveSceneAsync_003Ed__16, Scene>.SetStateMachine(ref stateMachine, ref runnerPromiseFieldRef);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA980");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA0F0");
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA880");
			LightProbes.Tetrahedralize();
			SceneInstance result = awaiter2.GetResult();
			_003C_003E1__state = -2;
			nint num5 = 0;
			if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder<Scene>)(object)0)
			{
				return;
			}
			AsyncUniTaskMethodBuilder<Scene> asyncUniTaskMethodBuilder = _003C_003Et__builder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rcx_v8 (Il2CppMethodInfo)+38]");
			SceneInstance sceneInstance = (SceneInstance)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rcx_v8 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				sceneInstance = awaiter2.GetResult();
			}
			UniTask<SceneInstance>.Awaiter awaiter5 = (UniTask<SceneInstance>.Awaiter)sceneInstance.m_Operation;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ rdx_v5 (Cysharp.Threading.Tasks.UniTask`1<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>+Awaiter<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>)+12D]");
			object obj14 = (nint)0 & (nint)1;
			bool flag8 = obj14 == null;
			object obj15 = !flag8;
			SceneInstance sceneInstance2 = (SceneInstance)awaiter5;
			if (obj15 == null)
			{
				SceneInstance result2 = ((UniTask<SceneInstance>.Awaiter*)awaiter5)->GetResult();
				sceneInstance2 = result2;
			}
			object obj16 = asyncUniTaskMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v584 @ r9_v4+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_01c8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v584 @ r9_v4+90]");
			object obj17 = 0;
			int num6 = 0;
			while (true)
			{
				object obj18 = num6 + num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ r8_v9+v642 @ rax_v21*8]");
				if ((object)0 == (object)sceneInstance2)
				{
					break;
				}
				num6++;
				int num7 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v584 @ r9_v4+126]");
				if ((nint)num7 < (nint)0)
				{
					continue;
				}
				goto IL_01c8;
			}
			object obj19 = num6 + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ r8_v9+8+v705 @ rcx_v15*8]");
			object obj20 = (nint)0 + (nint)2;
			object obj21 = obj20 + 19;
			object obj22 = obj21 << 4;
			object obj23 = obj22 + obj16;
			goto IL_01d7;
			IL_01c8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_01d7;
			IL_01d7:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v702 @ rax_v15] (should have been resolved before IL gen)");
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CUnloadSceneAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AssetsProvider _003C_003E4__this;

		public AssetReferenceScene sceneReference;

		private UniTask<SceneInstance>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0051: Expected I, but got Obj
			//IL_0010: Expected VT, but got I4
			//IL_002b: Expected I4, but got I8
			//IL_0228: Expected I4, but got I8
			//IL_029f: Invalid comparison between VT and I4
			//IL_0247: Expected Ref, but got VT
			//IL_0247: Expected Obj, but got I4
			//IL_028a: Expected VT, but got Ref
			//IL_019c: Invalid comparison between VT and I4
			//IL_01e8: Expected Ref, but got VT
			//IL_020b: Expected Obj, but got I4
			//IL_020b: Expected Obj, but got Ref
			AssetsProvider assetsProvider = _003C_003E4__this;
			UniTask<SceneInstance>.Awaiter awaiter = default;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask<SceneInstance>.Awaiter)0;
				_ = 0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				goto IL_0116;
			}
			AssetReferenceScene assetReferenceScene = sceneReference;
			nint num = (nint)assetReferenceScene;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v227 @ rdx_v8 (Il2CppClass<GameScripts.Services.AssetsProvider.AssetReferenceScene>)+1A0] (should have been resolved before IL gen)");
			string key = default;
			bool flag = assetsProvider.loadedScenes.Remove(key, out var _);
			bool flag2 = !flag;
			nint num2 = 0;
			if (!flag2)
			{
				AsyncOperationHandle<SceneInstance> asyncOperationHandle = default;
				bool flag3 = asyncOperationHandle.IsValid();
				bool flag4 = !flag3;
				num2 = 0;
				if (!flag4)
				{
					object obj = default;
					AsyncOperationHandle<SceneInstance> asyncOperationHandle3 = default;
					AsyncOperationHandle<SceneInstance> asyncOperationHandle2 = Addressables.UnloadSceneAsync((AsyncOperationHandle<SceneInstance>)(&obj), (byte)(&asyncOperationHandle3) != 0);
					CancellationToken exitCancellationToken = Application.exitCancellationToken;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180739FD0");
					bool isCompleted = awaiter.IsCompleted;
					bool flag5 = !isCompleted;
					num2 = 8;
					if (!flag5)
					{
						goto IL_0116;
					}
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ rax_v26+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ rax_v26+20]");
					_ = 0;
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ rdi_v9 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CUnloadSceneAsync_003Ed__17>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CUnloadSceneAsync_003Ed__17, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					bool flag6 = ((Dictionary<string, AsyncOperationHandle<SceneInstance>>)null).Remove((string)(object)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise), out *(AsyncOperationHandle<SceneInstance>*)_003C_003Et__builder);
					nint num4 = 0;
					bool flag7 = flag6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v619 @ r8_v14 (Il2CppMethodRgctx<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder::AwaitUnsafeOnCompleted>)+18]");
					bool flag8 = ((Dictionary<string, AsyncOperationHandle<SceneInstance>>)(&awaiter)).Remove((string)flag7, out *(AsyncOperationHandle<SceneInstance>*)null);
					return;
				}
			}
			goto IL_0219;
			IL_0116:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA880");
			LightProbes.Tetrahedralize();
			goto IL_0219;
			IL_0219:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				bool flag9 = ((Dictionary<string, AsyncOperationHandle<SceneInstance>>)2).Remove((string)(object)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise), out *(AsyncOperationHandle<SceneInstance>*)_003C_003Et__builder);
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<string, AsyncOperationHandle> loadedAssets;

	private readonly Dictionary<string, AsyncOperationHandle> currentlyLoadingAssets;

	private readonly Dictionary<string, AsyncOperationHandle<SceneInstance>> loadedScenes;

	public AssetsProvider()
	{
		Dictionary<string, AsyncOperationHandle> dictionary = new Dictionary<string, AsyncOperationHandle>();
		loadedAssets = dictionary;
		Dictionary<string, AsyncOperationHandle> dictionary2 = new Dictionary<string, AsyncOperationHandle>();
		currentlyLoadingAssets = dictionary2;
		Dictionary<string, AsyncOperationHandle<SceneInstance>> dictionary3 = new Dictionary<string, AsyncOperationHandle<SceneInstance>>();
		loadedScenes = dictionary3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		AsyncOperationHandle<IResourceLocator> asyncOperationHandle = Addressables.InitializeAsync();
		EventHandler<UnobservedTaskExceptionEventArgs> value = (object sender, UnobservedTaskExceptionEventArgs e) =>
		{
			Debug.LogException(e.m_exception);
		};
		TaskScheduler.UnobservedTaskException -= value;
		EventHandler<UnobservedTaskExceptionEventArgs> value2 = (object sender, UnobservedTaskExceptionEventArgs e) =>
		{
			Debug.LogException(e.m_exception);
		};
		TaskScheduler.UnobservedTaskException += value2;
	}

	public UniTask<T> Load<T>(AssetReference assetReference) where T : class
	{
		//IL_0047: Expected Obj, but got I
		//IL_0057: Expected Obj, but got I
		//IL_009e: Expected Obj, but got I
		//IL_00b8: Expected Obj, but got I
		//IL_00d8: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v6+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rsi_v2+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rsi_v2+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FD8210");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj5 = default;
		AssetsProvider assetsProvider = (AssetsProvider)obj5;
		loadedAssets = null;
		return (UniTask<T>)this;
	}

	public unsafe void Load<T>(AssetReference assetReference, Action<T> onComplete) where T : class
	{
		//IL_0062: Expected Obj, but got I
		//IL_01d1: Expected Obj, but got I
		//IL_00b3: Expected Obj, but got I
		//IL_0212: Expected Obj, but got I
		//IL_0122: Expected Obj, but got I
		//IL_015c: Expected VT, but got Ref
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected VT, but got Unknown
		//IL_0190: Expected Ref, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r9 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		object CS_0024_003C_003E8__locals10 = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v3 (System.Object)+20]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rdx_v6+1A0] (should have been resolved before IL gen)");
		string key = default;
		if (!loadedAssets.TryGetValue(key, out var value))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v3 (System.Object)+20]");
			object obj3 = 0;
			object obj4 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v304 @ rdx_v14+1A0] (should have been resolved before IL gen)");
			string key2 = default;
			if (!currentlyLoadingAssets.TryGetValue(key2, out var value2))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18073CD80");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v3 (System.Object)+20]");
				object obj5 = 0;
				object obj6 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v375 @ rdx_v21+1A0] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46FE0");
				System.__Canon key3 = default;
				object obj7 = default;
				((Dictionary<System.__Canon, AsyncOperationHandle>)(object)currentlyLoadingAssets).Add(key3, (AsyncOperationHandle)(&obj7));
				Action<AsyncOperationHandle<System.__Canon>> value3 = (AsyncOperationHandle<T> completedHandle) =>
				{
					//IL_001c: Expected I, but got Obj
					//IL_004c: Expected VT, but got Ref
					//IL_0072: Expected I, but got Obj
					//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d1: Expected Obj, but got Unknown
					AssetsProvider assetsProvider = ((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10)._003C_003E4__this;
					AssetReference assetReference2 = ((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10).assetReference;
					nint num = (nint)assetReference2;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ rdx_v2 (Il2CppClass<UnityEngine.AddressableAssets.AssetReference>)+1A0] (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46FE0");
					System.__Canon key4 = default;
					object obj9 = default;
					((Dictionary<System.__Canon, AsyncOperationHandle>)(object)assetsProvider.loadedAssets).Add(key4, (AsyncOperationHandle)(&obj9));
					AssetsProvider assetsProvider2 = ((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10)._003C_003E4__this;
					AssetReference assetReference3 = ((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10).assetReference;
					nint num2 = (nint)assetReference3;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v208 @ rdx_v6 (Il2CppClass<UnityEngine.AddressableAssets.AssetReference>)+1A0] (should have been resolved before IL gen)");
					string key5 = default;
					bool flag2 = assetsProvider2.currentlyLoadingAssets.Remove(key5);
					Action<T> onComplete2 = ((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10).onComplete;
					if (((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10).onComplete != null)
					{
						nint num3 = 0;
						object obj10 = CS_0024_003C_003E8__locals10 + 40;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E465E0");
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v214 @ rdi_v5 (System.Action`1<T>)+18] (should have been resolved before IL gen)");
					}
				};
				AsyncOperationHandle<System.__Canon> asyncOperationHandle = (AsyncOperationHandle<System.__Canon>)(CS_0024_003C_003E8__locals10 + 40);
				((AsyncOperationHandle<System.__Canon>*)asyncOperationHandle)->Completed += value3;
				return;
			}
			Action<AsyncOperationHandle> value4 = (AsyncOperationHandle completedHandle) =>
			{
				//IL_0032: Expected Ref, but got VT
				Action<T> onComplete2 = ((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10).onComplete;
				if (((_003C_003Ec__DisplayClass5_0<T>)CS_0024_003C_003E8__locals10).onComplete != null)
				{
					object result2 = ((AsyncOperationHandle*)completedHandle)->Result;
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v4 @ rbx_v1 (System.Action`1<T>)+18] (should have been resolved before IL gen)");
				}
			};
			value2.Completed += value4;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v3 (System.Object)+10]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v3 (System.Object)+10]");
			if ((nint)0 != 0)
			{
				object result = value.Result;
				bool flag = ((Dictionary<string, AsyncOperationHandle>)result).TryGetValue((string)0, out value);
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v293 @ rbx_v3+18] (should have been resolved before IL gen)");
			}
		}
	}

	public void Load<T>(string label, Action<List<T>> onComplete) where T : class
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r9 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		object CS_0024_003C_003E8__locals6 = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		List<T> list = new List<T>();
		object obj = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804FC900");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18073D8C0");
		Action<AsyncOperationHandle<System.__Canon>> value = (AsyncOperationHandle<IList<T>> operation) =>
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E46810");
			object obj2 = default;
			if ((nint)obj2 != 1)
			{
				string message = "Failed to load assets with label: " + ((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals6).label;
				Debug.LogError(message);
				Action<List<T>> onComplete2 = ((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals6).onComplete;
				if (((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals6).onComplete == null)
				{
					return;
				}
				List<T> list2 = null;
			}
			else
			{
				Action<List<T>> onComplete2 = ((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals6).onComplete;
				if (((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals6).onComplete == null)
				{
					return;
				}
				List<T> list2 = ((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals6).assets;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v132 @ rcx_v3 (System.Action`1<System.Collections.Generic.List`1<T>>)+18] (should have been resolved before IL gen)");
		};
		AsyncOperationHandle<System.__Canon> asyncOperationHandle = default;
		asyncOperationHandle.Completed += value;
	}

	public unsafe List<T> LoadSync<T>(string label) where T : class
	{
		//IL_004e: Expected Obj, but got Ref
		//IL_00a8: Expected Obj, but got Ref
		//IL_00ad: Expected I, but got Obj
		//IL_00b6: Expected Obj, but got I4
		//IL_019c: Expected Obj, but got I4
		//IL_0149: Expected Obj, but got I
		//IL_0152: Expected Obj, but got I4
		//IL_01e4: Expected I, but got Obj
		//IL_01f4: Expected Obj, but got Ref
		//IL_0267: Expected Obj, but got I
		//IL_01b7: Expected Obj, but got I4
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_0237: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		List<T> list = new List<T>();
		AsyncOperationHandle<System.__Canon> asyncOperationHandle2 = default;
		AsyncOperationHandle<IList<IResourceLocation>> asyncOperationHandle = Addressables.LoadResourceLocationsAsync((object)(&asyncOperationHandle2), (Type)(object)label);
		AsyncOperationHandle<System.__Canon> asyncOperationHandle3 = (AsyncOperationHandle<System.__Canon>)asyncOperationHandle;
		AsyncOperationBase<IList<IResourceLocation>> internalOp = asyncOperationHandle.m_InternalOp;
		AsyncOperationHandle<System.__Canon> asyncOperationHandle4 = default;
		System.__Canon _Canon = asyncOperationHandle4.WaitForCompletion();
		if (_Canon != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			object obj = (object)(&obj2);
			nint num = unchecked((nint)null);
			object obj3 = 1;
			List<T> list2 = null;
			object obj4 = default;
			AsyncOperationHandle<System.__Canon> asyncOperationHandle5 = default;
			AsyncOperationBase<IList<IResourceLocation>> asyncOperationBase = default;
			object obj14 = default;
			while (true)
			{
				object obj6;
				object obj13;
				if (obj2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (obj4 == null)
					{
						break;
					}
					bool flag = obj2 == null;
					list2 = null;
					if (!flag)
					{
						object obj5 = obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r10_v5+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_0189;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r10_v5+90]");
						obj6 = 0;
						object obj7 = 0;
						while (true)
						{
							object obj8 = obj7 + obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ r8_v11+v422 @ rax_v41*8]");
							if (0 == (nint)typeof(IEnumerator<IResourceLocation>))
							{
								break;
							}
							obj7++;
							object obj9 = obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r10_v5+126]");
							if ((nint)obj9 < 0)
							{
								continue;
							}
							goto IL_0189;
						}
						object obj10 = obj7 + obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ r8_v11+8+v478 @ rcx_v33*8]");
						object obj11 = (nint)0 + (nint)19;
						object obj12 = obj11 << 4;
						obj13 = obj12 + obj5;
						goto IL_0380;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
				IL_0380:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v484 @ rdx_v16] (should have been resolved before IL gen)");
				if (obj3 == null)
				{
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18073CE70");
				System.__Canon _Canon2 = asyncOperationHandle5.WaitForCompletion();
				AsyncOperationStatus status = ((AsyncOperationHandle<T>*)(&asyncOperationHandle5))->Status;
				bool flag2 = status != AsyncOperationStatus.Succeeded;
				internalOp = asyncOperationBase;
				num = (nint)typeof(IEnumerator<IResourceLocation>);
				asyncOperationHandle3 = asyncOperationHandle2;
				list2 = (List<T>)(&asyncOperationHandle5);
				if (!flag2)
				{
					T result = ((AsyncOperationHandle<T>*)(&asyncOperationHandle5))->Result;
					list.Add(result);
					internalOp = asyncOperationBase;
					num = (nint)typeof(IEnumerator<IResourceLocation>);
					asyncOperationHandle3 = asyncOperationHandle2;
				}
				continue;
				IL_0189:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				obj6 = 0;
				obj13 = obj14;
				goto IL_0380;
			}
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
		else
		{
			string message = "Failed to load assets with label: " + label;
			Debug.LogError(message);
		}
		return list;
	}

	public UniTask<List<T>> Load<T>(string label) where T : class
	{
		//IL_0047: Expected Obj, but got I
		//IL_0057: Expected Obj, but got I
		//IL_009e: Expected Obj, but got I
		//IL_00b8: Expected Obj, but got I
		//IL_00d8: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ r9+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ r9+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rax_v5+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rsi_v2+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rsi_v2+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FD8950");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ r9+38]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj5 = default;
		AssetsProvider assetsProvider = (AssetsProvider)obj5;
		loadedAssets = null;
		return (UniTask<List<T>>)this;
	}

	public UniTask<T> InstantiateAsync<T>(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		//IL_0047: Expected Obj, but got I
		//IL_0057: Expected Obj, but got I
		//IL_009e: Expected Obj, but got I
		//IL_00b8: Expected Obj, but got I
		//IL_00d8: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v6+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rsi_v2+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rsi_v2+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FD7E70");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ stack_28+38]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj5 = default;
		AssetsProvider assetsProvider = (AssetsProvider)obj5;
		loadedAssets = null;
		return (UniTask<T>)this;
	}

	public UniTask<GameObject> InstantiateAsync(AssetReference assetReference, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy)
	{
		//IL_002e: Expected VT, but got Obj
		_003CInstantiateAsync_003Ed__10 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj2 = default;
		AssetsProvider assetsProvider = (AssetsProvider)obj2;
		loadedAssets = null;
		return (UniTask<GameObject>)this;
	}

	public void InstantiateAsync<T>(AssetReference assetReference, Action<T> onComplete, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		//IL_006f: Expected Obj, but got I
		//IL_00bb: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ stack_28+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ stack_28+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ stack_28+38]");
		object obj = 0;
		object obj2 = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r8_v1+10]");
		Action<GameObject> onComplete2 = new Action<GameObject>(obj2, (IntPtr)0);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ stack_28+38]");
		object obj3 = 0;
		Load(assetReference, onComplete2);
	}

	public static T Instantiate<T>(T original, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180804CD0");
		T result = default;
		return result;
	}

	public static T Instantiate<T>(T original, Transform parent, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180804CD0");
		T result = default;
		return result;
	}

	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays, InjectionMethod injectionMethod = InjectionMethod.GameObjectHierarchy) where T : UnityEngine.Object
	{
		//IL_0094: Expected I, but got Obj
		//IL_009c: Expected I, but got Obj
		//IL_0342: Expected Obj, but got I
		//IL_026d: Expected Obj, but got I
		//IL_00e8: Expected Obj, but got I
		//IL_010d: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ stack_28+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ stack_28+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
		}
		bool flag = (object)original == null;
		UnityEngine.Object obj = null;
		UnityEngine.Object obj2 = null;
		T val;
		T val2;
		if (!flag)
		{
			nint num = (nint)typeof(MonoBehaviour);
			nint num2 = (nint)original;
			bool flag2 = (object)original.GetType() != typeof(GameObject);
			val = null;
			if (!flag2)
			{
				val = original;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rdx_v21 (Il2CppClass<UnityEngine.MonoBehaviour>)+128]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r8_v15 (Il2CppClass<T>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rdx_v21 (Il2CppClass<UnityEngine.MonoBehaviour>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r8_v15 (Il2CppClass<T>)+A8]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rax_v31+FFFFFFF8+v146 @ rax_v27*8]");
				bool flag3 = 0 == (nint)typeof(MonoBehaviour);
				val2 = (T)1;
				if (flag3)
				{
					goto IL_036e;
				}
			}
			val2 = null;
			goto IL_036e;
		}
		goto IL_013a;
		IL_025d:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ stack_28+38]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1809D9400");
		object obj6 = default;
		ServicesInjector.Inject(obj6, injectionMethod);
		Activate((UnityEngine.Object)obj6);
		bool active;
		((GameObject)obj)?.SetActive(active);
		if ((object)obj2 != null)
		{
			GameObject gameObject = ((Component)obj2).gameObject;
			if ((object)gameObject == null)
			{
				goto IL_031f;
			}
			gameObject.SetActive(active);
		}
		return (T)obj6;
		IL_031f:
		return (T)(object)new NullReferenceException();
		IL_0398:
		GameObject gameObject2;
		gameObject2.SetActive(value: false);
		goto IL_025d;
		IL_036e:
		bool flag4 = (object)val2 == null;
		obj = val;
		obj2 = null;
		if (!flag4)
		{
			obj = val;
			obj2 = original;
		}
		goto IL_013a;
		IL_013a:
		if (obj == null)
		{
			bool flag5 = obj2 != null;
			bool flag6 = !flag5;
			active = true;
			if (flag6)
			{
				goto IL_025d;
			}
			if ((object)obj2 != null)
			{
				GameObject gameObject3 = ((Component)obj2).gameObject;
				if ((object)gameObject3 != null)
				{
					bool activeSelf = gameObject3.activeSelf;
					GameObject gameObject4 = ((Component)obj2).gameObject;
					if ((object)gameObject4 != null)
					{
						active = activeSelf;
						gameObject2 = gameObject4;
						goto IL_0398;
					}
				}
			}
		}
		else if ((object)obj != null)
		{
			bool activeSelf2 = ((GameObject)obj).activeSelf;
			active = activeSelf2;
			gameObject2 = (GameObject)obj;
			goto IL_0398;
		}
		goto IL_031f;
	}

	private static void Activate(UnityEngine.Object clone)
	{
		//IL_004f: Expected I, but got Obj
		//IL_0057: Expected I, but got Obj
		//IL_0067: Expected Obj, but got I
		//IL_00a3: Expected Obj, but got I
		if ((object)clone == null)
		{
			return;
		}
		bool flag = (object)clone.GetType() != typeof(GameObject);
		UnityEngine.Object obj = null;
		if (!flag)
		{
			obj = clone;
		}
		bool flag2 = (object)obj != null;
		GameObject gameObject = (GameObject)obj;
		if (!flag2)
		{
			nint num = (nint)typeof(Component);
			nint num2 = (nint)clone;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rdx_v4 (Il2CppClass<UnityEngine.Component>)+128]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v4 (Il2CppClass<UnityEngine.Object>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rdx_v4 (Il2CppClass<UnityEngine.Component>)+128]");
			if (num3 < 0)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v4 (Il2CppClass<UnityEngine.Object>)+A8]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v7+FFFFFFF8+v57 @ rax_v6*8]");
			if (0 != (nint)typeof(Component))
			{
				return;
			}
			GameObject gameObject2 = ((Component)clone).gameObject;
			gameObject = gameObject2;
		}
		gameObject.SetActive(value: true);
	}

	public UniTask<Scene> LoadAdditiveSceneAsync(AssetReferenceScene sceneReference)
	{
		//IL_0037: Expected Obj, but got I
		//IL_0039: Expected VT, but got Obj
		_003CLoadAdditiveSceneAsync_003Ed__16 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA380");
		object obj2 = default;
		AssetsProvider assetsProvider = (AssetsProvider)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v7+10]");
		loadedAssets = (Dictionary<string, AsyncOperationHandle>)0;
		return (UniTask<Scene>)this;
	}

	public unsafe UniTask UnloadSceneAsync(AssetReferenceScene sceneReference)
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CUnloadSceneAsync_003Ed__17 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private static void InjectAdditiveScene(Scene scene, LoadSceneMode loadSceneMode)
	{
		if (loadSceneMode == LoadSceneMode.Additive)
		{
			ServicesInjector.InjectAllGameObjectsInScene(scene);
		}
	}

	public unsafe bool Release(AssetReference assetReference)
	{
		//IL_008c: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_00b2: Expected VT, but got Ref
		//IL_00ba: Expected I, but got Obj
		if (assetReference != null)
		{
			nint num = (nint)assetReference;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v51 @ rdx_v2 (Il2CppClass<UnityEngine.AddressableAssets.AssetReference>)+1A0] (should have been resolved before IL gen)");
			if (loadedAssets != null)
			{
				string key = default;
				bool flag = loadedAssets.TryGetValue(key, out var _);
				if (!flag)
				{
					return flag;
				}
				AsyncOperationHandle asyncOperationHandle = default;
				Addressables.Release((AsyncOperationHandle)(&asyncOperationHandle));
				nint num2 = (nint)assetReference;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v185 @ rdx_v6 (Il2CppClass<UnityEngine.AddressableAssets.AssetReference>)+1A0] (should have been resolved before IL gen)");
				if (loadedAssets != null)
				{
					string key2 = default;
					bool flag2 = loadedAssets.Remove(key2);
					return true;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe void ReleaseAll()
	{
		//IL_0044: Expected Obj, but got I4
		//IL_00c6: Expected VT, but got Ref
		//IL_00d4: Expected Obj, but got I4
		Dictionary<string, AsyncOperationHandle> dictionary = loadedAssets;
		if (loadedAssets != null)
		{
			Dictionary<string, AsyncOperationHandle>.ValueCollection values = loadedAssets.Values;
			if (values != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF270");
				object obj = 0;
				object obj2 = default;
				object obj3 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181741170");
					if (obj2 == null)
					{
						break;
					}
					if (obj == null)
					{
						obj = 1;
					}
					Addressables.Release((AsyncOperationHandle)(&obj3));
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				if (loadedAssets != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	internal static void _003C_002Ector_003Eg__TaskSchedulerOnUnobservedTaskException_007C3_0(object sender, UnobservedTaskExceptionEventArgs e)
	{
		Debug.LogException(e.m_exception);
	}
}
