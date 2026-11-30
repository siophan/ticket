using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Currency.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerDisplay : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEndResultHoldAsync_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public float duration;

			public CancellationToken cancellationToken;

			public TicketScannerDisplay _003C_003E4__this;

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
		private TicketScannerMessageView prompt;

		[SerializeField]
		private TicketScannerScanView scan;

		[SerializeField]
		private TicketScannerWinView win;

		[SerializeField]
		private TicketScannerQueueView queue;

		[SerializeField]
		private TicketScannerScreenGlass glass;

		[SerializeField]
		private float resultDisplayDuration;

		[SerializeField]
		private float jackpotDisplayDuration;

		private CancellationTokenSource resultHold;

		private bool isScanning;

		private bool isHoldingJackpot;

		private TicketTiersConfig.TicketTierConfig scanTier;

		[CompilerGenerated]
		private Action<TicketTiersConfig.TicketTierConfig> m_OnTierShown;

		[CompilerGenerated]
		private Action m_OnPromptShown;

		[field: SerializeField]
		public Transform PayoutPoint { get; private set; }

		private bool IsHoldingResult => false;

		public event Action<TicketTiersConfig.TicketTierConfig> OnTierShown
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnPromptShown
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnDestroy()
		{
		}

		public void ShowIdle()
		{
		}

		public void ShowScanning(float duration, TicketTiersConfig.TicketTierConfig tier, IReadOnlyList<TicketScannerConfig.ScanMultiplier> multipliers, int multiplierIndex, float multiplierLockDuration, float reelSpinDuration)
		{
		}

		public void ShowWin(Price payout, TicketTiersConfig.TicketTierConfig tier, TicketScannerConfig.ScanMultiplier face)
		{
		}

		public void FillQueue(int taken, int capacity)
		{
		}

		public void PulseQueue()
		{
		}

		private void HoldResult(float duration)
		{
		}

		[AsyncStateMachine(typeof(_003CEndResultHoldAsync_003Ed__30))]
		private UniTaskVoid EndResultHoldAsync(float duration, CancellationToken cancellationToken)
		{
			return default;
		}

		private void ReleaseResultHold()
		{
		}

		private void ShowPrompt()
		{
		}

		private void ShowScan()
		{
		}

		private void ShowTier(TicketTiersConfig.TicketTierConfig tier)
		{
		}

		private void HideCenterViews()
		{
		}
	}
}
