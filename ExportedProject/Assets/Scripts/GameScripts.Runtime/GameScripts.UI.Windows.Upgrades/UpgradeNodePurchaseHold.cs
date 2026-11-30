using DG.Tweening;
using GameScripts.Audio;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.VibrationsService;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace GameScripts.UI.Windows.Upgrades
{
	[RequireComponent(typeof(UpgradeNodeView))]
	public class UpgradeNodePurchaseHold : MonoBehaviour, IInjectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, ISubmitHandler, IDeselectHandler
	{
		[SerializeField]
		private CanvasGroup holdFill;

		[SerializeField]
		private float sinkDuration = 0.15f; // [recovered]

		[SerializeField]
		private float fadeOutDuration = 0.25f; // [recovered]

		[SerializeField]
		private float holdSoundFadeDuration = 0.05f; // [recovered]

		private IUpgradesService upgradesService;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		private float holdDuration;

		private UpgradeNodeView node;

		private RectTransform holdFillRect;

		private Tween holdTween;

		private SoundHandle holdSound;

		private bool isHolding;

		private bool isHeldBySubmit;

		// [recovered]
		private UpgradeNodeView Node => node ? node : (node = GetComponent<UpgradeNodeView>());

		// [recovered]
		private RectTransform HoldFillRect => holdFillRect ? holdFillRect : (holdFillRect = (RectTransform)holdFill.transform);

		[Inject]
		private void Construct(IUpgradesService upgradesService, IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService, IConfigsProvider configsProvider)
		{
			// [recovered]
			this.upgradesService = upgradesService;
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.vibrationsService = vibrationsService;
			holdDuration = configsProvider.GetConfig<UpgradesConfig>().PurchaseHoldDuration;
		}

		private void OnDisable()
		{
			// [recovered]
			isHolding = false;
			holdSound.Stop();
			ResetHoldFillNow();
		}

		private void Update()
		{
			// [recovered] a hold started by Submit ends when the submit action is released
			if (isHeldBySubmit && !IsSubmitHeld())
			{
				CancelHold();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			// [recovered]
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				Press();
			}
		}

		public void OnSubmit(BaseEventData eventData)
		{
			// [recovered]
			Press();
			isHeldBySubmit = isHolding;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			// [recovered]
			CancelHold();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			// [recovered]
			CancelHold();
		}

		public void OnDeselect(BaseEventData eventData)
		{
			// [recovered]
			CancelHold();
		}

		private void Press()
		{
			// [recovered]
			if (Node.State == UpgradeRankState.Owned || Node.State == UpgradeRankState.FullGame)
			{
				return;
			}
			if (!upgradesService.CanPurchase(Node.Rank))
			{
				Refuse();
			}
			else
			{
				StartHold();
			}
		}

		private static bool IsSubmitHeld()
		{
			// [recovered]
			if (!EventSystem.current)
			{
				return false;
			}
			if (EventSystem.current.currentInputModule is InputSystemUIInputModule inputModule && inputModule.submit != null)
			{
				UnityEngine.InputSystem.InputAction action = inputModule.submit.action;
				return action != null && action.IsPressed();
			}
			return false;
		}

		private void StartHold()
		{
			// [recovered] the fill grows from anchorMax (1,0) to (1,1) over the configured hold duration
			isHolding = true;
			ResetHoldFillNow();
			holdTween = HoldFillRect.DOAnchorMax(Vector2.one, holdDuration).SetEase(Ease.Linear).SetUpdate(true)
				.OnComplete(Purchase);
			holdSound = audioService.PlayAtListener(SoundId.UpgradePurchaseHolding, 1f);
		}

		private void CancelHold()
		{
			// [recovered] the fill sinks back at a speed proportional to how far it got
			isHeldBySubmit = false;
			if (!isHolding)
			{
				return;
			}
			isHolding = false;
			holdSound.Stop(holdSoundFadeDuration);
			if (holdTween != null)
			{
				holdTween.Kill();
			}
			holdTween = HoldFillRect.DOAnchorMax(Vector2.right, HoldFillRect.anchorMax.y * sinkDuration).SetUpdate(true);
		}

		private void Purchase()
		{
			// [recovered]
			isHolding = false;
			holdSound.Stop(holdSoundFadeDuration);
			holdTween = holdFill.DOFade(0f, fadeOutDuration).SetUpdate(true).OnComplete(ResetHoldFillNow);
			if (!upgradesService.CanPurchase(Node.Rank))
			{
				Refuse();
				return;
			}
			upgradesService.Purchase(Node.Rank);
			audioService.PlayAtListener(SoundId.UpgradePurchased, 1f);
			cameraService.PlayShake(CameraShakeId.UpgradePurchased);
			vibrationsService.TriggerSuccess();
		}

		private void Refuse()
		{
			// [recovered]
			Node.PlayRefusal();
			audioService.PlayAtListener(SoundId.Error, 1f);
			cameraService.PlayShake(CameraShakeId.UpgradeRefused);
			vibrationsService.TriggerFailure();
		}

		private void ResetHoldFillNow()
		{
			// [recovered]
			if (holdTween != null)
			{
				holdTween.Kill();
				holdTween = null;
			}
			HoldFillRect.anchorMax = Vector2.right;
			holdFill.alpha = 1f;
		}
	}
}
