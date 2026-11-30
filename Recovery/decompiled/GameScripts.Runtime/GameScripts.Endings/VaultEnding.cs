using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings;

public class VaultEnding : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CLoadAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public VaultEnding _003C_003E4__this;

		public EndingsConfig.EndingConfig ending;

		public int number;

		private UniTask<VaultEndingContent>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00bc: Invalid comparison between VT and I4
			//IL_0015: Expected F4, but got I
			//IL_003e: Expected VT, but got I
			//IL_0047: Expected VT, but got I4
			//IL_00e0: Expected Obj, but got I
			//IL_00f0: Expected VT, but got I
			//IL_07a5: Expected F4, but got VT
			//IL_050b: Expected Obj, but got I
			//IL_0a10: Expected Obj, but got Ref
			//IL_0055: Invalid comparison between VT and I4
			//IL_0533: Expected Obj, but got I
			//IL_054a: Expected Obj, but got I4
			//IL_0561: Expected Obj, but got I4
			//IL_01da: Expected Obj, but got I
			//IL_0588: Expected VT, but got Ref
			//IL_0588: Expected VT, but got Ref
			//IL_0203: Expected F4, but got I
			//IL_0180: Expected Obj, but got I
			//IL_0189: Expected Obj, but got I4
			//IL_059e: Expected Obj, but got I
			//IL_021e: Expected Obj, but got I
			//IL_05be: Expected Obj, but got I4
			//IL_0958: Expected Obj, but got I
			//IL_0961: Invalid comparison between VT and I4
			//IL_0970: Expected F4, but got I4
			//IL_0499: Expected Obj, but got I
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a7: Expected Obj, but got Unknown
			//IL_05d3: Expected Obj, but got I
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Expected Obj, but got Unknown
			//IL_0604: Expected Obj, but got I
			//IL_0275: Expected Obj, but got I
			//IL_0619: Expected Obj, but got I
			//IL_02bc: Expected Obj, but got I
			//IL_02d2: Expected Obj, but got I
			//IL_02ec: Expected Obj, but got I4
			//IL_0635: Expected Obj, but got I
			//IL_064d: Expected F4, but got I4
			//IL_067d: Expected Obj, but got I
			//IL_0713: Expected Obj, but got I
			//IL_0728: Expected Obj, but got I
			//IL_0757: Expected VT, but got Ref
			//IL_0757: Expected VT, but got Ref
			//IL_0757: Expected Obj, but got I
			//IL_0760: Expected F4, but got I4
			//IL_0768: Expected Obj, but got Ref
			//IL_06bb: Expected Obj, but got I
			//IL_06e9: Expected Obj, but got I
			//IL_0421: Invalid comparison between VT and I4
			if (_003C_003E1__state != 0)
			{
				goto IL_04c7;
			}
			object obj = default;
			UniTask<VaultEndingContent>.Awaiter awaiter;
			UniTask<VaultEndingContent>.Awaiter awaiter2 = default;
			float num;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+38]");
				num = 0f;
				_ = 0;
				_ = 0;
				ref _003CLoadAsync_003Ed__26 reference = ref *(_003CLoadAsync_003Ed__26*)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+28]");
				awaiter = (UniTask<VaultEndingContent>.Awaiter)0;
				awaiter2 = (UniTask<VaultEndingContent>.Awaiter)0;
				goto IL_0986;
			}
			_003CLoadAsync_003Ed__26 obj2 = default;
			object obj6;
			if (obj2 != (_003CLoadAsync_003Ed__26)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+40]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+18]");
				_003CLoadAsync_003Ed__26 obj4 = (_003CLoadAsync_003Ed__26)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+18]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+40]");
					if ((nint)0 != 0)
					{
						nint num2 = 0;
						object obj5 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ r10_v33+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_01c0;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ r10_v33+90]");
						obj6 = 0;
						object obj7 = 0;
						while (true)
						{
							object obj8 = obj7 + obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v622 @ r8_v48+v438 @ rax_v150*8]");
							if ((nint)0 == 0)
							{
								break;
							}
							obj7++;
							object obj9 = obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ r10_v33+126]");
							if ((nint)obj9 < 0)
							{
								continue;
							}
							goto IL_01c0;
						}
						object obj10 = obj7 + obj7;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v622 @ r8_v48+8+v621 @ rdx_v75*8]");
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rdi_v38 (Il2CppMethodInfo)+50]");
						object obj11 = num3 + 0;
						object obj12 = obj11 + 19;
						object obj13 = obj12 << 4;
						object obj14 = obj13 + obj5;
						goto IL_01df;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_0986:
			VaultEndingContent result = awaiter.GetResult();
			bool flag = 4294967295L >= 0L;
			_003CLoadAsync_003Ed__26 obj15 = obj2;
			if (!flag)
			{
				if (obj2 == (_003CLoadAsync_003Ed__26)(object)0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+20]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+78]");
				bool flag2 = num4 != 0;
				obj15 = obj2;
				if (!flag2)
				{
					_ = 0;
					obj15 = obj2;
				}
			}
			goto IL_04c7;
			IL_01c0:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rdi_v38 (Il2CppMethodInfo)+50]");
			obj6 = 0;
			goto IL_01df;
			IL_01df:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v639 @ rax_v114+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v711 @ rax_v115+10]");
			num = 0f;
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v875 @ rcx_v73 (Il2CppMethodInfo)+38]");
			object obj16 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v875 @ rcx_v73 (Il2CppMethodInfo)+38]");
			bool flag3 = (nint)0 != 0;
			UniTask<VaultEndingContent>.Awaiter awaiter3 = default;
			awaiter2 = awaiter3;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter2 = awaiter3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ rax_v118+18]");
			object obj17 = 0;
			bool flag4 = awaiter2 == (UniTask<VaultEndingContent>.Awaiter)(object)0;
			float num6 = 5f;
			awaiter = awaiter3;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ rcx_v74+38]");
				object obj18 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ rcx_v74+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1201 @ rax_v120+28]");
				object obj19 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1318 @ rax_v122+12D]");
				object obj20 = (nint)0 & (nint)1;
				bool flag5 = obj20 == null;
				object obj21 = !flag5;
				if (obj21 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj22 = default;
				bool flag6 = obj22 != null;
				num6 = num;
				awaiter = awaiter3;
				if (!flag6)
				{
					ref _003CLoadAsync_003Ed__26 reference = ref *(_003CLoadAsync_003Ed__26*)null;
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ rbx_v43 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+8]");
					if ((nint)0 == 0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CLoadAsync_003Ed__26>.SetStateMachine(ref reference, ref System.Runtime.CompilerServices.Unsafe.As<_003CLoadAsync_003Ed__26, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					if (0 < 0)
					{
						if (obj2 == (_003CLoadAsync_003Ed__26)(object)0)
						{
							throw new NullReferenceException();
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+20]");
						nint num9 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+78]");
						if (num9 == 0)
						{
							_ = 0;
						}
					}
					return;
				}
			}
			goto IL_0986;
			IL_04c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+20]");
			nint num10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ rcx_v5 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+78]");
			if (num10 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+18]");
				object obj23 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ rdx_v10+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+60]");
				Transform transform = ((Component)0).transform;
				Vector3 position = ((Transform)obj2.number).position;
				float x = ((Transform)obj2.number).rotation.x;
				float num11 = default;
				float num12 = default;
				transform.SetPositionAndRotation((Vector3)(&num11), (Quaternion)(&num12));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+60]");
				Transform transform2 = ((Component)0).transform;
				transform2.SetParent((Transform)obj2.number, worldPositionStays: true);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ stack_8_v2 (<LoadAsync>d__26&)+18]");
				object obj24 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1408 @ rdx_v19+18]");
				bool active = (nint)0 == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+30]");
				((GameObject)0).SetActive(active);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+60]");
				object obj25 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v499 @ rcx_v24+20]");
				bool flag7 = (UnityEngine.Object)0 != null;
				bool flag8 = !flag7;
				num6 = 0f;
				VaultEndingContent vaultEndingContent = null;
				num = position.x;
				if (!flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+60]");
					object obj26 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+7D]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+38]");
						Vector3 position2 = ((Transform)0).position;
						_ = position2.x;
						_ = position2.z;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+38]");
						_ = ((Transform)0).rotation.x;
						_ = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v737 @ rax_v38+20]");
					Vector3 position3 = ((Transform)0).position;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v737 @ rax_v38+20]");
					x = ((Transform)0).rotation.x;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ stack_20_v3 (GameScripts.Endings.VaultEnding+<LoadAsync>d__26)+38]");
					float num13 = default;
					((Transform)0).SetPositionAndRotation((Vector3)(&num11), (Quaternion)(&num13));
					num6 = 0f;
					vaultEndingContent = (VaultEndingContent)(&num13);
					num = position3.x;
				}
			}
			else
			{
				GameObject gameObject = result.gameObject;
				UnityEngine.Object.Destroy(gameObject);
				VaultEndingContent vaultEndingContent = result;
				float x = (float)awaiter2;
			}
			object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref *(byte*)4294967294L, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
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
	private struct _003CPlayAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VaultEnding _003C_003E4__this;

		public CancellationToken cancellationToken;

		public Player player;

		private CancellationToken _003Ctoken_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0283: Expected VT, but got I4
			//IL_0292: Expected I4, but got I8
			//IL_029b: Expected VT, but got I4
			//IL_02ae: Expected Obj, but got I4
			//IL_0015: Expected Obj, but got I4
			//IL_023e: Expected VT, but got I4
			//IL_024d: Expected I4, but got I8
			//IL_0256: Expected VT, but got I4
			//IL_0269: Expected Obj, but got I4
			//IL_0202: Expected VT, but got I4
			//IL_0211: Expected I4, but got I8
			//IL_021a: Expected VT, but got I4
			//IL_02f9: Expected Obj, but got I4
			//IL_056d: Invalid comparison between VT and I4
			//IL_057c: Expected VT, but got I4
			//IL_04b8: Expected I4, but got I8
			//IL_04c3: Expected VT, but got I4
			//IL_05c7: Invalid comparison between VT and I4
			//IL_0332: Expected VT, but got I4
			//IL_03da: Expected I, but got Obj
			//IL_0368: Expected VT, but got Ref
			//IL_0376: Expected Ref, but got VT
			//IL_05a0: Invalid comparison between VT and I4
			//IL_0479: Expected VT, but got Ref
			//IL_0487: Expected Ref, but got VT
			//IL_050f: Invalid comparison between VT and I4
			//IL_0522: Expected VT, but got Obj
			//IL_053d: Expected Obj, but got I4
			//IL_018d: Expected VT, but got Obj
			//IL_01a8: Expected Obj, but got I4
			//IL_01d5: Expected VT, but got Ref
			//IL_01e3: Expected Ref, but got VT
			VaultEnding CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj2;
			UniTask.Awaiter awaiter3 = default;
			CancellationToken cancellationToken;
			UniTask.Awaiter awaiter4;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				UniTask.Awaiter awaiter;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_0380;
				}
				if ((nint)obj == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_0491;
				}
				if (CS_0024_003C_003E8__locals13.playing != null)
				{
					CS_0024_003C_003E8__locals13.playing.Cancel();
				}
				if (CS_0024_003C_003E8__locals13.playing != null)
				{
					CS_0024_003C_003E8__locals13.playing.Dispose();
				}
				CS_0024_003C_003E8__locals13.playing = null;
				CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(CS_0024_003C_003E8__locals13);
				CancellationTokenSource playing = CancellationTokenSource.CreateLinkedTokenSource(this.cancellationToken, cancellationTokenOnDestroy);
				CS_0024_003C_003E8__locals13.playing = playing;
				CancellationToken token = CS_0024_003C_003E8__locals13.playing.Token;
				_003Ctoken_003E5__2 = token;
				Func<bool> predicate = () => CS_0024_003C_003E8__locals13.isLoading;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, _003Ctoken_003E5__2, cancelImmediately);
				bool flag2 = awaiter3 == (UniTask.Awaiter)(object)0;
				awaiter = (UniTask.Awaiter)uniTask.source;
				cancellationToken = _003Ctoken_003E5__2;
				awaiter4 = awaiter3;
				obj2 = 1;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num = default;
					bool flag3 = num != 0;
					awaiter = (UniTask.Awaiter)uniTask.source;
					cancellationToken = _003Ctoken_003E5__2;
					awaiter4 = awaiter3;
					obj2 = 1;
					if (!flag3)
					{
						_003C_003E1__state = num;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			else
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			UniTask uniTask2 = CS_0024_003C_003E8__locals13.vault.LockBehindPlayerAsync(_003Ctoken_003E5__2);
			if (obj2 == null)
			{
				obj2 = 1;
			}
			bool flag4 = awaiter3 == (UniTask.Awaiter)(object)0;
			cancellationToken = (CancellationToken)0;
			awaiter4 = awaiter3;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj3 = default;
				bool flag5 = obj3 != null;
				cancellationToken = (CancellationToken)0;
				awaiter4 = awaiter3;
				if (!flag5)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_0380;
			IL_04a0:
			CS_0024_003C_003E8__locals13.FinishEnding();
			_003C_003E1__state = -2;
			_003Ctoken_003E5__2 = (CancellationToken)0;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0380:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (CS_0024_003C_003E8__locals13.content != null)
			{
				VaultEndingContent content = CS_0024_003C_003E8__locals13.content;
				nint num2 = (nint)content;
				cancellationToken = _003Ctoken_003E5__2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v786 @ rax_v41 (Il2CppClass<GameScripts.Endings.VaultEndingContent>)+170] (should have been resolved before IL gen)");
				if (obj2 == null)
				{
				}
				bool flag6 = awaiter3 == (UniTask.Awaiter)(object)0;
				awaiter4 = awaiter3;
				if (!flag6)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj4 = default;
					bool flag7 = obj4 != null;
					awaiter4 = awaiter3;
					if (!flag7)
					{
						_003C_003E1__state = 2;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
				goto IL_0491;
			}
			goto IL_04a0;
			IL_0491:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_04a0;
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

	private Transform contentAnchor;

	private Transform restartPoint;

	private GameObject backWall;

	private Transform body;

	private IAssetsProvider assetsProvider;

	private IPlayerProgressService playerProgressService;

	private EndingsConfig config;

	private Vault vault;

	private VaultEndingContent content;

	private AssetReferenceGameObject contentPrefab;

	private CancellationTokenSource playing;

	private int loadNumber;

	private bool isLoading;

	private bool isBodyMoved;

	private Vector3 bodyRestPosition;

	private Quaternion bodyRestRotation;

	public bool CanPlay
	{
		get
		{
			//IL_0090: Expected I4, but got Obj
			if ((object)vault != null)
			{
				bool isOpen = vault.IsOpen;
				if (!isOpen)
				{
					return isOpen;
				}
				if ((object)vault != null)
				{
					bool isEndingPlayed = vault.IsEndingPlayed;
					return (byte)((isEndingPlayed ? 1u : 0u) ^ 1u) != 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IAssetsProvider assetsProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.assetsProvider = assetsProvider;
		this.playerProgressService = playerProgressService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+v71 @ rax_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+8+v127 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rax_v5+8]");
		EndingsConfig endingsConfig = ((IConfigsProvider)0).GetConfig<EndingsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rax_v6 (GameScripts.Endings.EndingsConfig)+8] (should have been resolved before IL gen)");
		EndingsConfig endingsConfig2 = default;
		config = endingsConfig2;
	}

	private void Awake()
	{
		Vault component = GetComponent<Vault>();
		vault = component;
	}

	private void Start()
	{
		Action value = LoadDrawnEnding;
		vault.OnOpened += value;
		if (vault.IsOpen)
		{
			LoadDrawnEnding();
		}
	}

	private void OnDestroy()
	{
		Action value = LoadDrawnEnding;
		vault.OnOpened -= value;
		int num = loadNumber + 1;
		loadNumber = num;
		if (playing != null)
		{
			playing.Cancel();
		}
		if (playing != null)
		{
			playing.Dispose();
		}
		playing = null;
		if (contentPrefab != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	public unsafe UniTask PlayAsync(Player player, CancellationToken cancellationToken)
	{
		//IL_0052: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CPlayAsync_003Ed__22 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public unsafe UniTask PlayAgainAsync(Player player, CancellationToken cancellationToken)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_01f9: Expected VT, but got Obj
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected VT, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected VT, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected VT, but got Unknown
		//IL_01ae: Expected Ref, but got VT
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_01e1: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = obj2 - 87;
		if ((object)player != null)
		{
			PlayerMovement movement = player.Movement;
			if ((object)restartPoint != null)
			{
				Vector3 position = restartPoint.position;
				if ((object)restartPoint != null)
				{
					Quaternion rotation = restartPoint.rotation;
					if ((object)movement != null)
					{
						Quaternion rotation2 = (Quaternion)(obj - 49);
						Vector3 position2 = (Vector3)(obj - 65);
						_ = position.x;
						_ = rotation.x;
						_ = position.z;
						movement.TeleportTo(position2, rotation2);
						PlayerLook look = player.Look;
						if ((object)look != null)
						{
							look.LookStraightAhead();
							_ = 0;
							_ = 0;
							_ = 0;
							_ = 0;
							_ = 0;
							_ = 0;
							_ = 0;
							_ = 4294967295L;
							_003CPlayAsync_003Ed__22 obj3 = (_003CPlayAsync_003Ed__22)(obj - 33);
							((_003CPlayAsync_003Ed__22*)obj3)->MoveNext();
							object obj4 = obj - 25;
							object obj5 = obj - 49;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
							UniTask uniTask = default;
							object source = default;
							System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
							return uniTask;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (UniTask)ex;
	}

	private void FinishEnding()
	{
		//IL_005f: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I
		//IL_00b4: Expected Obj, but got I
		//IL_00dd: Expected Obj, but got I
		//IL_013d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18059DAC0");
		if (vault.Ending != EndingId.None)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v6+60]");
			object obj = 0;
			EndingId ending = vault.Ending;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rbx_v6+10]");
			if (!((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0).Contains((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ending))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rbx_v6+10]");
				List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list = (List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v13 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v13 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v13 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r8_v8+18]");
				if (num >= 0)
				{
					list.AddWithResize((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ending);
					nint num2 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v13 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
					object obj3 = (nint)0 + (nint)1;
					nint num2 = 0;
				}
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private unsafe void LoadDrawnEnding()
	{
		//IL_0092: Expected VT, but got Ref
		//IL_0092: Expected VT, but got Ref
		if (playing != null)
		{
			playing.Cancel();
		}
		if (playing != null)
		{
			playing.Dispose();
		}
		playing = null;
		backWall.SetActive(value: true);
		if (isBodyMoved)
		{
			object obj = default;
			object obj2 = default;
			body.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
			isBodyMoved = false;
			AssetReferenceGameObject assetReferenceGameObject = null;
		}
		if (content != null)
		{
			GameObject gameObject = content.gameObject;
			gameObject.SetActive(value: false);
			GameObject obj3 = content.gameObject;
			UnityEngine.Object.Destroy(obj3);
			AssetReferenceGameObject assetReferenceGameObject = contentPrefab;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			content = null;
			contentPrefab = null;
		}
		int num = loadNumber + 1;
		loadNumber = num;
		EndingId ending = vault.Ending;
		if (isLoading = config.Contains(ending))
		{
			EndingId ending2 = vault.Ending;
			EndingsConfig.EndingConfig endingConfig = config.GetConfig(ending2);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
			_003CLoadAsync_003Ed__26 stateMachine = default;
			asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	private UniTaskVoid LoadAsync(EndingsConfig.EndingConfig ending, int number)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CLoadAsync_003Ed__26 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private unsafe void MoveBody(Transform pose)
	{
		//IL_00af: Expected VT, but got Ref
		//IL_00af: Expected VT, but got Ref
		//IL_0040: Expected VT, but got F4
		//IL_0078: Expected VT, but got F4
		if (!isBodyMoved)
		{
			Vector3 position = body.position;
			bodyRestPosition = (Vector3)position.x;
			_ = position.z;
			Quaternion rotation = body.rotation;
			isBodyMoved = true;
			bodyRestRotation = (Quaternion)rotation.x;
		}
		Vector3 position2 = pose.position;
		Quaternion rotation2 = pose.rotation;
		object obj = default;
		object obj2 = default;
		body.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
	}

	private unsafe void ReturnBody()
	{
		//IL_0032: Expected VT, but got Ref
		//IL_0032: Expected VT, but got Ref
		if (isBodyMoved)
		{
			object obj = default;
			object obj2 = default;
			body.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
			isBodyMoved = false;
		}
	}

	private unsafe void UnloadContent()
	{
		//IL_0047: Expected VT, but got Ref
		//IL_0047: Expected VT, but got Ref
		backWall.SetActive(value: true);
		if (isBodyMoved)
		{
			object obj = default;
			object obj2 = default;
			body.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
			isBodyMoved = false;
		}
		if (content != null)
		{
			GameObject gameObject = content.gameObject;
			gameObject.SetActive(value: false);
			GameObject obj3 = content.gameObject;
			UnityEngine.Object.Destroy(obj3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			content = null;
			contentPrefab = null;
		}
	}

	private void StopPlaying()
	{
		if (playing != null)
		{
			playing.Cancel();
		}
		if (playing != null)
		{
			playing.Dispose();
		}
		playing = null;
	}

	private bool _003CPlayAsync_003Eb__22_0()
	{
		return isLoading;
	}
}
