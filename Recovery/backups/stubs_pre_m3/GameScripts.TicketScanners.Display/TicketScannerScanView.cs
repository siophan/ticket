using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerScanView : UIPanel, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CShowLettering_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketTiersConfig.TicketTierConfig tier;

			public TicketScannerScanView _003C_003E4__this;

			public CancellationToken cancellationToken;

			private AssetReferenceGameObject _003Creference_003E5__2;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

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
		private TMP_Text tierText;

		[SerializeField]
		private Transform tierLetteringRoot;

		[SerializeField]
		private TicketScannerMultiplierReel reel;

		[SerializeField]
		private ProgressBar progressBar;

		private Tween fill;

		private IAssetsProvider assetsProvider;

		private TicketTiersConfig.TicketTierConfig shownTier;

		private CancellationTokenSource letteringLoad;

		private TicketTierLettering lettering;

		private string letteringAssetGuid;

		private string localizedTierName;

		[Inject]
		private void Construct(IAssetsProvider assetsProvider)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		public void StartScan(float duration, TicketTiersConfig.TicketTierConfig tier, IReadOnlyList<TicketScannerConfig.ScanMultiplier> multipliers, int multiplierIndex, float multiplierLockDuration, float reelSpinDuration)
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void ShowTier(TicketTiersConfig.TicketTierConfig tier)
		{
		}

		[AsyncStateMachine(typeof(_003CShowLettering_003Ed__18))]
		private UniTask ShowLettering(TicketTiersConfig.TicketTierConfig tier, CancellationToken cancellationToken)
		{
			return default;
		}

		private void ShowTierName(string text)
		{
		}

		private void UpdateLetteringOpacity()
		{
		}

		private void RemoveLettering()
		{
		}

		private void CancelLetteringLoad()
		{
		}

		private void StartFilling(float duration)
		{
		}
	}
}
