using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json;
using Unity.IL2CPP.Metadata;
using UnityEngine.Networking;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;

public class CubequadAnalyticsSender
{
	public enum Outcome
	{
		Taken,
		Refused,
		TooLarge,
		TryLater
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CSend_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Outcome> _003C_003Et__builder;

		public CubequadAnalyticsSender _003C_003E4__this;

		public CubequadSessionEvents batch;

		public CancellationToken cancellationToken;

		private UnityWebRequest _003Crequest_003E5__2;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0286: Expected Obj, but got I
			//IL_023f: Expected Obj, but got I
			//IL_0268: Expected VT, but got I
			//IL_0271: Expected VT, but got I4
			//IL_02bc: Expected Obj, but got I
			//IL_02d0: Expected Obj, but got I
			//IL_02dd: Expected VT, but got Obj
			//IL_02dd: Expected Obj, but got Ref
			//IL_0c43: Expected Obj, but got I4
			//IL_00a9: Expected Obj, but got I
			//IL_0309: Expected Obj, but got I
			//IL_0b2b: Expected Obj, but got I
			//IL_0b34: Invalid comparison between VT and I4
			//IL_0af6: Expected Obj, but got I
			//IL_00d2: Expected I, but got Obj
			//IL_0360: Expected Obj, but got I
			//IL_0604: Expected Obj, but got I
			//IL_03a7: Expected Obj, but got I
			//IL_03bd: Expected Obj, but got I
			//IL_03d7: Expected Obj, but got I4
			//IL_0129: Expected Obj, but got I
			//IL_0419: Expected Obj, but got I4
			//IL_0429: Expected Obj, but got VT
			//IL_08e6: Expected Obj, but got I
			//IL_08f3: Expected Obj, but got I4
			//IL_0635: Expected Obj, but got I
			//IL_090a: Expected Obj, but got I4
			//IL_066b: Expected Obj, but got I
			//IL_0172: Expected Obj, but got I
			//IL_092e: Expected Obj, but got Ref
			//IL_0bc8: Expected Obj, but got I4
			//IL_01b2: Expected Obj, but got I
			//IL_096b: Expected Obj, but got I
			//IL_094c: Expected Obj, but got I
			//IL_089e: Expected Obj, but got Ref
			//IL_06aa: Expected Obj, but got I
			//IL_04e7: Expected Obj, but got I
			//IL_09b2: Expected Obj, but got I
			//IL_09c8: Expected Obj, but got I
			//IL_09e2: Expected Obj, but got I4
			//IL_0545: Expected Obj, but got I
			//IL_055f: Expected Obj, but got I4
			//IL_08bc: Expected Obj, but got I
			//IL_06dc: Expected Obj, but got I
			//IL_0220: Expected Obj, but got I
			//IL_0712: Expected Obj, but got I
			//IL_0bba: Expected Obj, but got I4
			//IL_082d: Expected Obj, but got Ref
			//IL_0769: Expected Obj, but got I
			//IL_084b: Expected Obj, but got I
			//IL_0793: Expected Obj, but got I4
			//IL_07b7: Expected Obj, but got Ref
			//IL_07d5: Expected Obj, but got I
			CubequadAnalyticsSender cubequadAnalyticsSender = _003C_003E4__this;
			if (_003C_003E1__state != 0)
			{
				CubequadAnalyticsConfig config = cubequadAnalyticsSender.config;
				UnityWebRequest unityWebRequest = new UnityWebRequest(config.EndpointUrl__BackingField, "POST");
				_003Crequest_003E5__2 = unityWebRequest;
				string text = "POST";
				IUniTaskSource<UnityWebRequest> uniTaskSource = null;
			}
			object obj = default;
			if (obj != null)
			{
				Encoding uTF = Encoding.UTF8;
				if (cubequadAnalyticsSender == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+28]");
				string text2 = cubequadAnalyticsSender.WriteBody((CubequadSessionEvents)0);
				if (uTF == null)
				{
					throw new NullReferenceException();
				}
				nint num = (nint)uTF;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v680 @ r8_v49 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)");
				byte[] data = default;
				UploadHandlerRaw uploadHandler = new UploadHandlerRaw(data);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				((UnityWebRequest)0).uploadHandler = uploadHandler;
				DownloadHandlerBuffer downloadHandler = new DownloadHandlerBuffer();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				((UnityWebRequest)0).downloadHandler = downloadHandler;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				((UnityWebRequest)0).SetRequestHeader("Content-Type", "application/json");
				CubequadAnalyticsConfig config2 = cubequadAnalyticsSender.config;
				if ((object)cubequadAnalyticsSender.config == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				((UnityWebRequest)0).timeout = config2.RequestTimeoutSeconds__BackingField;
				string text = null;
				IUniTaskSource<UnityWebRequest> uniTaskSource = null;
			}
			UniTask<UnityWebRequest>.Awaiter awaiter = default;
			UnityWebRequest unityWebRequest2;
			object obj9;
			ref _003CSend_003Ed__4 reference = default;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+50]");
				IUniTaskSource<UnityWebRequest> uniTaskSource2 = (IUniTaskSource<UnityWebRequest>)0;
				_ = 0;
				_ = 0;
				reference = ref *(_003CSend_003Ed__4*)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+40]");
				awaiter = (UniTask<UnityWebRequest>.Awaiter)0;
				UniTask<UnityWebRequest>.Awaiter awaiter2 = (UniTask<UnityWebRequest>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				unityWebRequest2 = (UnityWebRequest)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = ((UnityWebRequest)0).SendWebRequest();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+30]");
				string text = (string)0;
				IUniTaskSource<UnityWebRequest> uniTaskSource2 = UnityAsyncExtensions.WithCancellation((UnityWebRequestAsyncOperation)(&awaiter), (CancellationToken)unityWebRequestAsyncOperation).source;
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v794 @ rcx_v50 (Il2CppMethodInfo)+38]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v794 @ rcx_v50 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				UniTask<UnityWebRequest>.Awaiter awaiter3 = default;
				UniTask<UnityWebRequest>.Awaiter awaiter2 = awaiter3;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter2 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v368 @ rax_v80+18]");
				object obj3 = 0;
				bool flag2 = awaiter2 == (UniTask<UnityWebRequest>.Awaiter)(object)0;
				awaiter = awaiter3;
				IUniTaskSource<UnityWebRequest> uniTaskSource = null;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ rcx_v51+38]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ rcx_v51+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v939 @ rax_v82+28]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v962 @ rax_v84+12D]");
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
					obj9 = 1;
					awaiter = awaiter3;
					text = (string)awaiter2;
					uniTaskSource = uniTaskSource2;
					if (!flag4)
					{
						reference = ref *(_003CSend_003Ed__4*)null;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+8]");
						bool flag5 = (nint)0 != 0;
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> runnerPromiseFieldRef = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>*)null;
						if (!flag5)
						{
							runnerPromiseFieldRef = ref System.Runtime.CompilerServices.Unsafe.As<_003CSend_003Ed__4, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSend_003Ed__4, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>.SetStateMachine(ref reference, ref runnerPromiseFieldRef);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+8]");
						if ((nint)0 != 0)
						{
							nint num3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1328 @ rax_v91 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsSender+Outcome>>)+A0]");
							object obj10 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1328 @ rax_v91 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsSender+Outcome>>)+A0]");
							if ((nint)0 == 0)
							{
								Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSend_003Ed__4, Outcome>.SetStateMachine(ref *(_003CSend_003Ed__4*)null, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Outcome>>(ref runnerPromiseFieldRef));
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1391 @ rax_v93+10]");
							ref _003CSend_003Ed__4 stateMachine = ref *(_003CSend_003Ed__4*)null;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1419 @ rax_v95 (<Send>d__4&)+12D]");
							object obj11 = (nint)0 & (nint)1;
							bool flag6 = obj11 == null;
							object obj12 = !flag6;
							if (obj12 == null)
							{
								Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSend_003Ed__4, Outcome>.SetStateMachine(ref stateMachine, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<Outcome>>(ref runnerPromiseFieldRef));
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							nint num4 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
							if (0 < 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
								}
							}
							return;
						}
						throw new NullReferenceException();
					}
					goto IL_0b55;
				}
			}
			obj9 = 1;
			goto IL_0b55;
			IL_0b55:
			UnityWebRequest result = awaiter.GetResult();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
			unityWebRequest2 = (UnityWebRequest)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
				UnityWebRequest.Result result2 = ((UnityWebRequest)0).result;
				if (result2 != UnityWebRequest.Result.Success)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
					unityWebRequest2 = (UnityWebRequest)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
					if ((nint)0 == 0)
					{
						throw new NullReferenceException();
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
					UnityWebRequest.Result result3 = ((UnityWebRequest)0).result;
					if (result3 == UnityWebRequest.Result.ProtocolError)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
						bool flag7 = IsServersOwnAnswer((UnityWebRequest)0, "\"error\"");
						bool flag8 = !flag7;
						string text = null;
						if (!flag8)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
							unityWebRequest2 = (UnityWebRequest)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
								long responseCode = ((UnityWebRequest)0).responseCode;
								if (responseCode != 413)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
									if ((nint)0 == 0)
									{
										throw new NullReferenceException();
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
									long responseCode2 = ((UnityWebRequest)0).responseCode;
									if (responseCode2 != 400)
									{
										obj9 = 3;
									}
									bool flag9 = 4294967295L >= 0L;
									text = null;
									if (!flag9)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
										bool flag10 = (nint)0 == 0;
										text = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
										if (!flag10)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
											text = (string)0;
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
										}
									}
								}
								else
								{
									bool flag11 = 4294967295L >= 0L;
									text = null;
									if (!flag11)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
										bool flag12 = (nint)0 == 0;
										text = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
										if (!flag12)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
											text = (string)0;
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
										}
									}
									obj9 = 2;
								}
								goto IL_0bfc;
							}
							throw new NullReferenceException();
						}
					}
					if (4294967295L < 0L)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
						bool flag13 = (nint)0 == 0;
						string text = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
						if (!flag13)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
							text = (string)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						}
					}
					obj9 = 3;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
					bool flag14 = IsServersOwnAnswer((UnityWebRequest)0, "\"ok\":true");
					obj9 = 0;
					if (!flag14)
					{
						obj9 = 3;
					}
					bool flag15 = 4294967295L >= 0L;
					string text = null;
					if (!flag15)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
						bool flag16 = (nint)0 == 0;
						text = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
						if (!flag16)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+38]");
							text = (string)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						}
					}
				}
				goto IL_0bfc;
			}
			throw new NullReferenceException();
			IL_0bfc:
			reference = ref *(_003CSend_003Ed__4*)4294967294L;
			_ = 0;
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ stack_8_v15 (<Send>d__4&)+8]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1273 @ rcx_v24 (Il2CppMethodInfo)+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1273 @ rcx_v24 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1352 @ rax_v48+10]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1415 @ rax_v50+12D]");
				object obj15 = (nint)0 & (nint)1;
				bool flag17 = obj15 == null;
				object obj16 = !flag17;
				if (obj16 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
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

	private static readonly JsonSerializerSettings JsonSettings;

	private readonly CubequadAnalyticsConfig config;

	public CubequadAnalyticsSender(CubequadAnalyticsConfig config)
	{
		this.config = config;
	}

	public UniTask<Outcome> Send(CubequadSessionEvents batch, CancellationToken cancellationToken)
	{
		//IL_0027: Expected VT, but got Obj
		_003CSend_003Ed__4 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806BA500");
		object obj2 = default;
		CubequadAnalyticsSender cubequadAnalyticsSender = (CubequadAnalyticsSender)obj2;
		return (UniTask<Outcome>)this;
	}

	private string WriteBody(CubequadSessionEvents batch)
	{
		//IL_00e8: Expected I8, but got Obj
		//IL_0178: Expected I4, but got Obj
		//IL_01d4: Expected I, but got Obj
		//IL_022a: Expected Obj, but got I
		if (batch != null)
		{
			CubequadSessionEnvelope envelope = batch.envelope;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			CubequadAnalyticsConfig cubequadAnalyticsConfig = config;
			if ((object)config != null && dictionary != null)
			{
				((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"game", (System.__Canon)(object)cubequadAnalyticsConfig.GameId__BackingField);
				CubequadAnalyticsConfig cubequadAnalyticsConfig2 = config;
				if ((object)config != null)
				{
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"key", (System.__Canon)(object)cubequadAnalyticsConfig2.IngestKey__BackingField);
					DateTimeOffset utcNow = DateTimeOffset.UtcNow;
					DateTimeOffset dateTimeOffset = default;
					long num = dateTimeOffset.ToUnixTimeMilliseconds();
					object obj = default;
					System.__Canon value = (System.__Canon)(object)(long)obj;
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"sent", value);
					if (batch.envelope != null)
					{
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"player", (System.__Canon)(object)envelope.player);
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"install", (System.__Canon)(object)envelope.install);
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"session", (System.__Canon)(object)envelope.session);
						object obj2 = default;
						System.__Canon value2 = (System.__Canon)(object)(int)obj2;
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"tzMinutes", value2);
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"build", (System.__Canon)(object)envelope.build);
						((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"events", (System.__Canon)(object)batch.events);
						nint num2 = (nint)typeof(CubequadAnalyticsSender);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ rax_v22 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsSender>)+98]");
						object settings = 0;
						return JsonConvert.SerializeObject(dictionary, (JsonSerializerSettings)settings);
					}
				}
			}
		}
		return (string)(object)new NullReferenceException();
	}

	private static bool IsServersOwnAnswer(UnityWebRequest request, string marker)
	{
		//IL_014b: Expected I4, but got Obj
		//IL_0053: Expected I, but got Obj
		//IL_018a: Expected I, but got Obj
		//IL_01c5: Expected Obj, but got I
		//IL_008b: Expected Obj, but got I
		//IL_00e0: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392992E]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (request == null)
		{
			goto IL_013d;
		}
		string responseHeader = request.GetResponseHeader("Content-Type");
		nint num = (nint)typeof(string);
		bool flag = responseHeader != null;
		string text = responseHeader;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rcx_v4 (Il2CppClass<System.String>)+98]");
			object obj = 0;
			text = (string)obj;
		}
		bool flag2 = request.m_DownloadHandler == null;
		nint num2 = (nint)typeof(string);
		string text3;
		if (!flag2)
		{
			string text2 = request.m_DownloadHandler.text;
			bool flag3 = text2 != null;
			text3 = text2;
			if (flag3)
			{
				goto IL_0198;
			}
			num2 = (nint)typeof(string);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rcx_v5 (Il2CppClass<System.String>)+98]");
		object obj2 = 0;
		text3 = (string)obj2;
		goto IL_0198;
		IL_013d:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0198:
		if (text != null)
		{
			bool flag4 = text.Contains("application/json");
			if (!flag4)
			{
				return flag4;
			}
			if (text3 != null)
			{
				return text3.Contains(marker);
			}
		}
		goto IL_013d;
	}

	static CubequadAnalyticsSender()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		};
		nint num = (nint)typeof(CubequadAnalyticsSender);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v5 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsSender>)+98]");
		object obj = 0;
		obj = jsonSerializerSettings;
	}
}
