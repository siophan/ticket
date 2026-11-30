using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.Audio;

namespace GameScripts.Services.AudioService;

public class AudioService : MonoBehaviour, IAudioService, IService, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CCreateMainAudioSource_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AudioService _003C_003E4__this;

		private UniTask<AudioSource>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_004a: Expected Obj, but got I
			//IL_0010: Expected VT, but got I4
			//IL_0025: Expected I4, but got I8
			//IL_03d4: Expected I4, but got I8
			//IL_03e4: Expected VT, but got Ref
			//IL_03ed: Expected Ref, but got VT
			//IL_006c: Expected Obj, but got I
			//IL_0081: Expected Obj, but got I
			//IL_030e: Expected Obj, but got I
			//IL_0346: Expected Obj, but got I
			//IL_0126: Expected Obj, but got I
			//IL_0368: Expected Obj, but got I
			//IL_0368: Expected Obj, but got I
			//IL_00cc: Expected Obj, but got I
			//IL_015a: Expected Obj, but got I
			//IL_042c: Expected Obj, but got I4
			//IL_01a1: Expected Obj, but got I
			//IL_01aa: Invalid comparison between VT and I4
			//IL_037a: Expected Obj, but got I4
			//IL_0397: Expected Obj, but got I
			//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Expected Obj, but got Unknown
			//IL_01d6: Expected Obj, but got I
			//IL_021d: Expected Obj, but got I
			//IL_0233: Expected Obj, but got I
			//IL_024d: Expected Obj, but got I4
			//IL_02ce: Expected VT, but got Ref
			//IL_02dc: Expected Ref, but got VT
			Component component = _003C_003E4__this;
			UniTask<AudioSource>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask<AudioSource>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				goto IL_02e1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdi_v1 (UnityEngine.Component)+70]");
			object obj4;
			if (!(UnityEngine.Object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdi_v1 (UnityEngine.Component)+20]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdi_v1 (UnityEngine.Component)+48]");
				object obj2 = 0;
				nint num = 0;
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ r10_v7+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_010c;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ r10_v7+90]");
				obj4 = 0;
				int num2 = 0;
				while (true)
				{
					object obj5 = num2 + num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v629 @ r8_v12+v561 @ rax_v57*8]");
					if ((nint)0 == 0)
					{
						break;
					}
					num2++;
					int num3 = num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ r10_v7+126]");
					if ((nint)num3 < (nint)0)
					{
						continue;
					}
					goto IL_010c;
				}
				object obj6 = num2 + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v629 @ r8_v12+8+v631 @ rdx_v28*8]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r14_v8 (Il2CppMethodInfo)+50]");
				object obj7 = num4 + 0;
				object obj8 = obj7 + 19;
				object obj9 = obj8 << 4;
				object obj10 = obj9 + obj3;
				goto IL_012b;
			}
			goto IL_03c5;
			IL_03c5:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetResult();
			return;
			IL_010c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r14_v8 (Il2CppMethodInfo)+50]");
			obj4 = 0;
			goto IL_012b;
			IL_012b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v648 @ rax_v36+8] (should have been resolved before IL gen)");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v677 @ rcx_v26 (Il2CppMethodInfo)+38]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v677 @ rcx_v26 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rax_v40+18]");
			object obj12 = 0;
			UniTask<AudioSource>.Awaiter awaiter2 = default;
			bool flag = awaiter2 == (UniTask<AudioSource>.Awaiter)(object)0;
			awaiter = awaiter2;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rcx_v27+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rcx_v27+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v703 @ rax_v42+28]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v716 @ rax_v44+12D]");
				object obj15 = (nint)0 & (nint)1;
				bool flag2 = obj15 == null;
				object obj16 = !flag2;
				if (obj16 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj17 = default;
				bool flag3 = obj17 != null;
				awaiter = awaiter2;
				if (!flag3)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v670 @ rax_v37+10]");
					_ = 0;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					UniTask<AudioSource>.Awaiter awaiter3 = default;
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_02e1;
			IL_02e1:
			AudioSource result = awaiter.GetResult();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdi_v1 (UnityEngine.Component)+70]");
			Transform transform = ((Component)0).transform;
			Transform transform2 = component.transform;
			transform.SetParent(transform2, worldPositionStays: false);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdi_v1 (UnityEngine.Component)+20]");
			object obj18 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdi_v1 (UnityEngine.Component)+70]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v649 @ rax_v27+48]");
			((AudioSource)num6).outputAudioMixerGroup = (AudioMixerGroup)0;
			goto IL_03c5;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CCreateVoicePool_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AudioService _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Expected Obj, but got I
			//IL_0015: Expected Obj, but got I
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0109: Expected Obj, but got I
			//IL_033a: Expected Obj, but got I
			//IL_0343: Invalid comparison between VT and I4
			//IL_0160: Expected Obj, but got I
			//IL_01a7: Expected Obj, but got I
			//IL_01bd: Expected Obj, but got I
			//IL_01d7: Expected Obj, but got I4
			//IL_00af: Expected I4, but got I8
			//IL_0316: Invalid comparison between VT and I4
			//IL_0285: Invalid comparison between VT and I4
			Component component = _003C_003E4__this;
			UniTask<GameObject>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AudioService.AudioService+<CreateVoicePool>d__31)+38]");
				object obj = 0;
				_003C_003Eu__1 = (UniTask<GameObject>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+20]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016BC0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ rcx_v21 (Il2CppMethodInfo)+38]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ rcx_v21 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				UniTask<GameObject>.Awaiter awaiter3 = default;
				UniTask<GameObject>.Awaiter awaiter2 = awaiter3;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter2 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v29+18]");
				object obj4 = 0;
				bool flag2 = awaiter2 == (UniTask<GameObject>.Awaiter)(object)0;
				object obj5 = default;
				object obj = obj5;
				awaiter = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v22+38]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v22+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ rax_v31+28]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v492 @ rax_v33+12D]");
					object obj8 = (nint)0 & (nint)1;
					bool flag3 = obj8 == null;
					object obj9 = !flag3;
					if (obj9 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num2 = default;
					bool flag4 = num2 != 0;
					obj = obj5;
					awaiter = awaiter3;
					if (!flag4)
					{
						_003C_003E1__state = num2;
						_003C_003Eu__1 = awaiter3;
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ rdi_v7 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CCreateVoicePool_003Ed__31>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CCreateVoicePool_003Ed__31, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			GameObject result = awaiter.GetResult();
			SoundVoice component2 = result.GetComponent<SoundVoice>();
			Transform transform = component.transform;
			SoundVoicePool soundVoicePool = new SoundVoicePool(component2, transform, (int)AudioSettings.GetConfiguration().speakerMode);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,0Ch\"");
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
	private struct _003CInitialize_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AudioService _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0342: Expected VT, but got I4
			//IL_0351: Expected I4, but got I8
			//IL_0015: Expected Obj, but got I4
			//IL_0319: Expected VT, but got I4
			//IL_0328: Expected I4, but got I8
			//IL_022d: Expected VT, but got I4
			//IL_023c: Expected I4, but got I8
			//IL_024f: Expected VT, but got I4
			//IL_0050: Expected Obj, but got I
			//IL_00fb: Expected Obj, but got I
			//IL_009b: Expected Obj, but got I
			//IL_0577: Expected VT, but got Ref
			//IL_0585: Expected Ref, but got VT
			//IL_0632: Invalid comparison between VT and I4
			//IL_0641: Expected VT, but got I4
			//IL_064a: Expected VT, but got I4
			//IL_05c5: Expected Obj, but got I4
			//IL_01cd: Expected Obj, but got I4
			//IL_01ea: Expected Obj, but got I
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Expected Obj, but got Unknown
			//IL_0446: Expected VT, but got I4
			//IL_044f: Expected VT, but got I4
			//IL_051d: Expected Obj, but got I
			//IL_0542: Expected I4, but got I8
			//IL_02d1: Expected Obj, but got I
			//IL_04b8: Invalid comparison between VT and I4
			//IL_067a: Invalid comparison between VT and I4
			//IL_01a8: Expected VT, but got Ref
			//IL_01b6: Expected Ref, but got VT
			MonoBehaviour monoBehaviour = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			TaskAwaiter taskAwaiter = default;
			UniTask.Awaiter awaiter2 = default;
			UniTask.Awaiter awaiter3;
			UniTask.Awaiter awaiter;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (!flag)
				{
					if ((nint)obj != 1)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rsi_v1 (UnityEngine.MonoBehaviour)+58]");
						object obj2 = 0;
						nint num = 0;
						object obj3 = obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r10_v16+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_00db;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r10_v16+90]");
						object obj4 = 0;
						int num2 = 0;
						while (true)
						{
							object obj5 = num2 + num2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v559 @ r8_v35+v562 @ rax_v121*8]");
							if ((nint)0 == 0)
							{
								break;
							}
							num2++;
							int num3 = num2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r10_v16+126]");
							if ((nint)num3 < (nint)0)
							{
								continue;
							}
							goto IL_00db;
						}
						object obj6 = num2 + num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v559 @ r8_v35+8+v847 @ rdx_v68*8]");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r14_v17 (Il2CppMethodInfo)+50]");
						object obj7 = num4 + 0;
						object obj8 = obj7 + 19;
						object obj9 = obj8 << 4;
						object obj10 = obj9 + obj3;
						goto IL_00ea;
					}
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__2;
					awaiter3 = (UniTask.Awaiter)0;
					goto IL_0660;
				}
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				taskAwaiter = _003C_003Eu__1;
				goto IL_03d2;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			taskAwaiter = _003C_003Eu__1;
			goto IL_05ec;
			IL_0660:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E4__this.FollowVolumeSettings();
			AudioSettings.AudioConfigurationChangeHandler value = _003C_003E4__this.RestartStoppedLoops;
			AudioSettings.OnAudioConfigurationChanged -= value;
			AudioSettings.AudioConfigurationChangeHandler value2 = _003C_003E4__this.RestartStoppedLoops;
			AudioSettings.OnAudioConfigurationChanged += value2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v973 @ rax_v13+19]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rsi_v1 (UnityEngine.MonoBehaviour)+20]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v615 @ rax_v21+38]");
				if ((nint)0 == 0)
				{
					_003C_003E4__this.Prewarm();
					goto IL_052d;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rsi_v1 (UnityEngine.MonoBehaviour)+40]");
			((SoundVoicePool)0).ReleaseAll();
			_003C_003E4__this.DestroyAllSoundEffects();
			goto IL_052d;
			IL_05ec:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
			_003CCreateMainAudioSource_003Ed__30 stateMachine = default;
			asyncTaskMethodBuilder.Start(ref stateMachine);
			Task task = asyncTaskMethodBuilder.Task;
			TaskAwaiter awaiter4 = task.GetAwaiter();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
			object obj12 = default;
			if (obj12 != null)
			{
				goto IL_03d2;
			}
			_003C_003E1__state = 1;
			_003C_003Eu__1 = taskAwaiter;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
			return;
			IL_052d:
			_ = 1;
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_03d2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(_003C_003E4__this);
			_003CCreateVoicePool_003Ed__31 obj13 = default;
			obj13.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			bool flag2 = awaiter2 == (UniTask.Awaiter)(object)0;
			awaiter3 = (UniTask.Awaiter)0;
			awaiter = (UniTask.Awaiter)0;
			UniTask.Awaiter awaiter5 = awaiter2;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj14 = default;
				bool flag3 = obj14 != null;
				awaiter3 = (UniTask.Awaiter)0;
				awaiter = (UniTask.Awaiter)0;
				awaiter5 = awaiter2;
				if (!flag3)
				{
					_003C_003E1__state = 2;
					_003C_003Eu__2 = awaiter2;
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v493 @ rbx_v18 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CInitialize_003Ed__28>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CInitialize_003Ed__28, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			goto IL_0660;
			IL_00ea:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v848 @ rax_v98+8]");
			SoundsConfig config = ((IConfigsProvider)0).GetConfig<SoundsConfig>();
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v864 @ rax_v99 (GameScripts.Services.AudioService.SoundsConfig)+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = default;
			_003CLoadSoundEffectsPrefabs_003Ed__29 stateMachine2 = default;
			asyncTaskMethodBuilder2.Start(ref stateMachine2);
			Task task2 = asyncTaskMethodBuilder2.Task;
			TaskAwaiter awaiter6 = task2.GetAwaiter();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
			object obj15 = default;
			if (obj15 == null)
			{
				_003C_003E1__state = 0;
				_003C_003Eu__1 = taskAwaiter;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
				return;
			}
			goto IL_05ec;
			IL_00db:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ea;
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
	private struct _003CLoadSoundEffectsPrefabs_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AudioService _003C_003E4__this;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_0025: Expected I4, but got I8
			//IL_006b: Expected Obj, but got I
			//IL_00b2: Expected Obj, but got I
			//IL_00bb: Invalid comparison between VT and I4
			//IL_021f: Expected I4, but got I8
			//IL_022f: Expected VT, but got Ref
			//IL_0238: Expected Ref, but got VT
			//IL_00e7: Expected Obj, but got I
			//IL_012e: Expected Obj, but got I
			//IL_0144: Expected Obj, but got I
			//IL_015e: Expected Obj, but got I4
			//IL_01de: Expected VT, but got Ref
			//IL_01ec: Expected Ref, but got VT
			AudioService audioService = _003C_003E4__this;
			UniTask<GameObject>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask<GameObject>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				SoundsConfig soundsConfig = audioService.soundsConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016BC0");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rcx_v13 (Il2CppMethodInfo)+38]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rcx_v13 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rax_v22+18]");
				object obj2 = 0;
				UniTask<GameObject>.Awaiter awaiter2 = default;
				bool flag = awaiter2 == (UniTask<GameObject>.Awaiter)(object)0;
				awaiter = awaiter2;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rcx_v14+38]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rcx_v14+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v381 @ rax_v24+28]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rax_v26+12D]");
					object obj5 = (nint)0 & (nint)1;
					bool flag2 = obj5 == null;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num2 = default;
					bool flag3 = num2 != 0;
					awaiter = awaiter2;
					if (!flag3)
					{
						_003C_003E1__state = num2;
						_003C_003Eu__1 = awaiter2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ rax_v19+10]");
						_ = 0;
						AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						UniTask<GameObject>.Awaiter awaiter3 = default;
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			GameObject result = awaiter.GetResult();
			audioService.soundEffectPrefab = result;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private SoundsConfig soundsConfig;

	private GameObject soundEffectPrefab;

	private readonly Dictionary<SoundId, Sound> soundEffects;

	private Sound currentMusic;

	private SoundVoicePool voicePool;

	private IAssetsProvider assetsProvider;

	private IPlayerProgressService playerProgressService;

	private IConfigsProvider configsProvider;

	private ISettingsService settingsService;

	private ICameraService cameraService;

	private const float SilentDecibels = -80f;

	private bool IsReady__BackingField;

	private Action<bool> m_OnSoundToggled;

	public AudioSource MainAudioSource
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool IsSoundEnabled
	{
		get
		{
			//IL_00aa: Expected I4, but got Obj
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+19]");
					if ((nint)0 == 0)
					{
						return false;
					}
					SoundsConfig soundsConfig = this.soundsConfig;
					if ((object)this.soundsConfig != null)
					{
						return !soundsConfig.MuteAllSounds__BackingField;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		private set
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		}
	}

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

	public bool HasFreeVoice
	{
		get
		{
			//IL_0069: Expected I4, but got Obj
			if (!IsReady__BackingField)
			{
				return false;
			}
			if (voicePool != null)
			{
				return voicePool.HasFreeVoice;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action<bool> OnSoundToggled
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSoundToggled;
			Action<bool> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<bool> onSoundToggled;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSoundToggled = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<bool>);
					onSoundToggled = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSoundToggled;
				Delegate obj3;
				if ((object)obj == this.m_OnSoundToggled)
				{
					this.m_OnSoundToggled = onSoundToggled;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSoundToggled;
				}
				object obj4 = this + 128;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSoundToggled;
			Action<bool> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<bool> onSoundToggled;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSoundToggled = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<bool>);
					onSoundToggled = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSoundToggled;
				Delegate obj3;
				if ((object)obj == this.m_OnSoundToggled)
				{
					this.m_OnSoundToggled = onSoundToggled;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSoundToggled;
				}
				object obj4 = this + 128;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public void Construct(IAssetsProvider assetsProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, ISettingsService settingsService, ICameraService cameraService)
	{
		ISettingsService settingsService2 = default;
		this.settingsService = settingsService2;
		ICameraService cameraService2 = default;
		this.cameraService = cameraService2;
		this.configsProvider = configsProvider;
		this.playerProgressService = playerProgressService;
		this.assetsProvider = assetsProvider;
	}

	public unsafe UniTask Initialize()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CInitialize_003Ed__28 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private Task LoadSoundEffectsPrefabs()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CLoadSoundEffectsPrefabs_003Ed__29 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	private Task CreateMainAudioSource()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CCreateMainAudioSource_003Ed__30 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	private unsafe UniTask CreateVoicePool(CancellationToken cancellationToken)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CCreateVoicePool_003Ed__31 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void FollowVolumeSettings()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0077: Expected Obj, but got I
		//IL_008f: Invalid comparison between F4 and I4
		//IL_0109: Expected Obj, but got I
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		SoundsConfig soundsConfig = this.soundsConfig;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		float num = default;
		while (true)
		{
			SoundsConfig.MixerVolume[] array = soundsConfig.MixerVolumes__BackingField;
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			SoundsConfig soundsConfig2 = this.soundsConfig;
			SoundsConfig.MixerVolume[] array2 = soundsConfig2.MixerVolumes__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r14_v4+v102 @ rax_v16 (MixerVolume[])]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			if (num > 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4400");
				num *= 20f;
				if (num > -80f)
				{
					goto IL_019a;
				}
			}
			num = -80f;
			goto IL_019a;
			IL_019a:
			SoundsConfig soundsConfig3 = this.soundsConfig;
			AudioMixer audioMixer = soundsConfig3.Mixer__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rdi_v7+18]");
			bool flag = audioMixer.SetFloat((string)0, num);
			soundsConfig = this.soundsConfig;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
		Action<SettingId> action = ApplyVolumeSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<SettingId> action2 = ApplyVolumeSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void FollowOutputDevice()
	{
		AudioSettings.AudioConfigurationChangeHandler value = RestartStoppedLoops;
		AudioSettings.OnAudioConfigurationChanged -= value;
		AudioSettings.AudioConfigurationChangeHandler value2 = RestartStoppedLoops;
		AudioSettings.OnAudioConfigurationChanged += value2;
	}

	private void OnDestroy()
	{
		Action<SettingId> action = ApplyVolumeSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		AudioSettings.AudioConfigurationChangeHandler value = RestartStoppedLoops;
		AudioSettings.OnAudioConfigurationChanged -= value;
	}

	private void RestartStoppedLoops(bool deviceWasChanged)
	{
		Dictionary<SoundId, Sound>.ValueCollection values = soundEffects.Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj = default;
		Sound sound = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj != null)
			{
				if ((object)sound == null)
				{
					break;
				}
				sound.RestartStoppedLoop();
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	private void ApplyVolumeSetting(SettingId id)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0081: Expected Obj, but got I
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_00d6: Expected Obj, but got I
		SoundsConfig soundsConfig = this.soundsConfig;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			SoundsConfig.MixerVolume[] array = soundsConfig.MixerVolumes__BackingField;
			if ((nint)obj2 < array.Length)
			{
				SoundsConfig soundsConfig2 = this.soundsConfig;
				SoundsConfig.MixerVolume[] array2 = soundsConfig2.MixerVolumes__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdi_v4+v111 @ rax_v8 (MixerVolume[])]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v5+10]");
				if ((nint)0 == (nint)id)
				{
					SoundsConfig soundsConfig3 = this.soundsConfig;
					SoundsConfig.MixerVolume[] array3 = soundsConfig3.MixerVolumes__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ rdx_v5 (MixerVolume[])+v40 @ rdi_v4]");
					ApplyVolume((SoundsConfig.MixerVolume)0);
				}
				soundsConfig = this.soundsConfig;
				obj3++;
				obj += 8;
				obj2 = obj3;
				continue;
			}
			break;
		}
	}

	private void ApplyVolume(SoundsConfig.MixerVolume mixerVolume)
	{
		//IL_0059: Invalid comparison between F4 and I
		//IL_0080: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		object obj = default;
		float num;
		if ((nint)obj > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4400");
			num = (float)obj * 20f;
			float num2 = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A50]");
			if (num2 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A50]");
				num = 0f;
			}
		}
		else
		{
			num = -80f;
		}
		SoundsConfig soundsConfig = this.soundsConfig;
		bool flag = soundsConfig.Mixer__BackingField.SetFloat(mixerVolume.ExposedParameter__BackingField, num);
	}

	private unsafe void Prewarm()
	{
		//IL_0080: Expected Obj, but got I4
		//IL_0112: Expected VT, but got Ref
		//IL_011b: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v5+19]");
		if ((nint)0 == 0)
		{
			return;
		}
		SoundsConfig soundsConfig = this.soundsConfig;
		if (soundsConfig.MuteAllSounds__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
		object obj = 0;
		object obj2 = default;
		SoundId soundId = default;
		SoundId soundId2 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181738600");
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
				if (soundId == SoundId.None)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ stack_-78 (GameScripts.Services.AudioService.SoundId)+2C]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ stack_-78 (GameScripts.Services.AudioService.SoundId)+2D]");
					if ((nint)0 == 0)
					{
						goto IL_0108;
					}
				}
				CreateSoundEffect(soundId);
				goto IL_0108;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
			IL_0108:
			TryInitializeMusic((KeyValuePair<SoundId, SoundsConfig.SoundConfig>)(&soundId2));
			obj = 0;
		}
		throw new NullReferenceException();
	}

	private unsafe void TryInitializeMusic(KeyValuePair<SoundId, SoundsConfig.SoundConfig> configData)
	{
		//IL_00bb: Expected Obj, but got Ref
		//IL_0040: Expected Obj, but got I
		//IL_009e: Expected I4, but got VT
		object obj = default;
		string text = ((Enum)(&obj)).ToString();
		if (!text.Contains("Music"))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [configData @ rdx (System.Collections.Generic.KeyValuePair`2<GameScripts.Services.AudioService.SoundId, GameScripts.Services.AudioService.SoundsConfig+SoundConfig>)+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v10+2E]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v10+2D]");
			if ((nint)0 != 0)
			{
				System.__Canon _Canon = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).get_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)configData);
				currentMusic = (Sound)(object)_Canon;
			}
		}
	}

	private void CreateSoundEffect(SoundId id)
	{
		//IL_001a: Expected Obj, but got I
		//IL_0080: Expected I4, but got Obj
		SoundsConfig soundsConfig = this.soundsConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rax_v2 (GameScripts.Services.AudioService.SoundsConfig)+18]");
		System.__Canon config = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)0).get_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
		GameObject gameObject = GameScripts.Services.AssetsProvider.AssetsProvider.Instantiate(soundEffectPrefab);
		Sound component = gameObject.GetComponent<Sound>();
		Transform transform = component.transform;
		Transform parent = base.transform;
		transform.SetParent(parent, worldPositionStays: false);
		object obj = default;
		object arg = (SoundId)obj;
		string text = $"{arg}Sound";
		component.name = text;
		component.Initialize((SoundsConfig.SoundConfig)(object)config);
		Dictionary<SoundId, Sound> dictionary = soundEffects;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rax_v5 (System.__Canon)+10]");
		bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)dictionary).TryAdd((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0, (System.__Canon)(object)component);
	}

	private void DestroySoundEffect(Sound sound)
	{
		SoundsConfig.SoundConfig soundConfig = sound.Config__BackingField;
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)soundConfig.Id__BackingField, out System.__Canon value))
		{
			GameObject obj = ((Component)(object)value).gameObject;
			UnityEngine.Object.Destroy(obj);
			SoundsConfig.SoundConfig soundConfig2 = sound.Config__BackingField;
			bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)soundConfig2.Id__BackingField);
		}
	}

	private void DestroyAllSoundEffects()
	{
		//IL_0044: Expected Obj, but got I4
		//IL_00a1: Expected Obj, but got I4
		if (soundEffects != null)
		{
			Dictionary<SoundId, Sound>.ValueCollection values = soundEffects.Values;
			if (values != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
				object obj = 0;
				object obj2 = default;
				Component component = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
					if (obj2 == null)
					{
						break;
					}
					if ((object)component != null)
					{
						GameObject obj3 = component.gameObject;
						if (obj == null)
						{
							obj = 1;
						}
						UnityEngine.Object.Destroy(obj3);
						continue;
					}
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				if (soundEffects != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	public Sound GetSoundEffect(SoundId soundId)
	{
		if (soundEffects != null)
		{
			if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)soundId, out System.__Canon value))
			{
				return (Sound)(object)value;
			}
			CreateSoundEffect(soundId);
			if (soundEffects != null)
			{
				return (Sound)(object)((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).get_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)soundId);
			}
		}
		return (Sound)(object)new NullReferenceException();
	}

	public void Play(SoundId soundId)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+19]");
		if ((nint)0 != 0)
		{
			SoundsConfig soundsConfig = this.soundsConfig;
			if (!soundsConfig.MuteAllSounds__BackingField)
			{
				Sound soundEffect = GetSoundEffect(soundId);
				soundEffect.Play();
			}
		}
	}

	public unsafe SoundHandle PlayAt(SoundId soundId, Vector3 position, float volumeScale = 1f)
	{
		//IL_0016: Expected VT, but got Ref
		//IL_0027: Expected native int or pointer, but got VT
		SoundHandle soundHandle = default;
		object obj = default;
		Transform target = default;
		float volumeScale2 = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, PlaySpatial(soundId, (Vector3)(&obj), target, volumeScale2).voice);
		return soundHandle;
	}

	public unsafe SoundHandle PlayAtListener(SoundId soundId, float volumeScale = 1f)
	{
		//IL_020a: Expected native int or pointer, but got VT
		//IL_022a: Expected VT, but got Obj
		//IL_0059: Expected I, but got Obj
		//IL_0091: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I4
		//IL_01db: Expected Obj, but got I
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_02a7: Expected native int or pointer, but got VT
		//IL_019d: Expected VT, but got Ref
		if (IsReady__BackingField && IsSoundEnabled)
		{
			ICameraService cameraService = this.cameraService;
			if (this.cameraService != null)
			{
				nint num = (nint)cameraService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_00d1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r8_v12+v260 @ rax_v27*8]");
					if (0 == (nint)typeof(ICameraService))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_00d1;
				}
				object obj5 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r8_v12+8+v318 @ rcx_v23*8]");
				object obj6 = (nint)0 + (nint)19;
				object obj7 = obj6 << 4;
				object obj8 = obj7 + num;
				goto IL_00e0;
			}
			goto IL_021c;
		}
		SoundHandle soundHandle = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, null);
		return soundHandle;
		IL_021c:
		NullReferenceException ex = new NullReferenceException();
		return (SoundHandle)ex;
		IL_00e0:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v315 @ rax_v8] (should have been resolved before IL gen)");
		Component component = default;
		if ((object)component != null)
		{
			Transform transform = component.transform;
			SoundVoice voice;
			if (IsReady__BackingField && IsSoundEnabled && transform != null)
			{
				if ((object)transform == null)
				{
					goto IL_021c;
				}
				Vector3 position = transform.position;
				object obj9 = default;
				Transform target = default;
				float volumeScale2 = default;
				voice = PlaySpatial(soundId, (Vector3)(&obj9), target, volumeScale2).voice;
			}
			else
			{
				voice = null;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, voice);
			return soundHandle;
		}
		goto IL_021c;
		IL_00d1:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e0;
	}

	public unsafe SoundHandle PlayAttached(SoundId soundId, Transform target, float volumeScale = 1f)
	{
		//IL_00e3: Expected native int or pointer, but got VT
		//IL_00bc: Expected VT, but got Obj
		//IL_0089: Expected VT, but got Ref
		SoundVoice voice;
		if (IsReady__BackingField && IsSoundEnabled && target != null)
		{
			if ((object)target == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (SoundHandle)ex;
			}
			Vector3 position = target.position;
			object obj = default;
			Transform target2 = default;
			float volumeScale2 = default;
			voice = PlaySpatial(soundId, (Vector3)(&obj), target2, volumeScale2).voice;
		}
		else
		{
			voice = null;
		}
		SoundHandle soundHandle = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, voice);
		return soundHandle;
	}

	private unsafe SoundHandle PlaySpatial(SoundId soundId, Vector3 position, Transform target, float volumeScale)
	{
		//IL_01a7: Expected native int or pointer, but got VT
		//IL_0180: Expected VT, but got Obj
		//IL_0130: Expected I4, but got F4
		//IL_0111: Expected VT, but got Ref
		if (!IsReady__BackingField || !IsSoundEnabled)
		{
			goto IL_0168;
		}
		Sound soundEffect = GetSoundEffect(soundId);
		SoundVoice voice2;
		if ((object)soundEffect != null)
		{
			SoundsConfig.SoundConfig soundConfig = soundEffect.Config__BackingField;
			if (soundEffect.Config__BackingField != null)
			{
				if (soundConfig.isSpatial)
				{
					if (voicePool == null)
					{
						goto IL_0172;
					}
					if (voicePool.TryRent(soundConfig.Priority__BackingField, out var voice))
					{
						object obj = default;
						Transform target2 = default;
						float volumeScale2 = default;
						voice2 = soundEffect.PlayOnVoice(voice, (Vector3)(&obj), target2, volumeScale2).voice;
						goto IL_019f;
					}
				}
				else
				{
					object arg = (SoundId)volumeScale;
					string message = string.Format("{0} is not marked spatial in {1}. Play it with {2}.", arg, "SoundsConfig", "Play");
					Debug.LogError(message);
				}
				goto IL_0168;
			}
		}
		goto IL_0172;
		IL_0172:
		NullReferenceException ex = new NullReferenceException();
		return (SoundHandle)ex;
		IL_0168:
		voice2 = null;
		goto IL_019f;
		IL_019f:
		SoundHandle soundHandle = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((SoundHandle*)(nint)soundHandle)->voice, voice2);
		return soundHandle;
	}

	public void Stop(SoundId soundId)
	{
		if (voicePool != null)
		{
			voicePool.Stop(soundId);
		}
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)soundId, out System.__Canon value) && (bool)(UnityEngine.Object)(object)value)
		{
			((Sound)(object)value).Stop();
		}
	}

	public void SetVolumeScale(SoundId soundId, float volumeScale)
	{
		if (voicePool != null)
		{
			voicePool.SetVolumeScale(soundId, volumeScale);
		}
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)soundEffects).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)soundId, out System.__Canon value) && (bool)(UnityEngine.Object)(object)value)
		{
			((Sound)(object)value).SetVolumeScale(volumeScale);
		}
	}

	public void PlayMusic(SoundId musicId)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v5+19]");
		if ((nint)0 == 0)
		{
			return;
		}
		ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary = soundsConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v7 (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.Services.AudioService.SoundsConfig+SoundConfig, GameScripts.Services.AudioService.SoundId>)+38]");
		if ((nint)0 != 0)
		{
			return;
		}
		bool flag = musicId != SoundId.VaultMusic;
		SoundId soundId = musicId;
		if (!flag)
		{
			bool flag2 = configsContainerDictionary.Contains(musicId);
			soundId = musicId;
			if (!flag2)
			{
				soundId = SoundId.GameplayMusic;
			}
		}
		Sound soundEffect = GetSoundEffect(soundId);
		if (soundEffect != currentMusic)
		{
			if ((bool)currentMusic)
			{
				currentMusic.Stop();
			}
			currentMusic = soundEffect;
			currentMusic.Play();
		}
	}

	public void ToggleSounds()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+19]");
		if ((nint)0 != 0)
		{
			SoundsConfig soundsConfig = this.soundsConfig;
			if (!soundsConfig.MuteAllSounds__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				_ = 0;
				voicePool.ReleaseAll();
				DestroyAllSoundEffects();
				goto IL_00cc;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		_ = 1;
		Prewarm();
		goto IL_00cc;
		IL_00cc:
		Action<bool> onSoundToggled = this.m_OnSoundToggled;
		if (this.m_OnSoundToggled != null)
		{
			bool isSoundEnabled = IsSoundEnabled;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v260 @ rdi_v1 (System.Action`1<System.Boolean>)+18] (should have been resolved before IL gen)");
		}
	}

	public void EnableSound()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		_ = 1;
		Prewarm();
	}

	public void DisableSound()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		_ = 0;
		voicePool.ReleaseAll();
		DestroyAllSoundEffects();
	}

	public void DisableSoundSilently()
	{
		voicePool.ReleaseAll();
		DestroyAllSoundEffects();
	}

	public void EnableSoundSilently()
	{
		Prewarm();
	}

	private void LoadSoundSettings()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+19]");
		if ((nint)0 != 0)
		{
			SoundsConfig soundsConfig = this.soundsConfig;
			if (!soundsConfig.MuteAllSounds__BackingField)
			{
				Prewarm();
				return;
			}
		}
		voicePool.ReleaseAll();
		DestroyAllSoundEffects();
	}

	public AudioService()
	{
		Dictionary<SoundId, Sound> dictionary = new Dictionary<SoundId, Sound>();
		soundEffects = dictionary;
		base._002Ector();
	}
}
