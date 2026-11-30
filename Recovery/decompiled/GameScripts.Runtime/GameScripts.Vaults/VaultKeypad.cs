using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Endings;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.VibrationsService;
using TMPro;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultKeypad : MonoBehaviour, IInjectable
{
	private enum KeypadState
	{
		Dark,
		Waiting,
		Opened
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CEndVerdictHoldAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public VaultKeypad _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0128: Expected I, but got Obj
			//IL_0138: Expected Obj, but got I
			//IL_021c: Invalid comparison between VT and I4
			//IL_0171: Expected I, but got Obj
			//IL_019f: Expected VT, but got Ref
			//IL_01ae: Expected I4, but got I8
			//IL_01b9: Expected Obj, but got Ref
			VaultKeypad vaultKeypad = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				VaultKeypadConfig config = vaultKeypad.config;
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(config.VerdictDuration__BackingField);
				CancellationToken cancellationToken = default;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj = default;
				bool flag = obj == null;
				UniTask.Awaiter awaiter2 = default;
				UniTask.Awaiter awaiter = awaiter2;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rbx_v8 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CEndVerdictHoldAsync_003Ed__30>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CEndVerdictHoldAsync_003Ed__30, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (vaultKeypad.verdictHold != null)
			{
				vaultKeypad.verdictHold.Cancel();
				vaultKeypad.verdictHold.Dispose();
				vaultKeypad.verdictHold = null;
			}
			nint num2 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ rax_v21 (Il2CppClass<System.String>)+98]");
			object typedCode = 0;
			vaultKeypad.typedCode = (string)typedCode;
			VaultKeypadDisplay display = vaultKeypad.display;
			TMP_Text code = display.code;
			nint num3 = (nint)code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v473 @ r8_v10 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			VaultKeypadDisplay display2 = vaultKeypad.display;
			Color color = default;
			vaultKeypad.display.FadeBacklightTo((Color)(&color));
			_003C_003E1__state = -2;
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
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

	private VaultKeypadDisplay display;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IVibrationsService vibrationsService;

	private VaultKeypadConfig config;

	private Vault vault;

	private string typedCode;

	private CancellationTokenSource verdictHold;

	private KeypadState shownState;

	public bool IsActive
	{
		get
		{
			//IL_0018: Expected Obj, but got I4
			KeypadState currentState = CurrentState;
			object obj = currentState - 1;
			return obj == null;
		}
	}

	private bool IsHoldingVerdict
	{
		get
		{
			bool flag = (nint)verdictHold < 0;
			bool flag2 = verdictHold == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private KeypadState CurrentState
	{
		get
		{
			//IL_028e: Expected I4, but got Obj
			//IL_0065: Expected Obj, but got I
			//IL_0117: Expected Obj, but got I
			//IL_014c: Expected Obj, but got I
			//IL_016c: Expected Obj, but got I4
			//IL_0175: Expected Obj, but got I4
			//IL_022e: Expected Obj, but got I
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Expected Obj, but got Unknown
			Vault vault = this.vault;
			if ((object)this.vault != null && vault.playerProgressService != null)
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
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+18]");
						if ((nint)0 != 0)
						{
							return KeypadState.Opened;
						}
						Vault vault2 = this.vault;
						if ((object)this.vault != null && vault2.playerProgressService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj3 = default;
							if (obj3 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v8+48]");
								object obj4 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v8+48]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rdi_v4+10]");
									object obj5 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rdi_v4+10]");
									bool flag = (nint)0 == 0;
									object obj6 = 0;
									object obj7 = 0;
									if (!flag)
									{
										object obj9 = default;
										while (true)
										{
											object obj8 = obj6;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v10+18]");
											if ((nint)obj8 < 0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rdi_v4+10]");
												if ((nint)0 == 0)
												{
													break;
												}
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
												if (obj9 == null)
												{
													break;
												}
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v12+29]");
												if ((nint)0 == 0)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rdi_v4+10]");
													obj5 = 0;
													obj7++;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rdi_v4+10]");
													if ((nint)0 == 0)
													{
														break;
													}
													obj6 = obj7;
													continue;
												}
												return KeypadState.Waiting;
											}
											return KeypadState.Dark;
										}
									}
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (KeypadState)ex;
		}
	}

	private void Construct(IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService, IConfigsProvider configsProvider)
	{
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.audioService = audioService;
		this.cameraService = cameraService;
		this.vibrationsService = vibrationsService;
		nint num = 0;
		object obj2 = default;
		object obj = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v1+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v1+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r8_v5+v75 @ rax_v14*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v1+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r8_v5+8+v131 @ rdx_v11*8]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj8 = num2 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + obj;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ rax_v6+8]");
		VaultKeypadConfig vaultKeypadConfig = ((IConfigsProvider)0).GetConfig<VaultKeypadConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v148 @ rax_v7 (GameScripts.Vaults.VaultKeypadConfig)+8] (should have been resolved before IL gen)");
		VaultKeypadConfig vaultKeypadConfig2 = default;
		config = vaultKeypadConfig2;
	}

	private void Awake()
	{
		Vault componentInParent = GetComponentInParent<Vault>();
		vault = componentInParent;
	}

	private void Start()
	{
		KeypadState currentState = CurrentState;
		ShowState(currentState);
	}

	private void Update()
	{
		KeypadState currentState = CurrentState;
		if (currentState != shownState)
		{
			ShowState(currentState);
		}
	}

	private void OnDestroy()
	{
		if (verdictHold != null)
		{
			verdictHold.Cancel();
			verdictHold.Dispose();
			verdictHold = null;
		}
	}

	public void PressKey(VaultKeypadKeyId keyId)
	{
		if ((nint)verdictHold > 0)
		{
			return;
		}
		switch (keyId)
		{
		case VaultKeypadKeyId.Clear:
			ClearTypedCode();
			break;
		case VaultKeypadKeyId.Enter:
		{
			string code = vault.Code;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
			object obj = default;
			if (obj == null)
			{
				RejectCode();
				if (verdictHold != null)
				{
					verdictHold.Cancel();
					verdictHold.Dispose();
					verdictHold = null;
				}
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				verdictHold = cancellationTokenSource;
				CancellationToken token = verdictHold.Token;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003CEndVerdictHoldAsync_003Ed__30 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
			else
			{
				AcceptCode();
			}
			break;
		}
		default:
			TypeDigit(keyId);
			break;
		}
	}

	private void TypeDigit(VaultKeypadKeyId digitKeyId)
	{
		//IL_0096: Expected I, but got Obj
		//IL_00dd: Expected I, but got Obj
		//IL_0115: Expected Obj, but got I
		//IL_011e: Expected Obj, but got I4
		//IL_0184: Expected Obj, but got I
		//IL_01a7: Expected Obj, but got I
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		string text = typedCode;
		VaultKeypadConfig vaultKeypadConfig = config;
		if (text._stringLength >= vaultKeypadConfig.MaxDigits__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181C1D6C0");
		string text3 = default;
		string text2 = text + text3;
		typedCode = text2;
		VaultKeypadDisplay vaultKeypadDisplay = display;
		TMP_Text code = vaultKeypadDisplay.code;
		nint num = (nint)code;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v268 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform = display.transform;
		Vector3 position = transform.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0155;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rcx_v18+v291 @ rax_v22*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0155;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj5 = 0;
		object obj6 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ rax_v23+8+v346 @ rcx_v20*8]");
		object obj7 = (nint)0 + (nint)10;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num2;
		goto IL_021b;
		IL_021b:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v354 @ rax_v15] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_0155:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_021b;
	}

	private void ClearTypedCode()
	{
		//IL_0157: Expected I, but got Obj
		//IL_0167: Expected Obj, but got I
		//IL_001f: Expected I, but got Obj
		//IL_0066: Expected I, but got Obj
		//IL_009e: Expected Obj, but got I
		//IL_00a7: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rax_v2 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		typedCode = (string)obj;
		VaultKeypadDisplay vaultKeypadDisplay = display;
		TMP_Text code = vaultKeypadDisplay.code;
		nint num2 = (nint)code;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v153 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform = display.transform;
		Vector3 position = transform.position;
		nint num3 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00de;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r8_v10+v205 @ rax_v17*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_00de;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r8_v10+8+v260 @ rcx_v16*8]");
		object obj7 = (nint)0 + (nint)10;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num3;
		goto IL_01b7;
		IL_00de:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01b7;
		IL_01b7:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v268 @ rax_v10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void CheckTypedCode()
	{
		string code = vault.Code;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj = default;
		if (obj == null)
		{
			RejectCode();
			if (verdictHold != null)
			{
				verdictHold.Cancel();
				verdictHold.Dispose();
				verdictHold = null;
			}
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			verdictHold = cancellationTokenSource;
			CancellationToken token = verdictHold.Token;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
			_003CEndVerdictHoldAsync_003Ed__30 stateMachine = default;
			asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
		else
		{
			AcceptCode();
		}
	}

	private unsafe void AcceptCode()
	{
		//IL_0014: Expected VT, but got Ref
		//IL_0051: Expected I, but got Obj
		//IL_008a: Expected Obj, but got I
		//IL_0093: Expected Obj, but got I4
		//IL_0249: Expected Obj, but got I
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected Obj, but got Unknown
		//IL_0120: Expected I, but got Obj
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_0158: Expected Obj, but got I
		//IL_0161: Expected Obj, but got I4
		//IL_029a: Expected Obj, but got I
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_020f: Expected Obj, but got I
		VaultKeypadDisplay vaultKeypadDisplay = display;
		shownState = KeypadState.Opened;
		Color color = default;
		display.FadeBacklightTo((Color)(&color));
		IAudioService audioService = this.audioService;
		Transform transform = display.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ca;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r9_v6+v319 @ rax_v36*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00ca;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r9_v6+8+v376 @ rcx_v28*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00d9;
		IL_00ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00d9;
		IL_00d9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v373 @ rax_v7] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform2 = display.transform;
		Vector3 position2 = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0198;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ r8_v16+v416 @ rax_v25*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0198;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ r8_v16+8+v470 @ rcx_v23*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_01a7;
		IL_01a7:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v467 @ rax_v12] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Vault vault = this.vault;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		List<EndingId> endings = vault.endingsConfig.Endings;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rax_v16+60]");
		EndingId ending = ((EndingsData)0).Draw(endings);
		vault.OpenWith(ending);
		return;
		IL_0198:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01a7;
	}

	private void FollowVaultState()
	{
		KeypadState currentState = CurrentState;
		if (currentState != shownState)
		{
			ShowState(currentState);
		}
	}

	private unsafe void ShowState(KeypadState state)
	{
		//IL_0035: Expected Obj, but got I4
		//IL_0136: Expected I, but got Obj
		//IL_013e: Expected I, but got Obj
		//IL_014e: Expected Obj, but got I
		//IL_017b: Expected VT, but got Ref
		//IL_00e8: Expected I, but got Obj
		//IL_00a0: Expected I, but got Obj
		shownState = state;
		bool flag = state == KeypadState.Dark;
		VaultKeypadDisplay vaultKeypadDisplay2;
		if (!flag)
		{
			object obj = state - 1;
			if (!flag)
			{
				if ((nint)obj != 1)
				{
					return;
				}
				VaultKeypadDisplay vaultKeypadDisplay = display;
				string code = vault.Code;
				TMP_Text code2 = vaultKeypadDisplay.code;
				nint num = (nint)code2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v250 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				vaultKeypadDisplay2 = display;
			}
			else
			{
				VaultKeypadDisplay vaultKeypadDisplay3 = display;
				TMP_Text code3 = vaultKeypadDisplay3.code;
				nint num2 = (nint)code3;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v242 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				vaultKeypadDisplay2 = display;
			}
		}
		else
		{
			VaultKeypadDisplay vaultKeypadDisplay4 = display;
			TMP_Text code4 = vaultKeypadDisplay4.code;
			nint num3 = (nint)typeof(string);
			nint num4 = (nint)code4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rax_v7 (Il2CppClass<System.String>)+98]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v219 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			vaultKeypadDisplay2 = display;
		}
		Color color = default;
		vaultKeypadDisplay2.FadeBacklightTo((Color)(&color));
	}

	private unsafe void RejectCode()
	{
		//IL_0014: Expected VT, but got Ref
		//IL_0051: Expected I, but got Obj
		//IL_008a: Expected Obj, but got I
		//IL_0093: Expected Obj, but got I4
		//IL_01e4: Expected Obj, but got I
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_0120: Expected I, but got Obj
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_0158: Expected Obj, but got I
		//IL_0161: Expected Obj, but got I4
		//IL_0235: Expected Obj, but got I
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected Obj, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		VaultKeypadDisplay vaultKeypadDisplay = display;
		Color color = default;
		display.FadeBacklightTo((Color)(&color));
		IAudioService audioService = this.audioService;
		Transform transform = display.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ca;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r9_v6+v252 @ rax_v30*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00ca;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r9_v6+8+v309 @ rcx_v22*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00d9;
		IL_00ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00d9;
		IL_00d9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v306 @ rax_v7] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform2 = display.transform;
		Vector3 position2 = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0198;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ r8_v13+v349 @ rax_v19*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0198;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ r8_v13+8+v403 @ rcx_v17*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_01a7;
		IL_01a7:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v400 @ rax_v12] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_0198:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01a7;
	}

	private void HoldVerdict()
	{
		if (verdictHold != null)
		{
			verdictHold.Cancel();
			verdictHold.Dispose();
			verdictHold = null;
		}
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		verdictHold = cancellationTokenSource;
		CancellationToken token = verdictHold.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CEndVerdictHoldAsync_003Ed__30 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid EndVerdictHoldAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CEndVerdictHoldAsync_003Ed__30 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void ReleaseVerdictHold()
	{
		if (verdictHold != null)
		{
			verdictHold.Cancel();
			verdictHold.Dispose();
			verdictHold = null;
		}
	}

	public VaultKeypad()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (Il2CppClass<System.String>)+98]");
		typedCode = (string)0;
		base._002Ector();
	}
}
