using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Currency.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerDisplay : MonoBehaviour
	{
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
		private float resultDisplayDuration = 1.2f; // [recovered]

		[SerializeField]
		private float jackpotDisplayDuration = 3f; // [recovered]

		private CancellationTokenSource resultHold;

		private bool isScanning;

		private bool isHoldingJackpot;

		private TicketTiersConfig.TicketTierConfig scanTier;

		[field: SerializeField]
		public Transform PayoutPoint { get; private set; }

		private bool IsHoldingResult => resultHold != null; // [recovered]

		public event Action<TicketTiersConfig.TicketTierConfig> OnTierShown;

		public event Action OnPromptShown;

		// [recovered]
		private void OnDestroy()
		{
			ReleaseResultHold();
		}

		// [recovered]
		public void ShowIdle()
		{
			isScanning = false;
			if (!IsHoldingResult)
			{
				ShowPrompt();
			}
		}

		// [recovered] a held win result stays on screen; the scan view takes over once the hold ends.
		public void ShowScanning(float duration, TicketTiersConfig.TicketTierConfig tier, IReadOnlyList<TicketScannerConfig.ScanMultiplier> multipliers, int multiplierIndex, float multiplierLockDuration, float reelSpinDuration)
		{
			isScanning = true;
			scanTier = tier;
			scan.StartScan(duration, tier, multipliers, multiplierIndex, multiplierLockDuration, reelSpinDuration);
			if (!IsHoldingResult)
			{
				ShowScan();
			}
		}

		// [recovered] a jackpot result is not replaced by a normal win until its hold ends.
		public void ShowWin(Price payout, TicketTiersConfig.TicketTierConfig tier, TicketScannerConfig.ScanMultiplier face)
		{
			if (isHoldingJackpot && !face.IsJackpot)
			{
				return;
			}
			HideCenterViews();
			win.Show(payout, tier, face);
			ShowTier(tier);
			HoldResult(face.IsJackpot ? jackpotDisplayDuration : resultDisplayDuration);
			isHoldingJackpot = face.IsJackpot;
		}

		// [recovered]
		public void FillQueue(int taken, int capacity)
		{
			queue.Fill(taken, capacity);
		}

		// [recovered]
		public void PulseQueue()
		{
			queue.Pulse();
		}

		// [recovered]
		private void HoldResult(float duration)
		{
			ReleaseResultHold();
			resultHold = new CancellationTokenSource();
			EndResultHoldAsync(duration, resultHold.Token).Forget();
		}

		// [recovered]
		private async UniTaskVoid EndResultHoldAsync(float duration, CancellationToken cancellationToken)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(duration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
			ReleaseResultHold();
			if (isScanning)
			{
				ShowScan();
			}
			else
			{
				ShowPrompt();
			}
		}

		// [recovered]
		private void ReleaseResultHold()
		{
			isHoldingJackpot = false;
			if (resultHold != null)
			{
				resultHold.Cancel();
				resultHold.Dispose();
				resultHold = null;
			}
		}

		// [recovered]
		private void ShowPrompt()
		{
			HideCenterViews();
			prompt.Show();
			glass.ShowIdle();
			OnPromptShown?.Invoke();
		}

		// [recovered]
		private void ShowScan()
		{
			HideCenterViews();
			scan.Show();
			ShowTier(scanTier);
		}

		// [recovered]
		private void ShowTier(TicketTiersConfig.TicketTierConfig tier)
		{
			glass.ShowTier(tier.Color);
			OnTierShown?.Invoke(tier);
		}

		// [recovered]
		private void HideCenterViews()
		{
			prompt.Hide();
			scan.Hide();
			win.Hide();
		}
	}
}
