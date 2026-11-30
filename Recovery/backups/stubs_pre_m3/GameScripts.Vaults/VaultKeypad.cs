using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEndVerdictHoldAsync_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public VaultKeypad _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private VaultKeypadDisplay display;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		private VaultKeypadConfig config;

		private Vault vault;

		private string typedCode;

		private CancellationTokenSource verdictHold;

		private KeypadState shownState;

		public bool IsActive => false;

		private bool IsHoldingVerdict => false;

		private KeypadState CurrentState => KeypadState.Dark;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		public void PressKey(VaultKeypadKeyId keyId)
		{
		}

		private void TypeDigit(VaultKeypadKeyId digitKeyId)
		{
		}

		private void ClearTypedCode()
		{
		}

		private void CheckTypedCode()
		{
		}

		private void AcceptCode()
		{
		}

		private void FollowVaultState()
		{
		}

		private void ShowState(KeypadState state)
		{
		}

		private void RejectCode()
		{
		}

		private void HoldVerdict()
		{
		}

		[AsyncStateMachine(typeof(_003CEndVerdictHoldAsync_003Ed__30))]
		private UniTaskVoid EndVerdictHoldAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		private void ReleaseVerdictHold()
		{
		}
	}
}
