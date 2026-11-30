using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Endings;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Vaults;

public class Vault : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CLockBehindPlayerAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Vault _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__2;

		private unsafe void MoveNext()
		{
			//IL_002b: Expected VT, but got I4
			//IL_003a: Expected I4, but got I8
			//IL_0043: Expected Obj, but got I4
			//IL_004c: Expected VT, but got I4
			//IL_0092: Expected VT, but got I4
			//IL_00a1: Expected I4, but got I8
			//IL_00aa: Expected Obj, but got I4
			//IL_00b3: Expected Obj, but got I4
			//IL_00bc: Expected VT, but got I4
			//IL_01ff: Expected Obj, but got I4
			//IL_037f: Expected I4, but got I8
			//IL_0451: Invalid comparison between VT and I4
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Expected Obj, but got Unknown
			//IL_01a2: Expected Obj, but got I4
			//IL_01ab: Expected VT, but got I4
			//IL_01b9: Expected VT, but got I8
			//IL_01cb: Expected VT, but got I4
			//IL_046e: Expected F8, but got Obj
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Expected Obj, but got Unknown
			//IL_03b4: Expected VT, but got Ref
			//IL_03c2: Expected Ref, but got VT
			//IL_028e: Expected Obj, but got I4
			//IL_0358: Expected VT, but got Ref
			//IL_0366: Expected Ref, but got VT
			//IL_02a1: Expected Obj, but got I4
			Vault vault = _003C_003E4__this;
			object obj;
			UniTask.Awaiter awaiter3 = default;
			object obj2;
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
				UniTask.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				if (_003C_003E1__state == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj2 = 0;
					obj = 0;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_02d4;
				}
				if (vault.opening != null)
				{
					vault.opening.Cancel();
				}
				if (vault.opening != null)
				{
					vault.opening.Dispose();
				}
				vault.opening = null;
				vault.doorwayBlocker.enabled = true;
				VaultDoor._003CCloseAsync_003Ed__39 obj3 = default;
				obj3.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj4 = default;
				bool flag = obj4 == null;
				obj = 1;
				UniTask.Awaiter awaiter4 = (UniTask.Awaiter)0;
				obj3 = (VaultDoor._003CCloseAsync_003Ed__39)4294967295L;
				bool flag2 = false;
				awaiter2 = (UniTask.Awaiter)0;
				awaiter = awaiter3;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003Ci_003E5__2 = 0;
			obj2 = 0;
			int num = 0;
			goto IL_020d;
			IL_020d:
			VaultLock[] locks = vault.locks;
			if (num < locks.Length)
			{
				bool flag3 = _003Ci_003E5__2 == 0;
				object obj5 = vault + 68;
				if (!flag3)
				{
					obj5 = vault + 72;
				}
				if (obj2 == null)
				{
					obj2 = 1;
				}
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds((double)obj5);
				if (obj == null)
				{
					obj = 1;
				}
				CancellationToken cancellationToken = default;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj6 = default;
				bool flag4 = obj6 == null;
				bool flag2 = false;
				UniTask.Awaiter awaiter = awaiter3;
				if (!flag4)
				{
					goto IL_02d4;
				}
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter3;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
				return;
			}
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_02d4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			VaultLock[] locks2 = vault.locks;
			int num2 = _003Ci_003E5__2;
			locks2[num2].Engage();
			num = ++_003Ci_003E5__2;
			goto IL_020d;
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
	private struct _003CReleaseLocksAndOpenAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public Vault _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__2;

		private unsafe void MoveNext()
		{
			//IL_01d7: Expected VT, but got I4
			//IL_01e6: Expected I4, but got I8
			//IL_01ef: Expected VT, but got I4
			//IL_0202: Expected Obj, but got I4
			//IL_020b: Expected Obj, but got I4
			//IL_0026: Expected Obj, but got I4
			//IL_0189: Expected VT, but got I4
			//IL_0198: Expected I4, but got I8
			//IL_01a1: Expected VT, but got I4
			//IL_01b4: Expected Obj, but got I4
			//IL_01bd: Expected Obj, but got I4
			//IL_014d: Expected VT, but got I4
			//IL_015c: Expected I4, but got I8
			//IL_0165: Expected VT, but got I4
			//IL_047f: Expected I4, but got I8
			//IL_048a: Expected Obj, but got Ref
			//IL_04ba: Expected VT, but got Ref
			//IL_04c8: Expected Ref, but got VT
			//IL_00e1: Expected Obj, but got I4
			//IL_00f2: Expected Obj, but got I4
			//IL_02a0: Expected Obj, but got I4
			//IL_0120: Expected VT, but got Ref
			//IL_012e: Expected Ref, but got VT
			//IL_0325: Expected VT, but got Ref
			//IL_0333: Expected Ref, but got VT
			//IL_02b3: Expected Obj, but got I4
			Vault vault = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj2;
			object obj3;
			UniTask.Awaiter awaiter3 = default;
			CancellationToken cancellationToken2 = default;
			bool cancelImmediately = default;
			bool flag3;
			PlayerLoopTiming playerLoopTiming;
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
					obj3 = 0;
					goto IL_02f1;
				}
				if ((nint)obj == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_0453;
				}
				double num = vault.firstLockDelay;
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(vault.firstLockDelay);
				CancellationToken cancellationToken = this.cancellationToken;
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken2, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj4 = default;
				bool flag2 = obj4 != null;
				flag3 = false;
				playerLoopTiming = PlayerLoopTiming.Update;
				obj2 = 1;
				awaiter = awaiter3;
				obj3 = 1;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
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
				obj3 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003Ci_003E5__2 = 0;
			int num2 = 0;
			goto IL_0210;
			IL_033d:
			VaultLock[] locks = vault.locks;
			int num3 = _003Ci_003E5__2;
			locks[num3].Release();
			num2 = ++_003Ci_003E5__2;
			goto IL_0210;
			IL_02f1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_033d;
			IL_0453:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			vault.door.Open();
			_003C_003E1__state = -2;
			object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0210:
			VaultLock[] locks2 = vault.locks;
			if (num2 < locks2.Length)
			{
				if (_003Ci_003E5__2 > 0)
				{
					double num = vault.lockReleaseInterval;
					if (obj3 == null)
					{
						obj3 = 1;
					}
					TimeSpan delayTimeSpan2 = TimeSpan.FromSeconds(num);
					CancellationToken cancellationToken = this.cancellationToken;
					if (obj2 == null)
					{
						obj2 = 1;
					}
					UniTask uniTask2 = UniTask.Delay(delayTimeSpan2, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken2, cancelImmediately);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
					object obj6 = default;
					bool flag4 = obj6 == null;
					flag3 = false;
					playerLoopTiming = PlayerLoopTiming.Update;
					UniTask.Awaiter awaiter = awaiter3;
					if (!flag4)
					{
						goto IL_02f1;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
				goto IL_033d;
			}
			if (obj3 == null)
			{
			}
			TimeSpan delayTimeSpan3 = TimeSpan.FromSeconds(vault.doorDelay);
			if (obj2 == null)
			{
			}
			UniTask uniTask3 = UniTask.Delay(delayTimeSpan3, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken2, cancelImmediately);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj7 = default;
			bool flag5 = obj7 == null;
			flag3 = false;
			playerLoopTiming = PlayerLoopTiming.Update;
			awaiter4 = awaiter3;
			if (!flag5)
			{
				goto IL_0453;
			}
			_003C_003E1__state = 2;
			_003C_003Eu__1 = awaiter3;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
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

	private VaultLock[] locks;

	private VaultDoor door;

	private Collider doorwayBlocker;

	private float firstLockDelay = 0.6f;

	private float lockReleaseInterval = 0.7f;

	private float doorDelay = 0.8f;

	private float firstLockCatchDelay = 0.3f;

	private float lockCatchInterval = 0.35f;

	private IPlayerProgressService playerProgressService;

	private IAudioService audioService;

	private EndingsConfig endingsConfig;

	private CancellationTokenSource opening;

	private Action m_OnOpened;

	public string Code
	{
		get
		{
			//IL_003c: Expected Obj, but got I
			//IL_0080: Expected Obj, but got I
			//IL_00a0: Expected Obj, but got I4
			//IL_00aa: Expected Obj, but got I4
			//IL_0252: Expected I, but got Obj
			//IL_0262: Expected Obj, but got I
			//IL_0272: Expected Obj, but got I
			//IL_02b9: Expected Obj, but got I
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Expected Obj, but got Unknown
			//IL_0228: Expected Obj, but got I
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Expected Obj, but got Unknown
			//IL_01e1: Expected Obj, but got I
			if (this.playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdi_v2+10]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdi_v2+10]");
						bool flag = (nint)0 == 0;
						object obj4 = 0;
						object obj5 = 0;
						if (!flag)
						{
							object obj8 = default;
							object obj9 = default;
							while (true)
							{
								object obj6 = obj5;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v7+18]");
								if ((nint)obj6 < 0)
								{
									string text = null;
									while (true)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdi_v2+10]");
										object obj7 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdi_v2+10]");
										if ((nint)0 == 0)
										{
											break;
										}
										string text2 = text;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v11+18]");
										if ((nint)text2 >= 0)
										{
											goto IL_0202;
										}
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
										if (obj8 == null)
										{
											break;
										}
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v13+20]");
										bool flag2 = 0 != (nint)obj4;
										IPlayerProgressService playerProgressService = null;
										if (!flag2)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdi_v2+10]");
											if ((nint)0 == 0)
											{
												break;
											}
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
											if (obj9 == null || stringBuilder == null)
											{
												break;
											}
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rax_v15+18]");
											StringBuilder stringBuilder2 = stringBuilder.Append((string)0);
											playerProgressService = null;
										}
										text++;
									}
								}
								else if (stringBuilder != null)
								{
									nint num = (nint)stringBuilder;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ rdx_v5 (Il2CppClass<System.Text.StringBuilder>)+160]");
									object obj10 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ rdx_v5 (Il2CppClass<System.Text.StringBuilder>)+168]");
									object obj11 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v196 @ rax_v9 (should have been resolved before IL gen)");
								}
								break;
								IL_0202:
								obj4++;
								obj5 = obj4;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdi_v2+10]");
								obj3 = 0;
							}
						}
					}
				}
			}
			return (string)(object)new NullReferenceException();
		}
	}

	public bool IsOpen
	{
		get
		{
			//IL_007c: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+18]");
						return false;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsAnyFragmentFound
	{
		get
		{
			//IL_0186: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			//IL_0071: Expected Obj, but got I
			//IL_0091: Expected Obj, but got I4
			//IL_009a: Expected Obj, but got I4
			//IL_012c: Expected Obj, but got I
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Expected Obj, but got Unknown
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v2+10]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v2+10]");
						bool flag = (nint)0 == 0;
						object obj4 = 0;
						object obj5 = 0;
						if (!flag)
						{
							object obj7 = default;
							while (true)
							{
								object obj6 = obj4;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6+18]");
								if ((nint)obj6 < 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v2+10]");
									if ((nint)0 == 0)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
									if (obj7 == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rax_v8+29]");
									if ((nint)0 == 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v2+10]");
										obj3 = 0;
										obj5++;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v2+10]");
										if ((nint)0 == 0)
										{
											break;
										}
										obj4 = obj5;
										continue;
									}
									return true;
								}
								return false;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public EndingId Ending
	{
		get
		{
			//IL_007c: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+1C]");
						return EndingId.None;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (EndingId)ex;
		}
	}

	public bool IsEndingPlayed
	{
		get
		{
			//IL_007c: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+20]");
						return false;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private VaultData Data
	{
		get
		{
			//IL_0039: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					return (VaultData)0;
				}
			}
			return (VaultData)(object)new NullReferenceException();
		}
	}

	public event Action OnOpened
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnOpened;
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
				bool flag3 = (object)obj == this.m_OnOpened;
				Delegate obj4;
				if ((object)obj == this.m_OnOpened)
				{
					this.m_OnOpened = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnOpened;
				}
				object obj5 = this + 112;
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
			Delegate obj = this.m_OnOpened;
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
				bool flag3 = (object)obj == this.m_OnOpened;
				Delegate obj4;
				if ((object)obj == this.m_OnOpened)
				{
					this.m_OnOpened = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnOpened;
				}
				object obj5 = this + 112;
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

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, IAudioService audioService)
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
		this.playerProgressService = playerProgressService;
		this.audioService = audioService;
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
		EndingsConfig config = ((IConfigsProvider)0).GetConfig<EndingsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rax_v6 (GameScripts.Endings.EndingsConfig)+8] (should have been resolved before IL gen)");
		EndingsConfig endingsConfig = default;
		this.endingsConfig = endingsConfig;
	}

	private unsafe void Start()
	{
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		//IL_0123: Expected Obj, but got I
		//IL_016a: Expected Obj, but got I4
		//IL_0193: Expected Obj, but got I
		//IL_01d9: Expected VT, but got Ref
		//IL_01f9: Expected I, but got Obj
		//IL_020e: Expected Obj, but got I
		//IL_021f: Expected VT, but got Ref
		//IL_021f: Expected I4, but got Obj
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected Obj, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected Obj, but got Unknown
		doorwayBlocker.enabled = false;
		VaultDoor vaultDoor = door;
		Action b = PlayVaultMusic;
		Delegate obj = vaultDoor.OnSwingOpenStarted;
		float x = default;
		Color releasedLight = default;
		while (true)
		{
			Delegate obj2 = Delegate.Combine(obj, b);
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
			bool flag3 = (object)obj == vaultDoor.OnSwingOpenStarted;
			Delegate obj4;
			if ((object)obj == vaultDoor.OnSwingOpenStarted)
			{
				vaultDoor.OnSwingOpenStarted = (Action)obj3;
				obj4 = obj;
			}
			else
			{
				obj4 = vaultDoor.OnSwingOpenStarted;
			}
			object obj5 = vaultDoor + 144;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj = obj4;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rax_v16+48]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v17+18]");
			if ((nint)0 == 0)
			{
				return;
			}
			VaultLock[] array = locks;
			Delegate obj7 = null;
			object obj8 = 32;
			Delegate obj9 = null;
			while ((nint)obj9 < array.Length)
			{
				VaultLock[] array2 = locks;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r14_v7+v86 @ rbx_v7 (GameScripts.Vaults.VaultLock[])]");
				VaultLock vaultLock = (VaultLock)0;
				vaultLock.IsReleased__BackingField = true;
				if (vaultLock.release != null)
				{
					TweenExtensions.Kill(vaultLock.release);
				}
				Vector3 boltReleasedPosition = vaultLock.BoltReleasedPosition;
				vaultLock.bolt.localPosition = (Vector3)(&x);
				Material lampMaterial = vaultLock.LampMaterial;
				nint num = (nint)typeof(VaultLock);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rdx_v17 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
				object obj10 = 0;
				lampMaterial.SetColor((int)obj10, (Color)(&releasedLight));
				array = locks;
				obj7 = (Delegate)(obj7 + 1);
				obj8 += 8;
				releasedLight = vaultLock.releasedLight;
				x = boltReleasedPosition.x;
				obj9 = obj7;
			}
			door.ShowOpen();
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		throw new NullReferenceException();
	}

	private void OnDestroy()
	{
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected Obj, but got Unknown
		//IL_01b8: Expected I, but got Obj
		VaultDoor vaultDoor = door;
		Action value = PlayVaultMusic;
		if ((object)door == null)
		{
			NullReferenceException ex = new NullReferenceException();
			object obj = this;
			nint num = 0;
		}
		else
		{
			Delegate obj2 = vaultDoor.OnSwingOpenStarted;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				bool flag = (object)obj3 == null;
				Delegate obj4 = null;
				if (!flag)
				{
					bool flag2 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag2)
					{
						obj4 = obj3;
					}
					bool flag3 = (object)obj4 == null;
					object obj = typeof(Action);
					nint num = unchecked((nint)null);
					NullReferenceException ex = (NullReferenceException)(object)obj3;
					if (flag3)
					{
						break;
					}
				}
				bool flag4 = (object)obj2 == vaultDoor.OnSwingOpenStarted;
				Delegate obj5;
				if ((object)obj2 == vaultDoor.OnSwingOpenStarted)
				{
					vaultDoor.OnSwingOpenStarted = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = vaultDoor.OnSwingOpenStarted;
				}
				object obj6 = door + 144;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				if (opening != null)
				{
					opening.Cancel();
				}
				if (opening != null)
				{
					opening.Dispose();
				}
				opening = null;
				return;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	public void Unlock()
	{
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		List<EndingId> endings = endingsConfig.Endings;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+60]");
		EndingId ending = ((EndingsData)0).Draw(endings);
		OpenWith(ending);
	}

	public unsafe UniTask LockBehindPlayerAsync(CancellationToken cancellationToken)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CLockBehindPlayerAsync_003Ed__31 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void OpenWith(EndingId ending)
	{
		//IL_0024: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v5+48]");
		object obj = 0;
		_ = 1;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		if (opening != null)
		{
			opening.Cancel();
		}
		if (opening != null)
		{
			opening.Dispose();
		}
		opening = null;
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		opening = cancellationTokenSource;
		CancellationToken token = opening.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CReleaseLocksAndOpenAsync_003Ed__33 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Action onOpened = this.m_OnOpened;
		if (this.m_OnOpened != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v241.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private UniTaskVoid ReleaseLocksAndOpenAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CReleaseLocksAndOpenAsync_003Ed__33 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void PlayVaultMusic()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ac: Expected Obj, but got I
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d9: Expected Obj, but got I
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r8_v5+v57 @ rax_v8*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		goto IL_00b6;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		object obj6 = default;
		object obj5 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rax_v3+8]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v127 @ r9_v2 (should have been resolved before IL gen)");
		goto IL_00b6;
		IL_00b6:
		object obj8 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r8_v5+8+v115 @ rcx_v9*8]");
		object obj9 = (nint)0 + (nint)17;
		object obj10 = obj9 + 19;
		object obj11 = obj10 << 4;
		obj6 = obj11 + num;
		goto IL_0094;
	}

	private unsafe void ShowOpen()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_0094: Expected VT, but got Ref
		//IL_00b4: Expected I, but got Obj
		//IL_00c9: Expected Obj, but got I
		//IL_00da: Expected VT, but got Ref
		//IL_00da: Expected I4, but got Obj
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		VaultLock[] array = locks;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		float x = default;
		Color releasedLight = default;
		while ((nint)obj2 < array.Length)
		{
			VaultLock[] array2 = locks;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ r14_v4+v70 @ rbx_v5 (GameScripts.Vaults.VaultLock[])]");
			VaultLock vaultLock = (VaultLock)0;
			vaultLock.IsReleased__BackingField = true;
			if (vaultLock.release != null)
			{
				TweenExtensions.Kill(vaultLock.release);
			}
			Vector3 boltReleasedPosition = vaultLock.BoltReleasedPosition;
			vaultLock.bolt.localPosition = (Vector3)(&x);
			Material lampMaterial = vaultLock.LampMaterial;
			nint num = (nint)typeof(VaultLock);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rdx_v11 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
			object obj4 = 0;
			lampMaterial.SetColor((int)obj4, (Color)(&releasedLight));
			array = locks;
			obj3++;
			obj += 8;
			releasedLight = vaultLock.releasedLight;
			x = boltReleasedPosition.x;
			obj2 = obj3;
		}
		door.ShowOpen();
	}

	private unsafe void ShowShut()
	{
		//IL_0092: Expected Obj, but got I4
		//IL_01fd: Expected VT, but got Ref
		//IL_01fd: Expected Obj, but got I
		//IL_00c0: Expected Obj, but got I
		//IL_021c: Expected VT, but got Ref
		//IL_01e2: Expected Obj, but got I
		//IL_00f4: Expected VT, but got Ref
		//IL_0114: Expected I, but got Obj
		//IL_0129: Expected Obj, but got I
		//IL_013a: Expected VT, but got Ref
		//IL_013a: Expected I4, but got Obj
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		if (opening != null)
		{
			opening.Cancel();
		}
		if (opening != null)
		{
			opening.Dispose();
		}
		opening = null;
		doorwayBlocker.enabled = false;
		VaultLock[] array = locks;
		object obj = 32;
		CancellationTokenSource cancellationTokenSource = null;
		CancellationTokenSource cancellationTokenSource2 = null;
		Vector3 boltLockedPosition = default;
		Color lockedLight = default;
		while ((nint)cancellationTokenSource2 < array.Length)
		{
			VaultLock[] array2 = locks;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r14_v4+v93 @ rbx_v6 (GameScripts.Vaults.VaultLock[])]");
			VaultLock vaultLock = (VaultLock)0;
			vaultLock.IsReleased__BackingField = false;
			if (vaultLock.release != null)
			{
				TweenExtensions.Kill(vaultLock.release);
			}
			vaultLock.bolt.localPosition = (Vector3)(&boltLockedPosition);
			Material lampMaterial = vaultLock.LampMaterial;
			nint num = (nint)typeof(VaultLock);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rdx_v17 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
			object obj2 = 0;
			lampMaterial.SetColor((int)obj2, (Color)(&lockedLight));
			array = locks;
			cancellationTokenSource = (CancellationTokenSource)(cancellationTokenSource + 1);
			obj += 8;
			lockedLight = vaultLock.lockedLight;
			boltLockedPosition = vaultLock.boltLockedPosition;
			cancellationTokenSource2 = cancellationTokenSource;
		}
		Component component = door;
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rbx_v4 (UnityEngine.Component)+78]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rbx_v4 (UnityEngine.Component)+78]");
			TweenExtensions.Kill((Tween)0);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rbx_v4 (UnityEngine.Component)+20]");
		((Transform)0).localRotation = (Quaternion)(&lockedLight);
		Transform transform = component.transform;
		transform.localRotation = (Quaternion)(&lockedLight);
	}

	private void CancelOpening()
	{
		if (opening != null)
		{
			opening.Cancel();
		}
		if (opening != null)
		{
			opening.Dispose();
		}
		opening = null;
	}
}
