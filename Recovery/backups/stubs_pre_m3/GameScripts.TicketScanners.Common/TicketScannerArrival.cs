using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.TicketScanners.Common
{
	[RequireComponent(typeof(TicketScanner))]
	public class TicketScannerArrival : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CArriveInSightAsync_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public TicketScannerArrival _003C_003E4__this;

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
		private Light spotLight;

		[SerializeField]
		private float riseDepth;

		[SerializeField]
		private float riseDuration;

		[SerializeField]
		private Ease riseEase;

		[SerializeField]
		private float spotFadeDuration;

		private IUpgradesService upgradesService;

		private ICameraService cameraService;

		private TicketScanner ticketScanner;

		private Vector3 placePosition;

		private float spotIntensity;

		private Tween rise;

		private Tween spotFade;

		private bool isWaitingToArrive;

		[CompilerGenerated]
		private Action m_OnRising;

		private TicketScanner TicketScanner => null;

		private bool IsBought => false;

		private bool IsRising => false;

		public event Action OnRising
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

		[Inject]
		private void Construct(IUpgradesService upgradesService, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void ArriveOnceBought(UpgradeRank rank)
		{
		}

		[AsyncStateMachine(typeof(_003CArriveInSightAsync_003Ed__27))]
		private UniTaskVoid ArriveInSightAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		private void Rise()
		{
		}

		private void SwitchSpotOn()
		{
		}

		private void FadeSpotIn()
		{
		}
	}
}
