using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Effects;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Services.EffectsFactory;

public class EffectsFactory : MonoBehaviour, IEffectsFactory, IService, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<KeyValuePair<EffectId, ParticlesEffect>> _003C_003Et__builder;

		public EffectsFactory _003C_003E4__this;

		public AssetReferenceGameObject prefab;

		public EffectId id;

		private TaskAwaiter<ParticlesEffect> _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_00a9: Expected I4, but got I8
			//IL_00ba: Invalid comparison between VT and I4
			//IL_026e: Invalid comparison between VT and I4
			//IL_02c1: Expected Obj, but got I
			//IL_00e8: Expected Obj, but got I
			//IL_031f: Expected Obj, but got I
			//IL_0339: Expected Obj, but got I4
			//IL_012f: Expected Obj, but got I
			//IL_0145: Expected Obj, but got I
			//IL_015f: Expected Obj, but got I4
			//IL_03a1: Expected Obj, but got VT
			//IL_0194: Expected Obj, but got I
			//IL_03d6: Expected Obj, but got I4
			//IL_01ff: Expected Obj, but got I4
			//IL_0215: Expected Obj, but got I
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected Obj, but got Unknown
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter<ParticlesEffect>)0;
				_003C_003E1__state = -1;
				TaskAwaiter<ParticlesEffect> taskAwaiter = _003C_003Eu__1;
			}
			else
			{
				Task<ParticlesEffect> task = _003C_003E4__this.SpawnEffect<ParticlesEffect>(prefab);
				TaskAwaiter awaiter = ((Task)task).GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj = default;
				if (obj == null)
				{
					_003C_003E1__state = 0;
					TaskAwaiter<ParticlesEffect> taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					bool flag = _003C_003Et__builder != (AsyncUniTaskMethodBuilder<KeyValuePair<EffectId, ParticlesEffect>>)(object)0;
					ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>> runnerPromiseFieldRef = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>>*)null;
					if (!flag)
					{
						runnerPromiseFieldRef = ref System.Runtime.CompilerServices.Unsafe.As<_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed, KeyValuePair<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>>.SetStateMachine(ref this, ref runnerPromiseFieldRef);
					}
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v446 @ rax_v38 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<System.Collections.Generic.KeyValuePair`2<GameScripts.Effects.EffectId, GameScripts.Effects.ParticlesEffect>>>)+A0]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v446 @ rax_v38 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<System.Collections.Generic.KeyValuePair`2<GameScripts.Effects.EffectId, GameScripts.Effects.ParticlesEffect>>>)+A0]");
					if ((nint)0 == 0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed, KeyValuePair<EffectId, ParticlesEffect>>.SetStateMachine(ref *(_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed*)null, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<EffectId, ParticlesEffect>>>(ref runnerPromiseFieldRef));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v458 @ rax_v40+10]");
					ref _003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed stateMachine = ref *(_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed*)null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rax_v42 (<<Prewarm>g__SpawnAndReturn|12_0>d&)+12D]");
					object obj3 = (nint)0 & (nint)1;
					bool flag2 = obj3 == null;
					object obj4 = !flag2;
					if (obj4 == null)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed, KeyValuePair<EffectId, ParticlesEffect>>.SetStateMachine(ref stateMachine, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<KeyValuePair<EffectId, ParticlesEffect>>>(ref runnerPromiseFieldRef));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDB0");
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105C7C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD19B0");
			_003C_003E1__state = -2;
			nint num2 = 0;
			if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder<KeyValuePair<EffectId, ParticlesEffect>>)(object)0)
			{
				return;
			}
			AsyncUniTaskMethodBuilder<KeyValuePair<EffectId, ParticlesEffect>> asyncUniTaskMethodBuilder = _003C_003Et__builder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rcx_v7 (Il2CppMethodInfo)+38]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rcx_v7 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ rax_v9+10]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ rdx_v7+12D]");
			object obj7 = (nint)0 & (nint)1;
			bool flag3 = obj7 == null;
			object obj8 = !flag3;
			if (obj8 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				object obj9 = default;
				obj6 = obj9;
			}
			object obj10 = asyncUniTaskMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r9_v3+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_01d4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r9_v3+90]");
			object obj11 = 0;
			int num3 = 0;
			while (true)
			{
				object obj12 = num3 + num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ r8_v8+v290 @ rax_v17*8]");
				if (0 == (nint)obj6)
				{
					break;
				}
				num3++;
				int num4 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r9_v3+126]");
				if ((nint)num4 < (nint)0)
				{
					continue;
				}
				goto IL_01d4;
			}
			object obj13 = num3 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ r8_v8+8+v356 @ rcx_v15*8]");
			object obj14 = (nint)0 + (nint)2;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + obj10;
			goto IL_01e3;
			IL_01e3:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v353 @ rax_v11] (should have been resolved before IL gen)");
			return;
			IL_01d4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_01e3;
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

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public EffectsFactory _003C_003E4__this;

		public EffectId id;

		public Action<ParticlesEffect> onComplete;

		internal void _003CSpawnNewEffectAndAddToPool_003Eb__0(ParticlesEffect clone)
		{
			_003C_003E4__this.AddToPool(id, clone);
			Action<ParticlesEffect> action = onComplete;
			if (onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v29 @ rcx_v2 (System.Action`1<GameScripts.Effects.ParticlesEffect>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public EffectsFactory _003C_003E4__this;

		public EffectId id;

		public Action<ParticlesEffect> onComplete;

		internal void _003CGetEffect_003Eb__0(ParticlesEffect clone)
		{
			bool flag = _003CGetEffect_003Eg__DequeueEffectFromPool_007C1();
		}

		internal bool _003CGetEffect_003Eg__DequeueEffectFromPool_007C1()
		{
			//IL_00ef: Expected I4, but got Obj
			EffectsFactory effectsFactory = _003C_003E4__this;
			if ((object)_003C_003E4__this != null && effectsFactory.effectPools != null)
			{
				if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)effectsFactory.effectPools).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, out System.__Canon value))
				{
					if (value == null)
					{
						goto IL_00e1;
					}
					if (((ParticlesEffectPool)(object)value).TryGet(out ParticlesEffect _))
					{
						Action<ParticlesEffect> action = onComplete;
						if (onComplete != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v159 @ rcx_v6 (System.Action`1<GameScripts.Effects.ParticlesEffect>)+18] (should have been resolved before IL gen)");
						}
						return true;
					}
				}
				return false;
			}
			goto IL_00e1;
			IL_00e1:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CInitialize_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EffectsFactory _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_002b: Expected VT, but got I4
			//IL_003a: Expected I4, but got I8
			//IL_0043: Expected VT, but got I4
			//IL_02a0: Expected I4, but got I8
			//IL_0223: Invalid comparison between VT and I4
			//IL_0259: Invalid comparison between VT and I4
			//IL_0270: Expected VT, but got I4
			//IL_0279: Expected VT, but got I4
			//IL_00fc: Expected VT, but got I4
			//IL_0105: Expected VT, but got I4
			//IL_0198: Invalid comparison between VT and I4
			EffectsFactory effectsFactory = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter3 = _003C_003Eu__1;
			}
			else
			{
				GameObject gameObject = new GameObject("Effects");
				Transform transform = gameObject.transform;
				effectsFactory.container = transform;
				UnityEngine.Object.DontDestroyOnLoad(effectsFactory.container);
				_003CPrewarm_003Ed__12 obj = default;
				obj.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				UniTask.Awaiter awaiter3 = default;
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter4 = awaiter3;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj2 = default;
					bool flag2 = obj2 != null;
					awaiter4 = awaiter3;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter = (UniTask.Awaiter)0;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						nint num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rdi_v4 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rdi_v4 (Il2CppMethodInfo)+38]");
							if ((nint)0 == 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
							}
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CInitialize_003Ed__10>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CInitialize_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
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

	[StructLayout((LayoutKind)3)]
	private struct _003CPrewarm_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EffectsFactory _003C_003E4__this;

		private UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_00a3: Expected Obj, but got Ref
			//IL_00a8: Expected I, but got Obj
			//IL_0433: Expected I4, but got I8
			//IL_00ce: Expected Obj, but got Ref
			//IL_0591: Invalid comparison between VT and I4
			//IL_03b9: Expected Obj, but got I4
			//IL_03d8: Expected Obj, but got I4
			//IL_01c5: Expected Obj, but got I
			//IL_03fe: Expected Obj, but got I
			//IL_0534: Expected Obj, but got I
			//IL_053d: Invalid comparison between VT and I4
			//IL_0119: Expected Obj, but got I
			//IL_012a: Expected I4, but got Obj
			//IL_012a: Expected Obj, but got Ref
			//IL_0145: Expected Obj, but got Ref
			//IL_021c: Expected Obj, but got I
			//IL_0161: Expected VT, but got Ref
			//IL_0263: Expected Obj, but got I
			//IL_0279: Expected Obj, but got I
			//IL_0293: Expected Obj, but got I4
			//IL_0351: Invalid comparison between VT and I4
			EffectsFactory effectsFactory = _003C_003E4__this;
			UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.EffectsFactory.EffectsFactory+<Prewarm>d__12)+30]");
				int num = 0;
				_003C_003Eu__1 = (UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter awaiter2 = (UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
				List<UniTask<KeyValuePair<EffectId, ParticlesEffect>>> list = new List<UniTask<KeyValuePair<EffectId, ParticlesEffect>>>();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
				int num2 = default;
				object obj = (object)(&num2);
				nint num3 = unchecked((nint)null);
				object obj2 = default;
				AssetReferenceGameObject assetReferenceGameObject = default;
				object obj3 = default;
				object obj4 = default;
				UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter awaiter3 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181738600");
					if (obj2 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
					bool flag = assetReferenceGameObject == null;
					EffectsFactory effectsFactory2 = (EffectsFactory)(&obj3);
					if (!flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v881 @ stack_-58 (UnityEngine.AddressableAssets.AssetReferenceGameObject)+18]");
						bool flag2 = (nint)0 == 0;
						AssetReferenceGameObject assetReferenceGameObject2 = assetReferenceGameObject;
						if (!flag2)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v881 @ stack_-58 (UnityEngine.AddressableAssets.AssetReferenceGameObject)+10]");
							assetReferenceGameObject2 = (AssetReferenceGameObject)0;
							UniTask<KeyValuePair<EffectId, ParticlesEffect>> uniTask = ((EffectsFactory)(&obj4))._003CPrewarm_003Eg__SpawnAndReturn_007C12_0((EffectId)effectsFactory, assetReferenceGameObject);
							bool flag3 = list == null;
							effectsFactory2 = (EffectsFactory)(&obj4);
							if (flag3)
							{
								throw new NullReferenceException();
							}
							list.Add((UniTask<KeyValuePair<EffectId, ParticlesEffect>>)(&awaiter3));
							num3 = 0;
						}
						continue;
					}
					throw new NullReferenceException();
				}
				if ((nint)obj < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABBDF0");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v974 @ rcx_v31 (Il2CppMethodInfo)+38]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v974 @ rcx_v31 (Il2CppMethodInfo)+38]");
				bool flag4 = (nint)0 != 0;
				UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter awaiter4 = awaiter3;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter4 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v53+18]");
				object obj6 = 0;
				bool flag5 = awaiter4 == (UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter)(object)0;
				int num = 0;
				awaiter = awaiter3;
				UniTask<KeyValuePair<EffectId, ParticlesEffect>[]>.Awaiter awaiter2 = awaiter4;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v32+38]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v32+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1001 @ rax_v55+28]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1014 @ rax_v57+12D]");
					object obj9 = (nint)0 & (nint)1;
					bool flag6 = obj9 == null;
					object obj10 = !flag6;
					if (obj10 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj11 = default;
					bool flag7 = obj11 != null;
					AssetReferenceGameObject assetReferenceGameObject2 = null;
					num = 0;
					awaiter = awaiter3;
					awaiter2 = awaiter4;
					if (!flag7)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						_ = 0;
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v853 @ rbx_v17 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CPrewarm_003Ed__12>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CPrewarm_003Ed__12, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			KeyValuePair<EffectId, ParticlesEffect>[] result = awaiter.GetResult();
			int num7 = 0;
			while (num7 < result.Length)
			{
				object obj12 = num7 + 2;
				object obj13 = obj12 + obj12;
				object obj14 = num7 + num7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v5 (System.Collections.Generic.KeyValuePair`2<GameScripts.Effects.EffectId, GameScripts.Effects.ParticlesEffect>[])+v641 @ rax_v13*8]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v5 (System.Collections.Generic.KeyValuePair`2<GameScripts.Effects.EffectId, GameScripts.Effects.ParticlesEffect>[])+28+v725 @ rax_v15*8]");
				effectsFactory.AddToPool((EffectId)num8, (ParticlesEffect)0);
				num7++;
				AssetReferenceGameObject assetReferenceGameObject2 = null;
			}
			effectsFactory.IsReady__BackingField = true;
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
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

	[StructLayout((LayoutKind)3)]
	private struct _003CSpawnEffect_003Ed__13<T> : IAsyncStateMachine where T : MonoBehaviour
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		public EffectsFactory _003C_003E4__this;

		public AssetReference effectAssetReference;

		private UniTask<T>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected Obj, but got I
			//IL_00b2: Expected Obj, but got I
			//IL_003d: Expected Obj, but got I
			//IL_0056: Expected VT, but got I8
			//IL_0066: Expected VT, but got I
			//IL_0075: Expected VT, but got I4
			//IL_0173: Expected Obj, but got I
			//IL_019c: Expected Obj, but got I
			//IL_0119: Expected Obj, but got I
			//IL_0122: Expected Obj, but got I4
			//IL_0350: Expected Obj, but got I
			//IL_01b7: Expected Obj, but got I
			//IL_01c7: Expected Obj, but got I
			//IL_036f: Expected VT, but got Ref
			//IL_020e: Expected Obj, but got I
			//IL_0217: Invalid comparison between VT and I4
			//IL_022d: Expected VT, but got I
			//IL_0236: Expected Obj, but got I4
			//IL_03ea: Expected Obj, but got I
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Expected Obj, but got Unknown
			//IL_039c: Expected VT, but got I8
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Expected Obj, but got Unknown
			//IL_03ad: Expected VT, but got Ref
			//IL_03ba: Expected Ref, but got VT
			//IL_0254: Expected Obj, but got I
			//IL_029b: Expected Obj, but got I
			//IL_02b1: Expected Obj, but got I
			//IL_02cb: Expected Obj, but got I4
			//IL_0421: Expected VT, but got I4
			//IL_043c: Expected VT, but got Ref
			//IL_044a: Expected Ref, but got VT
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1<T>)+20]");
			object obj = 0;
			object obj2;
			_003CSpawnEffect_003Ed__13<T> obj3;
			UniTask<System.__Canon>.Awaiter awaiter = default;
			nint num;
			UniTask<System.__Canon>.Awaiter awaiter2;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1<T>)+40]");
				obj2 = 0;
				_ = 0;
				_ = 0;
				obj3 = (_003CSpawnEffect_003Ed__13<T>)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1<T>)+30]");
				awaiter = (UniTask<System.__Canon>.Awaiter)0;
				num = 0;
				awaiter2 = (UniTask<System.__Canon>.Awaiter)0;
				goto IL_044f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ r14_v1+30]");
			object obj4 = 0;
			nint num2 = 0;
			IntPtr intPtr = num2;
			object obj5 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ r10_v5+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0159;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ r10_v5+90]");
			object obj6 = 0;
			object obj7 = 0;
			while (true)
			{
				object obj8 = obj7 + obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ r8_v14+v460 @ rax_v57*8]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r15_v6 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1::MoveNext>>)+20]");
				if (num3 == 0)
				{
					break;
				}
				obj7++;
				object obj9 = obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ r10_v5+126]");
				if ((nint)obj9 < 0)
				{
					continue;
				}
				goto IL_0159;
			}
			object obj10 = obj7 + obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ r8_v14+8+v528 @ rdx_v29*8]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r15_v6 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1::MoveNext>>)+50]");
			object obj11 = num4 + 0;
			object obj12 = obj11 + 19;
			object obj13 = obj12 << 4;
			object obj14 = obj13 + obj5;
			goto IL_0178;
			IL_044f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016B00");
			Component component = default;
			Transform transform = component.transform;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ r14_v1+20]");
			transform.SetParent((Transform)0, worldPositionStays: false);
			Transform transform2 = component.transform;
			UniTask<System.__Canon>.Awaiter awaiter3 = default;
			transform2.position = (Vector3)(&awaiter3);
			GameObject gameObject = component.gameObject;
			gameObject.SetActive(value: false);
			obj3 = (_003CSpawnEffect_003Ed__13<T>)4294967294L;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->SetResult((System.__Canon)(object)component);
			return;
			IL_0159:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r15_v6 (Il2CppClass<Il2CppMethodRgctx<GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1::MoveNext>>)+50]");
			obj6 = 0;
			goto IL_0178;
			IL_0178:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v545 @ rax_v32+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v588 @ rax_v33+10]");
			obj2 = 0;
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v597 @ rax_v35 (Il2CppMethodRgctx<GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1::MoveNext>)+10]");
			object obj15 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v598 @ rcx_v25+38]");
			object obj16 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v598 @ rcx_v25+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v636 @ rax_v37+18]");
			object obj17 = 0;
			bool flag = awaiter3 == (UniTask<System.__Canon>.Awaiter)(object)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.EffectsFactory.EffectsFactory+<SpawnEffect>d__13`1<T>)+28]");
			UniTask<System.__Canon>.Awaiter awaiter4 = (UniTask<System.__Canon>.Awaiter)0;
			object obj18 = 5;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ rcx_v26+38]");
				object obj19 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ rcx_v26+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v41+28]");
				object obj20 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v721 @ rax_v43+12D]");
				object obj21 = (nint)0 & (nint)1;
				bool flag2 = obj21 == null;
				object obj22 = !flag2;
				if (obj22 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj23 = default;
				if (obj23 == null)
				{
					obj3 = (_003CSpawnEffect_003Ed__13<T>)0;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref System.Runtime.CompilerServices.Unsafe.As<_003CSpawnEffect_003Ed__13<T>, _003CSpawnEffect_003Ed__13<System.__Canon>>(ref this));
					return;
				}
				awaiter4 = awaiter3;
				obj18 = obj2;
			}
			awaiter = awaiter3;
			num = 0;
			awaiter2 = awaiter3;
			goto IL_044f;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0024: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FDC510");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Transform container;

	private readonly Dictionary<EffectId, ParticlesEffectPool> effectPools;

	private IAssetsProvider assetsProvider;

	private IConfigsProvider configsProvider;

	private bool IsReady__BackingField;

	public bool IsReady
	{
		get
		{
			return IsReady__BackingField;
		}
		private set
		{
			IsReady__BackingField = value;
		}
	}

	public void GetEffect(EffectId id, Action<ParticlesEffect> onComplete)
	{
		//IL_00a2: Expected Obj, but got I
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.id = id;
		CS_0024_003C_003E8__locals11.onComplete = onComplete;
		if (CS_0024_003C_003E8__locals11._003CGetEffect_003Eg__DequeueEffectFromPool_007C1())
		{
			return;
		}
		Action<ParticlesEffect> onComplete2 = (ParticlesEffect clone) =>
		{
			bool flag = CS_0024_003C_003E8__locals11._003CGetEffect_003Eg__DequeueEffectFromPool_007C1();
		};
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.id = CS_0024_003C_003E8__locals11.id;
		CS_0024_003C_003E8__locals15.onComplete = onComplete2;
		((_003C_003Ec__DisplayClass8_0)0)._003CGetEffect_003Eb__0((ParticlesEffect)configsProvider);
		ConfigsContainerDictionary<EffectsConfig.EffectConfig, EffectId> configsContainerDictionary = default;
		EffectsConfig.EffectConfig config = configsContainerDictionary.GetConfig(CS_0024_003C_003E8__locals15.id);
		Action<ParticlesEffect> onComplete3 = (ParticlesEffect clone) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.AddToPool(CS_0024_003C_003E8__locals15.id, clone);
			Action<ParticlesEffect> onComplete4 = CS_0024_003C_003E8__locals15.onComplete;
			if (CS_0024_003C_003E8__locals15.onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v29 @ rcx_v2 (System.Action`1<GameScripts.Effects.ParticlesEffect>)+18] (should have been resolved before IL gen)");
			}
		};
		SpawnEffect(config.Prefab__BackingField, onComplete3);
	}

	private void Construct(IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
	{
		this.configsProvider = configsProvider;
		this.assetsProvider = assetsProvider;
	}

	public unsafe UniTask Initialize()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CInitialize_003Ed__10 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void CreateContainer()
	{
		GameObject gameObject = new GameObject("Effects");
		Transform transform = gameObject.transform;
		container = transform;
		UnityEngine.Object.DontDestroyOnLoad(container);
	}

	private unsafe UniTask Prewarm()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CPrewarm_003Ed__12 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe Task<T> SpawnEffect<T>(AssetReference effectAssetReference) where T : MonoBehaviour
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = default;
		_003CSpawnEffect_003Ed__13<System.__Canon> stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return ((AsyncTaskMethodBuilder<T>*)(&asyncTaskMethodBuilder))->Task;
	}

	private void SpawnEffect<T>(AssetReference effectAssetReference, Action<T> onComplete) where T : MonoBehaviour
	{
		//IL_004b: Expected I, but got Obj
		//IL_0061: Expected Obj, but got I
		//IL_0084: Expected Obj, but got I4
		//IL_00f4: Expected Obj, but got I
		//IL_00a2: Expected Obj, but got I
		//IL_00ab: Expected Obj, but got I4
		//IL_0138: Expected Obj, but got I
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		object obj = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		IAssetsProvider assetsProvider = this.assetsProvider;
		object obj2 = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804FC900");
		nint num = (nint)assetsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r10_v1 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r10_v1 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
		bool flag = (nint)0 >= (nint)0;
		object obj4 = 0;
		if (flag)
		{
			goto IL_00da;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r10_v1 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
		obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			object obj6 = obj5 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r9_v3+v171 @ rax_v17*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj5++;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
			{
				continue;
			}
			goto IL_00da;
		}
		object obj7 = obj5 + obj5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r9_v3+8+v226 @ rdx_v11*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj8 = num3 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + num;
		goto IL_00f9;
		IL_00da:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rbx_v2 (Il2CppMethodInfo)+50]");
		obj3 = 0;
		goto IL_00f9;
		IL_00f9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v232 @ rax_v11+8] (should have been resolved before IL gen)");
	}

	private void AddToPool(EffectId id, ParticlesEffect effect)
	{
		if (!((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)effectPools).ContainsKey((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id))
		{
			ParticlesEffectPool value = new ParticlesEffectPool();
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)effectPools).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, (System.__Canon)(object)value);
		}
		System.__Canon _Canon = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)effectPools).get_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
		bool flag = ((ParticlesEffectPool)(object)_Canon).Add(effect);
	}

	private void SpawnNewEffectAndAddToPool(EffectId id, Action<ParticlesEffect> onComplete)
	{
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.id = id;
		CS_0024_003C_003E8__locals8.onComplete = onComplete;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ConfigsContainerDictionary<EffectsConfig.EffectConfig, EffectId> configsContainerDictionary = default;
		EffectsConfig.EffectConfig config = configsContainerDictionary.GetConfig(CS_0024_003C_003E8__locals8.id);
		Action<ParticlesEffect> onComplete2 = (ParticlesEffect clone) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.AddToPool(CS_0024_003C_003E8__locals8.id, clone);
			Action<ParticlesEffect> onComplete3 = CS_0024_003C_003E8__locals8.onComplete;
			if (CS_0024_003C_003E8__locals8.onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v29 @ rcx_v2 (System.Action`1<GameScripts.Effects.ParticlesEffect>)+18] (should have been resolved before IL gen)");
			}
		};
		SpawnEffect(config.Prefab__BackingField, onComplete2);
	}

	public EffectsFactory()
	{
		Dictionary<EffectId, ParticlesEffectPool> dictionary = new Dictionary<EffectId, ParticlesEffectPool>();
		effectPools = dictionary;
		base._002Ector();
	}

	private UniTask<KeyValuePair<EffectId, ParticlesEffect>> _003CPrewarm_003Eg__SpawnAndReturn_007C12_0(EffectId id, AssetReferenceGameObject prefab)
	{
		//IL_0031: Expected VT, but got Obj
		_003C_003CPrewarm_003Eg__SpawnAndReturn_007C12_0_003Ed obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA1D0");
		object obj2 = default;
		EffectsFactory effectsFactory = (EffectsFactory)obj2;
		IntPtr cachedPtr = default;
		((UnityEngine.Object)this).m_CachedPtr = cachedPtr;
		return (UniTask<KeyValuePair<EffectId, ParticlesEffect>>)this;
	}
}
