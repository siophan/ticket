using DG.Tweening;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.VibrationsService;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.Upgrades
{
	[RequireComponent(typeof(UpgradeNodeView))]
	public class UpgradeNodePurchaseHold : MonoBehaviour, IInjectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, ISubmitHandler, IDeselectHandler
	{
		[SerializeField]
		private CanvasGroup holdFill;

		[SerializeField]
		private float sinkDuration;

		[SerializeField]
		private float fadeOutDuration;

		[SerializeField]
		private float holdSoundFadeDuration;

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

		private UpgradeNodeView Node => null;

		private RectTransform HoldFillRect => null;

		[Inject]
		private void Construct(IUpgradesService upgradesService, IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService, IConfigsProvider configsProvider)
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnDeselect(BaseEventData eventData)
		{
		}

		private void Press()
		{
		}

		private static bool IsSubmitHeld()
		{
			return false;
		}

		private void StartHold()
		{
		}

		private void CancelHold()
		{
		}

		private void Purchase()
		{
		}

		private void Refuse()
		{
		}

		private void ResetHoldFillNow()
		{
		}
	}
}
