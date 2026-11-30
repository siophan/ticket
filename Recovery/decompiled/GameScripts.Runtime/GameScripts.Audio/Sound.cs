using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.AudioService;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Audio;

public class Sound : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public SoundVoice voice;

		public int playbackId;

		public Sound _003C_003E4__this;

		public SoundVariation variation;

		internal void _003CPlayOnVoice_003Eb__0()
		{
			Sound sound = _003C_003E4__this;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Sound sound2 = _003C_003E4__this;
			AudioClip clip = default;
			float volume = default;
			float pitch = default;
			float startPosition = default;
			voice.Play(playbackId, clip, sound2.Config__BackingField, volume, pitch, startPosition);
		}
	}

	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public Sound _003C_003E4__this;

		public Action action;

		internal void _003CRunWhenReady_003Eg__Handler_007C0()
		{
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Expected Obj, but got Unknown
			//IL_01bf: Expected I, but got Obj
			//IL_00f8: Expected I, but got Obj
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			Sound sound = _003C_003E4__this;
			Action value = _003CRunWhenReady_003Eg__Handler_007C0;
			bool flag = (object)_003C_003E4__this == null;
			object obj = this;
			nint num = 0;
			if (flag)
			{
				goto IL_0137;
			}
			Delegate obj2 = sound.m_OnReady;
			NullReferenceException ex;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				bool flag2 = (object)obj3 == null;
				Delegate obj4 = null;
				if (!flag2)
				{
					bool flag3 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag3)
					{
						obj4 = obj3;
					}
					bool flag4 = (object)obj4 == null;
					obj = typeof(Action);
					num = unchecked((nint)null);
					ex = (NullReferenceException)(object)obj3;
					if (flag4)
					{
						break;
					}
				}
				bool flag5 = (object)obj2 == sound.m_OnReady;
				Delegate obj5;
				if ((object)obj2 == sound.m_OnReady)
				{
					sound.m_OnReady = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = sound.m_OnReady;
				}
				object obj6 = _003C_003E4__this + 104;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				goto IL_00c0;
			}
			goto IL_0226;
			IL_0226:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			return;
			IL_0137:
			ex = new NullReferenceException();
			goto IL_0226;
			IL_00c0:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			Action action = this.action;
			bool flag6 = this.action == null;
			obj = typeof(Action);
			num = unchecked((nint)null);
			if (!flag6)
			{
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				IntPtr method = ((Delegate)action).method;
				IntPtr method_code = ((Delegate)action).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v208 @ rax_v14 (System.IntPtr) (should have been resolved before IL gen)");
			}
			goto IL_0137;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLoadAudioClipAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AudioClip> _003C_003Et__builder;

		public Sound _003C_003E4__this;

		public AssetReference reference;

		private UniTask<AudioClip>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_018f: Expected I, but got Obj
			//IL_0015: Expected Obj, but got I
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0051: Expected VT, but got I4
			//IL_0221: Expected Obj, but got I
			//IL_06be: Expected I4, but got I8
			//IL_06cf: Invalid comparison between VT and I4
			//IL_024a: Expected Obj, but got I
			//IL_01c7: Expected Obj, but got I
			//IL_0265: Expected Obj, but got I
			//IL_0628: Expected Obj, but got I4
			//IL_0070: Expected Obj, but got I
			//IL_065a: Expected Obj, but got I
			//IL_0663: Invalid comparison between VT and I4
			//IL_067b: Expected VT, but got Obj
			//IL_04e9: Expected Obj, but got I4
			//IL_0506: Expected Obj, but got I
			//IL_050f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0514: Expected Obj, but got Unknown
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Expected Obj, but got Unknown
			//IL_00cb: Expected Obj, but got I
			//IL_00e5: Expected Obj, but got I4
			//IL_05c3: Expected Obj, but got VT
			//IL_02bc: Expected Obj, but got I
			//IL_0303: Expected Obj, but got I
			//IL_0319: Expected Obj, but got I
			//IL_0333: Expected Obj, but got I4
			//IL_011a: Expected Obj, but got I
			//IL_05f7: Expected Obj, but got I4
			//IL_0541: Expected Obj, but got I4
			//IL_0557: Expected Obj, but got I
			//IL_0560: Unknown result type (might be due to invalid IL or missing references)
			//IL_0565: Expected Obj, but got Unknown
			//IL_03cd: Invalid comparison between VT and I4
			//IL_0420: Expected Obj, but got I
			//IL_047e: Expected Obj, but got I
			//IL_0498: Expected Obj, but got I4
			Sound sound = _003C_003E4__this;
			int num;
			UniTask<AudioClip>.Awaiter awaiter;
			object obj;
			UniTask<AudioClip>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Audio.Sound+<LoadAudioClipAsync>d__25)+40]");
				obj = 0;
				_003C_003Eu__1 = (UniTask<AudioClip>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				num = 0;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<AudioClip>.Awaiter)0;
				goto IL_06a2;
			}
			IAssetsProvider assetsProvider = sound.assetsProvider;
			nint num2 = 0;
			nint num3 = (nint)assetsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v5 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0207;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v5 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
			object obj2 = 0;
			int num4 = 0;
			while (true)
			{
				object obj3 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r8_v10+v288 @ rax_v65*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v5 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0207;
			}
			object obj4 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r8_v10+8+v416 @ rdx_v24*8]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r14_v6 (Il2CppMethodInfo)+50]");
			object obj5 = num6 + 0;
			object obj6 = obj5 + 19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num3;
			goto IL_0226;
			IL_0226:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v433 @ rax_v30+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ rax_v31+10]");
			obj = 0;
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v541 @ rcx_v23 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v541 @ rcx_v23 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<AudioClip>.Awaiter awaiter4 = default;
			UniTask<AudioClip>.Awaiter awaiter3 = awaiter4;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter3 = awaiter4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v34+18]");
			object obj10 = 0;
			bool flag2 = awaiter3 == (UniTask<AudioClip>.Awaiter)(object)0;
			object obj12 = default;
			object obj11 = obj12;
			UniTask<AudioClip>.Awaiter awaiter5 = (UniTask<AudioClip>.Awaiter)reference;
			num = 0;
			awaiter = awaiter4;
			awaiter2 = awaiter3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v24+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v24+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ rax_v36+28]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v617 @ rax_v38+12D]");
				object obj15 = (nint)0 & (nint)1;
				bool flag3 = obj15 == null;
				object obj16 = !flag3;
				if (obj16 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj17 = default;
				bool flag4 = obj17 != null;
				obj11 = obj;
				awaiter5 = awaiter3;
				num = 0;
				awaiter = awaiter4;
				awaiter2 = awaiter3;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter4;
					bool flag5 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder<AudioClip>)(object)0;
					ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon> runnerPromiseFieldRef = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>*)null;
					if (!flag5)
					{
						runnerPromiseFieldRef = ref System.Runtime.CompilerServices.Unsafe.As<_003CLoadAudioClipAsync_003Ed__25, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadAudioClipAsync_003Ed__25, System.__Canon>.SetStateMachine(ref this, ref runnerPromiseFieldRef);
					}
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v680 @ rax_v44 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.AudioClip>>)+A0]");
					object obj18 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v680 @ rax_v44 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.AudioClip>>)+A0]");
					if ((nint)0 == 0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadAudioClipAsync_003Ed__25, AudioClip>.SetStateMachine(ref *(_003CLoadAudioClipAsync_003Ed__25*)null, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<AudioClip>>(ref runnerPromiseFieldRef));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ rax_v46+10]");
					ref _003CLoadAudioClipAsync_003Ed__25 stateMachine = ref *(_003CLoadAudioClipAsync_003Ed__25*)null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v698 @ rax_v48 (<LoadAudioClipAsync>d__25&)+12D]");
					object obj19 = (nint)0 & (nint)1;
					bool flag6 = obj19 == null;
					object obj20 = !flag6;
					if (obj20 == null)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadAudioClipAsync_003Ed__25, AudioClip>.SetStateMachine(ref stateMachine, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<AudioClip>>(ref runnerPromiseFieldRef));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_06a2;
			IL_0160:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v578 @ rax_v10] (should have been resolved before IL gen)");
			return;
			IL_0207:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r14_v6 (Il2CppMethodInfo)+50]");
			obj2 = 0;
			goto IL_0226;
			IL_06a2:
			AudioClip result = awaiter.GetResult();
			_003C_003E1__state = -2;
			nint num10 = 0;
			if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder<AudioClip>)(object)0)
			{
				return;
			}
			AsyncUniTaskMethodBuilder<AudioClip> asyncUniTaskMethodBuilder = _003C_003Et__builder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rcx_v6 (Il2CppMethodInfo)+38]");
			AudioClip audioClip = (AudioClip)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ rcx_v6 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				audioClip = ((UniTask<AudioClip>.Awaiter*)null)->GetResult();
			}
			IntPtr intPtr = ((UnityEngine.Object)audioClip).m_CachedPtr;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rdx_v6 (System.IntPtr)+12D]");
			object obj21 = (nint)0 & (nint)1;
			bool flag7 = obj21 == null;
			object obj22 = !flag7;
			if (obj22 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				IntPtr intPtr2 = default;
				intPtr = intPtr2;
			}
			object obj23 = asyncUniTaskMethodBuilder;
			int num11 = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v3+126]");
			if ((nint)num11 >= (nint)0)
			{
				goto IL_0151;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v3+90]");
			object obj24 = 0;
			while (true)
			{
				object obj25 = num + num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v509 @ r8_v7+v514 @ rax_v16*8]");
				if ((IntPtr)0 == intPtr)
				{
					break;
				}
				num++;
				int num12 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v3+126]");
				if ((nint)num12 < (nint)0)
				{
					continue;
				}
				goto IL_0151;
			}
			object obj26 = num + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v509 @ r8_v7+8+v581 @ rcx_v14*8]");
			object obj27 = (nint)0 + (nint)2;
			object obj28 = obj27 + 19;
			object obj29 = obj28 << 4;
			object obj30 = obj29 + obj23;
			goto IL_0160;
			IL_0151:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0160;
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
	private struct _003CLoadClips_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Sound _003C_003E4__this;

		private UniTask<AudioClip[]>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0026: Expected Obj, but got I
			//IL_0031: Expected VT, but got I4
			//IL_0046: Expected I4, but got I8
			//IL_004f: Expected VT, but got I4
			//IL_04b9: Expected I4, but got I8
			//IL_04ed: Invalid comparison between VT and I4
			//IL_025b: Expected Obj, but got Ref
			//IL_027a: Expected Obj, but got I
			//IL_02c1: Expected Obj, but got I
			//IL_02ca: Invalid comparison between VT and I4
			//IL_0174: Expected Obj, but got I
			//IL_02fe: Expected Obj, but got I
			//IL_01f1: Expected Obj, but got I
			//IL_0345: Expected Obj, but got I
			//IL_035b: Expected Obj, but got I
			//IL_0375: Expected Obj, but got I4
			//IL_0211: Expected Obj, but got I
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected Obj, but got Unknown
			//IL_0248: Expected Obj, but got I4
			//IL_01b5: Expected Obj, but got I
			//IL_01d6: Expected Obj, but got I4
			//IL_0424: Invalid comparison between VT and I4
			Sound sound = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Audio.Sound+<LoadClips>d__23)+30]");
				object obj = 0;
				_003C_003Eu__1 = (UniTask<AudioClip[]>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				UniTask<AudioClip[]>.Awaiter awaiter = (UniTask<AudioClip[]>.Awaiter)0;
			}
			else
			{
				SoundsConfig.SoundConfig soundConfig = sound.Config__BackingField;
				AssetReference[] array = soundConfig.Clips__BackingField;
				List<UniTask<AudioClip>> list = new List<UniTask<AudioClip>>(array.Length);
				int num = 0;
				_003CLoadAudioClipAsync_003Ed__25 obj2 = default;
				object obj5 = default;
				while (true)
				{
					SoundsConfig.SoundConfig soundConfig2 = sound.Config__BackingField;
					AssetReference[] array2 = soundConfig2.Clips__BackingField;
					if (num < array2.Length)
					{
						obj2.MoveNext();
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rax_v28 (System.Collections.Generic.List`1<Cysharp.Threading.Tasks.UniTask`1<UnityEngine.AudioClip>>)+1C]");
						_ = (nint)0 + (nint)1;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rax_v28 (System.Collections.Generic.List`1<Cysharp.Threading.Tasks.UniTask`1<UnityEngine.AudioClip>>)+10]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rax_v28 (System.Collections.Generic.List`1<Cysharp.Threading.Tasks.UniTask`1<UnityEngine.AudioClip>>)+18]");
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v672 @ r8_v26+18]");
						if (num3 >= 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v832 @ rcx_v50 (Il2CppMethodInfo)+38]");
							object obj4 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BEDFE0");
							num++;
							obj5 = 0;
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rax_v28 (System.Collections.Generic.List`1<Cysharp.Threading.Tasks.UniTask`1<UnityEngine.AudioClip>>)+18]");
							object obj6 = (nint)0 + (nint)1;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rax_v28 (System.Collections.Generic.List`1<Cysharp.Threading.Tasks.UniTask`1<UnityEngine.AudioClip>>)+18]");
							object obj7 = (nint)0 * (nint)2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rax_v28 (System.Collections.Generic.List`1<Cysharp.Threading.Tasks.UniTask`1<UnityEngine.AudioClip>>)+18]");
							object obj8 = 0 + obj7;
							_ = 0;
							num++;
							obj5 = 0;
						}
						continue;
					}
					break;
				}
				UniTask<AudioClip[]>.Awaiter awaiter2 = default;
				UniTask<System.__Canon[]> uniTask = UniTask.WhenAll((IEnumerable<UniTask<System.__Canon>>)(&awaiter2));
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v891 @ rcx_v27 (Il2CppMethodInfo)+38]");
				object obj9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v891 @ rcx_v27 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rax_v38+18]");
				object obj10 = 0;
				UniTask<AudioClip[]>.Awaiter awaiter3 = default;
				bool flag = awaiter3 == (UniTask<AudioClip[]>.Awaiter)(object)0;
				object obj = obj5;
				UniTask<AudioClip[]>.Awaiter awaiter = awaiter2;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ rcx_v28+38]");
					object obj11 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ rcx_v28+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v967 @ rax_v40+28]");
					object obj12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v981 @ rax_v42+12D]");
					object obj13 = (nint)0 & (nint)1;
					bool flag2 = obj13 == null;
					object obj14 = !flag2;
					if (obj14 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj15 = default;
					bool flag3 = obj15 != null;
					obj = obj5;
					awaiter = awaiter2;
					if (!flag3)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v740 @ rbx_v12 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CLoadClips_003Ed__23>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CLoadClips_003Ed__23, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			UniTask<AudioClip[]>.Awaiter awaiter4 = default;
			AudioClip[] result = awaiter4.GetResult();
			((List<System.__Canon>)(object)sound.clips).AddRange((IEnumerable<System.__Canon>)(object)result);
			Action onReady = sound.m_OnReady;
			if (sound.m_OnReady != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v612.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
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
	private struct _003CPlayNextClipAtEnd_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public Sound _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected Obj, but got I4
			//IL_003b: Expected VT, but got I4
			//IL_01ba: Expected VT, but got I4
			//IL_01c9: Expected I4, but got I8
			//IL_01d2: Expected VT, but got I4
			//IL_01fb: Expected I4, but got I8
			//IL_03fb: Invalid comparison between VT and I4
			//IL_041d: Invalid comparison between VT and I4
			//IL_042c: Expected Obj, but got I4
			//IL_044c: Expected VT, but got Obj
			//IL_0228: Expected VT, but got I4
			//IL_039a: Invalid comparison between VT and I4
			//IL_03c0: Expected VT, but got Obj
			//IL_02a8: Expected Obj, but got I4
			//IL_02b0: Expected I4, but got VT
			//IL_02c5: Expected VT, but got Obj
			//IL_00c8: Expected I4, but got VT
			//IL_00dd: Expected VT, but got Obj
			//IL_0325: Invalid comparison between VT and I4
			//IL_013e: Invalid comparison between VT and I4
			//IL_048d: Expected I, but got Obj
			//IL_04c1: Expected Obj, but got I
			//IL_03eb: Expected I, but got Obj
			//IL_04a2: Expected Obj, but got I
			object obj;
			UniTask.Awaiter awaiter3 = default;
			bool cancelImmediately = default;
			CancellationToken cancellationToken2 = default;
			PlayerLoopTiming playerLoopTiming;
			CancellationToken cancellationToken;
			UniTask.Awaiter awaiter4;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E1__state == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_03ce;
				}
				Func<bool> predicate = () =>
				{
					//IL_0041: Expected I4, but got Obj
					if ((object)_003C_003E4__this.audioSource == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					return _003C_003E4__this.audioSource.isPlaying;
				};
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, this.cancellationToken, cancelImmediately);
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				obj = 1;
				playerLoopTiming = PlayerLoopTiming.Update;
				cancellationToken = this.cancellationToken;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r13d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num = default;
					bool flag2 = num != 0;
					obj = 1;
					playerLoopTiming = (PlayerLoopTiming)awaiter3;
					cancellationToken = cancellationToken2;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = num;
						_003C_003Eu__1 = awaiter3;
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rbx_v12 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CPlayNextClipAtEnd_003Ed__36>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CPlayNextClipAtEnd_003Ed__36, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num3 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v842 @ r9_v18 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014D90");
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Func<bool> predicate2 = () =>
			{
				//IL_0041: Expected I4, but got Obj
				if ((object)_003C_003E4__this.audioSource == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				return _003C_003E4__this.audioSource.isPlaying;
			};
			if (obj == null)
			{
			}
			UniTask uniTask2 = UniTask.WaitWhile(predicate2, PlayerLoopTiming.Update, this.cancellationToken, cancelImmediately);
			bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
			playerLoopTiming = PlayerLoopTiming.Update;
			cancellationToken = this.cancellationToken;
			awaiter4 = (UniTask.Awaiter)uniTask2.source;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r13d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj3 = default;
				bool flag4 = obj3 != null;
				playerLoopTiming = (PlayerLoopTiming)awaiter3;
				cancellationToken = cancellationToken2;
				awaiter4 = (UniTask.Awaiter)uniTask2.source;
				if (!flag4)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v612 @ rbx_v3 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CPlayNextClipAtEnd_003Ed__36>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CPlayNextClipAtEnd_003Ed__36, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num5 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v849 @ r9_v6 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014D90");
					return;
				}
			}
			goto IL_03ce;
			IL_03ce:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E4__this.Play();
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Action continuation = default;
				PlayerLoopHelper.AddContinuation(PlayerLoopTiming.LastPostLateUpdate, continuation);
				_003C_003Et__builder = (AsyncUniTaskVoidMethodBuilder)0;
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

	private AudioSource audioSource;

	private readonly List<AudioClip> clips;

	private IAudioService audioService;

	private IAssetsProvider assetsProvider;

	private int currentSoundIndex;

	private float playVolume;

	private float volumeScale;

	private int lastPlaylistClipIndex;

	private CancellationTokenSource clipEndCancellation;

	private bool isLoopStarted;

	private const float MaxStartPosition = 0.9f;

	private SoundsConfig.SoundConfig Config__BackingField;

	private Action m_OnReady;

	private bool IsReady
	{
		get
		{
			//IL_00c2: Expected I4, but got Obj
			List<AudioClip> list = clips;
			if (clips != null)
			{
				int num = list._size ^ list._size;
				int num2 = list._size & num;
				bool flag = num2 < 0;
				bool flag2 = list._size < 0;
				bool flag3 = list._size == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public SoundsConfig.SoundConfig Config
	{
		get
		{
			return Config__BackingField;
		}
		private set
		{
			Config__BackingField = value;
		}
	}

	private event Action OnReady
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnReady;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnReady;
				Delegate obj4;
				if ((object)obj == this.m_OnReady)
				{
					this.m_OnReady = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnReady;
				}
				object obj5 = this + 104;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnReady;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnReady;
				Delegate obj4;
				if ((object)obj == this.m_OnReady)
				{
					this.m_OnReady = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnReady;
				}
				object obj5 = this + 104;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IAudioService audioService, IAssetsProvider assetsProvider)
	{
		this.assetsProvider = assetsProvider;
		this.audioService = audioService;
	}

	public unsafe void Initialize(SoundsConfig.SoundConfig config)
	{
		//IL_010c: Expected VT, but got Ref
		//IL_0052: Expected VT, but got Ref
		Config__BackingField = config;
		object obj = default;
		if (!config.isSpatial)
		{
			InitializeAudioSource();
			UniTask uniTask = LoadClips();
			UniTaskExtensions.Forget((UniTask)(&obj));
			SoundsConfig.SoundConfig soundConfig = Config__BackingField;
			bool flag = !soundConfig.Loop__BackingField;
			bool loop = false;
			if (!flag)
			{
				bool flag2 = !soundConfig.IsPlaylist__BackingField;
				loop = flag2;
			}
			audioSource.loop = loop;
			SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
			if (soundConfig2.PlayOnAwake__BackingField)
			{
				Play();
			}
		}
		else
		{
			UniTask uniTask2 = LoadClips();
			UniTaskExtensions.Forget((UniTask)(&obj));
		}
	}

	private void InitializeAudioSource()
	{
		//IL_013b: Expected I, but got Obj
		//IL_0173: Expected Obj, but got I
		//IL_017c: Expected Obj, but got I4
		//IL_01fa: Expected Obj, but got I
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected Obj, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		if (Config__BackingField.SourceType != SoundsConfig.SoundConfig.SourceTypes.MainSource)
		{
			AudioSource component = GetComponent<AudioSource>();
			this.audioSource = component;
			if (!this.audioSource)
			{
				GameObject gameObject = base.gameObject;
				AudioSource audioSource = gameObject.AddComponent<AudioSource>();
				this.audioSource = audioSource;
				this.audioSource.bypassEffects = true;
				this.audioSource.bypassListenerEffects = true;
				this.audioSource.bypassReverbZones = true;
				this.audioSource.playOnAwake = false;
				this.audioSource.loop = false;
			}
			SoundsConfig.SoundConfig soundConfig = Config__BackingField;
			this.audioSource.outputAudioMixerGroup = soundConfig.Output__BackingField;
			return;
		}
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01b3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r8_v6+v272 @ rax_v12*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_01b3;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ r8_v6+8+v336 @ rcx_v12*8]");
		object obj6 = (nint)0 + (nint)1;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_01c2;
		IL_01b3:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01c2;
		IL_01c2:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v333 @ rax_v5] (should have been resolved before IL gen)");
		AudioSource audioSource2 = default;
		this.audioSource = audioSource2;
	}

	private unsafe UniTask LoadClips()
	{
		//IL_00bf: Expected Obj, but got I
		//IL_00c8: Expected Obj, but got I4
		//IL_0063: Expected I, but got Obj
		//IL_0204: Expected native int or pointer, but got VT
		//IL_0140: Expected Obj, but got I
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_019e: Expected Obj, but got I
		//IL_01ae: Expected Obj, but got I
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CLoadClips_003Ed__23 obj = default;
		obj.MoveNext();
		object obj2 = default;
		IUniTaskSource source;
		UniTask uniTask = default;
		if (obj2 == null)
		{
			Exception ex = default;
			if (ex == null)
			{
				nint num = (nint)typeof(UniTask);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rax_v26 (Il2CppClass<Cysharp.Threading.Tasks.UniTask>)+98]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rax_v27+10]");
				source = (IUniTaskSource)0;
				goto IL_01fc;
			}
			uniTask = UniTask.FromException(ex);
			goto IL_01b3;
		}
		object obj4 = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r9_v3+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ff;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r9_v3+90]");
		object obj5 = 0;
		object obj6 = 0;
		while (true)
		{
			object obj7 = obj6 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v7+v134 @ rax_v15*8]");
			if (0 == (nint)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise))
			{
				break;
			}
			obj6++;
			object obj8 = obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r9_v3+126]");
			if ((nint)obj8 < 0)
			{
				continue;
			}
			goto IL_00ff;
		}
		object obj9 = obj6 + obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v7+8+v189 @ rcx_v12*8]");
		object obj10 = (nint)0 + (nint)1;
		object obj11 = obj10 + 19;
		object obj12 = obj11 << 4;
		object obj13 = obj12 + obj4;
		goto IL_010e;
		IL_00ff:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_010e;
		IL_01fc:
		UniTask uniTask2 = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask2)->source, source);
		return uniTask2;
		IL_01b3:
		source = uniTask.source;
		goto IL_01fc;
		IL_010e:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v191 @ rax_v9] (should have been resolved before IL gen)");
		goto IL_01b3;
	}

	private void ReleaseClips()
	{
		//IL_0020: Expected Obj, but got I4
		//IL_0079: Expected I, but got Obj
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_00b1: Expected Obj, but got I
		//IL_0233: Expected Obj, but got I4
		//IL_014f: Expected Obj, but got I4
		//IL_0165: Expected Obj, but got I
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		int num = 0;
		int num2 = 0;
		object obj = 32;
		while (true)
		{
			AssetReference[] array = soundConfig.Clips__BackingField;
			if (num2 >= array.Length)
			{
				break;
			}
			SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
			IAssetsProvider assetsProvider = this.assetsProvider;
			AssetReference[] array2 = soundConfig2.Clips__BackingField;
			nint num3 = (nint)assetsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r10_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r10_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
				object obj2 = 0;
				int num4 = 0;
				while (true)
				{
					object obj3 = num4 + num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v280 @ r8_v9+v285 @ rcx_v14*8]");
					if (0 == (nint)typeof(IAssetsProvider))
					{
						break;
					}
					num4++;
					int num5 = num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r10_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
					if ((nint)num5 < (nint)0)
					{
						continue;
					}
					goto IL_00f1;
				}
				object obj4 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v280 @ r8_v9+8+v341 @ rcx_v16*8]");
				object obj5 = (nint)0 + (nint)3;
				object obj6 = obj5 + 19;
				object obj7 = obj6 << 4;
				object obj8 = obj7 + num3;
				goto IL_0100;
			}
			goto IL_00f1;
			IL_00f1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0100;
			IL_0100:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v338 @ rax_v14] (should have been resolved before IL gen)");
			soundConfig = Config__BackingField;
			num++;
			obj += 8;
			num2 = num;
		}
		List<AudioClip> list = clips;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
	}

	private UniTask<AudioClip> LoadAudioClipAsync(AssetReference reference)
	{
		//IL_0032: Expected VT, but got Obj
		_003CLoadAudioClipAsync_003Ed__25 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj2 = default;
		Sound sound = (Sound)obj2;
		((UnityEngine.Object)this).m_CachedPtr = (IntPtr)0;
		return (UniTask<AudioClip>)this;
	}

	private void OnDestroy()
	{
		if (clipEndCancellation != null)
		{
			clipEndCancellation.Cancel();
			clipEndCancellation.Dispose();
			clipEndCancellation = null;
		}
		ReleaseClips();
	}

	private void TryAutoPlay()
	{
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (soundConfig.PlayOnAwake__BackingField)
		{
			Play();
		}
	}

	public void Play()
	{
		//IL_0067: Expected I4, but got Obj
		//IL_0095: Expected I, but got Obj
		//IL_00fd: Expected I, but got Obj
		//IL_010d: Expected Obj, but got I
		//IL_018c: Expected I, but got Obj
		//IL_019c: Expected Obj, but got I
		//IL_021b: Expected I, but got Obj
		//IL_022b: Expected Obj, but got I
		//IL_02aa: Expected I, but got Obj
		//IL_02ba: Expected Obj, but got I
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (!soundConfig.isSpatial)
		{
			Action action = () =>
			{
				//IL_0114: Expected Obj, but got I4
				//IL_02ae: Expected F4, but got I4
				//IL_020b: Expected Obj, but got I4
				float pitch = Config__BackingField.Pitch;
				audioSource.pitch = pitch;
				if (!Config__BackingField.CanPlayAsOneShot())
				{
					SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
					if (soundConfig2.IsPlaylist__BackingField)
					{
						int num7;
						if (soundConfig2.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
						{
							AssetReference[] array2 = soundConfig2.Clips__BackingField;
							int num6 = UnityEngine.Random.Range(0, array2.Length);
							num7 = num6;
						}
						else
						{
							num7 = currentSoundIndex;
							int num8 = ++currentSoundIndex;
							AssetReference[] array3 = soundConfig2.Clips__BackingField;
							object obj24 = array3.Length - 1;
							if (num8 > (nint)obj24)
							{
								currentSoundIndex = 0;
							}
						}
						bool flag9 = num7 != lastPlaylistClipIndex;
						int num9 = num7;
						if (!flag9)
						{
							bool flag11;
							do
							{
								SoundsConfig.SoundConfig soundConfig3 = Config__BackingField;
								AssetReference[] array4 = soundConfig3.Clips__BackingField;
								bool flag10 = array4.Length <= 1;
								num7 = num9;
								if (flag10)
								{
									break;
								}
								if (soundConfig3.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
								{
									int num10 = UnityEngine.Random.Range(0, array4.Length);
									num7 = num10;
								}
								else
								{
									num7 = currentSoundIndex;
									int num11 = ++currentSoundIndex;
									AssetReference[] array5 = soundConfig3.Clips__BackingField;
									object obj25 = array5.Length - 1;
									if (num11 > (nint)obj25)
									{
										currentSoundIndex = 0;
									}
								}
								flag11 = num7 == lastPlaylistClipIndex;
								num9 = num7;
							}
							while (flag11);
						}
						lastPlaylistClipIndex = num7;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					}
					else
					{
						AudioClip nextClip = GetNextClip();
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182A58950");
					SoundsConfig.SoundConfig soundConfig4 = Config__BackingField;
					float time;
					if (!soundConfig4.RandomizeStartTime__BackingField)
					{
						time = 0f;
					}
					else
					{
						AudioClip clip = audioSource.clip;
						float length = clip.length;
						time = UnityEngine.Random.Range(0f, length);
					}
					audioSource.time = time;
					float volume = (playVolume = Config__BackingField.Volume) * volumeScale;
					audioSource.volume = volume;
					audioSource.Play();
					SoundsConfig.SoundConfig soundConfig5 = Config__BackingField;
					bool flag12 = soundConfig5.Loop__BackingField || soundConfig5.IsPlaylist__BackingField;
					bool flag13 = !flag12;
					bool flag14 = !flag13;
					isLoopStarted = flag14;
					SoundsConfig.SoundConfig soundConfig6 = Config__BackingField;
					if (soundConfig6.IsPlaylist__BackingField)
					{
						if (clipEndCancellation != null)
						{
							clipEndCancellation.Cancel();
							clipEndCancellation.Dispose();
							clipEndCancellation = null;
						}
						CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
						clipEndCancellation = cancellationTokenSource;
						CancellationToken token = clipEndCancellation.Token;
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
						_003CPlayNextClipAtEnd_003Ed__36 stateMachine = default;
						asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					}
				}
				else
				{
					AudioClip nextClip2 = GetNextClip();
					float volume2 = Config__BackingField.Volume;
					float num12 = volume2 * volumeScale;
					audioSource.PlayOneShot(nextClip2, num12);
				}
			};
			RunWhenReady(action);
			return;
		}
		object[] array = new object[5];
		object obj = default;
		Sound sound = (Sound)(object)(SoundId)obj;
		if ((object)sound != null)
		{
			nint num = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			object obj2 = default;
			if (obj2 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				object obj3 = default;
				throw obj3;
			}
		}
		array[0] = sound;
		bool flag = "IAudioService" == null;
		object obj4 = "IAudioService";
		if (!flag)
		{
			nint num2 = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ rdx_v33 (Il2CppClass<System.Object[]>)+40]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			object obj6 = default;
			bool flag2 = obj6 == null;
			object obj7 = "IAudioService";
			if (flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				object obj8 = default;
				throw obj8;
			}
			obj4 = "IAudioService";
		}
		array[1] = obj4;
		bool flag3 = "PlayAt" == null;
		object obj9 = "PlayAt";
		if (!flag3)
		{
			nint num3 = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v479 @ rdx_v31 (Il2CppClass<System.Object[]>)+40]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			object obj11 = default;
			bool flag4 = obj11 == null;
			object obj12 = "PlayAt";
			if (flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				object obj13 = default;
				throw obj13;
			}
			obj9 = "PlayAt";
		}
		array[2] = obj9;
		bool flag5 = "PlayAttached" == null;
		object obj14 = "PlayAttached";
		if (!flag5)
		{
			nint num4 = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ rdx_v29 (Il2CppClass<System.Object[]>)+40]");
			object obj15 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			object obj16 = default;
			bool flag6 = obj16 == null;
			object obj17 = "PlayAttached";
			if (flag6)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				object obj18 = default;
				throw obj18;
			}
			obj14 = "PlayAttached";
		}
		array[3] = obj14;
		bool flag7 = "PlayAtListener" == null;
		object obj19 = "PlayAtListener";
		if (!flag7)
		{
			nint num5 = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ rdx_v27 (Il2CppClass<System.Object[]>)+40]");
			object obj20 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			object obj21 = default;
			bool flag8 = obj21 == null;
			object obj22 = "PlayAtListener";
			if (flag8)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				object obj23 = default;
				throw obj23;
			}
			obj19 = "PlayAtListener";
		}
		array[4] = obj19;
		string message = string.Format("{0} is a spatial sound. Play it with {1}.{2} or {3} or {4}.", array);
		Debug.LogError(message);
	}

	public unsafe SoundHandle PlayOnVoice(SoundVoice voice, Vector3 position, Transform target, float volumeScale)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_089b: Expected VT, but got Obj
		//IL_04bd: Expected I4, but got F4
		//IL_0111: Expected Obj, but got I4
		//IL_011b: Expected I4, but got Obj
		//IL_015a: Expected Obj, but got I4
		//IL_00e6: Expected I4, but got Obj
		//IL_0503: Expected I, but got Obj
		//IL_0513: Expected Obj, but got I
		//IL_0583: Expected I, but got Obj
		//IL_0593: Expected Obj, but got I
		//IL_0612: Expected I, but got Obj
		//IL_0622: Expected Obj, but got I
		//IL_06a1: Expected I, but got Obj
		//IL_06b1: Expected Obj, but got I
		//IL_072b: Expected native int or pointer, but got VT
		//IL_025d: Expected F4, but got I4
		//IL_07b7: Expected VT, but got F4
		//IL_0332: Expected VT, but got Ref
		//IL_038b: Expected Obj, but got I4
		//IL_047d: Expected native int or pointer, but got VT
		_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals23 = new _003C_003Ec__DisplayClass29_0();
		bool flag = CS_0024_003C_003E8__locals23 == null;
		Sound sound = null;
		_003C_003Ec__DisplayClass29_0 obj = CS_0024_003C_003E8__locals23;
		if (!flag)
		{
			SoundVoice voice2 = default;
			CS_0024_003C_003E8__locals23.voice = voice2;
			obj = (_003C_003Ec__DisplayClass29_0)(CS_0024_003C_003E8__locals23 + 32);
			CS_0024_003C_003E8__locals23._003C_003E4__this = this;
			SoundsConfig.SoundConfig soundConfig = Config__BackingField;
			bool flag2 = Config__BackingField == null;
			sound = this;
			if (!flag2)
			{
				SoundHandle soundHandle = default;
				if (soundConfig.isSpatial)
				{
					if (soundConfig.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
					{
						sound = (Sound)(object)soundConfig.Clips__BackingField;
						if (soundConfig.Clips__BackingField == null)
						{
							goto IL_0775;
						}
						int num = UnityEngine.Random.Range(0, (int)((MonoBehaviour)sound).m_CancellationTokenSource);
						voice2 = null;
						sound = (Sound)(object)((MonoBehaviour)sound).m_CancellationTokenSource;
					}
					else
					{
						sound = (Sound)(currentSoundIndex + 1);
						currentSoundIndex = (int)sound;
						AssetReference[] array = soundConfig.Clips__BackingField;
						if (soundConfig.Clips__BackingField == null)
						{
							goto IL_0775;
						}
						object obj2 = array.Length - 1;
						if (System.Runtime.CompilerServices.Unsafe.As<Sound, UIntPtr>(ref sound) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
						{
							currentSoundIndex = 0;
						}
					}
					bool flag3 = Config__BackingField == null;
					obj = (_003C_003Ec__DisplayClass29_0)(object)Config__BackingField;
					if (!flag3)
					{
						float volume = Config__BackingField.Volume;
						bool flag4 = Config__BackingField == null;
						sound = null;
						obj = (_003C_003Ec__DisplayClass29_0)(object)Config__BackingField;
						if (!flag4)
						{
							volume = Config__BackingField.Pitch;
							SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
							bool flag5 = Config__BackingField == null;
							sound = null;
							obj = (_003C_003Ec__DisplayClass29_0)(object)Config__BackingField;
							if (!flag5)
							{
								if (soundConfig2.RandomizeStartTime__BackingField)
								{
									float num2 = UnityEngine.Random.Range(0f, 0.9f);
									float num3 = num2;
									voice2 = null;
								}
								else
								{
									float num3 = 0f;
								}
								float num4 = default;
								CS_0024_003C_003E8__locals23.variation = (SoundVariation)num4;
								SoundsConfig.SoundConfig soundConfig3 = Config__BackingField;
								bool flag6 = Config__BackingField == null;
								volume = num4;
								sound = null;
								obj = (_003C_003Ec__DisplayClass29_0)(object)Config__BackingField;
								if (!flag6)
								{
									SoundVoice voice3 = CS_0024_003C_003E8__locals23.voice;
									bool flag7 = (object)CS_0024_003C_003E8__locals23.voice == null;
									volume = num4;
									sound = null;
									obj = (_003C_003Ec__DisplayClass29_0)(object)Config__BackingField;
									if (!flag7)
									{
										CS_0024_003C_003E8__locals23.voice.StopPlayback();
										int playbackId = voice3.playbackId + 1;
										voice3.playbackId = playbackId;
										voice3.volumeScale = 1f;
										voice3.IsBusy__BackingField = true;
										voice3.SoundId__BackingField = soundConfig3.Id__BackingField;
										voice3.Priority__BackingField = soundConfig3.Priority__BackingField;
										volume = Time.unscaledTime;
										voice3.ReservedAtTime__BackingField = volume;
										UnityEngine.Object obj3 = default;
										voice3.target = (Transform)obj3;
										bool isAttached = obj3 != null;
										voice3.isAttached = isAttached;
										Transform transform = CS_0024_003C_003E8__locals23.voice.transform;
										bool flag8 = (object)transform == null;
										voice2 = null;
										sound = null;
										obj = (_003C_003Ec__DisplayClass29_0)(object)CS_0024_003C_003E8__locals23.voice;
										if (!flag8)
										{
											volume = position.x;
											float num5 = default;
											transform.position = (Vector3)(&num5);
											CS_0024_003C_003E8__locals23.voice.enabled = true;
											SoundVoice voice4 = CS_0024_003C_003E8__locals23.voice;
											CS_0024_003C_003E8__locals23.playbackId = voice3.playbackId;
											bool flag9 = (object)CS_0024_003C_003E8__locals23.voice == null;
											voice2 = null;
											sound = (Sound)1;
											obj = (_003C_003Ec__DisplayClass29_0)(object)CS_0024_003C_003E8__locals23.voice;
											if (!flag9)
											{
												bool flag10 = !voice4.isStarted;
												voice4.volumeScale = this.volumeScale;
												if (!flag10)
												{
													AudioSource audioSource = CS_0024_003C_003E8__locals23.voice.AudioSource;
													bool flag11 = (object)audioSource == null;
													voice2 = null;
													sound = null;
													obj = (_003C_003Ec__DisplayClass29_0)(object)CS_0024_003C_003E8__locals23.voice;
													if (flag11)
													{
														goto IL_0775;
													}
													float volume2 = voice4.volumeScale * voice4.playVolume;
													audioSource.volume = volume2;
												}
												Action action = () =>
												{
													Sound sound2 = CS_0024_003C_003E8__locals23._003C_003E4__this;
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
													Sound sound3 = CS_0024_003C_003E8__locals23._003C_003E4__this;
													AudioClip clip = default;
													float volume3 = default;
													float pitch = default;
													float startPosition = default;
													CS_0024_003C_003E8__locals23.voice.Play(CS_0024_003C_003E8__locals23.playbackId, clip, sound3.Config__BackingField, volume3, pitch, startPosition);
												};
												RunWhenReady(action);
												System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, CS_0024_003C_003E8__locals23.voice);
												return soundHandle;
											}
										}
									}
								}
							}
						}
					}
					goto IL_0775;
				}
				object[] array2 = new object[4];
				if (Config__BackingField != null)
				{
					_003C_003Ec__DisplayClass29_0 obj4 = (_003C_003Ec__DisplayClass29_0)(object)(SoundId)volumeScale;
					if (array2 != null)
					{
						if (obj4 != null)
						{
							nint num6 = (nint)array2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v659 @ rdx_v34 (Il2CppClass<System.Object[]>)+40]");
							sound = (Sound)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj5 = default;
							bool flag12 = obj5 == null;
							obj = obj4;
							if (flag12)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj6 = default;
								throw obj6;
							}
						}
						array2[0] = obj4;
						bool flag13 = "SoundsConfig" == null;
						object obj7 = "SoundsConfig";
						if (!flag13)
						{
							nint num7 = (nint)array2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v836 @ rdx_v32 (Il2CppClass<System.Object[]>)+40]");
							object obj8 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj9 = default;
							bool flag14 = obj9 == null;
							object obj10 = "SoundsConfig";
							if (flag14)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj11 = default;
								throw obj11;
							}
							obj7 = "SoundsConfig";
						}
						array2[1] = obj7;
						bool flag15 = "IAudioService" == null;
						object obj12 = "IAudioService";
						if (!flag15)
						{
							nint num8 = (nint)array2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v913 @ rdx_v30 (Il2CppClass<System.Object[]>)+40]");
							object obj13 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj14 = default;
							bool flag16 = obj14 == null;
							object obj15 = "IAudioService";
							if (flag16)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj16 = default;
								throw obj16;
							}
							obj12 = "IAudioService";
						}
						array2[2] = obj12;
						bool flag17 = "Play" == null;
						object obj17 = "Play";
						if (!flag17)
						{
							nint num9 = (nint)array2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v958 @ rdx_v28 (Il2CppClass<System.Object[]>)+40]");
							object obj18 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj19 = default;
							bool flag18 = obj19 == null;
							object obj20 = "Play";
							if (flag18)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj21 = default;
								throw obj21;
							}
							obj17 = "Play";
						}
						array2[3] = obj17;
						string message = string.Format("{0} is not marked spatial in {1}. Play it with {2}.{3}.", array2);
						Debug.LogError(message);
						System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, null);
						return soundHandle;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (SoundHandle)ex;
			}
		}
		throw new NullReferenceException();
		IL_0775:
		throw new NullReferenceException();
	}

	private unsafe SoundVariation RollVariation(float volumeScale)
	{
		//IL_022f: Expected VT, but got Obj
		//IL_0101: Expected Obj, but got I4
		//IL_01b3: Expected F4, but got I4
		//IL_01f0: Expected native int or pointer, but got VT
		//IL_01fd: Expected native int or pointer, but got VT
		//IL_020a: Expected native int or pointer, but got VT
		//IL_0217: Expected native int or pointer, but got VT
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (Config__BackingField != null)
		{
			int num2;
			if (soundConfig.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
			{
				AssetReference[] array = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField == null)
				{
					goto IL_0221;
				}
				int num = UnityEngine.Random.Range(0, array.Length);
				num2 = num;
			}
			else
			{
				num2 = currentSoundIndex;
				int num3 = ++currentSoundIndex;
				AssetReference[] array2 = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField == null)
				{
					goto IL_0221;
				}
				object obj = array2.Length - 1;
				if (num3 > (nint)obj)
				{
					currentSoundIndex = 0;
				}
			}
			if (Config__BackingField != null)
			{
				float volume = Config__BackingField.Volume;
				if (Config__BackingField != null)
				{
					float pitch = Config__BackingField.Pitch;
					SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
					if (Config__BackingField != null)
					{
						bool flag = !soundConfig2.RandomizeStartTime__BackingField;
						float num4 = 0f;
						if (!flag)
						{
							num4 = UnityEngine.Random.Range(0f, 0.9f);
						}
						float num5 = volume * volumeScale;
						SoundVariation soundVariation = default;
						((SoundVariation*)(nint)soundVariation)->ClipIndex__BackingField = num2;
						((SoundVariation*)(nint)soundVariation)->Volume__BackingField = num5;
						((SoundVariation*)(nint)soundVariation)->Pitch__BackingField = pitch;
						((SoundVariation*)(nint)soundVariation)->StartPosition__BackingField = num4;
						return soundVariation;
					}
				}
			}
		}
		goto IL_0221;
		IL_0221:
		NullReferenceException ex = new NullReferenceException();
		return (SoundVariation)ex;
	}

	public void Stop()
	{
		this.m_OnReady = null;
		bool flag = clipEndCancellation == null;
		isLoopStarted = false;
		if (!flag)
		{
			clipEndCancellation.Cancel();
			clipEndCancellation.Dispose();
			clipEndCancellation = null;
		}
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (!soundConfig.isSpatial)
		{
			audioSource.Stop();
		}
	}

	public void RestartStoppedLoop()
	{
		if (isLoopStarted && !audioSource.isPlaying)
		{
			Play();
		}
	}

	public void SetVolumeScale(float volumeScale)
	{
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		this.volumeScale = volumeScale;
		if (!soundConfig.isSpatial)
		{
			SoundsConfig.SoundConfig.SourceTypes sourceType = soundConfig.SourceType;
			if (sourceType == SoundsConfig.SoundConfig.SourceTypes.OwnSource)
			{
				float volume = this.volumeScale * playVolume;
				audioSource.volume = volume;
			}
		}
	}

	private void WaitForClipEnd()
	{
		if (clipEndCancellation != null)
		{
			clipEndCancellation.Cancel();
			clipEndCancellation.Dispose();
			clipEndCancellation = null;
		}
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		clipEndCancellation = cancellationTokenSource;
		CancellationToken token = clipEndCancellation.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CPlayNextClipAtEnd_003Ed__36 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private void CancelWaitForClipEnd()
	{
		if (clipEndCancellation != null)
		{
			clipEndCancellation.Cancel();
			clipEndCancellation.Dispose();
			clipEndCancellation = null;
		}
	}

	private UniTaskVoid PlayNextClipAtEnd(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CPlayNextClipAtEnd_003Ed__36 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void RunWhenReady(Action action)
	{
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected Obj, but got Unknown
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass37_0();
		bool flag = CS_0024_003C_003E8__locals12 == null;
		Action action2 = null;
		NullReferenceException ex;
		if (!flag)
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this = this;
			CS_0024_003C_003E8__locals12.action = action;
			List<AudioClip> list = clips;
			bool flag2 = clips == null;
			action2 = action;
			if (!flag2)
			{
				if (list._size <= 0)
				{
					Action b = () =>
					{
						//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
						//IL_01e5: Expected Obj, but got Unknown
						//IL_01bf: Expected I, but got Obj
						//IL_00f8: Expected I, but got Obj
						// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
						Sound sound = CS_0024_003C_003E8__locals12._003C_003E4__this;
						Action value = CS_0024_003C_003E8__locals12._003CRunWhenReady_003Eg__Handler_007C0;
						bool flag8 = (object)CS_0024_003C_003E8__locals12._003C_003E4__this == null;
						object obj6 = CS_0024_003C_003E8__locals12;
						nint num = 0;
						if (flag8)
						{
							goto IL_0137;
						}
						Delegate obj7 = sound.m_OnReady;
						NullReferenceException ex2;
						while (true)
						{
							Delegate obj8 = Delegate.Remove(obj7, value);
							bool flag9 = (object)obj8 == null;
							Delegate obj9 = null;
							if (!flag9)
							{
								bool flag10 = (object)obj8.GetType() != typeof(Action);
								obj9 = null;
								if (!flag10)
								{
									obj9 = obj8;
								}
								bool flag11 = (object)obj9 == null;
								obj6 = typeof(Action);
								num = unchecked((nint)null);
								ex2 = (NullReferenceException)(object)obj8;
								if (flag11)
								{
									break;
								}
							}
							bool flag12 = (object)obj7 == sound.m_OnReady;
							Delegate obj10;
							if ((object)obj7 == sound.m_OnReady)
							{
								sound.m_OnReady = (Action)obj9;
								obj10 = obj7;
							}
							else
							{
								obj10 = sound.m_OnReady;
							}
							object obj11 = CS_0024_003C_003E8__locals12._003C_003E4__this + 104;
							if (!flag12)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
								obj7 = obj10;
								continue;
							}
							goto IL_00c0;
						}
						goto IL_0226;
						IL_0226:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
						return;
						IL_0137:
						ex2 = new NullReferenceException();
						goto IL_0226;
						IL_00c0:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
						Action action4 = CS_0024_003C_003E8__locals12.action;
						bool flag13 = CS_0024_003C_003E8__locals12.action == null;
						obj6 = typeof(Action);
						num = unchecked((nint)null);
						if (!flag13)
						{
							IntPtr invoke_impl2 = ((Delegate)action4).invoke_impl;
							IntPtr method2 = ((Delegate)action4).method;
							IntPtr method_code2 = ((Delegate)action4).method_code;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v208 @ rax_v14 (System.IntPtr) (should have been resolved before IL gen)");
						}
						goto IL_0137;
					};
					Delegate obj = this.m_OnReady;
					while (true)
					{
						Delegate obj2 = Delegate.Combine(obj, b);
						bool flag3 = (object)obj2 == null;
						Delegate obj3 = null;
						if (!flag3)
						{
							bool flag4 = (object)obj2.GetType() != typeof(Action);
							obj3 = null;
							if (!flag4)
							{
								obj3 = obj2;
							}
							bool flag5 = (object)obj3 == null;
							action2 = (Action)(object)typeof(Action);
							ex = (NullReferenceException)(object)obj2;
							if (flag5)
							{
								break;
							}
						}
						bool flag6 = (object)obj == this.m_OnReady;
						Delegate obj4;
						if ((object)obj == this.m_OnReady)
						{
							this.m_OnReady = (Action)obj3;
							obj4 = obj;
						}
						else
						{
							obj4 = this.m_OnReady;
						}
						object obj5 = this + 104;
						if (!flag6)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
							obj = obj4;
							continue;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
						return;
					}
					goto IL_0278;
				}
				Action action3 = CS_0024_003C_003E8__locals12.action;
				bool flag7 = CS_0024_003C_003E8__locals12.action == null;
				action2 = action;
				if (!flag7)
				{
					IntPtr invoke_impl = ((Delegate)action3).invoke_impl;
					IntPtr method = ((Delegate)action3).method;
					IntPtr method_code = ((Delegate)action3).method_code;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v163 @ rax_v11 (System.IntPtr) (should have been resolved before IL gen)");
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_0278;
		IL_0278:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private void UpdatePitch()
	{
		float pitch = Config__BackingField.Pitch;
		audioSource.pitch = pitch;
	}

	private void ResetPitch()
	{
		audioSource.pitch = 1f;
	}

	private void UpdatePlayStartTime()
	{
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (!soundConfig.RandomizeStartTime__BackingField)
		{
			audioSource.time = 0f;
			return;
		}
		AudioClip clip = audioSource.clip;
		float length = clip.length;
		float time = UnityEngine.Random.Range(0f, length);
		audioSource.time = time;
	}

	private void RandomizePlayStartTime()
	{
		AudioClip clip = audioSource.clip;
		float length = clip.length;
		float time = UnityEngine.Random.Range(0f, length);
		audioSource.time = time;
	}

	private void ResetPlayStartTime()
	{
		audioSource.time = 0f;
	}

	private void UpdateVolume()
	{
		float volume = (playVolume = Config__BackingField.Volume) * volumeScale;
		audioSource.volume = volume;
	}

	private void ApplyVolume()
	{
		float volume = volumeScale * playVolume;
		audioSource.volume = volume;
	}

	private AudioClip GetNextClip()
	{
		//IL_0101: Expected Obj, but got I4
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (Config__BackingField != null)
		{
			if (soundConfig.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
			{
				AssetReference[] array = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField == null)
				{
					goto IL_013f;
				}
				int num = UnityEngine.Random.Range(0, array.Length);
				int num2 = num;
			}
			else
			{
				int num2 = currentSoundIndex;
				int num3 = ++currentSoundIndex;
				AssetReference[] array2 = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField == null)
				{
					goto IL_013f;
				}
				object obj = array2.Length - 1;
				if (num3 > (nint)obj)
				{
					currentSoundIndex = 0;
				}
			}
			if (clips != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				AudioClip result = default;
				return result;
			}
		}
		goto IL_013f;
		IL_013f:
		return (AudioClip)(object)new NullReferenceException();
	}

	private AudioClip GetNextPlaylistClip()
	{
		//IL_0101: Expected Obj, but got I4
		//IL_0232: Expected Obj, but got I4
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		int num2;
		if (Config__BackingField != null)
		{
			if (soundConfig.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
			{
				AssetReference[] array = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField == null)
				{
					goto IL_0299;
				}
				int num = UnityEngine.Random.Range(0, array.Length);
				num2 = num;
			}
			else
			{
				num2 = currentSoundIndex;
				int num3 = ++currentSoundIndex;
				AssetReference[] array2 = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField == null)
				{
					goto IL_0299;
				}
				object obj = array2.Length - 1;
				if (num3 > (nint)obj)
				{
					currentSoundIndex = 0;
				}
			}
			bool flag = num2 != lastPlaylistClipIndex;
			int num4 = num2;
			if (flag)
			{
				goto IL_0261;
			}
			while (true)
			{
				SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
				if (Config__BackingField == null)
				{
					break;
				}
				AssetReference[] array3 = soundConfig2.Clips__BackingField;
				if (soundConfig2.Clips__BackingField == null)
				{
					break;
				}
				bool flag2 = array3.Length <= 1;
				num2 = num4;
				if (!flag2)
				{
					if (soundConfig2.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
					{
						int num5 = UnityEngine.Random.Range(0, array3.Length);
						num2 = num5;
					}
					else
					{
						num2 = currentSoundIndex;
						int num6 = ++currentSoundIndex;
						AssetReference[] array4 = soundConfig2.Clips__BackingField;
						if (soundConfig2.Clips__BackingField == null)
						{
							break;
						}
						object obj2 = array4.Length - 1;
						if (num6 > (nint)obj2)
						{
							currentSoundIndex = 0;
						}
					}
					bool flag3 = num2 == lastPlaylistClipIndex;
					num4 = num2;
					if (flag3)
					{
						continue;
					}
				}
				goto IL_0261;
			}
		}
		goto IL_0299;
		IL_0299:
		return (AudioClip)(object)new NullReferenceException();
		IL_0261:
		lastPlaylistClipIndex = num2;
		if (clips != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			AudioClip result = default;
			return result;
		}
		goto IL_0299;
	}

	private int GetNextClipIndex()
	{
		//IL_012c: Expected I4, but got Obj
		//IL_00ef: Expected Obj, but got I4
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (Config__BackingField != null)
		{
			if (soundConfig.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
			{
				AssetReference[] array = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField != null)
				{
					return UnityEngine.Random.Range(0, array.Length);
				}
			}
			else
			{
				int num = ++currentSoundIndex;
				AssetReference[] array2 = soundConfig.Clips__BackingField;
				if (soundConfig.Clips__BackingField != null)
				{
					object obj = array2.Length - 1;
					if (num > (nint)obj)
					{
						currentSoundIndex = 0;
					}
					return currentSoundIndex;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private int GetNextInOrderClipIndex()
	{
		//IL_00bf: Expected I4, but got Obj
		//IL_0082: Expected Obj, but got I4
		int num = ++currentSoundIndex;
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		if (Config__BackingField != null)
		{
			AssetReference[] array = soundConfig.Clips__BackingField;
			if (soundConfig.Clips__BackingField != null)
			{
				object obj = array.Length - 1;
				if (num > (nint)obj)
				{
					currentSoundIndex = 0;
				}
				return currentSoundIndex;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private void TrySetLoop()
	{
		SoundsConfig.SoundConfig soundConfig = Config__BackingField;
		bool flag = !soundConfig.Loop__BackingField;
		bool loop = false;
		if (!flag)
		{
			bool flag2 = !soundConfig.IsPlaylist__BackingField;
			loop = flag2;
		}
		audioSource.loop = loop;
	}

	public Sound()
	{
		//IL_001f: Expected I4, but got I8
		List<AudioClip> list = new List<AudioClip>();
		clips = list;
		volumeScale = 1f;
		lastPlaylistClipIndex = -1;
		base._002Ector();
	}

	private void _003CPlay_003Eb__28_0()
	{
		//IL_0114: Expected Obj, but got I4
		//IL_02ae: Expected F4, but got I4
		//IL_020b: Expected Obj, but got I4
		float pitch = Config__BackingField.Pitch;
		audioSource.pitch = pitch;
		if (!Config__BackingField.CanPlayAsOneShot())
		{
			SoundsConfig.SoundConfig soundConfig = Config__BackingField;
			if (soundConfig.IsPlaylist__BackingField)
			{
				int num2;
				if (soundConfig.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
				{
					AssetReference[] array = soundConfig.Clips__BackingField;
					int num = UnityEngine.Random.Range(0, array.Length);
					num2 = num;
				}
				else
				{
					num2 = currentSoundIndex;
					int num3 = ++currentSoundIndex;
					AssetReference[] array2 = soundConfig.Clips__BackingField;
					object obj = array2.Length - 1;
					if (num3 > (nint)obj)
					{
						currentSoundIndex = 0;
					}
				}
				bool flag = num2 != lastPlaylistClipIndex;
				int num4 = num2;
				if (!flag)
				{
					bool flag3;
					do
					{
						SoundsConfig.SoundConfig soundConfig2 = Config__BackingField;
						AssetReference[] array3 = soundConfig2.Clips__BackingField;
						bool flag2 = array3.Length <= 1;
						num2 = num4;
						if (flag2)
						{
							break;
						}
						if (soundConfig2.PlayOrderType__BackingField == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
						{
							int num5 = UnityEngine.Random.Range(0, array3.Length);
							num2 = num5;
						}
						else
						{
							num2 = currentSoundIndex;
							int num6 = ++currentSoundIndex;
							AssetReference[] array4 = soundConfig2.Clips__BackingField;
							object obj2 = array4.Length - 1;
							if (num6 > (nint)obj2)
							{
								currentSoundIndex = 0;
							}
						}
						flag3 = num2 == lastPlaylistClipIndex;
						num4 = num2;
					}
					while (flag3);
				}
				lastPlaylistClipIndex = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			}
			else
			{
				AudioClip nextClip = GetNextClip();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182A58950");
			SoundsConfig.SoundConfig soundConfig3 = Config__BackingField;
			float time;
			if (!soundConfig3.RandomizeStartTime__BackingField)
			{
				time = 0f;
			}
			else
			{
				AudioClip clip = audioSource.clip;
				float length = clip.length;
				time = UnityEngine.Random.Range(0f, length);
			}
			audioSource.time = time;
			float volume = (playVolume = Config__BackingField.Volume) * volumeScale;
			audioSource.volume = volume;
			audioSource.Play();
			SoundsConfig.SoundConfig soundConfig4 = Config__BackingField;
			bool flag4 = soundConfig4.Loop__BackingField || soundConfig4.IsPlaylist__BackingField;
			bool flag5 = !flag4;
			bool flag6 = !flag5;
			isLoopStarted = flag6;
			SoundsConfig.SoundConfig soundConfig5 = Config__BackingField;
			if (soundConfig5.IsPlaylist__BackingField)
			{
				if (clipEndCancellation != null)
				{
					clipEndCancellation.Cancel();
					clipEndCancellation.Dispose();
					clipEndCancellation = null;
				}
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				clipEndCancellation = cancellationTokenSource;
				CancellationToken token = clipEndCancellation.Token;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003CPlayNextClipAtEnd_003Ed__36 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
		else
		{
			AudioClip nextClip2 = GetNextClip();
			float volume2 = Config__BackingField.Volume;
			float num7 = volume2 * volumeScale;
			audioSource.PlayOneShot(nextClip2, num7);
		}
	}

	private bool _003CPlayNextClipAtEnd_003Eb__36_0()
	{
		//IL_0041: Expected I4, but got Obj
		if ((object)audioSource != null)
		{
			return audioSource.isPlaying;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool _003CPlayNextClipAtEnd_003Eb__36_1()
	{
		//IL_0041: Expected I4, but got Obj
		if ((object)audioSource != null)
		{
			return audioSource.isPlaying;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
