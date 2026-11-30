using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
		[SerializeField]
		private Light spotLight;

		[SerializeField]
		private float riseDepth = 2f; // [recovered]

		[SerializeField]
		private float riseDuration = 1.2f; // [recovered]

		[SerializeField]
		private Ease riseEase = Ease.OutCubic; // [recovered]

		[SerializeField]
		private float spotFadeDuration = 0.5f; // [recovered]

		private IUpgradesService upgradesService;

		private ICameraService cameraService;

		private TicketScanner ticketScanner;

		private Vector3 placePosition;

		private float spotIntensity;

		private Tween rise;

		private Tween spotFade;

		private bool isWaitingToArrive;

		// [recovered]
		private TicketScanner TicketScanner
		{
			get
			{
				if ((bool)ticketScanner)
				{
					return ticketScanner;
				}
				return ticketScanner = GetComponent<TicketScanner>();
			}
		}

		// [recovered] TicketScanner.IsBought inlined: machine N is bought once the Machines upgrade value reaches N.
		private bool IsBought => upgradesService.GetValue(UpgradeId.Machines, 1f) >= TicketScanner.MachineNumber;

		private bool IsRising => rise != null && rise.IsActive(); // [recovered]

		public event Action OnRising;

		// [recovered]
		[Inject]
		private void Construct(IUpgradesService upgradesService, ICameraService cameraService)
		{
			this.upgradesService = upgradesService;
			this.cameraService = cameraService;
			upgradesService.OnPurchased += ArriveOnceBought;
			if (IsBought)
			{
				gameObject.SetActive(true);
			}
		}

		// [recovered]
		private void Awake()
		{
			placePosition = transform.position;
			spotIntensity = spotLight.intensity;
		}

		// [recovered]
		private void Start()
		{
			if (IsBought)
			{
				if (!IsRising)
				{
					SwitchSpotOn();
				}
			}
			else
			{
				gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			rise?.Kill();
			spotFade?.Kill();
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= ArriveOnceBought;
			}
		}

		// [recovered]
		private void ArriveOnceBought(UpgradeRank rank)
		{
			if (!this)
			{
				upgradesService.OnPurchased -= ArriveOnceBought;
				return;
			}
			if (rank.Id == UpgradeId.Machines && !gameObject.activeSelf && !isWaitingToArrive && IsBought)
			{
				ArriveInSightAsync(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		// [recovered]
		private async UniTaskVoid ArriveInSightAsync(CancellationToken cancellationToken)
		{
			isWaitingToArrive = true;
			try
			{
				await UniTask.WaitWhile(() => cameraService.IsViewCovered, PlayerLoopTiming.Update, cancellationToken);
			}
			finally
			{
				isWaitingToArrive = false;
			}
			Rise();
		}

		// [recovered] the start offset vector was lost; rising from riseDepth below the place position (field names).
		private void Rise()
		{
			gameObject.SetActive(true);
			spotFade?.Kill();
			spotLight.enabled = false;
			rise?.Kill();
			transform.position = placePosition + Vector3.down * riseDepth;
			rise = transform.DOMove(placePosition, riseDuration)
				.SetEase(riseEase)
				.OnStart(() => OnRising?.Invoke())
				.OnComplete(FadeSpotIn)
				.SetLink(gameObject);
		}

		// [recovered]
		private void SwitchSpotOn()
		{
			spotFade?.Kill();
			spotLight.intensity = spotIntensity;
			spotLight.enabled = true;
		}

		// [recovered]
		private void FadeSpotIn()
		{
			spotFade?.Kill();
			spotLight.intensity = 0f;
			spotLight.enabled = true;
			spotFade = spotLight.DOIntensity(spotIntensity, spotFadeDuration).SetLink(gameObject);
		}
	}
}
