using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AudioService;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeReadyNudgeView : UIPanel, IInjectable
	{
		[SerializeField]
		private TMP_Text count;

		[SerializeField]
		private AttractAnimation countPunch;

		[SerializeField]
		private CanvasGroup glow;

		[SerializeField]
		private float glowDimOpacity = 0.35f; // [recovered]

		[SerializeField]
		private float glowBrightOpacity = 0.8f; // [recovered]

		[SerializeField]
		[Unit(Units.Second)]
		private float glowPulseDuration = 1.1f; // [recovered]

		private IUpgradesService upgradesService;

		private IAudioService audioService;

		private Tween glowPulse;

		private int shownCount;

		[Inject]
		private void Construct(IUpgradesService upgradesService, IAudioService audioService)
		{
			// [recovered]
			this.upgradesService = upgradesService;
			this.audioService = audioService;
		}

		private void Start()
		{
			// [recovered]
			GameScripts.Currency.Common.Currency.OnCurrencyChanged += RefreshOnBalanceChange;
			upgradesService.OnPurchased += RefreshOnPurchase;
			Refresh();
		}

		private void OnDestroy()
		{
			// [recovered]
			GameScripts.Currency.Common.Currency.OnCurrencyChanged -= RefreshOnBalanceChange;
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= RefreshOnPurchase;
			}
			if (glowPulse != null)
			{
				glowPulse.Kill();
			}
		}

		private void RefreshOnBalanceChange(GameScripts.Currency.Common.Currency currency)
		{
			// [recovered]
			int previousCount = shownCount;
			Refresh();
			if (shownCount > previousCount)
			{
				audioService.PlayAtListener(SoundId.UpgradeBecameAvailable, 1f);
			}
		}

		private void RefreshOnPurchase(UpgradeRank rank)
		{
			// [recovered]
			Refresh();
		}

		private void Refresh()
		{
			// [recovered]
			int purchasable = upgradesService.CountPurchasable();
			if (purchasable == shownCount)
			{
				return;
			}
			bool increased = purchasable > shownCount;
			shownCount = purchasable;
			if (purchasable == 0)
			{
				HideNudge();
				return;
			}
			count.text = purchasable.ToString();
			ShowNudge();
			if (increased)
			{
				countPunch.StartAnimation();
			}
		}

		private void ShowNudge()
		{
			// [recovered]
			if (IsVisible)
			{
				return;
			}
			ShowRoot();
			if (glowPulse != null)
			{
				glowPulse.Kill();
			}
			glow.alpha = glowDimOpacity;
			glowPulse = glow.DOFade(glowBrightOpacity, glowPulseDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true)
				.SetLink(gameObject);
		}

		private void HideNudge()
		{
			// [recovered]
			HideRoot();
			if (glowPulse != null)
			{
				glowPulse.Kill();
			}
			glowPulse = null;
		}
	}
}
