using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.VibrationsService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultKeypad : MonoBehaviour, IInjectable
	{
		private enum KeypadState
		{
			Dark,
			Waiting,
			Opened
		}

		[SerializeField]
		private VaultKeypadDisplay display;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		private VaultKeypadConfig config;

		private Vault vault;

		private string typedCode = string.Empty;

		private CancellationTokenSource verdictHold;

		private KeypadState shownState;

		// [recovered]
		public bool IsActive => CurrentState == KeypadState.Waiting;

		// [recovered]
		private bool IsHoldingVerdict => verdictHold != null;

		// [recovered]
		private KeypadState CurrentState
		{
			get
			{
				if (vault.IsOpen)
				{
					return KeypadState.Opened;
				}
				if (vault.IsAnyFragmentFound)
				{
					return KeypadState.Waiting;
				}
				return KeypadState.Dark;
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService, IConfigsProvider configsProvider)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.vibrationsService = vibrationsService;
			config = configsProvider.GetConfig<VaultKeypadConfig>();
		}

		// [recovered]
		private void Awake()
		{
			vault = GetComponentInParent<Vault>();
		}

		// [recovered]
		private void Start()
		{
			ShowState(CurrentState);
		}

		// [recovered] identical code to FollowVaultState in the build
		private void Update()
		{
			FollowVaultState();
		}

		// [recovered] identical code to ReleaseVerdictHold in the build
		private void OnDestroy()
		{
			ReleaseVerdictHold();
		}

		// [recovered]
		public void PressKey(VaultKeypadKeyId keyId)
		{
			if (IsHoldingVerdict)
			{
				return;
			}
			switch (keyId)
			{
			case VaultKeypadKeyId.Clear:
				ClearTypedCode();
				break;
			case VaultKeypadKeyId.Enter:
				CheckTypedCode();
				break;
			default:
				TypeDigit(keyId);
				break;
			}
		}

		// [recovered]
		private void TypeDigit(VaultKeypadKeyId digitKeyId)
		{
			if (typedCode.Length >= config.MaxDigits)
			{
				return;
			}
			typedCode += ((char)(digitKeyId + 48)).ToString();
			display.ShowCode(typedCode);
			cameraService.PlayShake(CameraShakeId.KeypadKeyPressed, display.transform.position);
			vibrationsService.TriggerLightImpact();
		}

		// [recovered]
		private void ClearTypedCode()
		{
			typedCode = string.Empty;
			display.ShowCode(typedCode);
			cameraService.PlayShake(CameraShakeId.KeypadKeyPressed, display.transform.position);
			vibrationsService.TriggerLightImpact();
		}

		// [recovered]
		private void CheckTypedCode()
		{
			if (typedCode == vault.Code)
			{
				AcceptCode();
				return;
			}
			RejectCode();
			HoldVerdict();
		}

		// [recovered]
		private void AcceptCode()
		{
			shownState = KeypadState.Opened;
			display.ShowAccepted();
			audioService.PlayAt(SoundId.VaultKeypadCodeAccepted, display.transform.position);
			cameraService.PlayShake(CameraShakeId.VaultCodeAccepted, display.transform.position);
			vibrationsService.TriggerSuccess();
			vault.Unlock();
		}

		// [recovered]
		private void FollowVaultState()
		{
			KeypadState state = CurrentState;
			if (state != shownState)
			{
				ShowState(state);
			}
		}

		// [recovered]
		private void ShowState(KeypadState state)
		{
			shownState = state;
			switch (state)
			{
			case KeypadState.Dark:
				display.ShowCode(string.Empty);
				display.ShowOff();
				break;
			case KeypadState.Waiting:
				display.ShowCode(typedCode);
				display.ShowIdle();
				break;
			case KeypadState.Opened:
				display.ShowCode(vault.Code);
				display.ShowAccepted();
				break;
			}
		}

		// [recovered]
		private void RejectCode()
		{
			display.ShowRejected();
			audioService.PlayAt(SoundId.VaultKeypadCodeRejected, display.transform.position);
			cameraService.PlayShake(CameraShakeId.VaultCodeRejected, display.transform.position);
			vibrationsService.TriggerFailure();
		}

		// [recovered]
		private void HoldVerdict()
		{
			ReleaseVerdictHold();
			verdictHold = new CancellationTokenSource();
			EndVerdictHoldAsync(verdictHold.Token).Forget();
		}

		// [recovered]
		private async UniTaskVoid EndVerdictHoldAsync(CancellationToken cancellationToken)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(config.VerdictDuration), cancellationToken: cancellationToken);
			ReleaseVerdictHold();
			typedCode = string.Empty;
			display.ShowCode(typedCode);
			display.ShowIdle();
		}

		// [recovered]
		private void ReleaseVerdictHold()
		{
			if (IsHoldingVerdict)
			{
				verdictHold.Cancel();
				verdictHold.Dispose();
				verdictHold = null;
			}
		}
	}
}
